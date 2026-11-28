namespace QuickBite.Api.Application.DTOs.Products;

/// <summary>
/// Request payload for creating a new product.
/// Newly created products start inactive until explicitly activated by an administrator.
/// </summary>
public sealed record CreateProductRequest
{
    /// <summary>
    /// Gets the product name (required, max 150 characters, unique within its category).
    /// </summary>
    [Required(ErrorMessage = "Product name is required.")]
    [MaxLength(150, ErrorMessage = "Product name must not exceed 150 characters.")]
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Gets an optional product description (max 1000 characters).
    /// </summary>
    [MaxLength(1000, ErrorMessage = "Product description must not exceed 1000 characters.")]
    public string? Description { get; init; }

    /// <summary>
    /// Gets the non-negative base price (maximum 2 decimal places).
    /// </summary>
    [Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true, ErrorMessage = "Base price must be non-negative.")]
    public decimal BasePrice { get; init; }

    /// <summary>
    /// Gets the active category identifier to which this product belongs.
    /// </summary>
    [Required(ErrorMessage = "CategoryId is required.")]
    public Guid CategoryId { get; init; }
}
