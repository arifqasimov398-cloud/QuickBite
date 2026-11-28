namespace QuickBite.Api.Application.DTOs.Ingredients;

/// <summary>
/// Request payload for creating a new ingredient.
/// Intentionally excludes protected server-managed fields (Id, IsActive, CreatedAt, UpdatedAt).
/// </summary>
public sealed record CreateIngredientRequest
{
    /// <summary>
    /// Gets the ingredient name (required, maximum 100 characters).
    /// </summary>
    [Required(ErrorMessage = "Ingredient name is required.")]
    [MaxLength(100, ErrorMessage = "Ingredient name must not exceed 100 characters.")]
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Gets an optional ingredient description (maximum 500 characters).
    /// </summary>
    [MaxLength(500, ErrorMessage = "Ingredient description must not exceed 500 characters.")]
    public string? Description { get; init; }
}
