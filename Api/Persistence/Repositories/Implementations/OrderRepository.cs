namespace QuickBite.Api.Persistence.Repositories.Implementations;

/// <summary>
/// Entity Framework Core repository for <see cref="Order"/> persistence, ownership-scoped queries,
/// server-side filtering/sorting/pagination, and atomic transactions.
/// </summary>
public sealed class OrderRepository(AppDbContext context)
    : GenericRepository<Order>(context), IOrderRepository
{
    /// <inheritdoc />
    public async Task<TResult> ExecuteInRepeatableReadTransactionAsync<TResult>(
        Func<CancellationToken, Task<TResult>> operation,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(operation);

        await using IDbContextTransaction transaction =
            await Context.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, cancellationToken);

        try
        {
            TResult result = await operation(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return result;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<(IReadOnlyList<OrderSummaryProjection> Items, int TotalCount)> GetPagedOrdersAsync(
        OrderQueryCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Order> query = DbSet.AsNoTracking();

        // Apply ownership and filter predicates strictly in SQL before counting, sorting, and pagination.
        if (criteria.UserId.HasValue)
        {
            query = query.Where(o => o.UserId == criteria.UserId.Value);
        }

        if (criteria.Status.HasValue)
        {
            query = query.Where(o => o.Status == criteria.Status.Value);
        }

        if (criteria.OrderType.HasValue)
        {
            query = query.Where(o => o.OrderType == criteria.OrderType.Value);
        }

        if (criteria.FromUtcInclusive.HasValue)
        {
            query = query.Where(o => o.CreatedAt >= criteria.FromUtcInclusive.Value);
        }

        if (criteria.ToUtcExclusive.HasValue)
        {
            query = query.Where(o => o.CreatedAt < criteria.ToUtcExclusive.Value);
        }

        int totalCount = await query.CountAsync(cancellationToken);
        if (totalCount == 0 || criteria.Skip >= totalCount)
        {
            return ([], totalCount);
        }

        IOrderedQueryable<Order> sortedQuery = ApplySorting(query, criteria.SortBy, criteria.SortDescending);

        // Project directly into a lightweight summary DTO in SQL (inline SUM of quantities, never selecting PasswordHash).
        List<OrderSummaryProjection> items = await sortedQuery
            .Skip(criteria.Skip)
            .Take(criteria.Take)
            .Select(o => new OrderSummaryProjection(
                o.Id,
                o.UserId,
                o.User.FullName,
                o.User.Email,
                o.OrderType,
                o.Status,
                o.Subtotal,
                o.DiscountPercentage,
                o.DiscountAmount,
                o.DeliveryFee,
                o.TotalAmount,
                o.OrderItems.Sum(i => i.Quantity),
                o.CreatedAt))
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    /// <inheritdoc />
    public async Task<Order?> GetByIdForUserWithDetailsAsync(
        Guid orderId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .AsNoTracking()
            .AsSplitQuery()
            .Include(o => o.User)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.OrderItemIngredients)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Order?> GetByIdWithDetailsAsync(
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .AsNoTracking()
            .AsSplitQuery()
            .Include(o => o.User)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.OrderItemIngredients)
            .FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Order?> GetByIdForUserAsync(
        Guid orderId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> TryUpdateStatusAsync(
        Guid orderId,
        OrderStatus expectedCurrentStatus,
        OrderStatus newStatus,
        DateTime updatedAtUtc,
        Guid? requiredUserId = null,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Order> query = DbSet
            .Where(o => o.Id == orderId && o.Status == expectedCurrentStatus);

        if (requiredUserId.HasValue)
        {
            query = query.Where(o => o.UserId == requiredUserId.Value);
        }

        int affectedRows = await query.ExecuteUpdateAsync(
            setters => setters
                .SetProperty(o => o.Status, newStatus)
                .SetProperty(o => o.UpdatedAt, updatedAtUtc),
            cancellationToken);

        return affectedRows == 1;
    }

    /// <summary>
    /// Applies strongly typed allowlisted sorting with a deterministic secondary sort on <see cref="BaseEntity.Id"/>.
    /// Status and OrderType sort according to their defined enum declaration order via SQL-translatable CASE expressions.
    /// </summary>
    private static IOrderedQueryable<Order> ApplySorting(
        IQueryable<Order> query,
        OrderSortField sortBy,
        bool sortDescending)
    {
        return (sortBy, sortDescending) switch
        {
            (OrderSortField.CreatedAt, true) => query
                .OrderByDescending(o => o.CreatedAt)
                .ThenByDescending(o => o.Id),
            (OrderSortField.CreatedAt, false) => query
                .OrderBy(o => o.CreatedAt)
                .ThenBy(o => o.Id),

            (OrderSortField.TotalAmount, true) => query
                .OrderByDescending(o => o.TotalAmount)
                .ThenByDescending(o => o.Id),
            (OrderSortField.TotalAmount, false) => query
                .OrderBy(o => o.TotalAmount)
                .ThenBy(o => o.Id),

            (OrderSortField.Status, true) => query
                .OrderByDescending(o =>
                    o.Status == OrderStatus.Pending ? 1 :
                    o.Status == OrderStatus.Confirmed ? 2 :
                    o.Status == OrderStatus.Preparing ? 3 :
                    o.Status == OrderStatus.Ready ? 4 :
                    o.Status == OrderStatus.Completed ? 5 : 6)
                .ThenByDescending(o => o.Id),
            (OrderSortField.Status, false) => query
                .OrderBy(o =>
                    o.Status == OrderStatus.Pending ? 1 :
                    o.Status == OrderStatus.Confirmed ? 2 :
                    o.Status == OrderStatus.Preparing ? 3 :
                    o.Status == OrderStatus.Ready ? 4 :
                    o.Status == OrderStatus.Completed ? 5 : 6)
                .ThenBy(o => o.Id),

            (OrderSortField.OrderType, true) => query
                .OrderByDescending(o =>
                    o.OrderType == OrderType.DineIn ? 1 :
                    o.OrderType == OrderType.Takeaway ? 2 : 3)
                .ThenByDescending(o => o.Id),
            (OrderSortField.OrderType, false) => query
                .OrderBy(o =>
                    o.OrderType == OrderType.DineIn ? 1 :
                    o.OrderType == OrderType.Takeaway ? 2 : 3)
                .ThenBy(o => o.Id),

            _ => query
                .OrderByDescending(o => o.CreatedAt)
                .ThenByDescending(o => o.Id)
        };
    }
}
