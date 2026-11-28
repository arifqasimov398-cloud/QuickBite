namespace QuickBite.Api.Infrastructure.Authentication;

/// <summary>
/// Strongly typed configuration settings for JSON Web Token (JWT) generation and validation.
/// </summary>
public sealed class JwtSettings
{
    /// <summary>
    /// Configuration section name inside appsettings and secret stores.
    /// </summary>
    public const string SectionName = "JwtSettings";

    /// <summary>
    /// Gets or sets the symmetric signing key. Must be at least 32 UTF-8 bytes (256 bits) for HMAC-SHA256.
    /// </summary>
    [Required]
    public string SecretKey { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the expected token issuer (<c>iss</c> claim).
    /// </summary>
    [Required]
    public string Issuer { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the expected token audience (<c>aud</c> claim).
    /// </summary>
    [Required]
    public string Audience { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the access token lifetime in minutes.
    /// </summary>
    [Range(1, 1440)]
    public int ExpirationMinutes { get; set; } = 60;
}
