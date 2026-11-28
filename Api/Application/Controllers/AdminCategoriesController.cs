namespace QuickBite.Api.Application.Controllers;

/// <summary>
/// Exposes administrative category management endpoints protected by the Admin role.
/// Supports viewing active and inactive categories, creating, updating, activating, and deactivating categories.
/// </summary>
[ApiController]
[Route("api/admin/categories")]
[Authorize(Roles = nameof(UserRole.Admin))]
public sealed class AdminCategoriesController(ICategoryService categoryService) : ControllerBase
{
    /// <summary>
    /// Retrieves all categories, including inactive categories.
    /// </summary>
    [HttpGet]
    [EndpointSummary("[Admin] Get All Categories")]
    [EndpointDescription("Returns all menu categories, including deactivated categories. Requires Admin role.")]
    [ProducesResponseType(typeof(IReadOnlyList<CategoryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<CategoryResponse>>> GetAllCategories(
        CancellationToken cancellationToken)
    {
        IReadOnlyList<CategoryResponse> categories = await categoryService.GetAllCategoriesAsync(cancellationToken);
        return Ok(categories);
    }

    /// <summary>
    /// Retrieves any category (active or inactive) by ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [EndpointSummary("[Admin] Get Category by ID")]
    [EndpointDescription("Returns category details for either active or inactive categories. Requires Admin role.")]
    [ProducesResponseType(typeof(CategoryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoryResponse>> GetCategoryById(
        Guid id,
        CancellationToken cancellationToken)
    {
        CategoryResponse category = await categoryService.GetCategoryByIdAsync(
            id,
            includeInactive: true,
            cancellationToken);

        return Ok(category);
    }

    /// <summary>
    /// Creates a new active menu category.
    /// </summary>
    [HttpPost]
    [EndpointSummary("[Admin] Create Category")]
    [EndpointDescription("Creates a new active menu category with a case-insensitive unique name. Requires Admin role.")]
    [ProducesResponseType(typeof(CategoryResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CategoryResponse>> CreateCategory(
        [FromBody] CreateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        CategoryResponse created = await categoryService.CreateCategoryAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetCategoryById), new { id = created.Id }, created);
    }

    /// <summary>
    /// Updates an existing menu category's name and description.
    /// </summary>
    [HttpPut("{id:guid}")]
    [EndpointSummary("[Admin] Update Category")]
    [EndpointDescription("Updates an existing category's name and description. Requires Admin role.")]
    [ProducesResponseType(typeof(CategoryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CategoryResponse>> UpdateCategory(
        Guid id,
        [FromBody] UpdateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        CategoryResponse updated = await categoryService.UpdateCategoryAsync(id, request, cancellationToken);
        return Ok(updated);
    }

    /// <summary>
    /// Deactivates a category so it is hidden from public menu endpoints without physical deletion.
    /// </summary>
    [HttpPatch("{id:guid}/deactivate")]
    [EndpointSummary("[Admin] Deactivate Category")]
    [EndpointDescription("Soft-deactivates an existing category (idempotent). Requires Admin role.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeactivateCategory(
        Guid id,
        CancellationToken cancellationToken)
    {
        await categoryService.DeactivateCategoryAsync(id, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Reactivates a previously deactivated category.
    /// </summary>
    [HttpPatch("{id:guid}/activate")]
    [EndpointSummary("[Admin] Activate Category")]
    [EndpointDescription("Reactivates an existing category (idempotent). Requires Admin role.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ActivateCategory(
        Guid id,
        CancellationToken cancellationToken)
    {
        await categoryService.ActivateCategoryAsync(id, cancellationToken);
        return NoContent();
    }
}
