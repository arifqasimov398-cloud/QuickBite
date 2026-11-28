namespace QuickBite.Api.Persistence.Repositories.Implementations;

/// <summary>
/// Entity Framework Core repository for <see cref="Category"/> database queries.
/// Reuses <see cref="GenericRepository{T}"/> for standard operations without duplicating CRUD logic.
/// </summary>
public sealed class CategoryRepository(AppDbContext context)
    : GenericRepository<Category>(context), ICategoryRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Category>> GetActiveCategoriesAsync(CancellationToken cancellationToken = default)
    {
        return await DbSet
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Category>> GetAllCategoriesAsync(CancellationToken cancellationToken = default)
    {
        return await DbSet
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        string normalizedName = name.ToLower();
        return await DbSet.AnyAsync(c => c.Name.ToLower() == normalizedName, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> ExistsByNameExcludingIdAsync(
        string name,
        Guid excludeId,
        CancellationToken cancellationToken = default)
    {
        string normalizedName = name.ToLower();
        return await DbSet.AnyAsync(
            c => c.Id != excludeId && c.Name.ToLower() == normalizedName,
            cancellationToken);
    }
}
