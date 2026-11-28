namespace QuickBite.Api.Persistence.Repositories.Interfaces;

/// <summary>
/// Defines product-specific asynchronous queries extending <see cref="IGenericRepository{T}"/>.
/// </summary>
public interface IProductRepository : IGenericRepository<Product>
{
    /// <summary>
    /// Retrieves all products with category and ingredient composition loaded for administrative inspection,
    /// supporting optional category, active-status, and search filtering.
    /// </summary>
    Task<IReadOnlyList<Product>> GetAllWithDetailsAsync(
        Guid? categoryId = null,
        bool? isActive = null,
        string? search = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves only active and publicly available products with category and ingredients loaded,
    /// supporting optional category and search filters without N+1 queries.
    /// </summary>
    Task<IReadOnlyList<Product>> GetAvailableProductsAsync(
        Guid? categoryId = null,
        string? search = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a single product with its category and ingredient composition loaded.
    /// </summary>
    Task<Product?> GetByIdWithDetailsAsync(
        Guid id,
        bool trackChanges = false,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Loads multiple products with their categories and ingredient compositions in a single batched query
    /// to support consistent, N+1-free multi-item order validation.
    /// </summary>
    Task<IReadOnlyList<Product>> GetByIdsWithDetailsAsync(
        IReadOnlyCollection<Guid> ids,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks whether a product with the specified name already exists in the given category (case-insensitive).
    /// </summary>
    Task<bool> ExistsByNameInCategoryAsync(
        string name,
        Guid categoryId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks whether another product (excluding <paramref name="excludeProductId"/>) uses the same name
    /// within the given category (case-insensitive).
    /// </summary>
    Task<bool> ExistsByNameInCategoryExcludingIdAsync(
        string name,
        Guid categoryId,
        Guid excludeProductId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks whether a product with the specified identifier exists.
    /// </summary>
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
