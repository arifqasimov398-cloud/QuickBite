namespace QuickBite.Api.Infrastructure.Security;

/// <summary>
/// Configurable BCrypt hashing parameters bound from application configuration.
/// Increasing <see cref="WorkFactor"/> strengthens newly created hashes while preserving verification
/// compatibility with existing stored hashes (each BCrypt hash embeds its own work factor).
/// </summary>
public sealed class PasswordHashingSettings
{
    /// <summary>
    /// Configuration section name inside appsettings.
    /// </summary>
    public const string SectionName = "PasswordHashingSettings";

    /// <summary>
    /// Gets or sets the BCrypt cost factor (default 12; allowed range 10–16).
    /// </summary>
    [Range(10, 16)]
    public int WorkFactor { get; set; } = 12;
}
