namespace QuickBite.Api.Application.Controllers;

/// <summary>
/// Exposes Customer-only product customization preview and price calculation endpoints.
/// Does not create orders, carts, or persist customization selections.
/// </summary>
[ApiController]
[Route("api/products")]
[Authorize(Roles = nameof(UserRole.Customer))]
public sealed class ProductCustomizationController(
    IProductCustomizationService productCustomizationService) : ControllerBase
{
    /// <summary>
    /// Calculates customized unit and total prices for an available product based on permitted ingredient removals,
    /// ingredient additions, and quantity.
    /// </summary>
    [HttpPost("{id:guid}/customize")]
    [EndpointSummary("[Customer] Preview Product Customization & Price")]
    [EndpointDescription(
        "Validates ingredient removals/additions and calculates server-authoritative unit and total prices in AZN without creating an order. " +
        "Requires Customer JWT Bearer token. " +
        "Standard example: {\"quantity\":2,\"removedIngredientIds\":[],\"addedIngredientIds\":[]}. " +
        "Cheeseburger example (7.50 - 0.20 Onion + 1.00 extra Cheese = 8.30 x 2 = 16.60 AZN): remove Onion ID, add Cheese ID, quantity 2. " +
        "Invalid selections (required/non-removable removal, inactive/prohibited addition, duplicates, conflicting add+remove, zero/negative quantity) return 400 Bad Request.")]
    [ProducesResponseType(typeof(ProductCustomizationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductCustomizationResponse>> CustomizeProduct(
        Guid id,
        [FromBody] ProductCustomizationRequest request,
        CancellationToken cancellationToken)
    {
        // Verify authenticated customer identity exists in JWT claims; UserId is never accepted from request bodies.
        string? subject = User.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(subject, out Guid customerId) || customerId == Guid.Empty)
        {
            throw new UnauthorizedException("Invalid authentication token.");
        }

        ProductCustomizationResponse result = await productCustomizationService.CalculateCustomizationAsync(
            id,
            request,
            cancellationToken);

        return Ok(result);
    }
}
