namespace QuickBite.Api.Application.Interfaces;

/// <summary>
/// Validates product customization selections and computes server-authoritative unit and total prices.
/// Designed for both customer preview requests and direct in-process reuse by the future Order Service.
/// </summary>
public interface IProductCustomizationService
{
    /// <summary>
    /// Loads the target product and ingredient configuration, validates availability and selections,
    /// and calculates the customized unit price and total price without persisting any data.
    /// </summary>
    Task<ProductCustomizationResponse> CalculateCustomizationAsync(
        Guid productId,
        ProductCustomizationRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Validates selections and calculates customized pricing for an already-loaded available <see cref="Product"/> graph.
    /// </summary>
    ProductCustomizationResponse CalculateForProduct(
        Product product,
        ProductCustomizationRequest request);
}
