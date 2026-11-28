namespace QuickBite.Api.Application.DTOs.Products;

/// <summary>
/// Request payload for updating an existing product's core attributes.
/// Activation and deactivation are performed through dedicated endpoints.
/// </summary>
public sealed record UpdateProductRequest
{
    /// <summary>
    /// Gets the updated product name (required, max 150 characters).
    /// </summary>
    [Required(ErrorMessage = "Product name is required.")]
    [MaxLength(150, ErrorMessage = "Product name must not exceed 150 characters.")]
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Gets the updated optional description (max 1000 characters).
    /// </summary>
    [MaxLength(1000, ErrorMessage = "Product description must not exceed 1000 characters.")]
    public string? Description { get; init; }

    /// <summary>
    /// Gets the updated non-negative base price (maximum 2 decimal places).
    /// </summary>
    [Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true, ErrorMessage = "Base price must be non-negative.")]
    public decimal BasePrice { get; init; }

    /// <summary>
    /// Gets the active category identifier for this product.
    /// </summary>
    [Required(ErrorMessage = "CategoryId is required.")]
    public Guid CategoryId { get; init; }
}
