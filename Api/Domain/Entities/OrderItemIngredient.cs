namespace QuickBite.Api.Domain.Entities;

/// <summary>
/// Stores a historical snapshot of an added or removed ingredient on an <see cref="OrderItem"/>.
/// Deliberately references <see cref="Ingredient"/> (not <see cref="ProductIngredient"/>) and stores
/// a non-negative per-unit price difference alongside <see cref="IngredientAction"/> so future menu edits
/// never invalidate historical orders.
/// </summary>
public sealed class OrderItemIngredient : BaseEntity
{
    /// <summary>
    /// Gets or sets the parent order item identifier.
    /// </summary>
    public Guid OrderItemId { get; set; }

    /// <summary>
    /// Gets or sets the referenced ingredient identifier.
    /// </summary>
    public Guid IngredientId { get; set; }

    /// <summary>
    /// Gets or sets the ingredient name captured at the time of ordering.
    /// </summary>
    public string IngredientNameSnapshot { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets whether the ingredient was added or removed.
    /// </summary>
    public IngredientAction Action { get; set; }

    /// <summary>
    /// Gets or sets the non-negative per-unit monetary difference captured at ordering time.
    /// Use <see cref="Action"/> to determine whether this value was added to or subtracted from the base price.
    /// </summary>
    public decimal PriceDifferenceSnapshot { get; set; }

    /// <summary>
    /// Gets or sets the navigation reference to the parent order item.
    /// </summary>
    public OrderItem OrderItem { get; set; } = null!;

    /// <summary>
    /// Gets or sets the navigation reference to the ingredient.
    /// </summary>
    public Ingredient Ingredient { get; set; } = null!;
}

/// <summary>
/// Configures Entity Framework Core schema, composite uniqueness, non-negative price constraint,
/// and relationships for <see cref="OrderItemIngredient"/>.
/// </summary>
public sealed class OrderItemIngredientConfiguration : IEntityTypeConfiguration<OrderItemIngredient>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<OrderItemIngredient> builder)
    {
        builder.ToTable("OrderItemIngredients", tableBuilder =>
        {
            tableBuilder.HasCheckConstraint(
                "CK_OrderItemIngredients_PriceDifferenceSnapshot_NonNegative",
                "[PriceDifferenceSnapshot] >= 0");
        });

        builder.HasKey(oii => oii.Id);

        builder.Property(oii => oii.Id)
            .ValueGeneratedNever();

        builder.Property(oii => oii.OrderItemId)
            .IsRequired();

        builder.Property(oii => oii.IngredientId)
            .IsRequired();

        builder.Property(oii => oii.IngredientNameSnapshot)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(oii => oii.Action)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(oii => oii.PriceDifferenceSnapshot)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(oii => oii.CreatedAt)
            .IsRequired();

        builder.Property(oii => oii.UpdatedAt)
            .IsRequired(false);

        builder.HasOne(oii => oii.OrderItem)
            .WithMany(oi => oi.OrderItemIngredients)
            .HasForeignKey(oii => oii.OrderItemId)
            .OnDelete(DeleteBehavior.Cascade);

        // Prevent physical deletion of ingredients referenced by historical order items.
        builder.HasOne(oii => oii.Ingredient)
            .WithMany(i => i.OrderItemIngredients)
            .HasForeignKey(oii => oii.IngredientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(oii => new { oii.OrderItemId, oii.IngredientId })
            .IsUnique()
            .HasDatabaseName("IX_OrderItemIngredients_OrderItemId_IngredientId");
    }
}
