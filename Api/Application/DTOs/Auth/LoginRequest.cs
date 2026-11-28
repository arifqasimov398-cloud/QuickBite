namespace QuickBite.Api.Application.DTOs.Auth;

/// <summary>
/// Request payload for authenticating an existing user with email and password credentials.
/// </summary>
public sealed record LoginRequest
{
    /// <summary>
    /// Gets the user's email address.
    /// </summary>
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "A valid email address is required.")]
    public string Email { get; init; } = string.Empty;

    /// <summary>
    /// Gets the user's plain-text password.
    /// </summary>
    [Required(ErrorMessage = "Password is required.")]
    public string Password { get; init; } = string.Empty;
}
