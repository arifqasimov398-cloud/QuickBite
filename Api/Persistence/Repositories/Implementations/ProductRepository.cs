namespace QuickBite.Api.Persistence.Repositories.Implementations;

/// <summary>
/// Entity Framework Core repository for <see cref="Product"/> persistence operations.
/// Uses split eager-loading queries and <c>AsNoTracking</c> for read paths to prevent N+1 queries.
/// </summary>
public sealed class ProductRepository(AppDbContext context)
    : GenericRepository<Product>(context), IProductRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Product>> GetAllWithDetailsAsync(
        Guid? categoryId = null,
        bool? isActive = null,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Product> query = DbSet
            .AsNoTracking()
            .AsSplitQuery()
            .Include(p => p.Category)
            .Include(p => p.ProductIngredients)
                .ThenInclude(pi => pi.Ingredient);

        if (categoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        if (isActive.HasValue)
        {
            query = query.Where(p => p.IsActive == isActive.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            string pattern = search.Trim().ToLower();
            query = query.Where(p =>
                p.Name.ToLower().Contains(pattern)
                || (p.Description != null && p.Description.ToLower().Contains(pattern)));
        }

        return await query
            .OrderBy(p => p.Category.Name)
            .ThenBy(p => p.Name)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Product>> GetAvailableProductsAsync(
        Guid? categoryId = null,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Product> query = DbSet
            .AsNoTracking()
            .AsSplitQuery()
            .Include(p => p.Category)
            .Include(p => p.ProductIngredients)
                .ThenInclude(pi => pi.Ingredient)
            .Where(ProductAvailabilityRules.IsAvailableExpression);

        if (categoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            string pattern = search.Trim().ToLower();
            query = query.Where(p =>
                p.Name.ToLower().Contains(pattern)
                || (p.Description != null && p.Description.ToLower().Contains(pattern)));
        }

        return await query
            .OrderBy(p => p.Category.Name)
            .ThenBy(p => p.Name)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Product?> GetByIdWithDetailsAsync(
        Guid id,
        bool trackChanges = false,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Product> query = DbSet
            .AsSplitQuery()
            .Include(p => p.Category)
            .Include(p => p.ProductIngredients)
                .ThenInclude(pi => pi.Ingredient);

        if (!trackChanges)
        {
            query = query.AsNoTracking();
        }

        return await query.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Product>> GetByIdsWithDetailsAsync(
        IReadOnlyCollection<Guid> ids,
        CancellationToken cancellationToken = default)
    {
        if (ids.Count == 0)
        {
            return [];
        }

        return await DbSet
            .AsNoTracking()
            .AsSplitQuery()
            .Include(p => p.Category)
            .Include(p => p.ProductIngredients)
                .ThenInclude(pi => pi.Ingredient)
            .Where(p => ids.Contains(p.Id))
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> ExistsByNameInCategoryAsync(
        string name,
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        string normalizedName = name.ToLower();
        return await DbSet.AnyAsync(
            p => p.CategoryId == categoryId && p.Name.ToLower() == normalizedName,
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> ExistsByNameInCategoryExcludingIdAsync(
        string name,
        Guid categoryId,
        Guid excludeProductId,
        CancellationToken cancellationToken = default)
    {
        string normalizedName = name.ToLower();
        return await DbSet.AnyAsync(
            p => p.CategoryId == categoryId
                 && p.Id != excludeProductId
                 && p.Name.ToLower() == normalizedName,
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await DbSet.AnyAsync(p => p.Id == id, cancellationToken);
    }
}
