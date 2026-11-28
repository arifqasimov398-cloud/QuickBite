namespace QuickBite.Api.Application.Controllers;

/// <summary>
/// Exposes anonymous public storefront product and grouped menu endpoints.
/// Returns only active and currently available products, omitting inactive optional add-ons.
/// </summary>
[ApiController]
[AllowAnonymous]
public sealed class ProductsController(IProductService productService) : ControllerBase
{
    /// <summary>
    /// Retrieves all publicly available products with optional category and text search filters.
    /// </summary>
    [HttpGet("api/products")]
    [EndpointSummary("Get Available Products")]
    [EndpointDescription("Returns active and available products, optionally filtered by categoryId and/or search keyword.")]
    [ProducesResponseType(typeof(IReadOnlyList<PublicProductSummaryResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PublicProductSummaryResponse>>> GetAvailableProducts(
        [FromQuery] Guid? categoryId = null,
        [FromQuery] string? search = null,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<PublicProductSummaryResponse> products = await productService.GetPublicProductsAsync(
            categoryId,
            search,
            cancellationToken);

        return Ok(products);
    }

    /// <summary>
    /// Retrieves full public details for an available product, including standard ingredients and active customization options.
    /// </summary>
    [HttpGet("api/products/{id:guid}")]
    [EndpointSummary("Get Available Product Details")]
    [EndpointDescription("Returns available product details and active customization options. Returns 404 when the product does not exist or is unavailable.")]
    [ProducesResponseType(typeof(PublicProductDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PublicProductDetailResponse>> GetAvailableProductById(
        Guid id,
        CancellationToken cancellationToken)
    {
        PublicProductDetailResponse product = await productService.GetPublicProductByIdAsync(id, cancellationToken);
        return Ok(product);
    }

    /// <summary>
    /// Retrieves available products belonging to a selected active category.
    /// </summary>
    [HttpGet("api/categories/{categoryId:guid}/products")]
    [EndpointSummary("Get Available Products by Category")]
    [EndpointDescription("Returns available products belonging to the specified active category. Returns 404 if the category does not exist or is inactive.")]
    [ProducesResponseType(typeof(IReadOnlyList<PublicProductSummaryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<PublicProductSummaryResponse>>> GetProductsByCategory(
        Guid categoryId,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<PublicProductSummaryResponse> products =
            await productService.GetPublicProductsByCategoryAsync(categoryId, cancellationToken);

        return Ok(products);
    }

    /// <summary>
    /// Retrieves the grouped public menu consisting of active categories and their available products.
    /// </summary>
    [HttpGet("api/menu")]
    [EndpointSummary("Get Public Menu")]
    [EndpointDescription("Returns all active categories grouped with their currently available products.")]
    [ProducesResponseType(typeof(IReadOnlyList<MenuCategoryResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<MenuCategoryResponse>>> GetPublicMenu(
        CancellationToken cancellationToken)
    {
        IReadOnlyList<MenuCategoryResponse> menu = await productService.GetPublicMenuAsync(cancellationToken);
        return Ok(menu);
    }
}
