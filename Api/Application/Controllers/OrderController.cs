namespace QuickBite.Api.Application.Controllers;

/// <summary>
/// Exposes Customer-only order pricing preview, order creation, and ownership-scoped order retrieval endpoints.
/// Customer identity is always extracted strictly from authenticated JWT claims.
/// </summary>
[ApiController]
[Route("api/orders")]
[Authorize(Roles = nameof(UserRole.Customer))]
public sealed class OrderController(
    IOrderService orderService,
    IOrderStatusService orderStatusService) : ControllerBase
{
    /// <summary>
    /// Previews complete server-calculated item and order pricing (automatic tiered discounts and delivery fees)
    /// without persisting an order or reserving prices.
    /// </summary>
    [HttpPost("preview")]
    [EndpointSummary("[Customer] Preview Order Pricing (Discounts & Delivery Fee)")]
    [EndpointDescription(
        "Validates order type, delivery address, products, and ingredient customizations, then computes server-authoritative pricing in AZN without saving an order. " +
        "Automatic discount tiers (based on pre-discount subtotal): < 30.00 AZN = 0%, 30.00–49.99 AZN = 10%, >= 50.00 AZN = 15%. " +
        "Delivery fee: 2.50 AZN for Delivery when pre-discount subtotal < 50.00 AZN, free (0.00 AZN) when >= 50.00 AZN, always 0.00 AZN for DineIn and Takeaway. " +
        "Example (Subtotal 34.10 AZN): 10% discount = 3.41 AZN, DiscountedSubtotal = 30.69 AZN; Delivery total = 33.19 AZN, DineIn/Takeaway total = 30.69 AZN. " +
        "Requires Customer JWT Bearer token.")]
    [ProducesResponseType(typeof(OrderPreviewResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<OrderPreviewResponse>> PreviewOrder(
        [FromBody] CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        Guid userId = ExtractAuthenticatedUserId();
        OrderPreviewResponse preview = await orderService.PreviewOrderAsync(userId, request, cancellationToken);
        return Ok(preview);
    }

    /// <summary>
    /// Creates a new Pending customer order using live server-calculated customizations, automatic discounts,
    /// delivery fee rules, and immutable historical price snapshots.
    /// </summary>
    [HttpPost]
    [EndpointSummary("[Customer] Create Order")]
    [EndpointDescription(
        "Atomically creates a new Pending customer order with live server-calculated discounts (0%/10%/15%), delivery fees (2.50 AZN or free >= 50.00 AZN pre-discount subtotal), and immutable historical snapshots. " +
        "Always recalculates from current database prices; never trusts client totals or previous previews. " +
        "Requires Customer JWT Bearer token.")]
    [ProducesResponseType(typeof(OrderDetailResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<OrderDetailResponse>> CreateOrder(
        [FromBody] CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        Guid userId = ExtractAuthenticatedUserId();
        OrderDetailResponse created = await orderService.CreateOrderAsync(userId, request, cancellationToken);
        return CreatedAtAction(nameof(GetMyOrderById), new { id = created.Id }, created);
    }

    /// <summary>
    /// Retrieves filtered, sorted, and paginated historical orders belonging strictly to the authenticated customer.
    /// Rejects unauthorized CustomerId or UserId query parameters.
    /// </summary>
    [HttpGet]
    [EndpointSummary("[Customer] Get My Orders (Filtered, Sorted & Paginated)")]
    [EndpointDescription(
        "Returns a paginated list of orders belonging exclusively to the authenticated customer (ownership enforced from JWT claims). " +
        "Supports optional UTC ISO date filters (fromDate, toDate in YYYY-MM-DD against CreatedAt; toDate is inclusive via < next UTC day), status (Pending..Cancelled), orderType (DineIn|Takeaway|Delivery), " +
        "sorting (sortBy: CreatedAt|TotalAmount|Status|OrderType, sortDirection: Asc|Desc; default CreatedAt Desc), and server-side pagination (pageNumber default 1, pageSize default 20, max 100). " +
        "Supplying customerId or userId returns 400 Bad Request. Requires Customer JWT Bearer token.")]
    [ProducesResponseType(typeof(PagedResponse<OrderSummaryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PagedResponse<OrderSummaryResponse>>> GetMyOrders(
        [FromQuery] CustomerOrderFilterRequest filter,
        CancellationToken cancellationToken)
    {
        // Explicitly reject attempts to filter customer orders by CustomerId or UserId.
        if (Request.Query.ContainsKey("customerId") || Request.Query.ContainsKey("userId"))
        {
            throw new BadRequestException(
                "CustomerId and UserId query parameters are not permitted on customer order endpoints.");
        }

        Guid userId = ExtractAuthenticatedUserId();
        PagedResponse<OrderSummaryResponse> orders = await orderService.GetCustomerOrdersAsync(
            userId,
            filter,
            cancellationToken);

        return Ok(orders);
    }

    /// <summary>
    /// Retrieves full historical details of a specific order belonging to the authenticated customer.
    /// Returns 404 Not Found if the order does not exist or belongs to another customer.
    /// </summary>
    [HttpGet("{id:guid}")]
    [EndpointSummary("[Customer] Get My Order Details")]
    [EndpointDescription("Returns complete historical snapshots and stored pricing for an order owned by the authenticated customer. Returns 404 if missing or owned by another user.")]
    [ProducesResponseType(typeof(OrderDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDetailResponse>> GetMyOrderById(
        Guid id,
        CancellationToken cancellationToken)
    {
        Guid userId = ExtractAuthenticatedUserId();
        OrderDetailResponse order = await orderService.GetCustomerOrderByIdAsync(id, userId, cancellationToken);
        return Ok(order);
    }

    /// <summary>
    /// Cancels the authenticated customer's own Pending order without requiring a request body.
    /// Returns 404 for nonexistent or other customers' orders, and 409 if the order is no longer Pending or changed concurrently.
    /// </summary>
    [HttpPatch("{id}/cancel")]
    [EndpointSummary("[Customer] Cancel My Pending Order")]
    [EndpointDescription(
        "Cancels a customer-owned order only while its status is Pending (Pending -> Cancelled). " +
        "No request body is required; target status is determined server-side and customer identity comes strictly from JWT claims. " +
        "Returns 404 if the order does not exist or belongs to another customer, and 409 Conflict if the order is Confirmed, Preparing, Ready, Completed, already Cancelled, or modified concurrently.")]
    [ProducesResponseType(typeof(OrderStatusResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<OrderStatusResponse>> CancelMyOrder(
        Guid id,
        CancellationToken cancellationToken)
    {
        Guid userId = ExtractAuthenticatedUserId();
        OrderStatusResponse response = await orderStatusService.CancelCustomerOrderAsync(id, userId, cancellationToken);
        return Ok(response);
    }

    private Guid ExtractAuthenticatedUserId()
    {
        string? subject = User.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(subject, out Guid userId) || userId == Guid.Empty)
        {
            throw new UnauthorizedException("Invalid authentication token.");
        }

        return userId;
    }
}
