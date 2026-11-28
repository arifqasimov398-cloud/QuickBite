namespace QuickBite.Api.Infrastructure.Configuration;

/// <summary>
/// Idempotently seeds the initial Admin user configured through <see cref="AdminSeedSettings"/>.
/// </summary>
public sealed class AdminSeeder(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IOptions<AdminSeedSettings> adminSeedOptions,
    ILogger<AdminSeeder> logger)
{
    private readonly AdminSeedSettings _settings = adminSeedOptions.Value;

    /// <summary>
    /// Ensures the configured initial administrator account exists without creating duplicates on restart.
    /// Never logs passwords or secrets.
    /// </summary>
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        string normalizedEmail = _settings.Email.Trim().ToLowerInvariant();

        bool adminExists = await userRepository.ExistsByEmailAsync(normalizedEmail, cancellationToken);
        if (adminExists)
        {
            logger.LogInformation("Initial administrator account already exists. Skipping admin seed.");
            return;
        }

        User adminUser = new()
        {
            FullName = _settings.FullName.Trim(),
            Email = normalizedEmail,
            PasswordHash = passwordHasher.HashPassword(_settings.Password),
            Role = UserRole.Admin,
            IsActive = true
        };

        try
        {
            await userRepository.AddAsync(adminUser, cancellationToken);
            await userRepository.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Initial administrator account seeded successfully.");
        }
        catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
        {
            // Safeguard against concurrent startup instances attempting to seed the same admin simultaneously.
            logger.LogInformation("Initial administrator account was created concurrently. Skipping admin seed.");
        }
    }

    private static bool IsUniqueConstraintViolation(DbUpdateException exception)
    {
        return exception.InnerException is SqlException sqlException
            && (sqlException.Number == 2601 || sqlException.Number == 2627);
    }
}
