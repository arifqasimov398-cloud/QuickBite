namespace QuickBite.Api.Application.DTOs.Orders;

/// <summary>
/// Represents a single requested product line item and its ingredient customizations within an order request.
/// Disallows unmapped fields so clients cannot submit prices, totals, or server-managed identifiers.
/// </summary>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record CreateOrderItemRequest
{
    /// <summary>
    /// Gets the identifier of the product being ordered.
    /// </summary>
    [Required(ErrorMessage = "ProductId is required.")]
    public Guid ProductId { get; init; }

    /// <summary>
    /// Gets the positive integer quantity of this customized product.
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be a positive integer greater than zero.")]
    public int Quantity { get; init; }

    /// <summary>
    /// Gets the optional list of removable default ingredient IDs to exclude per unit.
    /// </summary>
    public IReadOnlyList<Guid> RemovedIngredientIds { get; init; } = [];

    /// <summary>
    /// Gets the optional list of permitted active ingredient IDs to add per unit.
    /// </summary>
    public IReadOnlyList<Guid> AddedIngredientIds { get; init; } = [];
}

/// <summary>
/// Request payload for creating a new customer order.
/// Disallows unmapped fields so clients cannot override UserId, Status, prices, discounts, or delivery fees.
/// </summary>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record CreateOrderRequest
{
    /// <summary>
    /// Gets the requested fulfillment type (DineIn, Takeaway, or Delivery).
    /// </summary>
    [Required(ErrorMessage = "OrderType is required.")]
    public OrderType OrderType { get; init; }

    /// <summary>
    /// Gets the delivery address (mandatory for Delivery orders, ignored/normalized to null for DineIn and Takeaway).
    /// </summary>
    [MaxLength(500, ErrorMessage = "Delivery address must not exceed 500 characters.")]
    public string? DeliveryAddress { get; init; }

    /// <summary>
    /// Gets the non-empty collection of product line items to order.
    /// </summary>
    [Required(ErrorMessage = "At least one order item is required.")]
    public IReadOnlyList<CreateOrderItemRequest>? Items { get; init; }
}
