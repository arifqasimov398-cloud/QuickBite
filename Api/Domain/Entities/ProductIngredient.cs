namespace QuickBite.Api.Domain.Entities;

/// <summary>
/// Configures the many-to-many relationship between a <see cref="Product"/> and an <see cref="Ingredient"/>,
/// including product-specific default/required flags, customization permissions, and addition/removal prices.
/// </summary>
public sealed class ProductIngredient : BaseEntity
{
    /// <summary>
    /// Gets or sets the foreign key to the owning <see cref="Product"/>.
    /// </summary>
    public Guid ProductId { get; set; }

    /// <summary>
    /// Gets or sets the foreign key to the referenced <see cref="Ingredient"/>.
    /// </summary>
    public Guid IngredientId { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the ingredient is included in the product by default.
    /// </summary>
    public bool IsDefault { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the ingredient is mandatory for the product.
    /// </summary>
    public bool IsRequired { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether customers are allowed to remove this default ingredient.
    /// </summary>
    public bool CanRemove { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether customers are allowed to add an extra portion of this ingredient.
    /// </summary>
    public bool CanAdd { get; set; }

    /// <summary>
    /// Gets or sets the non-negative monetary discount applied when a customer removes this ingredient.
    /// </summary>
    public decimal RemovalPrice { get; set; }

    /// <summary>
    /// Gets or sets the non-negative monetary surcharge applied when a customer adds this ingredient.
    /// </summary>
    public decimal AdditionPrice { get; set; }

    /// <summary>
    /// Gets or sets the navigation reference to the product.
    /// </summary>
    public Product Product { get; set; } = null!;

    /// <summary>
    /// Gets or sets the navigation reference to the ingredient.
    /// </summary>
    public Ingredient Ingredient { get; set; } = null!;
}

/// <summary>
/// Configures Entity Framework Core schema, composite uniqueness, non-negative price constraints,
/// and foreign key relationships for <see cref="ProductIngredient"/>.
/// </summary>
public sealed class ProductIngredientConfiguration : IEntityTypeConfiguration<ProductIngredient>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<ProductIngredient> builder)
    {
        builder.ToTable("ProductIngredients", tableBuilder =>
        {
            tableBuilder.HasCheckConstraint("CK_ProductIngredients_RemovalPrice_NonNegative", "[RemovalPrice] >= 0");
            tableBuilder.HasCheckConstraint("CK_ProductIngredients_AdditionPrice_NonNegative", "[AdditionPrice] >= 0");
        });

        builder.HasKey(pi => pi.Id);

        builder.Property(pi => pi.Id)
            .ValueGeneratedNever();

        builder.Property(pi => pi.ProductId)
            .IsRequired();

        builder.Property(pi => pi.IngredientId)
            .IsRequired();

        builder.Property(pi => pi.IsDefault)
            .IsRequired();

        builder.Property(pi => pi.IsRequired)
            .IsRequired();

        builder.Property(pi => pi.CanRemove)
            .IsRequired();

        builder.Property(pi => pi.CanAdd)
            .IsRequired();

        builder.Property(pi => pi.RemovalPrice)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(pi => pi.AdditionPrice)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(pi => pi.CreatedAt)
            .IsRequired();

        builder.Property(pi => pi.UpdatedAt)
            .IsRequired(false);

        builder.HasOne(pi => pi.Product)
            .WithMany(p => p.ProductIngredients)
            .HasForeignKey(pi => pi.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        // Restrict physical deletion of ingredients that are referenced by any product configuration.
        builder.HasOne(pi => pi.Ingredient)
            .WithMany(i => i.ProductIngredients)
            .HasForeignKey(pi => pi.IngredientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(pi => new { pi.ProductId, pi.IngredientId })
            .IsUnique()
            .HasDatabaseName("IX_ProductIngredients_ProductId_IngredientId");
    }
}
