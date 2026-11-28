namespace QuickBite.Api.Application.DTOs.Products;

/// <summary>
/// Administrative representation of a product-ingredient rule, including ingredient active status.
/// </summary>
public sealed record ProductIngredientResponse(
    Guid IngredientId,
    string IngredientName,
    bool IsActive,
    bool IsDefault,
    bool IsRequired,
    bool CanRemove,
    bool CanAdd,
    decimal RemovalPrice,
    decimal AdditionPrice);

/// <summary>
/// Public menu representation of an active ingredient participating in a product.
/// </summary>
public sealed record PublicProductIngredientResponse(
    Guid IngredientId,
    string IngredientName,
    bool IsDefault,
    bool IsRequired,
    bool CanRemove,
    bool CanAdd,
    decimal RemovalPrice,
    decimal AdditionPrice);

/// <summary>
/// Summary projection of a product used in listing endpoints.
/// </summary>
public sealed record ProductSummaryResponse(
    Guid Id,
    string Name,
    string? Description,
    decimal BasePrice,
    Guid CategoryId,
    string CategoryName,
    bool IsActive,
    bool IsAvailable);

/// <summary>
/// Public summary projection of an available menu product.
/// </summary>
public sealed record PublicProductSummaryResponse(
    Guid Id,
    string Name,
    string? Description,
    decimal BasePrice,
    Guid CategoryId,
    string CategoryName);

/// <summary>
/// Full administrative representation of a product including all configured ingredients and audit timestamps.
/// </summary>
public sealed record ProductDetailResponse(
    Guid Id,
    string Name,
    string? Description,
    decimal BasePrice,
    Guid CategoryId,
    string CategoryName,
    bool IsActive,
    bool IsAvailable,
    IReadOnlyList<ProductIngredientResponse> Ingredients,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

/// <summary>
/// Full public menu representation of an available product, exposing only active standard ingredients
/// and active customization options.
/// </summary>
public sealed record PublicProductDetailResponse(
    Guid Id,
    string Name,
    string? Description,
    decimal BasePrice,
    Guid CategoryId,
    string CategoryName,
    IReadOnlyList<PublicProductIngredientResponse> Ingredients);

/// <summary>
/// Public menu category grouping containing an active category and its currently available products.
/// </summary>
public sealed record MenuCategoryResponse(
    Guid CategoryId,
    string CategoryName,
    string? CategoryDescription,
    IReadOnlyList<PublicProductSummaryResponse> Products);
