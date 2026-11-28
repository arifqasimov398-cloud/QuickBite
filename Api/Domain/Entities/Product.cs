namespace QuickBite.Api.Domain.Entities;

/// <summary>
/// Represents a menu product belonging to a category with a base price and configurable ingredient composition.
/// New products start inactive until an administrator completes ingredient setup and activates them.
/// </summary>
public sealed class Product : BaseEntity
{
    /// <summary>
    /// Gets or sets the product display name (unique per category, case-insensitive).
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets an optional detailed description of the product.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the base monetary price of the product before customizations.
    /// </summary>
    public decimal BasePrice { get; set; }

    /// <summary>
    /// Gets or sets the foreign key to the owning <see cref="Category"/>.
    /// </summary>
    public Guid CategoryId { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the product is active.
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Gets or sets the navigation reference to the owning category.
    /// </summary>
    public Category Category { get; set; } = null!;

    /// <summary>
    /// Gets or sets the configured ingredient rules associated with this product.
    /// </summary>
    public ICollection<ProductIngredient> ProductIngredients { get; set; } = [];

    /// <summary>
    /// Gets or sets the historical order items referencing this product.
    /// </summary>
    public ICollection<OrderItem> OrderItems { get; set; } = [];
}

/// <summary>
/// Configures Entity Framework Core schema, constraints, relationships, and indexes for <see cref="Product"/>.
/// </summary>
public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products", tableBuilder =>
        {
            tableBuilder.HasCheckConstraint("CK_Products_BasePrice_NonNegative", "[BasePrice] >= 0");
        });

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .ValueGeneratedNever();

        // SQL Server case-insensitive collation ensures duplicate product names within the same category
        // (e.g., "Cheeseburger" vs "cheeseburger") are blocked directly at the database index level.
        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(150)
            .UseCollation("SQL_Latin1_General_CP1_CI_AS");

        builder.Property(p => p.Description)
            .IsRequired(false)
            .HasMaxLength(1000);

        builder.Property(p => p.BasePrice)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(p => p.CategoryId)
            .IsRequired();

        // ValueGeneratedNever ensures EF Core always sends the explicit IsActive value on INSERT
        // so newly created inactive products are never overridden by a SQL default.
        builder.Property(p => p.IsActive)
            .IsRequired()
            .HasDefaultValue(false)
            .ValueGeneratedNever();

        builder.Property(p => p.CreatedAt)
            .IsRequired();

        builder.Property(p => p.UpdatedAt)
            .IsRequired(false);

        // Prevent physical deletion of categories referenced by products.
        builder.HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(p => p.CategoryId)
            .HasDatabaseName("IX_Products_CategoryId");

        builder.HasIndex(p => p.IsActive)
            .HasDatabaseName("IX_Products_IsActive");

        builder.HasIndex(p => new { p.CategoryId, p.Name })
            .IsUnique()
            .HasDatabaseName("IX_Products_CategoryId_Name");
    }
}
