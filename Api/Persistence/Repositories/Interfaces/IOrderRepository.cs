namespace QuickBite.Api.Persistence.Repositories.Interfaces;

/// <summary>
/// Allowlisted strongly typed sort fields for order list queries.
/// </summary>
public enum OrderSortField
{
    CreatedAt = 1,
    TotalAmount = 2,
    Status = 3,
    OrderType = 4
}

/// <summary>
/// Validated, server-normalized query criteria for filtered, sorted, and paginated order retrieval.
/// </summary>
public sealed record OrderQueryCriteria(
    DateTime? FromUtcInclusive,
    DateTime? ToUtcExclusive,
    OrderStatus? Status,
    OrderType? OrderType,
    Guid? UserId,
    OrderSortField SortBy,
    bool SortDescending,
    int Skip,
    int Take);

/// <summary>
/// Lightweight database projection for paginated order summary rows, avoiding N+1 loading of OrderItem rows
/// and never reading sensitive user fields such as PasswordHash.
/// </summary>
public sealed record OrderSummaryProjection(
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
    int ItemCount,
    DateTime CreatedAt);

/// <summary>
/// Defines order-specific asynchronous queries and atomic transaction coordination extending <see cref="IGenericRepository{T}"/>.
/// Keeps all EF Core transaction and isolation mechanics encapsulated in the Persistence layer.
/// </summary>
public interface IOrderRepository : IGenericRepository<Order>
{
    /// <summary>
    /// Executes an operation inside a SQL Server <see cref="IsolationLevel.RepeatableRead"/> database transaction
    /// so concurrent menu updates cannot produce inconsistent snapshots across items in the same order,
    /// and any persistence failure rolls back the entire order aggregate atomically.
    /// </summary>
    Task<TResult> ExecuteInRepeatableReadTransactionAsync<TResult>(
        Func<CancellationToken, Task<TResult>> operation,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Executes a filtered, sorted, server-side paginated query over persisted orders without loading
    /// unfiltered records into memory. Returns the requested page slice and the pre-pagination total count.
    /// </summary>
    Task<(IReadOnlyList<OrderSummaryProjection> Items, int TotalCount)> GetPagedOrdersAsync(
        OrderQueryCriteria criteria,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a single order with all items and ingredient snapshots, enforcing ownership by matching both
    /// <paramref name="orderId"/> and <paramref name="userId"/>.
    /// </summary>
    Task<Order?> GetByIdForUserWithDetailsAsync(
        Guid orderId,
        Guid userId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves complete details of any order by ID for administrative review.
    /// </summary>
    Task<Order?> GetByIdWithDetailsAsync(Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a lightweight order header owned by a specific customer without change tracking.
    /// </summary>
    Task<Order?> GetByIdForUserAsync(
        Guid orderId,
        Guid userId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Performs an atomic conditional SQL update (<c>WHERE Id = @id AND Status = @expected</c>) to transition
    /// an order's status and UTC <c>UpdatedAt</c> timestamp safely under concurrent requests without mutating
    /// historical prices, items, or <c>CreatedAt</c>. Returns <c>false</c> if a concurrent update already changed the status.
    /// </summary>
    Task<bool> TryUpdateStatusAsync(
        Guid orderId,
        OrderStatus expectedCurrentStatus,
        OrderStatus newStatus,
        DateTime updatedAtUtc,
        Guid? requiredUserId = null,
        CancellationToken cancellationToken = default);
}
