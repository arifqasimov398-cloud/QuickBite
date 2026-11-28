namespace QuickBite.Api.Application.Controllers;

/// <summary>
/// Exposes Admin-only endpoints for creating, retrieving, updating, activating, and deactivating ingredients.
/// Customers and anonymous visitors are strictly prohibited from accessing ingredient administration endpoints.
/// </summary>
[ApiController]
[Route("api/admin/ingredients")]
[Authorize(Roles = nameof(UserRole.Admin))]
public sealed class IngredientController(IIngredientService ingredientService) : ControllerBase
{
    /// <summary>
    /// Retrieves all ingredients, including inactive ones, with an optional <c>isActive</c> query filter.
    /// </summary>
    [HttpGet]
    [EndpointSummary("[Admin] Get Ingredients")]
    [EndpointDescription("Returns all ingredients (active and inactive), with optional filtering via ?isActive=true|false. Requires Admin role.")]
    [ProducesResponseType(typeof(IReadOnlyList<IngredientResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<IngredientResponse>>> GetAllIngredients(
        [FromQuery] bool? isActive = null,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<IngredientResponse> ingredients = await ingredientService.GetAllIngredientsAsync(
            isActive,
            cancellationToken);

        return Ok(ingredients);
    }

    /// <summary>
    /// Retrieves details for a specific ingredient by ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [EndpointSummary("[Admin] Get Ingredient by ID")]
    [EndpointDescription("Returns details for a specific ingredient (active or inactive). Requires Admin role.")]
    [ProducesResponseType(typeof(IngredientResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IngredientResponse>> GetIngredientById(
        Guid id,
        CancellationToken cancellationToken)
    {
        IngredientResponse ingredient = await ingredientService.GetIngredientByIdAsync(id, cancellationToken);
        return Ok(ingredient);
    }

    /// <summary>
    /// Creates a new active ingredient.
    /// </summary>
    [HttpPost]
    [EndpointSummary("[Admin] Create Ingredient")]
    [EndpointDescription("Creates a new active ingredient with a case-insensitive unique name. Requires Admin role.")]
    [ProducesResponseType(typeof(IngredientResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<IngredientResponse>> CreateIngredient(
        [FromBody] CreateIngredientRequest request,
        CancellationToken cancellationToken)
    {
        IngredientResponse created = await ingredientService.CreateIngredientAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetIngredientById), new { id = created.Id }, created);
    }

    /// <summary>
    /// Updates an existing ingredient's name and description.
    /// </summary>
    [HttpPut("{id:guid}")]
    [EndpointSummary("[Admin] Update Ingredient")]
    [EndpointDescription("Updates an existing ingredient's name and description while preserving name uniqueness. Requires Admin role.")]
    [ProducesResponseType(typeof(IngredientResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<IngredientResponse>> UpdateIngredient(
        Guid id,
        [FromBody] UpdateIngredientRequest request,
        CancellationToken cancellationToken)
    {
        IngredientResponse updated = await ingredientService.UpdateIngredientAsync(id, request, cancellationToken);
        return Ok(updated);
    }

    /// <summary>
    /// Reactivates an existing ingredient (idempotent).
    /// </summary>
    [HttpPatch("{id:guid}/activate")]
    [EndpointSummary("[Admin] Activate Ingredient")]
    [EndpointDescription("Reactivates an existing ingredient. Repeated activation requests are idempotent. Requires Admin role.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ActivateIngredient(
        Guid id,
        CancellationToken cancellationToken)
    {
        await ingredientService.ActivateIngredientAsync(id, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Soft-deactivates an existing ingredient without physical deletion (idempotent).
    /// </summary>
    [HttpPatch("{id:guid}/deactivate")]
    [EndpointSummary("[Admin] Deactivate Ingredient")]
    [EndpointDescription("Soft-deactivates an existing ingredient without physical deletion. Repeated deactivation requests are idempotent. Requires Admin role.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeactivateIngredient(
        Guid id,
        CancellationToken cancellationToken)
    {
        await ingredientService.DeactivateIngredientAsync(id, cancellationToken);
        return NoContent();
    }
}
