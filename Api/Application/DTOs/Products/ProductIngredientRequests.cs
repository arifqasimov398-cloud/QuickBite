namespace QuickBite.Api.Application.DTOs.Products;

/// <summary>
/// Request item defining how a specific ingredient participates in a product's composition and customization rules.
/// </summary>
public sealed record ProductIngredientRequest
{
    /// <summary>
    /// Gets the referenced ingredient identifier.
    /// </summary>
    [Required]
    public Guid IngredientId { get; init; }

    /// <summary>
    /// Gets a value indicating whether the ingredient is included by default.
    /// </summary>
    public bool IsDefault { get; init; }

    /// <summary>
    /// Gets a value indicating whether the ingredient is mandatory for the product.
    /// </summary>
    public bool IsRequired { get; init; }

    /// <summary>
    /// Gets a value indicating whether the ingredient can be removed by customers.
    /// </summary>
    public bool CanRemove { get; init; }

    /// <summary>
    /// Gets a value indicating whether an extra portion of this ingredient can be added by customers.
    /// </summary>
    public bool CanAdd { get; init; }

    /// <summary>
    /// Gets the non-negative price reduction when removed (max 2 decimal places).
    /// </summary>
    public decimal RemovalPrice { get; init; }

    /// <summary>
    /// Gets the non-negative extra charge when added (max 2 decimal places).
    /// </summary>
    public decimal AdditionPrice { get; init; }
}

/// <summary>
/// Request payload for atomically replacing a product's full ingredient configuration.
/// </summary>
public sealed record UpdateProductIngredientsRequest
{
    /// <summary>
    /// Gets the complete set of ingredient rules to assign to the product.
    /// </summary>
    [Required(ErrorMessage = "Ingredients collection is required.")]
    public IReadOnlyList<ProductIngredientRequest> Ingredients { get; init; } = [];
}
