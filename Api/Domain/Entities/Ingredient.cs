namespace QuickBite.Api.Domain.Entities;

/// <summary>
/// Represents a reusable menu ingredient (e.g., Cheese, Beef Patty, Pickles) managed by restaurant administrators.
/// Product-specific pricing and customization rules (addition/removal prices, required/default flags)
/// are intentionally excluded here and will be modeled in the future ProductIngredient relationship.
/// </summary>
public sealed class Ingredient : BaseEntity
{
    /// <summary>
    /// Gets or sets the unique display name of the ingredient.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets an optional short description of the ingredient.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the ingredient is currently active and available for menu configuration.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Gets or sets the collection of product-specific ingredient configurations referencing this ingredient.
    /// </summary>
    public ICollection<ProductIngredient> ProductIngredients { get; set; } = [];

    /// <summary>
    /// Gets or sets the historical order item ingredient snapshots referencing this ingredient.
    /// </summary>
    public ICollection<OrderItemIngredient> OrderItemIngredients { get; set; } = [];
}

/// <summary>
/// Configures Entity Framework Core schema, SQL Server case-insensitive uniqueness, and indexes
/// for the <see cref="Ingredient"/> entity.
/// </summary>
public sealed class IngredientConfiguration : IEntityTypeConfiguration<Ingredient>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Ingredient> builder)
    {
        builder.ToTable("Ingredients");

        builder.HasKey(i => i.Id);

        // IDs are generated deterministically on the server via BaseEntity (Guid.CreateVersion7()).
        builder.Property(i => i.Id)
            .ValueGeneratedNever();

        // Enforce case-insensitive uniqueness directly in SQL Server so concurrent requests
        // for "Cheese" and "cheese" cannot bypass uniqueness checks.
        builder.Property(i => i.Name)
            .IsRequired()
            .HasMaxLength(100)
            .UseCollation("SQL_Latin1_General_CP1_CI_AS");

        builder.HasIndex(i => i.Name)
            .IsUnique()
            .HasDatabaseName("IX_Ingredients_Name");

        builder.Property(i => i.Description)
            .IsRequired(false)
            .HasMaxLength(500);

        builder.Property(i => i.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        // Index IsActive to accelerate active/inactive filtering queries.
        builder.HasIndex(i => i.IsActive)
            .HasDatabaseName("IX_Ingredients_IsActive");

        builder.Property(i => i.CreatedAt)
            .IsRequired();

        builder.Property(i => i.UpdatedAt)
            .IsRequired(false);
    }
}
