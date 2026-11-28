namespace QuickBite.Api.Application.Interfaces;

/// <summary>
/// Defines authentication and current-user business operations.
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Registers a new customer account after validating input, password rules, and email uniqueness.
    /// </summary>
    Task<UserResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Authenticates a user by normalized email and password and issues a signed JWT access token.
    /// </summary>
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves safe profile information for the currently authenticated active user.
    /// </summary>
    Task<UserResponse> GetCurrentUserAsync(Guid userId, CancellationToken cancellationToken = default);
}
