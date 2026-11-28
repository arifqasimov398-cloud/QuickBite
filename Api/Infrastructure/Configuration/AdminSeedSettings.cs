namespace QuickBite.Api.Infrastructure.Configuration;

/// <summary>
/// Strongly typed configuration for seeding the initial system administrator account at startup.
/// </summary>
public sealed class AdminSeedSettings
{
    /// <summary>
    /// Configuration section name inside appsettings and secret stores.
    /// </summary>
    public const string SectionName = "AdminSeedSettings";

    /// <summary>
    /// Gets or sets the initial administrator email address.
    /// </summary>
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the initial administrator password supplied via secret storage (never hardcoded).
    /// </summary>
    [Required]
    [MinLength(8)]
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the initial administrator display name.
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;
}
