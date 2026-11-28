namespace QuickBite.Api.Application.Services;

/// <summary>
/// Centralizes QuickBite product availability rules so public menu endpoints, admin inspection,
/// and future Phase 05 order validation evaluate availability identically.
/// </summary>
public static class ProductAvailabilityRules
{
    /// <summary>
    /// EF Core-translatable predicate determining whether a product is publicly available for ordering.
    /// A product is available only when:
    /// 1) the product itself is active,
    /// 2) its category is active, and
    /// 3) all required and default ingredients assigned to the product are active.
    /// Inactive optional add-ons do not disable the product; they are simply omitted from public options.
    /// </summary>
    public static Expression<Func<Product, bool>> IsAvailableExpression =>
        p => p.IsActive
             && p.Category.IsActive
             && !p.ProductIngredients.Any(pi => (pi.IsRequired || pi.IsDefault) && !pi.Ingredient.IsActive);

    /// <summary>
    /// Evaluates availability for an already loaded <see cref="Product"/> graph (with <see cref="Product.Category"/>
    /// and <see cref="Product.ProductIngredients"/> including <see cref="ProductIngredient.Ingredient"/> loaded).
    /// </summary>
    public static bool IsAvailable(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);

        if (!product.IsActive)
        {
            return false;
        }

        if (product.Category is null || !product.Category.IsActive)
        {
            return false;
        }

        return product.ProductIngredients.All(pi =>
            !(pi.IsRequired || pi.IsDefault) || (pi.Ingredient is { IsActive: true }));
    }

    /// <summary>
    /// Validates that a monetary value is non-negative and contains at most two decimal places.
    /// </summary>
    public static bool HasValidMonetaryPrecision(decimal value)
    {
        return decimal.Round(value, 2, MidpointRounding.AwayFromZero) == value;
    }
}
