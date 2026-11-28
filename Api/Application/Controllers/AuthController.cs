namespace QuickBite.Api.Application.Controllers;

/// <summary>
/// Exposes authentication, current-user profile, and temporary development role-verification endpoints.
/// Delegates all business logic to <see cref="IAuthService"/> without accessing <see cref="AppDbContext"/> directly.
/// </summary>
[ApiController]
[Route("api/auth")]
public sealed class AuthController(
    IAuthService authService,
    IHostEnvironment environment) : ControllerBase
{
    /// <summary>
    /// Registers a new customer account.
    /// </summary>
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitingPolicies.Register)]
    [HttpPost("register")]
    [EndpointSummary("Register Customer Account")]
    [EndpointDescription("Registers a new Customer account (minimum 8 chars, maximum 72 UTF-8 bytes password). Protected by IP-based fixed-window rate limiting (429 Too Many Requests with Retry-After).")]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<UserResponse>> Register(
        [FromBody] RegisterRequest request,
        CancellationToken cancellationToken)
    {
        UserResponse createdUser = await authService.RegisterAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, createdUser);
    }

    /// <summary>
    /// Authenticates an existing active user and returns a signed JWT Bearer access token.
    /// </summary>
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitingPolicies.Login)]
    [HttpPost("login")]
    [EndpointSummary("Authenticate User & Issue JWT")]
    [EndpointDescription("Authenticates an existing active user with email and password and issues an HMAC-SHA256 signed JWT Bearer token. Protected by IP-based fixed-window rate limiting (429 Too Many Requests with Retry-After).")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<AuthResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        AuthResponse authResponse = await authService.LoginAsync(request, cancellationToken);
        return Ok(authResponse);
    }

    /// <summary>
    /// Retrieves safe profile information for the currently authenticated user.
    /// The user identifier is extracted strictly from authenticated JWT claims and never accepted as a request parameter.
    /// </summary>
    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserResponse>> GetCurrentUser(CancellationToken cancellationToken)
    {
        Guid userId = ExtractAuthenticatedUserId();
        UserResponse currentUser = await authService.GetCurrentUserAsync(userId, cancellationToken);
        return Ok(currentUser);
    }

    /// <summary>
    /// TEMPORARY DEVELOPMENT TEST ENDPOINT: Verifies that Customer role authorization succeeds (200)
    /// while unauthenticated requests return 401 and non-Customer roles return 403.
    /// </summary>
    [Authorize(Roles = nameof(UserRole.Customer))]
    [HttpGet("customer-test")]
    [EndpointSummary("[Temporary Dev Test] Verify Customer Role Access")]
    [EndpointDescription("Temporary Phase 01 development endpoint used solely to verify Customer role-based authorization.")]
    [ProducesResponseType(typeof(RoleTestResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public ActionResult<RoleTestResponse> CustomerRoleTest()
    {
        if (!environment.IsDevelopment())
        {
            return NotFound();
        }

        Guid userId = ExtractAuthenticatedUserId();
        return Ok(new RoleTestResponse(
            Message: "Temporary development test endpoint: Customer role access granted.",
            UserId: userId,
            Role: nameof(UserRole.Customer),
            IsTemporaryDevelopmentEndpoint: true));
    }

    /// <summary>
    /// TEMPORARY DEVELOPMENT TEST ENDPOINT: Verifies that Admin role authorization succeeds (200)
    /// while unauthenticated requests return 401 and Customer role requests return 403.
    /// </summary>
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpGet("admin-test")]
    [EndpointSummary("[Temporary Dev Test] Verify Admin Role Access")]
    [EndpointDescription("Temporary Phase 01 development endpoint used solely to verify Admin role-based authorization.")]
    [ProducesResponseType(typeof(RoleTestResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public ActionResult<RoleTestResponse> AdminRoleTest()
    {
        if (!environment.IsDevelopment())
        {
            return NotFound();
        }

        Guid userId = ExtractAuthenticatedUserId();
        return Ok(new RoleTestResponse(
            Message: "Temporary development test endpoint: Admin role access granted.",
            UserId: userId,
            Role: nameof(UserRole.Admin),
            IsTemporaryDevelopmentEndpoint: true));
    }

    /// <summary>
    /// Extracts the authenticated user ID exclusively from validated JWT claims to prevent IDOR attacks.
    /// </summary>
    private Guid ExtractAuthenticatedUserId()
    {
        string? subject = User.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(subject, out Guid userId) || userId == Guid.Empty)
        {
            throw new UnauthorizedException("Invalid authentication token.");
        }

        return userId;
    }
}

/// <summary>
/// Response payload returned by temporary development role-verification endpoints.
/// </summary>
public sealed record RoleTestResponse(
    string Message,
    Guid UserId,
    string Role,
    bool IsTemporaryDevelopmentEndpoint);
