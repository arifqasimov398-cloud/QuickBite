namespace QuickBite.Api.Application.Controllers;

/// <summary>
/// Exposes Admin-only read-only restaurant sales summary and top-selling product analytics endpoints.
/// </summary>
[ApiController]
[Route("api/admin/reports")]
[Authorize(Roles = nameof(UserRole.Admin))]
public sealed class AdminReportsController(IReportService reportService) : ControllerBase
{
    /// <summary>
    /// Generates the general sales report for an optional UTC ISO date interval (<c>YYYY-MM-DD</c>).
    /// </summary>
    [HttpGet("sales-summary")]
    [EndpointSummary("[Admin] General Sales Report")]
    [EndpointDescription(
        "Computes order counts (TotalOrders = Completed + Cancelled + Active), Completed-only TotalRevenue (using historical Order.TotalAmount after discounts and delivery fees), " +
        "and AverageOrderAmount (TotalRevenue / CompletedOrders, rounded AwayFromZero) in AZN. " +
        "Supports optional UTC ISO date filters (fromDate, toDate evaluated against Order.CreatedAt; toDate inclusive via < next UTC day). " +
        "Returns 200 OK with zeros when no orders match. Requires Admin JWT Bearer token.")]
    [ProducesResponseType(typeof(GeneralSalesReportResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<GeneralSalesReportResponse>> GetSalesSummary(
        [FromQuery] SalesReportFilterRequest filter,
        CancellationToken cancellationToken)
    {
        GeneralSalesReportResponse report = await reportService.GetGeneralSalesReportAsync(filter, cancellationToken);
        return Ok(report);
    }

    /// <summary>
    /// Generates the Top 5 best-selling products report across Completed orders for an optional UTC ISO date interval.
    /// </summary>
    [HttpGet("top-selling-products")]
    [EndpointSummary("[Admin] Top 5 Best-Selling Products Report")]
    [EndpointDescription(
        "Returns up to 5 best-selling products across Completed orders only, ordered by TotalQuantitySold descending (then TotalProductRevenue descending, then ProductId ascending). " +
        "Supports optional UTC ISO date filters (fromDate, toDate evaluated against Order.CreatedAt). " +
        "Returns 200 OK with an empty Items array when no completed orders match. Requires Admin JWT Bearer token.")]
    [ProducesResponseType(typeof(TopSellingProductsReportResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<TopSellingProductsReportResponse>> GetTopSellingProducts(
        [FromQuery] SalesReportFilterRequest filter,
        CancellationToken cancellationToken)
    {
        TopSellingProductsReportResponse report = await reportService.GetTopSellingProductsReportAsync(
            filter,
            cancellationToken);

        return Ok(report);
    }
}
