namespace QuickBite.Api.Application.DTOs.Reports;

/// <summary>
/// Optional UTC date-range query parameters shared by all administrative sales report endpoints.
/// When omitted, reports aggregate across all historical persisted orders.
/// </summary>
public sealed record SalesReportFilterRequest
{
    /// <summary>
    /// Inclusive UTC start date (<c>YYYY-MM-DD</c>) evaluated against <c>Order.CreatedAt</c>.
    /// </summary>
    public DateOnly? FromDate { get; init; }

    /// <summary>
    /// Inclusive UTC calendar end date (<c>YYYY-MM-DD</c>), implemented as <c>CreatedAt &lt; (ToDate + 1 day) 00:00:00 UTC</c>.
    /// </summary>
    public DateOnly? ToDate { get; init; }
}

/// <summary>
/// General restaurant sales summary calculated dynamically from persisted orders.
/// Revenue and average order amount include Completed orders only; no customer PII is exposed.
/// </summary>
public sealed record GeneralSalesReportResponse(
    DateOnly? FromDate,
    DateOnly? ToDate,
    long TotalOrders,
    long CompletedOrders,
    long CancelledOrders,
    long ActiveOrders,
    decimal TotalRevenue,
    decimal AverageOrderAmount,
    string Currency);

/// <summary>
/// Individual best-selling product metrics aggregated across Completed orders.
/// </summary>
public sealed record TopSellingProductItemResponse(
    int Rank,
    Guid ProductId,
    string ProductName,
    long TotalQuantitySold,
    decimal TotalProductRevenue,
    long OrderCount);

/// <summary>
/// Top 5 best-selling products report calculated from Completed orders within the optional UTC date interval.
/// </summary>
public sealed record TopSellingProductsReportResponse(
    DateOnly? FromDate,
    DateOnly? ToDate,
    IReadOnlyList<TopSellingProductItemResponse> Items,
    string Currency);
