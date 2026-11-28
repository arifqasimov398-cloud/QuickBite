namespace QuickBite.Api.Application.Services;

/// <summary>
/// Implements customer registration, credential login, and current-user retrieval business rules.
/// </summary>
public sealed class AuthService(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwtTokenService,
    ILogger<AuthService> logger) : IAuthService
{
    private const int MinPasswordLength = 8;
    private const int MaxFullNameLength = 100;
    private const int MaxEmailLength = 256;
    private const string GenericInvalidCredentialsMessage = "Invalid email or password.";

    /// <summary>
    /// Registers a new customer account.
    /// Enforces trimmed non-empty names, valid normalized unique emails, minimum password strength,
    /// BCrypt's 72-byte UTF-8 ceiling, password confirmation matching, and fixed <see cref="UserRole.Customer"/> assignment.
    /// </summary>
    public async Task<UserResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        string fullName = request.FullName?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new BadRequestException("Full name is required.");
        }

        if (fullName.Length > MaxFullNameLength)
        {
            throw new BadRequestException($"Full name must not exceed {MaxFullNameLength} characters.");
        }

        string normalizedEmail = NormalizeAndValidateEmail(request.Email);
        ValidateRegistrationPassword(request.Password, request.ConfirmPassword);

        // Pre-check uniqueness to return a clear 409 Conflict before computing a costly BCrypt hash.
        bool emailExists = await userRepository.ExistsByEmailAsync(normalizedEmail, cancellationToken);
        if (emailExists)
        {
            throw new ConflictException("An account with this email address already exists.");
        }

        // Always enforce Customer role and active status on self-registration so callers cannot elevate privileges.
        User user = new()
        {
            FullName = fullName,
            Email = normalizedEmail,
            PasswordHash = passwordHasher.HashPassword(request.Password),
            Role = UserRole.Customer,
            IsActive = true
        };

        try
        {
            await userRepository.AddAsync(user, cancellationToken);
            await userRepository.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsSqlUniqueViolation(ex))
        {
            // Handle concurrent registration race conditions that pass the pre-check simultaneously.
            throw new ConflictException("An account with this email address already exists.");
        }

        logger.LogInformation("Registered new customer account {UserId}.", user.Id);
        return MapToUserResponse(user);
    }

    /// <summary>
    /// Authenticates an active user by normalized email and BCrypt password verification and issues a JWT.
    /// Returns a generic error for nonexistent accounts, wrong passwords, or inactive accounts to prevent account enumeration.
    /// </summary>
    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrEmpty(request.Password))
        {
            throw new BadRequestException("Email and password are required.");
        }

        string normalizedEmail = NormalizeAndValidateEmail(request.Email);

        User? user = await userRepository.GetByEmailAsync(normalizedEmail, cancellationToken);

        // Reject missing accounts, inactive accounts, and wrong passwords with the same generic 401 error
        // so attackers cannot probe which email addresses exist in QuickBite.
        if (user is null
            || !user.IsActive
            || !passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            logger.LogWarning("Authentication failed for a login attempt.");
            throw new UnauthorizedException(GenericInvalidCredentialsMessage);
        }

        JwtTokenResult tokenResult = jwtTokenService.GenerateToken(user);
        logger.LogInformation("User {UserId} ({Role}) authenticated successfully.", user.Id, user.Role);

        return new AuthResponse(
            AccessToken: tokenResult.AccessToken,
            TokenType: "Bearer",
            ExpiresAt: tokenResult.ExpiresAt,
            UserId: user.Id,
            FullName: user.FullName,
            Email: user.Email,
            Role: user.Role.ToString());
    }

    /// <summary>
    /// Retrieves safe profile details for the authenticated user ID extracted from JWT claims.
    /// Re-verifies account existence and active status against the database so deactivated accounts
    /// cannot continue using previously issued tokens.
    /// </summary>
    public async Task<UserResponse> GetCurrentUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
        {
            throw new UnauthorizedException("Invalid authentication token.");
        }

        User? user = await userRepository.GetByIdAsync(userId, cancellationToken);
        if (user is null || !user.IsActive)
        {
            throw new UnauthorizedException("The authenticated user account is unavailable or inactive.");
        }

        return MapToUserResponse(user);
    }

    /// <summary>
    /// Normalizes email addresses consistently (trimmed and lowercase) before persistence or lookup
    /// so duplicate detection and login matching behave identically across case variations.
    /// </summary>
    private static string NormalizeAndValidateEmail(string? email)
    {
        string normalized = email?.Trim().ToLowerInvariant() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new BadRequestException("Email is required.");
        }

        if (normalized.Length > MaxEmailLength || !IsValidEmailFormat(normalized))
        {
            throw new BadRequestException("A valid email address is required.");
        }

        return normalized;
    }

    /// <summary>
    /// Validates email syntax including requiring a domain dot (e.g., user@example.com) so malformed inputs are rejected.
    /// </summary>
    private static bool IsValidEmailFormat(string email)
    {
        if (email.Contains(' '))
        {
            return false;
        }

        try
        {
            MailAddress address = new(email);
            if (!string.Equals(address.Address, email, StringComparison.Ordinal))
            {
                return false;
            }

            int atIndex = email.LastIndexOf('@');
            if (atIndex <= 0 || atIndex == email.Length - 1)
            {
                return false;
            }

            string domain = email[(atIndex + 1)..];
            return domain.Contains('.') && !domain.StartsWith('.') && !domain.EndsWith('.');
        }
        catch (FormatException)
        {
            return false;
        }
    }

    /// <summary>
    /// Enforces minimum password length, BCrypt's 72-byte UTF-8 ceiling, and exact confirmation match.
    /// </summary>
    private void ValidateRegistrationPassword(string? password, string? confirmPassword)
    {
        if (string.IsNullOrEmpty(password) || password.Length < MinPasswordLength)
        {
            throw new BadRequestException($"Password must be at least {MinPasswordLength} characters long.");
        }

        // Reject passwords exceeding BCrypt's 72-byte UTF-8 limit to avoid silent truncation.
        if (passwordHasher.ExceedsMaxByteLength(password))
        {
            throw new BadRequestException(
                $"Password must not exceed {IPasswordHasher.MaxPasswordUtf8Bytes} UTF-8 bytes.");
        }

        if (!string.Equals(password, confirmPassword, StringComparison.Ordinal))
        {
            throw new BadRequestException("Password and confirmation password do not match.");
        }
    }

    private static bool IsSqlUniqueViolation(DbUpdateException exception)
    {
        return exception.InnerException is SqlException sqlException
            && (sqlException.Number == 2601 || sqlException.Number == 2627);
    }

    private static UserResponse MapToUserResponse(User user)
    {
        return new UserResponse(
            Id: user.Id,
            FullName: user.FullName,
            Email: user.Email,
            Role: user.Role.ToString(),
            IsActive: user.IsActive,
            CreatedAt: user.CreatedAt);
    }
}
