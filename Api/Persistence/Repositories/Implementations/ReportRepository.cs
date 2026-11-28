namespace QuickBite.Api.Persistence.Repositories.Implementations;

/// <summary>
/// Entity Framework Core repository executing server-side SQL Server aggregations for read-only sales reports.
/// Relies on existing composite indexes (<c>IX_Orders_Status_CreatedAt</c>, <c>IX_Orders_CreatedAt</c>,
/// <c>IX_OrderItems_OrderId</c>, <c>IX_OrderItems_ProductId</c>) without mutating persisted records.
/// </summary>
public sealed class ReportRepository(AppDbContext context) : IReportRepository
{
    /// <inheritdoc />
    public async Task<SalesSummaryAggregation> GetSalesSummaryAsync(
        DateTime? fromUtcInclusive,
        DateTime? toUtcExclusive,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Order> ordersQuery = ApplyCreatedAtFilter(context.Orders.AsNoTracking(), fromUtcInclusive, toUtcExclusive);

        // Execute a single conditional-aggregation query in SQL Server so no order rows are materialized into memory
        // and counts/revenue remain mutually consistent within a single atomic statement.
        var summary = await ordersQuery
            .GroupBy(_ => 1)
            .Select(group => new
            {
                TotalOrders = group.LongCount(),
                CompletedOrders = group.LongCount(o => o.Status == OrderStatus.Completed),
                CancelledOrders = group.LongCount(o => o.Status == OrderStatus.Cancelled),
                ActiveOrders = group.LongCount(o =>
                    o.Status == OrderStatus.Pending
                    || o.Status == OrderStatus.Confirmed
                    || o.Status == OrderStatus.Preparing
                    || o.Status == OrderStatus.Ready),
                TotalRevenue = group.Sum(o => o.Status == OrderStatus.Completed ? o.TotalAmount : 0m)
            })
            .FirstOrDefaultAsync(cancellationToken);

        return summary is null
            ? new SalesSummaryAggregation(
                TotalOrders: 0,
                CompletedOrders: 0,
                CancelledOrders: 0,
                ActiveOrders: 0,
                TotalRevenue: 0.00m)
            : new SalesSummaryAggregation(
                TotalOrders: summary.TotalOrders,
                CompletedOrders: summary.CompletedOrders,
                CancelledOrders: summary.CancelledOrders,
                ActiveOrders: summary.ActiveOrders,
                TotalRevenue: summary.TotalRevenue);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<TopSellingProductAggregation>> GetTopSellingProductsAsync(
        DateTime? fromUtcInclusive,
        DateTime? toUtcExclusive,
        int topCount = 5,
        CancellationToken cancellationToken = default)
    {
        IQueryable<OrderItem> completedItemsQuery = context.OrderItems
            .AsNoTracking()
            .Where(oi => oi.Order.Status == OrderStatus.Completed);

        if (fromUtcInclusive.HasValue)
        {
            completedItemsQuery = completedItemsQuery.Where(oi => oi.Order.CreatedAt >= fromUtcInclusive.Value);
        }

        if (toUtcExclusive.HasValue)
        {
            completedItemsQuery = completedItemsQuery.Where(oi => oi.Order.CreatedAt < toUtcExclusive.Value);
        }

        // 1. Perform server-side SQL aggregation strictly grouped by ProductId so renamed products are never split
        //    and deactivated products remain included in historical analytics.
        var topStats = await completedItemsQuery
            .GroupBy(oi => oi.ProductId)
            .Select(group => new
            {
                ProductId = group.Key,
                TotalQuantitySold = group.Sum(x => (long)x.Quantity),
                TotalProductRevenue = group.Sum(x => x.LineTotal)
            })
            .OrderByDescending(x => x.TotalQuantitySold)
            .ThenByDescending(x => x.TotalProductRevenue)
            .ThenBy(x => x.ProductId)
            .Take(topCount)
            .ToListAsync(cancellationToken);

        if (topStats.Count == 0)
        {
            return [];
        }

        List<Guid> topProductIds = topStats.Select(x => x.ProductId).ToList();

        // 2. Count distinct Completed orders containing each top product directly in SQL Server.
        Dictionary<Guid, long> orderCounts = await completedItemsQuery
            .Where(oi => topProductIds.Contains(oi.ProductId))
            .Select(oi => new { oi.ProductId, oi.OrderId })
            .Distinct()
            .GroupBy(x => x.ProductId)
            .Select(group => new
            {
                ProductId = group.Key,
                OrderCount = group.LongCount()
            })
            .ToDictionaryAsync(x => x.ProductId, x => x.OrderCount, cancellationToken);

        // 3. Resolve the latest historical ProductNameSnapshot captured in Completed orders for each top product.
        //    This honors historical order snapshots so post-order menu renames never retroactively alter past reports.
        Dictionary<Guid, string> snapshotNames = await completedItemsQuery
            .Where(oi => topProductIds.Contains(oi.ProductId))
            .GroupBy(oi => oi.ProductId)
            .Select(group => new
            {
                ProductId = group.Key,
                ProductName = group
                    .OrderByDescending(x => x.Order.CreatedAt)
                    .ThenByDescending(x => x.Id)
                    .Select(x => x.ProductNameSnapshot)
                    .First()
            })
            .ToDictionaryAsync(x => x.ProductId, x => x.ProductName, cancellationToken);

        return topStats
            .Select(item => new TopSellingProductAggregation(
                ProductId: item.ProductId,
                ProductName: snapshotNames.GetValueOrDefault(item.ProductId, string.Empty),
                TotalQuantitySold: item.TotalQuantitySold,
                TotalProductRevenue: item.TotalProductRevenue,
                OrderCount: orderCounts.GetValueOrDefault(item.ProductId, 0)))
            .ToList();
    }

    private static IQueryable<Order> ApplyCreatedAtFilter(
        IQueryable<Order> query,
        DateTime? fromUtcInclusive,
        DateTime? toUtcExclusive)
    {
        if (fromUtcInclusive.HasValue)
        {
            query = query.Where(o => o.CreatedAt >= fromUtcInclusive.Value);
        }

        if (toUtcExclusive.HasValue)
        {
            query = query.Where(o => o.CreatedAt < toUtcExclusive.Value);
        }

        return query;
    }
}
