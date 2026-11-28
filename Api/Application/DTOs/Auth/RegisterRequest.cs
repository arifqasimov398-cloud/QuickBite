namespace QuickBite.Api.Application.DTOs.Auth;

/// <summary>
/// Request payload for registering a new customer account.
/// Intentionally excludes Role, IsActive, Id, and PasswordHash to prevent mass-assignment privilege escalation.
/// </summary>
public sealed record RegisterRequest
{
    /// <summary>
    /// Gets the customer's full display name.
    /// </summary>
    [Required(ErrorMessage = "Full name is required.")]
    [MaxLength(100, ErrorMessage = "Full name must not exceed 100 characters.")]
    public string FullName { get; init; } = string.Empty;

    /// <summary>
    /// Gets the customer's email address.
    /// </summary>
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "A valid email address is required.")]
    [MaxLength(256, ErrorMessage = "Email must not exceed 256 characters.")]
    public string Email { get; init; } = string.Empty;

    /// <summary>
    /// Gets the plain-text password (minimum 8 characters, maximum 72 UTF-8 bytes).
    /// </summary>
    [Required(ErrorMessage = "Password is required.")]
    [MinLength(8, ErrorMessage = "Password must be at least 8 characters long.")]
    public string Password { get; init; } = string.Empty;

    /// <summary>
    /// Gets the password confirmation, which must match <see cref="Password"/>.
    /// </summary>
    [Required(ErrorMessage = "Password confirmation is required.")]
    [Compare(nameof(Password), ErrorMessage = "Password and confirmation password do not match.")]
    public string ConfirmPassword { get; init; } = string.Empty;
}
