namespace QuickBite.Api.Persistence.Repositories.Interfaces;

/// <summary>
/// Defines persistence operations for <see cref="ProductIngredient"/> relationships,
/// including atomic full-composition replacement.
/// </summary>
public interface IProductIngredientRepository : IGenericRepository<ProductIngredient>
{
    /// <summary>
    /// Retrieves all configured ingredient relationships for a specific product without change tracking.
    /// </summary>
    Task<IReadOnlyList<ProductIngredient>> GetByProductIdAsync(
        Guid productId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Loads all referenced <see cref="Ingredient"/> records matching <paramref name="ingredientIds"/> in a single query.
    /// </summary>
    Task<IReadOnlyList<Ingredient>> GetIngredientsByIdsAsync(
        IReadOnlyCollection<Guid> ingredientIds,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Atomically replaces all <see cref="ProductIngredient"/> rows for <paramref name="productId"/>
    /// inside a database transaction so failures never leave partially modified ingredient compositions.
    /// </summary>
    Task ReplaceProductIngredientsAsync(
        Guid productId,
        IReadOnlyList<ProductIngredient> newIngredients,
        CancellationToken cancellationToken = default);
}
