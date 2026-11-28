namespace QuickBite.Api.Application.Interfaces;

/// <summary>
/// Defines administrative product management and public menu query operations.
/// </summary>
public interface IProductService
{
    /// <summary>
    /// Retrieves all products (active and inactive) for administrative views with optional filters.
    /// </summary>
    Task<IReadOnlyList<ProductSummaryResponse>> GetAllProductsAsync(
        Guid? categoryId = null,
        bool? isActive = null,
        string? search = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves full administrative details for a product, including all configured ingredients.
    /// </summary>
    Task<ProductDetailResponse> GetProductByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new product in an inactive state until an administrator completes configuration and activates it.
    /// </summary>
    Task<ProductDetailResponse> CreateProductAsync(
        CreateProductRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing product's name, description, base price, and category assignment.
    /// </summary>
    Task<ProductDetailResponse> UpdateProductAsync(
        Guid id,
        UpdateProductRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Explicitly activates a product so it becomes eligible for public menu display (idempotent).
    /// </summary>
    Task ActivateProductAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Soft-deactivates a product so it is hidden from public menu endpoints without physical deletion (idempotent).
    /// </summary>
    Task DeactivateProductAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves publicly available products with optional category and search filters.
    /// </summary>
    Task<IReadOnlyList<PublicProductSummaryResponse>> GetPublicProductsAsync(
        Guid? categoryId = null,
        string? search = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves full public details for an available product, omitting inactive optional add-on ingredients.
    /// Returns 404 Not Found if the product does not exist or is currently unavailable.
    /// </summary>
    Task<PublicProductDetailResponse> GetPublicProductByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves available products belonging to a specific active category.
    /// Returns 404 Not Found if the category does not exist or is inactive.
    /// </summary>
    Task<IReadOnlyList<PublicProductSummaryResponse>> GetPublicProductsByCategoryAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves all active categories grouped with their currently available products.
    /// </summary>
    Task<IReadOnlyList<MenuCategoryResponse>> GetPublicMenuAsync(CancellationToken cancellationToken = default);
}
