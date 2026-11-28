namespace QuickBite.Api.Application.Controllers;

/// <summary>
/// Exposes Admin-only order inspection, status workflow progression, and cancellation endpoints.
/// </summary>
[ApiController]
[Route("api/admin/orders")]
[Authorize(Roles = nameof(UserRole.Admin))]
public sealed class AdminOrdersController(
    IOrderService orderService,
    IOrderStatusService orderStatusService) : ControllerBase
{
    /// <summary>
    /// Retrieves filtered, sorted, and server-side paginated customer orders across all users.
    /// </summary>
    [HttpGet]
    [EndpointSummary("[Admin] Get All Orders (Filtered, Sorted & Paginated)")]
    [EndpointDescription(
        "Returns a paginated list of customer orders with optional combined filters: fromDate & toDate (UTC ISO YYYY-MM-DD against CreatedAt; toDate inclusive via < next UTC day), " +
        "status (Pending|Confirmed|Preparing|Ready|Completed|Cancelled), orderType (DineIn|Takeaway|Delivery), customerId (valid GUID). " +
        "Sorting allowlist: sortBy = CreatedAt|TotalAmount|Status|OrderType (Status and OrderType follow enum order), sortDirection = Asc|Desc (default CreatedAt Desc with deterministic Id tie-breaker). " +
        "Pagination: pageNumber >= 1 (default 1), pageSize 1..100 (default 20). Example: ?status=Completed&orderType=Delivery&fromDate=2026-11-01&toDate=2026-11-30&pageNumber=1&pageSize=20. Requires Admin role.")]
    [ProducesResponseType(typeof(PagedResponse<AdminOrderSummaryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PagedResponse<AdminOrderSummaryResponse>>> GetAllOrders(
        [FromQuery] AdminOrderFilterRequest filter,
        CancellationToken cancellationToken)
    {
        PagedResponse<AdminOrderSummaryResponse> orders = await orderService.GetAllOrdersAsync(
            filter,
            cancellationToken);

        return Ok(orders);
    }

    /// <summary>
    /// Retrieves complete historical details of any order by ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [EndpointSummary("[Admin] Get Order Details")]
    [EndpointDescription("Returns complete historical snapshots (customer info, line items, and ingredient modifications) for any order. Requires Admin role.")]
    [ProducesResponseType(typeof(OrderDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDetailResponse>> GetOrderById(
        Guid id,
        CancellationToken cancellationToken)
    {
        OrderDetailResponse order = await orderService.GetOrderByIdForAdminAsync(id, cancellationToken);
        return Ok(order);
    }

    /// <summary>
    /// Advances or cancels an order strictly according to the permitted workflow transitions.
    /// </summary>
    [HttpPatch("{id}/status")]
    [EndpointSummary("[Admin] Update Order Status")]
    [EndpointDescription(
        "Transitions an order strictly along permitted workflow stages: Pending -> Confirmed | Cancelled, Confirmed -> Preparing | Cancelled, Preparing -> Ready, Ready -> Completed. " +
        "Completed and Cancelled are terminal statuses. Skipped stages (e.g., Pending -> Preparing), backwards transitions (e.g., Confirmed -> Pending), repeated same-status updates, and concurrent stale updates return 409 Conflict. " +
        "Undefined/missing/malformed status values return 400 Bad Request. Requires Admin JWT Bearer token.")]
    [ProducesResponseType(typeof(OrderStatusResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<OrderStatusResponse>> UpdateOrderStatus(
        Guid id,
        [FromBody] UpdateOrderStatusRequest request,
        CancellationToken cancellationToken)
    {
        if (request.Status is null)
        {
            throw new BadRequestException("Status is required.");
        }

        OrderStatusResponse response = await orderStatusService.UpdateOrderStatusAsync(
            id,
            request.Status.Value,
            cancellationToken);

        return Ok(response);
    }

    /// <summary>
    /// Cancels an order as an administrator (permitted only when the order is Pending or Confirmed).
    /// </summary>
    [HttpPatch("{id}/cancel")]
    [EndpointSummary("[Admin] Cancel Order")]
    [EndpointDescription(
        "Cancels an order without physically deleting historical records or modifying stored prices. " +
        "Permitted only from Pending or Confirmed; returns 409 Conflict for Preparing, Ready, Completed, already Cancelled, or concurrent stale updates. Requires Admin JWT Bearer token.")]
    [ProducesResponseType(typeof(OrderStatusResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<OrderStatusResponse>> CancelOrder(
        Guid id,
        CancellationToken cancellationToken)
    {
        OrderStatusResponse response = await orderStatusService.CancelAdminOrderAsync(id, cancellationToken);
        return Ok(response);
    }
}
