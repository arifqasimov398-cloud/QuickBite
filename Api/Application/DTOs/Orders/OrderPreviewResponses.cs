namespace QuickBite.Api.Application.DTOs.Orders;

/// <summary>
/// Item-level pricing breakdown returned by <c>POST /api/orders/preview</c>.
/// </summary>
public sealed record OrderPreviewItemResponse(
    Guid ProductId,
    string ProductName,
    decimal BasePrice,
    int Quantity,
    IReadOnlyList<CustomizedIngredientAdjustmentResponse> RemovedIngredients,
    IReadOnlyList<CustomizedIngredientAdjustmentResponse> AddedIngredients,
    decimal RemovalAmountPerUnit,
    decimal AdditionAmountPerUnit,
    decimal UnitPrice,
    decimal LineTotal);

/// <summary>
/// Non-persisted order pricing preview returned by <c>POST /api/orders/preview</c>.
/// Intentionally omits OrderId and OrderStatus because previewing does not create an order or reserve prices.
/// </summary>
public sealed record OrderPreviewResponse(
    OrderType OrderType,
    string? DeliveryAddress,
    IReadOnlyList<OrderPreviewItemResponse> Items,
    decimal Subtotal,
    decimal DiscountPercentage,
    decimal DiscountAmount,
    decimal DiscountedSubtotal,
    decimal DeliveryFee,
    decimal TotalAmount,
    string Currency);
