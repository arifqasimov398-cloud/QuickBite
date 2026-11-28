namespace QuickBite.Api.Domain.Entities;

/// <summary>
/// Represents a persisted customer order aggregate with immutable historical monetary snapshots.
/// </summary>
public sealed class Order : BaseEntity
{
    /// <summary>
    /// Gets or sets the identifier of the customer who placed the order.
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// Gets or sets the fulfillment type (<see cref="Enums.OrderType.DineIn"/>, <see cref="Enums.OrderType.Takeaway"/>, or <see cref="Enums.OrderType.Delivery"/>).
    /// </summary>
    public OrderType OrderType { get; set; }

    /// <summary>
    /// Gets or sets the current lifecycle status of the order. Always initialized to <see cref="OrderStatus.Pending"/>.
    /// </summary>
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    /// <summary>
    /// Gets or sets the delivery address for <see cref="Enums.OrderType.Delivery"/> orders; normalized to <c>null</c> for DineIn and Takeaway.
    /// </summary>
    public string? DeliveryAddress { get; set; }

    /// <summary>
    /// Gets or sets the pre-discount sum of all order item line totals.
    /// </summary>
    public decimal Subtotal { get; set; }

    /// <summary>
    /// Gets or sets the automatic discount percentage applied (0–100; finalized in Phase 07).
    /// </summary>
    public decimal DiscountPercentage { get; set; }

    /// <summary>
    /// Gets or sets the monetary discount amount subtracted from the subtotal (finalized in Phase 07).
    /// </summary>
    public decimal DiscountAmount { get; set; }

    /// <summary>
    /// Gets or sets the delivery fee applied to the order (finalized in Phase 07).
    /// </summary>
    public decimal DeliveryFee { get; set; }

    /// <summary>
    /// Gets or sets the final payable monetary total (<c>Subtotal - DiscountAmount + DeliveryFee</c>).
    /// </summary>
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// Gets or sets the navigation reference to the customer who owns this order.
    /// </summary>
    public User User { get; set; } = null!;

    /// <summary>
    /// Gets or sets the line items included in this order.
    /// </summary>
    public ICollection<OrderItem> OrderItems { get; set; } = [];
}

/// <summary>
/// Configures Entity Framework Core schema, check constraints, relationships, and indexes for <see cref="Order"/>.
/// </summary>
public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders", tableBuilder =>
        {
            tableBuilder.HasCheckConstraint("CK_Orders_Subtotal_NonNegative", "[Subtotal] >= 0");
            tableBuilder.HasCheckConstraint("CK_Orders_DiscountPercentage_Range", "[DiscountPercentage] >= 0 AND [DiscountPercentage] <= 100");
            tableBuilder.HasCheckConstraint("CK_Orders_DiscountAmount_NonNegative", "[DiscountAmount] >= 0");
            tableBuilder.HasCheckConstraint("CK_Orders_DeliveryFee_NonNegative", "[DeliveryFee] >= 0");
            tableBuilder.HasCheckConstraint("CK_Orders_TotalAmount_NonNegative", "[TotalAmount] >= 0");
        });

        builder.HasKey(o => o.Id);

        builder.Property(o => o.Id)
            .ValueGeneratedNever();

        builder.Property(o => o.UserId)
            .IsRequired();

        builder.Property(o => o.OrderType)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(o => o.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(OrderStatus.Pending)
            .ValueGeneratedNever();

        builder.Property(o => o.DeliveryAddress)
            .IsRequired(false)
            .HasMaxLength(500);

        builder.Property(o => o.Subtotal)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(o => o.DiscountPercentage)
            .IsRequired()
            .HasPrecision(5, 2);

        builder.Property(o => o.DiscountAmount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(o => o.DeliveryFee)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(o => o.TotalAmount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(o => o.CreatedAt)
            .IsRequired();

        builder.Property(o => o.UpdatedAt)
            .IsRequired(false);

        // Prevent physical deletion of users referenced by historical orders.
        builder.HasOne(o => o.User)
            .WithMany(u => u.Orders)
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Composite indexes optimize the most frequent filtering + UTC CreatedAt range/sort queries
        // while still serving single-column equality seeks via their left-most key column without duplicate indexes.
        builder.HasIndex(o => new { o.UserId, o.CreatedAt })
            .HasDatabaseName("IX_Orders_UserId_CreatedAt");

        builder.HasIndex(o => new { o.Status, o.CreatedAt })
            .HasDatabaseName("IX_Orders_Status_CreatedAt");

        builder.HasIndex(o => new { o.OrderType, o.CreatedAt })
            .HasDatabaseName("IX_Orders_OrderType_CreatedAt");

        builder.HasIndex(o => o.CreatedAt)
            .HasDatabaseName("IX_Orders_CreatedAt");
    }
}
