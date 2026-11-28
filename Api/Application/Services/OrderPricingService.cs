namespace QuickBite.Api.Application.Services;

/// <summary>
/// Implements QuickBite's automatic tiered discount rules and delivery fee pricing rules
/// using exact decimal arithmetic and <see cref="MidpointRounding.AwayFromZero"/> rounding.
/// </summary>
public sealed class OrderPricingService : IOrderPricingService
{
    private const string DefaultCurrency = "AZN";
    private const decimal Tier1Threshold = 30.00m;
    private const decimal Tier2Threshold = 50.00m;
    private const decimal Tier0DiscountPercentage = 0m;
    private const decimal Tier1DiscountPercentage = 10m;
    private const decimal Tier2DiscountPercentage = 15m;
    private const decimal StandardDeliveryFee = 2.50m;
    private const decimal MaxSqlDecimal18Scale2 = 9_999_999_999_999_999.99m;

    /// <summary>
    /// Determines the single applicable automatic discount tier from the pre-discount subtotal:
    /// below 30.00 AZN = 0%, 30.00 to 49.99 AZN = 10%, 50.00 AZN and above = 15%.
    /// </summary>
    public decimal CalculateDiscountPercentage(decimal subtotal)
    {
        ValidateSubtotal(subtotal);

        if (subtotal >= Tier2Threshold)
        {
            return Tier2DiscountPercentage;
        }

        if (subtotal >= Tier1Threshold)
        {
            return Tier1DiscountPercentage;
        }

        return Tier0DiscountPercentage;
    }

    /// <summary>
    /// Computes <c>Subtotal * DiscountPercentage / 100</c> rounded to two decimal places using AwayFromZero.
    /// Guarantees the discount is non-negative and never exceeds the subtotal.
    /// </summary>
    public decimal CalculateDiscountAmount(decimal subtotal, decimal discountPercentage)
    {
        ValidateSubtotal(subtotal);

        if (discountPercentage is not (Tier0DiscountPercentage or Tier1DiscountPercentage or Tier2DiscountPercentage))
        {
            throw new BadRequestException("Discount percentage must be 0, 10, or 15.");
        }

        if (discountPercentage == Tier0DiscountPercentage || subtotal == 0m)
        {
            return 0.00m;
        }

        try
        {
            checked
            {
                // Divide by 100 before/after multiplying safely while keeping exact decimal arithmetic.
                decimal rawDiscount = (subtotal / 100m) * discountPercentage;
                decimal roundedDiscount = RoundMoney(rawDiscount);

                if (roundedDiscount < 0m || roundedDiscount > subtotal)
                {
                    throw new BadRequestException("Calculated discount amount is outside valid monetary bounds.");
                }

                ValidateFitsSqlDecimal(roundedDiscount, "Discount amount");
                return roundedDiscount;
            }
        }
        catch (OverflowException)
        {
            throw new BadRequestException("Calculated discount amount exceeds the maximum supported monetary value.");
        }
    }

    /// <summary>
    /// Determines delivery fee using <paramref name="orderType"/> and the original pre-discount <paramref name="subtotal"/>.
    /// DineIn and Takeaway are always 0.00 AZN; Delivery is 2.50 AZN below 50.00 AZN and free (0.00 AZN) at or above 50.00 AZN.
    /// </summary>
    public decimal CalculateDeliveryFee(decimal subtotal, OrderType orderType)
    {
        ValidateSubtotal(subtotal);

        if (!Enum.IsDefined(orderType))
        {
            throw new BadRequestException("A valid OrderType (DineIn, Takeaway, or Delivery) is required.");
        }

        if (orderType != OrderType.Delivery)
        {
            return 0.00m;
        }

        // Free delivery eligibility is strictly evaluated against the pre-discount subtotal.
        return subtotal >= Tier2Threshold ? 0.00m : StandardDeliveryFee;
    }

    /// <summary>
    /// Calculates the final payable total (<c>Subtotal - DiscountAmount + DeliveryFee</c>) rounded to two decimal places.
    /// Never discounts the delivery fee and safely guards against overflow or values exceeding SQL decimal(18,2).
    /// </summary>
    public decimal CalculateTotalAmount(decimal subtotal, decimal discountAmount, decimal deliveryFee)
    {
        ValidateSubtotal(subtotal);

        if (discountAmount < 0m || discountAmount > subtotal)
        {
            throw new BadRequestException("Discount amount must be non-negative and cannot exceed subtotal.");
        }

        if (deliveryFee < 0m)
        {
            throw new BadRequestException("Delivery fee cannot be negative.");
        }

        try
        {
            checked
            {
                decimal discountedSubtotal = RoundMoney(subtotal - discountAmount);
                if (discountedSubtotal < 0m)
                {
                    throw new BadRequestException("Discounted subtotal cannot be negative.");
                }

                decimal totalAmount = RoundMoney(discountedSubtotal + deliveryFee);
                if (totalAmount < 0m)
                {
                    throw new BadRequestException("Total amount cannot be negative.");
                }

                ValidateFitsSqlDecimal(totalAmount, "Order total amount");
                return totalAmount;
            }
        }
        catch (OverflowException)
        {
            throw new BadRequestException("Calculated order total exceeds the maximum supported monetary value.");
        }
    }

    /// <summary>
    /// Runs the complete server-side pricing pipeline from validated pre-discount subtotal and order type.
    /// </summary>
    public OrderPricingResult CalculateOrderPricing(decimal subtotal, OrderType orderType)
    {
        ValidateSubtotal(subtotal);

        if (!Enum.IsDefined(orderType))
        {
            throw new BadRequestException("A valid OrderType (DineIn, Takeaway, or Delivery) is required.");
        }

        decimal roundedSubtotal = RoundMoney(subtotal);
        ValidateFitsSqlDecimal(roundedSubtotal, "Order subtotal");

        decimal discountPercentage = CalculateDiscountPercentage(roundedSubtotal);
        decimal discountAmount = CalculateDiscountAmount(roundedSubtotal, discountPercentage);
        decimal discountedSubtotal = RoundMoney(roundedSubtotal - discountAmount);

        if (discountedSubtotal < 0m)
        {
            throw new BadRequestException("Discounted subtotal cannot be negative.");
        }

        decimal deliveryFee = CalculateDeliveryFee(roundedSubtotal, orderType);
        decimal totalAmount = CalculateTotalAmount(roundedSubtotal, discountAmount, deliveryFee);

        return new OrderPricingResult(
            Subtotal: roundedSubtotal,
            DiscountPercentage: discountPercentage,
            DiscountAmount: discountAmount,
            DiscountedSubtotal: discountedSubtotal,
            DeliveryFee: deliveryFee,
            TotalAmount: totalAmount,
            Currency: DefaultCurrency);
    }

    private static void ValidateSubtotal(decimal subtotal)
    {
        if (subtotal < 0m)
        {
            throw new BadRequestException("Order subtotal cannot be negative.");
        }

        ValidateFitsSqlDecimal(subtotal, "Order subtotal");
    }

    private static void ValidateFitsSqlDecimal(decimal value, string fieldName)
    {
        if (value < 0m || value > MaxSqlDecimal18Scale2)
        {
            throw new BadRequestException($"{fieldName} exceeds the supported database monetary precision.");
        }
    }

    private static decimal RoundMoney(decimal value)
    {
        return decimal.Round(value, 2, MidpointRounding.AwayFromZero);
    }
}
