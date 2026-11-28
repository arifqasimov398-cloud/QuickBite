namespace QuickBite.Api.Persistence;

/// <summary>
/// Entity Framework Core database context for QuickBite.
/// Automatically maintains UTC creation and modification timestamps for all <see cref="BaseEntity"/> records.
/// </summary>
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    /// <summary>
    /// Gets the Users table set.
    /// </summary>
    public DbSet<User> Users => Set<User>();

    /// <summary>
    /// Gets the Categories table set.
    /// </summary>
    public DbSet<Category> Categories => Set<Category>();

    /// <summary>
    /// Gets the Ingredients table set.
    /// </summary>
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();

    /// <summary>
    /// Gets the Products table set.
    /// </summary>
    public DbSet<Product> Products => Set<Product>();

    /// <summary>
    /// Gets the ProductIngredients table set.
    /// </summary>
    public DbSet<ProductIngredient> ProductIngredients => Set<ProductIngredient>();

    /// <summary>
    /// Gets the Orders table set.
    /// </summary>
    public DbSet<Order> Orders => Set<Order>();

    /// <summary>
    /// Gets the OrderItems table set.
    /// </summary>
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    /// <summary>
    /// Gets the OrderItemIngredients table set.
    /// </summary>
    public DbSet<OrderItemIngredient> OrderItemIngredients => Set<OrderItemIngredient>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Ensure all BaseEntity UTC timestamps retain DateTimeKind.Utc when materialized from SQL Server datetime2
        // so JSON serialization consistently emits ISO-8601 UTC timestamps with trailing 'Z'.
        ValueConverter<DateTime, DateTime> utcDateTimeConverter = new(
            v => DateTime.SpecifyKind(v, DateTimeKind.Utc),
            v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

        ValueConverter<DateTime?, DateTime?> nullableUtcDateTimeConverter = new(
            v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v,
            v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (!typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                continue;
            }

            entityType.FindProperty(nameof(BaseEntity.CreatedAt))?.SetValueConverter(utcDateTimeConverter);
            entityType.FindProperty(nameof(BaseEntity.UpdatedAt))?.SetValueConverter(nullableUtcDateTimeConverter);
        }
    }

    /// <inheritdoc />
    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ApplyAuditTimestamps();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    /// <inheritdoc />
    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        ApplyAuditTimestamps();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    /// <summary>
    /// Automatically populates UTC <see cref="BaseEntity.CreatedAt"/> and <see cref="BaseEntity.UpdatedAt"/>
    /// timestamps so business services do not need to duplicate audit tracking logic.
    /// </summary>
    private void ApplyAuditTimestamps()
    {
        DateTime utcNow = DateTime.UtcNow;

        foreach (EntityEntry<BaseEntity> entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = utcNow;
                entry.Entity.UpdatedAt = null;
            }
            else if (entry.State == EntityState.Modified)
            {
                // Preserve original creation timestamp even if a caller detaches and re-attaches the entity.
                entry.Property(e => e.CreatedAt).IsModified = false;
                entry.Entity.UpdatedAt = utcNow;
            }
        }
    }
}
