namespace QuickBite.Api.Application.DTOs.Ingredients;

/// <summary>
/// Administrative representation of an ingredient returned by API endpoints.
/// </summary>
public sealed record IngredientResponse(
    Guid Id,
    string Name,
    string? Description,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
