namespace QuickBite.Api.Application.Services;

/// <summary>
/// Implements administrative sales summary and top-selling product analytics using server-side aggregations,
/// exact decimal arithmetic, and consistent <see cref="MidpointRounding.AwayFromZero"/> monetary rounding.
/// </summary>
public sealed class ReportService(IReportRepository reportRepository) : IReportService
{
    private const string DefaultCurrency = "AZN";
    private const int DefaultTopProductsLimit = 5;

    /// <summary>
    /// Validates the UTC date interval and computes the general sales report from persisted orders.
    /// Revenue and average order amount are strictly derived from <see cref="OrderStatus.Completed"/> orders
    /// using historical <c>Order.TotalAmount</c> snapshots (never dividing by zero or by TotalOrders).
    /// </summary>
    public async Task<GeneralSalesReportResponse> GetGeneralSalesReportAsync(
        SalesReportFilterRequest filter,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(filter);

        (DateTime? fromUtcInclusive, DateTime? toUtcExclusive) =
            UtcDateRangeValidator.ResolveUtcDateRange(filter.FromDate, filter.ToDate);

        SalesSummaryAggregation summary = await reportRepository.GetSalesSummaryAsync(
            fromUtcInclusive,
            toUtcExclusive,
            cancellationToken);

        decimal totalRevenue = RoundMoney(summary.TotalRevenue);
        decimal averageOrderAmount = CalculateAverageOrderAmount(totalRevenue, summary.CompletedOrders);

        return new GeneralSalesReportResponse(
            FromDate: filter.FromDate,
            ToDate: filter.ToDate,
            TotalOrders: summary.TotalOrders,
            CompletedOrders: summary.CompletedOrders,
            CancelledOrders: summary.CancelledOrders,
            ActiveOrders: summary.ActiveOrders,
            TotalRevenue: totalRevenue,
            AverageOrderAmount: averageOrderAmount,
            Currency: DefaultCurrency);
    }

    /// <summary>
    /// Validates the UTC date interval and retrieves the top 5 best-selling products across Completed orders.
    /// Returns an empty non-null collection when no completed orders match.
    /// </summary>
    public async Task<TopSellingProductsReportResponse> GetTopSellingProductsReportAsync(
        SalesReportFilterRequest filter,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(filter);

        (DateTime? fromUtcInclusive, DateTime? toUtcExclusive) =
            UtcDateRangeValidator.ResolveUtcDateRange(filter.FromDate, filter.ToDate);

        IReadOnlyList<TopSellingProductAggregation> rows = await reportRepository.GetTopSellingProductsAsync(
            fromUtcInclusive,
            toUtcExclusive,
            topCount: DefaultTopProductsLimit,
            cancellationToken);

        IReadOnlyList<TopSellingProductItemResponse> items = rows
            .Select((r, index) => new TopSellingProductItemResponse(
                Rank: index + 1,
                ProductId: r.ProductId,
                ProductName: r.ProductName,
                TotalQuantitySold: r.TotalQuantitySold,
                TotalProductRevenue: RoundMoney(r.TotalProductRevenue),
                OrderCount: r.OrderCount))
            .ToList();

        return new TopSellingProductsReportResponse(
            FromDate: filter.FromDate,
            ToDate: filter.ToDate,
            Items: items,
            Currency: DefaultCurrency);
    }

    /// <summary>
    /// Safely computes <c>TotalRevenue / CompletedOrders</c> rounded to two decimal places using AwayFromZero,
    /// returning 0.00 AZN whenever <paramref name="completedOrders"/> is zero.
    /// </summary>
    public static decimal CalculateAverageOrderAmount(decimal totalRevenue, long completedOrders)
    {
        if (completedOrders <= 0)
        {
            return 0.00m;
        }

        return RoundMoney(totalRevenue / completedOrders);
    }

    private static decimal RoundMoney(decimal value)
    {
        return decimal.Round(value, 2, MidpointRounding.AwayFromZero);
    }
}
