namespace QuickBite.Api.Application.DTOs.Orders;

/// <summary>
/// Server-calculated order-level pricing breakdown including automatic discount tier,
/// delivery fee eligibility, and final payable amount in AZN.
/// </summary>
/// <param name="Subtotal">Pre-discount sum of all order item line totals.</param>
/// <param name="DiscountPercentage">Applicable automatic discount tier expressed as a whole percentage (0, 10, or 15).</param>
/// <param name="DiscountAmount">Rounded monetary discount subtracted from <paramref name="Subtotal"/>.</param>
/// <param name="DiscountedSubtotal">Subtotal remaining after applying <paramref name="DiscountAmount"/>.</param>
/// <param name="DeliveryFee">Delivery fee (2.50 AZN for Delivery orders under 50.00 AZN pre-discount subtotal; 0.00 AZN otherwise).</param>
/// <param name="TotalAmount">Final payable total (<c>Subtotal - DiscountAmount + DeliveryFee</c>).</param>
/// <param name="Currency">ISO currency code (<c>AZN</c>).</param>
public sealed record OrderPricingResult(
    decimal Subtotal,
    decimal DiscountPercentage,
    decimal DiscountAmount,
    decimal DiscountedSubtotal,
    decimal DeliveryFee,
    decimal TotalAmount,
    string Currency);
