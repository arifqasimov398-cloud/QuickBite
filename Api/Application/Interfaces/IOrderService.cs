namespace QuickBite.Api.Application.Interfaces;

/// <summary>
/// Defines customer order preview, order creation, ownership-scoped retrieval, and administrative order review operations.
/// </summary>
public interface IOrderService
{
    /// <summary>
    /// Validates the order request and calculates complete item-level and order-level pricing
    /// (automatic discounts and delivery fee) without persisting any records or reserving prices.
    /// </summary>
    Task<OrderPreviewResponse> PreviewOrderAsync(
        Guid userId,
        CreateOrderRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Validates and atomically creates a new customer order with server-calculated discounts, delivery fees,
    /// and immutable historical product/ingredient snapshots.
    /// </summary>
    Task<OrderDetailResponse> CreateOrderAsync(
        Guid userId,
        CreateOrderRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves filtered, sorted, and paginated orders belonging strictly to the authenticated customer.
    /// </summary>
    Task<PagedResponse<OrderSummaryResponse>> GetCustomerOrdersAsync(
        Guid userId,
        CustomerOrderFilterRequest filter,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves full historical details of an order belonging to the authenticated customer.
    /// Returns 404 Not Found if the order does not exist or belongs to another customer.
    /// </summary>
    Task<OrderDetailResponse> GetCustomerOrderByIdAsync(
        Guid orderId,
        Guid userId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves filtered, sorted, and paginated orders across all customers for administrative review.
    /// </summary>
    Task<PagedResponse<AdminOrderSummaryResponse>> GetAllOrdersAsync(
        AdminOrderFilterRequest filter,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves full historical details of any order by ID for administrative review.
    /// </summary>
    Task<OrderDetailResponse> GetOrderByIdForAdminAsync(
        Guid orderId,
        CancellationToken cancellationToken = default);
}
