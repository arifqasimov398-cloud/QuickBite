namespace QuickBite.Api.Application.DTOs.Auth;

/// <summary>
/// Successful authentication payload containing a signed JWT access token and safe user identity details.
/// </summary>
public sealed record AuthResponse(
    string AccessToken,
    string TokenType,
    DateTime ExpiresAt,
    Guid UserId,
    string FullName,
    string Email,
    string Role);
