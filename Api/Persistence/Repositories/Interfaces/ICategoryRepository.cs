namespace QuickBite.Api.Persistence.Repositories.Interfaces;

/// <summary>
/// Defines category-specific asynchronous database queries extending <see cref="IGenericRepository{T}"/>.
/// </summary>
public interface ICategoryRepository : IGenericRepository<Category>
{
    /// <summary>
    /// Retrieves all active categories ordered alphabetically by name without change tracking.
    /// </summary>
    Task<IReadOnlyList<Category>> GetActiveCategoriesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves all categories (both active and inactive) ordered alphabetically by name without change tracking.
    /// </summary>
    Task<IReadOnlyList<Category>> GetAllCategoriesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks whether a category with the specified name already exists (case-insensitive).
    /// </summary>
    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks whether another category (excluding <paramref name="excludeId"/>) already uses the specified name (case-insensitive).
    /// </summary>
    Task<bool> ExistsByNameExcludingIdAsync(
        string name,
        Guid excludeId,
        CancellationToken cancellationToken = default);
}
