namespace QuickBite.Api.Application.Interfaces;

/// <summary>
/// Defines administrative restaurant sales reporting and analytics operations.
/// </summary>
public interface IReportService
{
    /// <summary>
    /// Generates the general sales report (order counts, completed-only revenue, and average order amount in AZN)
    /// for the optional UTC date interval.
    /// </summary>
    Task<GeneralSalesReportResponse> GetGeneralSalesReportAsync(
        SalesReportFilterRequest filter,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Generates the top 5 best-selling products report aggregated across Completed orders
    /// for the optional UTC date interval.
    /// </summary>
    Task<TopSellingProductsReportResponse> GetTopSellingProductsReportAsync(
        SalesReportFilterRequest filter,
        CancellationToken cancellationToken = default);
}
