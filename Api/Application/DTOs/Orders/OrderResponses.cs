namespace QuickBite.Api.Application.DTOs.Orders;

/// <summary>
/// Historical snapshot of an added or removed ingredient on a persisted order item.
/// </summary>
public sealed record OrderItemIngredientResponse(
    Guid IngredientId,
    string IngredientName,
    IngredientAction Action,
    decimal PriceDifference);

/// <summary>
/// Historical snapshot of an individual product line within a persisted order.
/// </summary>
public sealed record OrderItemResponse(
    Guid Id,
    Guid ProductId,
    string ProductName,
    decimal BasePrice,
    int Quantity,
    decimal RemovalAmountPerUnit,
    decimal AdditionAmountPerUnit,
    decimal UnitPrice,
    decimal LineTotal,
    IReadOnlyList<OrderItemIngredientResponse> Ingredients);

/// <summary>
/// Summary projection of a customer's own order.
/// </summary>
public sealed record OrderSummaryResponse(
    Guid Id,
    OrderType OrderType,
    OrderStatus Status,
    decimal Subtotal,
    decimal DiscountPercentage,
    decimal DiscountAmount,
    decimal DeliveryFee,
    decimal TotalAmount,
    string Currency,
    int ItemCount,
    DateTime CreatedAt);

/// <summary>
/// Administrative summary projection of an order including safe customer identity details.
/// </summary>
public sealed record AdminOrderSummaryResponse(
    Guid Id,
    Guid UserId,
    string CustomerFullName,
    string CustomerEmail,
    OrderType OrderType,
    OrderStatus Status,
    decimal Subtotal,
    decimal DiscountPercentage,
    decimal DiscountAmount,
    decimal DeliveryFee,
    decimal TotalAmount,
    string Currency,
    int ItemCount,
    DateTime CreatedAt);

/// <summary>
/// Full historical detail representation of a persisted order and all line item / ingredient snapshots.
/// </summary>
public sealed record OrderDetailResponse(
    Guid Id,
    Guid UserId,
    string CustomerFullName,
    string CustomerEmail,
    OrderType OrderType,
    OrderStatus Status,
    string? DeliveryAddress,
    decimal Subtotal,
    decimal DiscountPercentage,
    decimal DiscountAmount,
    decimal DeliveryFee,
    decimal TotalAmount,
    string Currency,
    IReadOnlyList<OrderItemResponse> Items,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
