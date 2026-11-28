namespace QuickBite.Api.Domain.Entities;

/// <summary>
/// Represents a menu category used to organize fast food products (e.g., Burgers, Drinks, Desserts).
/// </summary>
public sealed class Category : BaseEntity
{
    /// <summary>
    /// Gets or sets the unique display name of the category.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets an optional short description of the category.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the category is active and visible on public menu endpoints.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Gets or sets the collection of products belonging to this category.
    /// </summary>
    public ICollection<Product> Products { get; set; } = [];
}

/// <summary>
/// Configures Entity Framework Core schema, SQL Server case-insensitive uniqueness, and indexes
/// for the <see cref="Category"/> entity.
/// </summary>
public sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories");

        builder.HasKey(c => c.Id);

        // IDs are generated deterministically on the server via BaseEntity (Guid.CreateVersion7()).
        builder.Property(c => c.Id)
            .ValueGeneratedNever();

        // Apply SQL Server case-insensitive collation so duplicate names differing only by case
        // (e.g., "Burgers" vs "burgers") are blocked directly at the database index level.
        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(100)
            .UseCollation("SQL_Latin1_General_CP1_CI_AS");

        builder.HasIndex(c => c.Name)
            .IsUnique()
            .HasDatabaseName("IX_Categories_Name");

        builder.Property(c => c.Description)
            .IsRequired(false)
            .HasMaxLength(500);

        builder.Property(c => c.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        // Index IsActive to accelerate public menu queries filtering active categories.
        builder.HasIndex(c => c.IsActive)
            .HasDatabaseName("IX_Categories_IsActive");

        builder.Property(c => c.CreatedAt)
            .IsRequired();

        builder.Property(c => c.UpdatedAt)
            .IsRequired(false);
    }
}
