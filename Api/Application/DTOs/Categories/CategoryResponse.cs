namespace QuickBite.Api.Application.DTOs.Categories;

/// <summary>
/// Public and administrative representation of a menu category.
/// </summary>
public sealed record CategoryResponse(
    Guid Id,
    string Name,
    string? Description,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
