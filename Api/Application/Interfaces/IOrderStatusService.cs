namespace QuickBite.Api.Application.Interfaces;

/// <summary>
/// Centralizes QuickBite order status workflow validation, administrative status transitions,
/// and customer/admin cancellation rules with atomic concurrency protection.
/// </summary>
public interface IOrderStatusService
{
    /// <summary>
    /// Validates whether an administrative transition from <paramref name="currentStatus"/> to
    /// <paramref name="targetStatus"/> is permitted by the order workflow.
    /// Throws <see cref="BadRequestException"/> for undefined status values and <see cref="ConflictException"/> for forbidden transitions.
    /// </summary>
    void ValidateStatusTransition(OrderStatus currentStatus, OrderStatus targetStatus);

    /// <summary>
    /// Determines whether an administrative transition from <paramref name="currentStatus"/> to
    /// <paramref name="targetStatus"/> is permitted by the order workflow.
    /// </summary>
    bool IsValidAdminTransition(OrderStatus currentStatus, OrderStatus targetStatus);

    /// <summary>
    /// Determines whether a customer is permitted to cancel an order in <paramref name="currentStatus"/>.
    /// Customers may only cancel <see cref="OrderStatus.Pending"/> orders.
    /// </summary>
    bool CanCustomerCancel(OrderStatus currentStatus);

    /// <summary>
    /// Transitions an order to <paramref name="targetStatus"/> on behalf of an administrator using an atomic conditional update.
    /// </summary>
    Task<OrderStatusResponse> UpdateOrderStatusAsync(
        Guid orderId,
        OrderStatus targetStatus,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Cancels an order on behalf of an administrator (permitted only from Pending or Confirmed).
    /// </summary>
    Task<OrderStatusResponse> CancelAdminOrderAsync(
        Guid orderId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Cancels a customer's own <see cref="OrderStatus.Pending"/> order using an atomic conditional update.
    /// Returns 404 when the order does not exist or belongs to another customer, and 409 when status or concurrency disallows cancellation.
    /// </summary>
    Task<OrderStatusResponse> CancelCustomerOrderAsync(
        Guid orderId,
        Guid customerId,
        CancellationToken cancellationToken = default);
}
