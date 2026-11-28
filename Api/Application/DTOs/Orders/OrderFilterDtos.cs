namespace QuickBite.Api.Application.DTOs.Orders;

/// <summary>
/// Generic server-side paginated response wrapper containing the requested page slice and pagination metadata.
/// </summary>
public sealed record PagedResponse<T>(
    IReadOnlyList<T> Items,
    int PageNumber,
    int PageSize,
    int TotalCount,
    int TotalPages,
    bool HasPreviousPage,
    bool HasNextPage)
{
    /// <summary>
    /// Creates a <see cref="PagedResponse{T}"/> from a page slice and pre-pagination total count.
    /// </summary>
    public static PagedResponse<T> Create(
        IReadOnlyList<T> items,
        int pageNumber,
        int pageSize,
        int totalCount)
    {
        int totalPages = totalCount == 0
            ? 0
            : (int)Math.Ceiling(totalCount / (double)pageSize);

        return new PagedResponse<T>(
            Items: items,
            PageNumber: pageNumber,
            PageSize: pageSize,
            TotalCount: totalCount,
            TotalPages: totalPages,
            HasPreviousPage: pageNumber > 1 && totalCount > 0,
            HasNextPage: pageNumber < totalPages);
    }
}

/// <summary>
/// Query filter, sorting, and pagination parameters for <c>GET /api/admin/orders</c>.
/// All parameters are optional; defaults are PageNumber=1, PageSize=20 (max 100), SortBy=CreatedAt, SortDirection=Desc.
/// </summary>
public sealed record AdminOrderFilterRequest
{
    /// <summary>
    /// Inclusive UTC start date filter (<c>YYYY-MM-DD</c>) evaluated against <c>Order.CreatedAt</c>.
    /// </summary>
    public DateOnly? FromDate { get; init; }

    /// <summary>
    /// Inclusive UTC calendar end date filter (<c>YYYY-MM-DD</c>), implemented as <c>CreatedAt &lt; ToDate + 1 day (00:00:00 UTC)</c>.
    /// </summary>
    public DateOnly? ToDate { get; init; }

    /// <summary>
    /// Optional order lifecycle status filter.
    /// </summary>
    public OrderStatus? Status { get; init; }

    /// <summary>
    /// Optional fulfillment type filter (DineIn, Takeaway, Delivery).
    /// </summary>
    public OrderType? OrderType { get; init; }

    /// <summary>
    /// Optional customer user identifier filter (Admin only).
    /// </summary>
    public Guid? CustomerId { get; init; }

    /// <summary>
    /// 1-based page number (default 1).
    /// </summary>
    public int? PageNumber { get; init; }

    /// <summary>
    /// Number of items per page (default 20, range 1–100).
    /// </summary>
    public int? PageSize { get; init; }

    /// <summary>
    /// Sorting field allowlist: <c>CreatedAt</c> (default), <c>TotalAmount</c>, <c>Status</c>, or <c>OrderType</c>.
    /// </summary>
    public string? SortBy { get; init; }

    /// <summary>
    /// Sorting direction: <c>Desc</c> (default) or <c>Asc</c>.
    /// </summary>
    public string? SortDirection { get; init; }
}

/// <summary>
/// Query filter, sorting, and pagination parameters for <c>GET /api/orders</c>.
/// Deliberately excludes CustomerId and UserId; ownership is strictly enforced from JWT claims.
/// </summary>
public sealed record CustomerOrderFilterRequest
{
    /// <summary>
    /// Inclusive UTC start date filter (<c>YYYY-MM-DD</c>) evaluated against <c>Order.CreatedAt</c>.
    /// </summary>
    public DateOnly? FromDate { get; init; }

    /// <summary>
    /// Inclusive UTC calendar end date filter (<c>YYYY-MM-DD</c>), implemented as <c>CreatedAt &lt; ToDate + 1 day (00:00:00 UTC)</c>.
    /// </summary>
    public DateOnly? ToDate { get; init; }

    /// <summary>
    /// Optional order lifecycle status filter.
    /// </summary>
    public OrderStatus? Status { get; init; }

    /// <summary>
    /// Optional fulfillment type filter (DineIn, Takeaway, Delivery).
    /// </summary>
    public OrderType? OrderType { get; init; }

    /// <summary>
    /// 1-based page number (default 1).
    /// </summary>
    public int? PageNumber { get; init; }

    /// <summary>
    /// Number of items per page (default 20, range 1–100).
    /// </summary>
    public int? PageSize { get; init; }

    /// <summary>
    /// Sorting field allowlist: <c>CreatedAt</c> (default), <c>TotalAmount</c>, <c>Status</c>, or <c>OrderType</c>.
    /// </summary>
    public string? SortBy { get; init; }

    /// <summary>
    /// Sorting direction: <c>Desc</c> (default) or <c>Asc</c>.
    /// </summary>
    public string? SortDirection { get; init; }
}
