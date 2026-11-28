namespace QuickBite.Api.Persistence.Repositories.Interfaces;

/// <summary>
/// Database-computed general sales aggregation result across persisted orders.
/// </summary>
public sealed record SalesSummaryAggregation(
    long TotalOrders,
    long CompletedOrders,
    long CancelledOrders,
    long ActiveOrders,
    decimal TotalRevenue);

/// <summary>
/// Database-computed best-selling product aggregation row across Completed orders.
/// </summary>
public sealed record TopSellingProductAggregation(
    Guid ProductId,
    string ProductName,
    long TotalQuantitySold,
    decimal TotalProductRevenue,
    long OrderCount);

/// <summary>
/// Defines read-only SQL Server aggregation queries for QuickBite sales reports.
/// </summary>
public interface IReportRepository
{
    /// <summary>
    /// Aggregates total, completed, cancelled, and active order counts alongside completed-order revenue
    /// directly in SQL Server without loading individual orders into memory.
    /// </summary>
    Task<SalesSummaryAggregation> GetSalesSummaryAsync(
        DateTime? fromUtcInclusive,
        DateTime? toUtcExclusive,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Aggregates the top <paramref name="topCount"/> best-selling products across Completed orders
    /// directly in SQL Server, ordered by total quantity sold descending, then product revenue descending, then ProductId ascending.
    /// </summary>
    Task<IReadOnlyList<TopSellingProductAggregation>> GetTopSellingProductsAsync(
        DateTime? fromUtcInclusive,
        DateTime? toUtcExclusive,
        int topCount = 5,
        CancellationToken cancellationToken = default);
}
