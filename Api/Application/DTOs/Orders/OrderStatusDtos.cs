namespace QuickBite.Api.Application.DTOs.Orders;

/// <summary>
/// Request payload for administrative order status transitions.
/// Disallows unmapped fields so clients cannot alter prices, ownership, items, or timestamps.
/// </summary>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record UpdateOrderStatusRequest
{
    /// <summary>
    /// Gets the target <see cref="OrderStatus"/> value (required).
    /// </summary>
    [Required(ErrorMessage = "Status is required.")]
    public OrderStatus? Status { get; init; }
}

/// <summary>
/// Response payload returned after a successful order status transition or cancellation.
/// </summary>
public sealed record OrderStatusResponse(
    Guid OrderId,
    OrderStatus PreviousStatus,
    OrderStatus CurrentStatus,
    DateTime UpdatedAt);
