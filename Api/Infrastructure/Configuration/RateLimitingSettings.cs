namespace QuickBite.Api.Infrastructure.Configuration;

/// <summary>
/// Named ASP.NET Core rate-limiting policy constants applied to sensitive authentication endpoints.
/// </summary>
public static class RateLimitingPolicies
{
    /// <summary>
    /// Fixed-window rate-limiting policy protecting <c>POST /api/auth/login</c> against credential brute-forcing.
    /// </summary>
    public const string Login = "auth-login";

    /// <summary>
    /// Fixed-window rate-limiting policy protecting <c>POST /api/auth/register</c> against automated account spam.
    /// </summary>
    public const string Register = "auth-register";
}

/// <summary>
/// Configurable fixed-window parameters for an individual rate-limiting policy.
/// </summary>
public sealed class FixedWindowRateLimitOptions
{
    /// <summary>
    /// Gets or sets the maximum number of requests permitted per client IP within <see cref="WindowSeconds"/>.
    /// </summary>
    [Range(1, 10000)]
    public int PermitLimit { get; set; } = 10;

    /// <summary>
    /// Gets or sets the fixed window duration in seconds.
    /// </summary>
    [Range(1, 3600)]
    public int WindowSeconds { get; set; } = 60;

    /// <summary>
    /// Gets or sets the maximum queued requests (0 rejects excess requests immediately with HTTP 429).
    /// </summary>
    [Range(0, 100)]
    public int QueueLimit { get; set; }
}

/// <summary>
/// Configurable ASP.NET Core rate-limiting settings for QuickBite authentication endpoints.
/// Partitioning strictly uses <c>HttpContext.Connection.RemoteIpAddress</c> and never trusts unverified client headers.
/// </summary>
public sealed class RateLimitingSettings
{
    /// <summary>
    /// Configuration section name inside appsettings.
    /// </summary>
    public const string SectionName = "RateLimitingSettings";

    /// <summary>
    /// Gets or sets rate-limiting settings for <c>POST /api/auth/login</c>.
    /// </summary>
    [Required]
    public FixedWindowRateLimitOptions Login { get; set; } = new()
    {
        PermitLimit = 10,
        WindowSeconds = 60,
        QueueLimit = 0
    };

    /// <summary>
    /// Gets or sets rate-limiting settings for <c>POST /api/auth/register</c>.
    /// </summary>
    [Required]
    public FixedWindowRateLimitOptions Register { get; set; } = new()
    {
        PermitLimit = 5,
        WindowSeconds = 60,
        QueueLimit = 0
    };
}

/// <summary>
/// Configurable HTTP transport security settings such as maximum request payload size.
/// </summary>
public sealed class ApiSecuritySettings
{
    /// <summary>
    /// Configuration section name inside appsettings.
    /// </summary>
    public const string SectionName = "ApiSecuritySettings";

    /// <summary>
    /// Gets or sets the maximum allowed HTTP request body size in bytes (default 1 MB = 1,048,576 bytes).
    /// </summary>
    [Range(1024, 10_485_760)]
    public long MaxRequestBodySizeBytes { get; set; } = 1_048_576;

    /// <summary>
    /// Gets or sets the explicit list of permitted frontend origins for CORS requests.
    /// Never uses unrestricted wildcards; empty array disables cross-origin browser access.
    /// </summary>
    public string[] AllowedCorsOrigins { get; set; } = [];
}
