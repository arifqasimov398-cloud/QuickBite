namespace QuickBite.Api.Application.Interfaces;

/// <summary>
/// Provides pure, synchronous, server-authoritative order-level pricing calculations
/// (automatic discount tiers, delivery fee eligibility, and final total).
/// Reused identically by both order preview and order creation.
/// </summary>
public interface IOrderPricingService
{
    /// <summary>
    /// Determines the single applicable automatic discount percentage (0, 10, or 15) from the pre-discount subtotal.
    /// </summary>
    decimal CalculateDiscountPercentage(decimal subtotal);

    /// <summary>
    /// Calculates and rounds the monetary discount amount (<c>Subtotal * DiscountPercentage / 100</c>).
    /// </summary>
    decimal CalculateDiscountAmount(decimal subtotal, decimal discountPercentage);

    /// <summary>
    /// Determines the delivery fee using <paramref name="orderType"/> and the pre-discount <paramref name="subtotal"/>.
    /// </summary>
    decimal CalculateDeliveryFee(decimal subtotal, OrderType orderType);

    /// <summary>
    /// Calculates and rounds the final order total (<c>Subtotal - DiscountAmount + DeliveryFee</c>).
    /// </summary>
    decimal CalculateTotalAmount(decimal subtotal, decimal discountAmount, decimal deliveryFee);

    /// <summary>
    /// Executes the full order pricing sequence and returns a validated <see cref="OrderPricingResult"/>.
    /// </summary>
    OrderPricingResult CalculateOrderPricing(decimal subtotal, OrderType orderType);
}
