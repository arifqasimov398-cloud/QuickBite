namespace QuickBite.Api.Application.Services;

/// <summary>
/// Implements centralized order workflow transitions, terminal-status protection, role-aware cancellation rules,
/// and atomic conditional status updates to prevent race conditions under concurrent requests.
/// </summary>
public sealed class OrderStatusService(IOrderRepository orderRepository) : IOrderStatusService
{
    /// <summary>
    /// Single source of truth for permitted administrative order transitions:
    /// Pending -&gt; Confirmed | Cancelled,
    /// Confirmed -&gt; Preparing | Cancelled,
    /// Preparing -&gt; Ready,
    /// Ready -&gt; Completed.
    /// Completed and Cancelled are terminal statuses with no outgoing transitions.
    /// </summary>
    public bool IsValidAdminTransition(OrderStatus currentStatus, OrderStatus targetStatus)
    {
        if (!Enum.IsDefined(currentStatus) || !Enum.IsDefined(targetStatus))
        {
            return false;
        }

        return (currentStatus, targetStatus) switch
        {
            (OrderStatus.Pending, OrderStatus.Confirmed) => true,
            (OrderStatus.Pending, OrderStatus.Cancelled) => true,
            (OrderStatus.Confirmed, OrderStatus.Preparing) => true,
            (OrderStatus.Confirmed, OrderStatus.Cancelled) => true,
            (OrderStatus.Preparing, OrderStatus.Ready) => true,
            (OrderStatus.Ready, OrderStatus.Completed) => true,
            _ => false
        };
    }

    /// <summary>
    /// Enforces workflow transition rules, rejecting undefined enum values with 400 Bad Request
    /// and rejecting invalid, backwards, skipped, terminal, or repeated same-status transitions with 409 Conflict.
    /// </summary>
    public void ValidateStatusTransition(OrderStatus currentStatus, OrderStatus targetStatus)
    {
        if (!Enum.IsDefined(targetStatus))
        {
            throw new BadRequestException("A valid OrderStatus value is required.");
        }

        if (currentStatus == targetStatus)
        {
            throw new ConflictException($"Order is already in '{currentStatus}' status.");
        }

        if (currentStatus is OrderStatus.Completed or OrderStatus.Cancelled)
        {
            throw new ConflictException(
                $"Order is in terminal status '{currentStatus}' and cannot transition to '{targetStatus}'.");
        }

        if (!IsValidAdminTransition(currentStatus, targetStatus))
        {
            throw new ConflictException(
                $"Transition from '{currentStatus}' to '{targetStatus}' is not permitted by the order workflow.");
        }
    }

    /// <summary>
    /// Customers may only cancel their own orders while the order is still <see cref="OrderStatus.Pending"/>.
    /// </summary>
    public bool CanCustomerCancel(OrderStatus currentStatus)
    {
        return currentStatus == OrderStatus.Pending;
    }

    /// <summary>
    /// Validates and atomically updates an order's status for an administrator without altering historical prices or items.
    /// Rejects stale concurrent updates with 409 Conflict via SQL conditional update (<c>WHERE Status = @expected</c>).
    /// </summary>
    public async Task<OrderStatusResponse> UpdateOrderStatusAsync(
        Guid orderId,
        OrderStatus targetStatus,
        CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(targetStatus))
        {
            throw new BadRequestException("A valid OrderStatus value is required.");
        }

        Order? order = await orderRepository.GetByIdAsync(orderId, cancellationToken);
        if (order is null)
        {
            throw new NotFoundException($"Order with ID '{orderId}' was not found.");
        }

        OrderStatus previousStatus = order.Status;
        ValidateStatusTransition(previousStatus, targetStatus);

        DateTime updatedAtUtc = DateTime.UtcNow;
        bool updated = await orderRepository.TryUpdateStatusAsync(
            orderId,
            expectedCurrentStatus: previousStatus,
            newStatus: targetStatus,
            updatedAtUtc: updatedAtUtc,
            requiredUserId: null,
            cancellationToken: cancellationToken);

        if (!updated)
        {
            throw new ConflictException(
                $"Order '{orderId}' status was modified concurrently before transitioning from '{previousStatus}' to '{targetStatus}'. Please refresh and retry.");
        }

        return new OrderStatusResponse(
            OrderId: orderId,
            PreviousStatus: previousStatus,
            CurrentStatus: targetStatus,
            UpdatedAt: updatedAtUtc);
    }

    /// <summary>
    /// Cancels an order as an administrator by delegating to <see cref="UpdateOrderStatusAsync"/>,
    /// reusing the exact same centralized transition validation (Pending/Confirmed -&gt; Cancelled only).
    /// </summary>
    public Task<OrderStatusResponse> CancelAdminOrderAsync(
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        return UpdateOrderStatusAsync(orderId, OrderStatus.Cancelled, cancellationToken);
    }

    /// <summary>
    /// Cancels a customer-owned Pending order without deleting historical order data.
    /// Returns 404 if the order does not exist or belongs to another customer, and 409 if the order is no longer Pending
    /// or was modified concurrently (e.g., confirmed by an admin at the same moment).
    /// </summary>
    public async Task<OrderStatusResponse> CancelCustomerOrderAsync(
        Guid orderId,
        Guid customerId,
        CancellationToken cancellationToken = default)
    {
        if (customerId == Guid.Empty)
        {
            throw new UnauthorizedException("Invalid authentication token.");
        }

        Order? order = await orderRepository.GetByIdForUserAsync(orderId, customerId, cancellationToken);
        if (order is null)
        {
            throw new NotFoundException($"Order with ID '{orderId}' was not found.");
        }

        OrderStatus previousStatus = order.Status;
        if (!CanCustomerCancel(previousStatus))
        {
            throw new ConflictException(
                $"Customers can only cancel Pending orders. Current status is '{previousStatus}'.");
        }

        DateTime updatedAtUtc = DateTime.UtcNow;
        bool updated = await orderRepository.TryUpdateStatusAsync(
            orderId,
            expectedCurrentStatus: OrderStatus.Pending,
            newStatus: OrderStatus.Cancelled,
            updatedAtUtc: updatedAtUtc,
            requiredUserId: customerId,
            cancellationToken: cancellationToken);

        if (!updated)
        {
            throw new ConflictException(
                $"Order '{orderId}' could not be cancelled because its status changed concurrently.");
        }

        return new OrderStatusResponse(
            OrderId: orderId,
            PreviousStatus: previousStatus,
            CurrentStatus: OrderStatus.Cancelled,
            UpdatedAt: updatedAtUtc);
    }
}
