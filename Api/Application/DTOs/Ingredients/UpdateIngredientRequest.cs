namespace QuickBite.Api.Application.DTOs.Ingredients;

/// <summary>
/// Request payload for updating an existing ingredient's name and description.
/// Activation and deactivation are handled through dedicated endpoints.
/// </summary>
public sealed record UpdateIngredientRequest
{
    /// <summary>
    /// Gets the updated ingredient name (required, maximum 100 characters).
    /// </summary>
    [Required(ErrorMessage = "Ingredient name is required.")]
    [MaxLength(100, ErrorMessage = "Ingredient name must not exceed 100 characters.")]
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Gets the updated optional ingredient description (maximum 500 characters).
    /// </summary>
    [MaxLength(500, ErrorMessage = "Ingredient description must not exceed 500 characters.")]
    public string? Description { get; init; }
}
