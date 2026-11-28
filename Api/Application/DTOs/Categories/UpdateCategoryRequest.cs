namespace QuickBite.Api.Application.DTOs.Categories;

/// <summary>
/// Request payload for updating an existing menu category's editable details.
/// Activation and deactivation are handled through dedicated endpoints.
/// </summary>
public sealed record UpdateCategoryRequest
{
    /// <summary>
    /// Gets the updated category display name (required, maximum 100 characters).
    /// </summary>
    [Required(ErrorMessage = "Category name is required.")]
    [MaxLength(100, ErrorMessage = "Category name must not exceed 100 characters.")]
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Gets the updated optional category description (maximum 500 characters).
    /// </summary>
    [MaxLength(500, ErrorMessage = "Category description must not exceed 500 characters.")]
    public string? Description { get; init; }
}
