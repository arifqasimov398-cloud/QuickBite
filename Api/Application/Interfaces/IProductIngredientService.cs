namespace QuickBite.Api.Application.Interfaces;

/// <summary>
/// Defines administrative operations for managing a product's ingredient composition and customization rules.
/// </summary>
public interface IProductIngredientService
{
    /// <summary>
    /// Retrieves all ingredient configurations currently assigned to a product.
    /// </summary>
    Task<IReadOnlyList<ProductIngredientResponse>> GetProductIngredientsAsync(
        Guid productId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Validates and atomically replaces a product's complete ingredient composition and pricing rules.
    /// </summary>
    Task<IReadOnlyList<ProductIngredientResponse>> UpdateProductIngredientsAsync(
        Guid productId,
        UpdateProductIngredientsRequest request,
        CancellationToken cancellationToken = default);
}
