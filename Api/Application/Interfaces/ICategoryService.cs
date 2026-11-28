namespace QuickBite.Api.Application.Interfaces;

/// <summary>
/// Defines business operations for public category browsing and administrative category management.
/// </summary>
public interface ICategoryService
{
    /// <summary>
    /// Retrieves all active categories visible to public menu consumers.
    /// </summary>
    Task<IReadOnlyList<CategoryResponse>> GetActiveCategoriesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves all categories, including inactive categories, for administrative management.
    /// </summary>
    Task<IReadOnlyList<CategoryResponse>> GetAllCategoriesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a single category by ID. When <paramref name="includeInactive"/> is <c>false</c>,
    /// inactive categories are treated as unavailable and result in a 404 Not Found error.
    /// </summary>
    Task<CategoryResponse> GetCategoryByIdAsync(
        Guid id,
        bool includeInactive = false,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new active category after validating name/description rules and case-insensitive uniqueness.
    /// </summary>
    Task<CategoryResponse> CreateCategoryAsync(
        CreateCategoryRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing category's name and description while preserving uniqueness across other categories.
    /// </summary>
    Task<CategoryResponse> UpdateCategoryAsync(
        Guid id,
        UpdateCategoryRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Soft-deactivates an existing category so it disappears from public endpoints without breaking historical records.
    /// </summary>
    Task DeactivateCategoryAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Reactivates an existing category so it becomes visible on public endpoints again.
    /// </summary>
    Task ActivateCategoryAsync(Guid id, CancellationToken cancellationToken = default);
}
