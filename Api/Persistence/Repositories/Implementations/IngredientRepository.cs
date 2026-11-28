namespace QuickBite.Api.Persistence.Repositories.Implementations;

/// <summary>
/// Entity Framework Core repository for <see cref="Ingredient"/> database queries.
/// Reuses <see cref="GenericRepository{T}"/> for standard operations without duplicating generic CRUD logic.
/// </summary>
public sealed class IngredientRepository(AppDbContext context)
    : GenericRepository<Ingredient>(context), IIngredientRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Ingredient>> GetAllIngredientsAsync(
        bool? isActive = null,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Ingredient> query = DbSet.AsNoTracking();

        if (isActive.HasValue)
        {
            query = query.Where(i => i.IsActive == isActive.Value);
        }

        return await query
            .OrderBy(i => i.Name)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Ingredient>> GetActiveIngredientsAsync(CancellationToken cancellationToken = default)
    {
        return await DbSet
            .AsNoTracking()
            .Where(i => i.IsActive)
            .OrderBy(i => i.Name)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        string normalizedName = name.ToLower();
        return await DbSet.AnyAsync(i => i.Name.ToLower() == normalizedName, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> ExistsByNameExcludingIdAsync(
        string name,
        Guid excludeId,
        CancellationToken cancellationToken = default)
    {
        string normalizedName = name.ToLower();
        return await DbSet.AnyAsync(
            i => i.Id != excludeId && i.Name.ToLower() == normalizedName,
            cancellationToken);
    }
}
