namespace QuickBite.Api.Persistence.Repositories.Interfaces;

/// <summary>
/// Defines common asynchronous data access operations for entities inheriting from <see cref="BaseEntity"/>.
/// </summary>
/// <typeparam name="T">The domain entity type.</typeparam>
public interface IGenericRepository<T> where T : BaseEntity
{
    /// <summary>
    /// Retrieves an entity by its unique identifier.
    /// </summary>
    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves all entities of type <typeparamref name="T"/> without change tracking.
    /// </summary>
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves entities matching the specified predicate without change tracking.
    /// </summary>
    Task<IReadOnlyList<T>> FindAsync(
        Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Determines whether any entity matches the specified predicate.
    /// </summary>
    Task<bool> AnyAsync(
        Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Stages a new entity for insertion into the database.
    /// </summary>
    Task AddAsync(T entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Marks an existing entity as modified.
    /// </summary>
    void Update(T entity);

    /// <summary>
    /// Marks an entity for deletion from the database.
    /// </summary>
    void Remove(T entity);

    /// <summary>
    /// Persists all pending changes in the underlying context to the database.
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
