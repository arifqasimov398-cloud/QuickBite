namespace QuickBite.Api.Application.Interfaces;

/// <summary>
/// Defines administrative business operations for ingredient management.
/// </summary>
public interface IIngredientService
{
    /// <summary>
    /// Retrieves all ingredients, optionally filtered by active status.
    /// </summary>
    Task<IReadOnlyList<IngredientResponse>> GetAllIngredientsAsync(
        bool? isActive = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves only active ingredients.
    /// </summary>
    Task<IReadOnlyList<IngredientResponse>> GetActiveIngredientsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a single ingredient by its unique identifier.
    /// </summary>
    Task<IngredientResponse> GetIngredientByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new active ingredient after enforcing validation and case-insensitive uniqueness rules.
    /// </summary>
    Task<IngredientResponse> CreateIngredientAsync(
        CreateIngredientRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing ingredient's name and description while preserving uniqueness across other ingredients.
    /// </summary>
    Task<IngredientResponse> UpdateIngredientAsync(
        Guid id,
        UpdateIngredientRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Reactivates an existing ingredient (idempotent).
    /// </summary>
    Task ActivateIngredientAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Soft-deactivates an existing ingredient without physical deletion (idempotent).
    /// </summary>
    Task DeactivateIngredientAsync(Guid id, CancellationToken cancellationToken = default);
}
