namespace QuickBite.Api.Application.Controllers;

/// <summary>
/// Exposes public read-only menu category endpoints for anonymous visitors and authenticated customers.
/// Returns only active categories.
/// </summary>
[ApiController]
[Route("api/categories")]
[AllowAnonymous]
public sealed class CategoriesController(ICategoryService categoryService) : ControllerBase
{
    /// <summary>
    /// Retrieves all active menu categories.
    /// </summary>
    [HttpGet]
    [EndpointSummary("Get Active Categories")]
    [EndpointDescription("Returns all currently active menu categories available to customers and anonymous visitors.")]
    [ProducesResponseType(typeof(IReadOnlyList<CategoryResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CategoryResponse>>> GetActiveCategories(
        CancellationToken cancellationToken)
    {
        IReadOnlyList<CategoryResponse> categories = await categoryService.GetActiveCategoriesAsync(cancellationToken);
        return Ok(categories);
    }

    /// <summary>
    /// Retrieves a single active menu category by ID. Returns 404 if the category does not exist or is inactive.
    /// </summary>
    [HttpGet("{id:guid}")]
    [EndpointSummary("Get Active Category by ID")]
    [EndpointDescription("Returns a single active category. Inactive or nonexistent categories return 404 Not Found.")]
    [ProducesResponseType(typeof(CategoryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoryResponse>> GetActiveCategoryById(
        Guid id,
        CancellationToken cancellationToken)
    {
        CategoryResponse category = await categoryService.GetCategoryByIdAsync(
            id,
            includeInactive: false,
            cancellationToken);

        return Ok(category);
    }
}
