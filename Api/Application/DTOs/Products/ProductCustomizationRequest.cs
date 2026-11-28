namespace QuickBite.Api.Application.DTOs.Products;

/// <summary>
/// Request payload for previewing a product customization and server-side price calculation.
/// Rejects unmapped JSON properties (such as client-supplied prices, discounts, or user IDs)
/// so clients can never influence monetary calculations or bypass server authority.
/// </summary>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ProductCustomizationRequest
{
    /// <summary>
    /// Gets the desired positive integer quantity of the customized product.
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be a positive integer greater than zero.")]
    public int Quantity { get; init; } = 1;

    /// <summary>
    /// Gets the optional list of removable default ingredient identifiers to exclude from each unit.
    /// </summary>
    public IReadOnlyList<Guid> RemovedIngredientIds { get; init; } = [];

    /// <summary>
    /// Gets the optional list of permitted active ingredient identifiers to add to each unit.
    /// </summary>
    public IReadOnlyList<Guid> AddedIngredientIds { get; init; } = [];
}
