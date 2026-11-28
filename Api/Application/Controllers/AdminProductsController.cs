namespace QuickBite.Api.Application.Controllers;

/// <summary>
/// Exposes Admin-only endpoints for product CRUD, activation/deactivation, and product ingredient configuration.
/// </summary>
[ApiController]
[Route("api/admin/products")]
[Authorize(Roles = nameof(UserRole.Admin))]
public sealed class AdminProductsController(
    IProductService productService,
    IProductIngredientService productIngredientService) : ControllerBase
{
    /// <summary>
    /// Retrieves all products (active and inactive) with optional category, active-status, and search filters.
    /// </summary>
    [HttpGet]
    [EndpointSummary("[Admin] Get All Products")]
    [EndpointDescription("Returns all products including inactive and unavailable items, with optional categoryId, isActive, and search filters. Requires Admin role.")]
    [ProducesResponseType(typeof(IReadOnlyList<ProductSummaryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<ProductSummaryResponse>>> GetAllProducts(
        [FromQuery] Guid? categoryId = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] string? search = null,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<ProductSummaryResponse> products = await productService.GetAllProductsAsync(
            categoryId,
            isActive,
            search,
            cancellationToken);

        return Ok(products);
    }

    /// <summary>
    /// Retrieves complete details for a specific product including its configured ingredients.
    /// </summary>
    [HttpGet("{id:guid}")]
    [EndpointSummary("[Admin] Get Product Details")]
    [EndpointDescription("Returns full product details and all configured ingredients (including inactive ones). Requires Admin role.")]
    [ProducesResponseType(typeof(ProductDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDetailResponse>> GetProductById(
        Guid id,
        CancellationToken cancellationToken)
    {
        ProductDetailResponse product = await productService.GetProductByIdAsync(id, cancellationToken);
        return Ok(product);
    }

    /// <summary>
    /// Creates a new inactive product assigned to an active category.
    /// </summary>
    [HttpPost]
    [EndpointSummary("[Admin] Create Product")]
    [EndpointDescription("Creates a new product (inactive by default until ingredient setup is complete and Admin activates it). Example: Cheeseburger, BasePrice 7.50 AZN. Requires Admin role.")]
    [ProducesResponseType(typeof(ProductDetailResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProductDetailResponse>> CreateProduct(
        [FromBody] CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        ProductDetailResponse created = await productService.CreateProductAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetProductById), new { id = created.Id }, created);
    }

    /// <summary>
    /// Updates an existing product's name, description, base price, and category.
    /// </summary>
    [HttpPut("{id:guid}")]
    [EndpointSummary("[Admin] Update Product")]
    [EndpointDescription("Updates an existing product's name, description, base price, and active category. Requires Admin role.")]
    [ProducesResponseType(typeof(ProductDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProductDetailResponse>> UpdateProduct(
        Guid id,
        [FromBody] UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        ProductDetailResponse updated = await productService.UpdateProductAsync(id, request, cancellationToken);
        return Ok(updated);
    }

    /// <summary>
    /// Explicitly activates a product so it becomes visible on public menu endpoints (idempotent).
    /// </summary>
    [HttpPatch("{id:guid}/activate")]
    [EndpointSummary("[Admin] Activate Product")]
    [EndpointDescription("Activates an existing product so it can appear on public menu endpoints (idempotent). Requires Admin role.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ActivateProduct(
        Guid id,
        CancellationToken cancellationToken)
    {
        await productService.ActivateProductAsync(id, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Soft-deactivates a product so it is hidden from public menu endpoints (idempotent).
    /// </summary>
    [HttpPatch("{id:guid}/deactivate")]
    [EndpointSummary("[Admin] Deactivate Product")]
    [EndpointDescription("Soft-deactivates an existing product without physical deletion (idempotent). Requires Admin role.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeactivateProduct(
        Guid id,
        CancellationToken cancellationToken)
    {
        await productService.DeactivateProductAsync(id, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Retrieves all ingredient configurations currently assigned to a product.
    /// </summary>
    [HttpGet("{id:guid}/ingredients")]
    [EndpointSummary("[Admin] Get Product Ingredients")]
    [EndpointDescription("Returns the product-specific ingredient composition and customization pricing rules. Requires Admin role.")]
    [ProducesResponseType(typeof(IReadOnlyList<ProductIngredientResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<ProductIngredientResponse>>> GetProductIngredients(
        Guid id,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<ProductIngredientResponse> ingredients =
            await productIngredientService.GetProductIngredientsAsync(id, cancellationToken);

        return Ok(ingredients);
    }

    /// <summary>
    /// Atomically replaces a product's complete ingredient composition and product-specific pricing rules.
    /// </summary>
    [HttpPut("{id:guid}/ingredients")]
    [EndpointSummary("[Admin] Configure Product Ingredients")]
    [EndpointDescription("Validates and atomically replaces a product's ingredient composition (default/required flags, removal/addition permissions and prices). Requires Admin role.")]
    [ProducesResponseType(typeof(IReadOnlyList<ProductIngredientResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<ProductIngredientResponse>>> UpdateProductIngredients(
        Guid id,
        [FromBody] UpdateProductIngredientsRequest request,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<ProductIngredientResponse> updated =
            await productIngredientService.UpdateProductIngredientsAsync(id, request, cancellationToken);

        return Ok(updated);
    }
}
