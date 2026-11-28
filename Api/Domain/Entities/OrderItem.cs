namespace QuickBite.Api.Domain.Entities;

/// <summary>
/// Represents an individual product line within an <see cref="Order"/>, storing historical name and price snapshots
/// so later menu changes never mutate completed orders.
/// The same product may appear in multiple order lines with distinct ingredient customizations.
/// </summary>
public sealed class OrderItem : BaseEntity
{
    /// <summary>
    /// Gets or sets the parent order identifier.
    /// </summary>
    public Guid OrderId { get; set; }

    /// <summary>
    /// Gets or sets the referenced product identifier.
    /// </summary>
    public Guid ProductId { get; set; }

    /// <summary>
    /// Gets or sets the product display name captured at the time of ordering.
    /// </summary>
    public string ProductNameSnapshot { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the product base price captured at the time of ordering.
    /// </summary>
    public decimal BasePriceSnapshot { get; set; }

    /// <summary>
    /// Gets or sets the ordered unit quantity (must be greater than zero).
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// Gets or sets the total ingredient removal discount per unit captured at ordering time.
    /// </summary>
    public decimal RemovalAmountPerUnit { get; set; }

    /// <summary>
    /// Gets or sets the total ingredient addition surcharge per unit captured at ordering time.
    /// </summary>
    public decimal AdditionAmountPerUnit { get; set; }

    /// <summary>
    /// Gets or sets the customized unit price (<c>BasePriceSnapshot - RemovalAmountPerUnit + AdditionAmountPerUnit</c>).
    /// </summary>
    public decimal UnitPrice { get; set; }

    /// <summary>
    /// Gets or sets the total monetary amount for this line (<c>UnitPrice * Quantity</c>).
    /// </summary>
    public decimal LineTotal { get; set; }

    /// <summary>
    /// Gets or sets the navigation reference to the parent order.
    /// </summary>
    public Order Order { get; set; } = null!;

    /// <summary>
    /// Gets or sets the navigation reference to the product.
    /// </summary>
    public Product Product { get; set; } = null!;

    /// <summary>
    /// Gets or sets the historical ingredient addition/removal snapshots for this line item.
    /// </summary>
    public ICollection<OrderItemIngredient> OrderItemIngredients { get; set; } = [];
}

/// <summary>
/// Configures Entity Framework Core schema, check constraints, relationships, and indexes for <see cref="OrderItem"/>.
/// Intentionally does not enforce uniqueness on (OrderId, ProductId) so the same product can appear
/// in multiple lines with different customizations.
/// </summary>
public sealed class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("OrderItems", tableBuilder =>
        {
            tableBuilder.HasCheckConstraint("CK_OrderItems_Quantity_Positive", "[Quantity] > 0");
            tableBuilder.HasCheckConstraint("CK_OrderItems_BasePriceSnapshot_NonNegative", "[BasePriceSnapshot] >= 0");
            tableBuilder.HasCheckConstraint("CK_OrderItems_RemovalAmountPerUnit_NonNegative", "[RemovalAmountPerUnit] >= 0");
            tableBuilder.HasCheckConstraint("CK_OrderItems_AdditionAmountPerUnit_NonNegative", "[AdditionAmountPerUnit] >= 0");
            tableBuilder.HasCheckConstraint("CK_OrderItems_UnitPrice_NonNegative", "[UnitPrice] >= 0");
            tableBuilder.HasCheckConstraint("CK_OrderItems_LineTotal_NonNegative", "[LineTotal] >= 0");
        });

        builder.HasKey(oi => oi.Id);

        builder.Property(oi => oi.Id)
            .ValueGeneratedNever();

        builder.Property(oi => oi.OrderId)
            .IsRequired();

        builder.Property(oi => oi.ProductId)
            .IsRequired();

        builder.Property(oi => oi.ProductNameSnapshot)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(oi => oi.BasePriceSnapshot)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(oi => oi.Quantity)
            .IsRequired();

        builder.Property(oi => oi.RemovalAmountPerUnit)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(oi => oi.AdditionAmountPerUnit)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(oi => oi.UnitPrice)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(oi => oi.LineTotal)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(oi => oi.CreatedAt)
            .IsRequired();

        builder.Property(oi => oi.UpdatedAt)
            .IsRequired(false);

        builder.HasOne(oi => oi.Order)
            .WithMany(o => o.OrderItems)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        // Restrict physical deletion of products referenced by historical order items.
        builder.HasOne(oi => oi.Product)
            .WithMany(p => p.OrderItems)
            .HasForeignKey(oi => oi.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(oi => oi.OrderId)
            .HasDatabaseName("IX_OrderItems_OrderId");

        builder.HasIndex(oi => oi.ProductId)
            .HasDatabaseName("IX_OrderItems_ProductId");
    }
}
