namespace QuickBite.Api.Persistence.Repositories.Interfaces;

/// <summary>
/// Defines ingredient-specific asynchronous database queries extending <see cref="IGenericRepository{T}"/>.
/// </summary>
public interface IIngredientRepository : IGenericRepository<Ingredient>
{
    /// <summary>
    /// Retrieves ingredients ordered alphabetically by name without change tracking,
    /// optionally filtered by active status.
    /// </summary>
    Task<IReadOnlyList<Ingredient>> GetAllIngredientsAsync(
        bool? isActive = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves only active ingredients ordered alphabetically by name without change tracking.
    /// </summary>
    Task<IReadOnlyList<Ingredient>> GetActiveIngredientsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks whether an ingredient with the specified name already exists (case-insensitive).
    /// </summary>
    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks whether another ingredient (excluding <paramref name="excludeId"/>) already uses the specified name (case-insensitive).
    /// </summary>
    Task<bool> ExistsByNameExcludingIdAsync(
        string name,
        Guid excludeId,
        CancellationToken cancellationToken = default);
}
