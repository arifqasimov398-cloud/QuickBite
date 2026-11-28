namespace QuickBite.Api.Application.DTOs.Users;

/// <summary>
/// Safe user representation returned by API endpoints. Never exposes <see cref="User.PasswordHash"/>.
/// </summary>
public sealed record UserResponse(
    Guid Id,
    string FullName,
    string Email,
    string Role,
    bool IsActive,
    DateTime CreatedAt);
