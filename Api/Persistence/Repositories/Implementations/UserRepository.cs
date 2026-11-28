namespace QuickBite.Api.Persistence.Repositories.Implementations;

/// <summary>
/// Entity Framework Core repository for <see cref="User"/> persistence operations.
/// </summary>
public sealed class UserRepository(AppDbContext context)
    : GenericRepository<User>(context), IUserRepository
{
    /// <inheritdoc />
    public async Task<User?> GetByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == normalizedEmail, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> ExistsByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default)
    {
        return await DbSet.AnyAsync(u => u.Email == normalizedEmail, cancellationToken);
    }
}
