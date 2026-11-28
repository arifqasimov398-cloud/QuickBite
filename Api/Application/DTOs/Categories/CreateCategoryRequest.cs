namespace QuickBite.Api.Application.DTOs.Categories;

/// <summary>
/// Request payload for creating a new menu category.
/// Intentionally excludes Id, IsActive, CreatedAt, and UpdatedAt so clients cannot set server-managed fields.
/// </summary>
public sealed record CreateCategoryRequest
{
    /// <summary>
    /// Gets the category display name (required, maximum 100 characters).
    /// </summary>
    [Required(ErrorMessage = "Category name is required.")]
    [MaxLength(100, ErrorMessage = "Category name must not exceed 100 characters.")]
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Gets an optional category description (maximum 500 characters).
    /// </summary>
    [MaxLength(500, ErrorMessage = "Category description must not exceed 500 characters.")]
    public string? Description { get; init; }
}
