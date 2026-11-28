namespace QuickBite.Api.Persistence.Repositories.Interfaces;

/// <summary>
/// Defines user-specific database query operations.
/// </summary>
public interface IUserRepository : IGenericRepository<User>
{
    /// <summary>
    /// Finds a user by their normalized (trimmed, lowercase) email address.
    /// </summary>
    Task<User?> GetByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks whether a user account with the specified normalized email address already exists.
    /// </summary>
    Task<bool> ExistsByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default);
}
