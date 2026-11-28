namespace QuickBite.Api.Persistence.Repositories.Implementations;

/// <summary>
/// Entity Framework Core repository for <see cref="ProductIngredient"/> queries and transactional updates.
/// </summary>
public sealed class ProductIngredientRepository(AppDbContext context)
    : GenericRepository<ProductIngredient>(context), IProductIngredientRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<ProductIngredient>> GetByProductIdAsync(
        Guid productId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .AsNoTracking()
            .Include(pi => pi.Ingredient)
            .Where(pi => pi.ProductId == productId)
            .OrderByDescending(pi => pi.IsDefault)
            .ThenBy(pi => pi.Ingredient.Name)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Ingredient>> GetIngredientsByIdsAsync(
        IReadOnlyCollection<Guid> ingredientIds,
        CancellationToken cancellationToken = default)
    {
        if (ingredientIds.Count == 0)
        {
            return [];
        }

        return await Context.Ingredients
            .AsNoTracking()
            .Where(i => ingredientIds.Contains(i.Id))
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task ReplaceProductIngredientsAsync(
        Guid productId,
        IReadOnlyList<ProductIngredient> newIngredients,
        CancellationToken cancellationToken = default)
    {
        await using IDbContextTransaction transaction =
            await Context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            List<ProductIngredient> existing = await DbSet
                .Where(pi => pi.ProductId == productId)
                .ToListAsync(cancellationToken);

            if (existing.Count > 0)
            {
                DbSet.RemoveRange(existing);
                // Persist deletions first within the transaction so re-inserting the same (ProductId, IngredientId)
                // composite unique key cannot collide during SQL batch ordering.
                await Context.SaveChangesAsync(cancellationToken);
            }

            if (newIngredients.Count > 0)
            {
                await DbSet.AddRangeAsync(newIngredients, cancellationToken);
                await Context.SaveChangesAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
