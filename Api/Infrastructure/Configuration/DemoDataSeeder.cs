namespace QuickBite.Api.Infrastructure.Configuration;

/// <summary>
/// Controls optional, idempotent development-only demo menu seeding.
/// Disabled by default so existing databases are never populated unless explicitly opted in.
/// </summary>
public sealed class DemoDataSeedSettings
{
    /// <summary>
    /// Configuration section name inside appsettings.
    /// </summary>
    public const string SectionName = "DemoDataSeedSettings";

    /// <summary>
    /// Gets or sets a value indicating whether development demo menu seeding should run at startup.
    /// Always defaults to <c>false</c> and is ignored outside the Development environment.
    /// </summary>
    public bool Enabled { get; set; }
}

/// <summary>
/// Idempotently seeds sample QuickBite menu categories, ingredients, products, and Cheeseburger customization rules
/// strictly in the Development environment when <see cref="DemoDataSeedSettings.Enabled"/> is <c>true</c>.
/// Never duplicates or overwrites existing records, never creates demo orders, and never hardcodes account passwords.
/// </summary>
public sealed class DemoDataSeeder(
    AppDbContext dbContext,
    IOptions<DemoDataSeedSettings> options,
    IHostEnvironment environment,
    ILogger<DemoDataSeeder> logger)
{
    private readonly DemoDataSeedSettings _settings = options.Value;

    /// <summary>
    /// Seeds sample menu records if and only if running in Development with <c>DemoDataSeedSettings:Enabled = true</c>.
    /// </summary>
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (!environment.IsDevelopment() || !_settings.Enabled)
        {
            return;
        }

        logger.LogInformation("Development demo menu seeding is enabled. Verifying sample catalog records.");

        Dictionary<string, Category> categories = await EnsureCategoriesAsync(cancellationToken);
        Dictionary<string, Ingredient> ingredients = await EnsureIngredientsAsync(cancellationToken);
        Dictionary<string, Product> products = await EnsureProductsAsync(categories, cancellationToken);

        await EnsureCheeseburgerIngredientsAsync(products["Cheeseburger"], ingredients, cancellationToken);

        logger.LogInformation("Development demo menu seeding check completed without overwriting existing data.");
    }

    private async Task<Dictionary<string, Category>> EnsureCategoriesAsync(CancellationToken cancellationToken)
    {
        (string Name, string Description)[] desiredCategories =
        [
            ("Burgers", "Freshly grilled signature fast food burgers."),
            ("Fries and Snacks", "Crispy fries and bite-sized snacks."),
            ("Drinks", "Chilled soft drinks and beverages."),
            ("Desserts", "Sweet treats to finish your meal.")
        ];

        List<Category> existing = await dbContext.Categories.ToListAsync(cancellationToken);
        Dictionary<string, Category> lookup = existing.ToDictionary(c => c.Name, StringComparer.OrdinalIgnoreCase);

        bool addedAny = false;
        foreach ((string name, string description) in desiredCategories)
        {
            if (lookup.ContainsKey(name))
            {
                continue;
            }

            Category category = new()
            {
                Name = name,
                Description = description,
                IsActive = true
            };

            dbContext.Categories.Add(category);
            lookup[name] = category;
            addedAny = true;
        }

        if (addedAny)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        return lookup;
    }

    private async Task<Dictionary<string, Ingredient>> EnsureIngredientsAsync(CancellationToken cancellationToken)
    {
        (string Name, string Description)[] desiredIngredients =
        [
            ("Burger Bun", "Toasted sesame burger bun."),
            ("Beef Patty", "Seasoned grilled beef patty."),
            ("Cheese", "Melted cheddar cheese slice."),
            ("Onion", "Fresh sliced red onion."),
            ("Lettuce", "Crisp iceberg lettuce."),
            ("Tomato", "Fresh ripe tomato slices."),
            ("Ketchup", "Classic tomato ketchup."),
            ("Mayonnaise", "Creamy mayonnaise sauce.")
        ];

        List<Ingredient> existing = await dbContext.Ingredients.ToListAsync(cancellationToken);
        Dictionary<string, Ingredient> lookup = existing.ToDictionary(i => i.Name, StringComparer.OrdinalIgnoreCase);

        bool addedAny = false;
        foreach ((string name, string description) in desiredIngredients)
        {
            if (lookup.ContainsKey(name))
            {
                continue;
            }

            Ingredient ingredient = new()
            {
                Name = name,
                Description = description,
                IsActive = true
            };

            dbContext.Ingredients.Add(ingredient);
            lookup[name] = ingredient;
            addedAny = true;
        }

        if (addedAny)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        return lookup;
    }

    private async Task<Dictionary<string, Product>> EnsureProductsAsync(
        Dictionary<string, Category> categories,
        CancellationToken cancellationToken)
    {
        (string Name, string CategoryName, decimal BasePrice, string Description)[] desiredProducts =
        [
            ("Cheeseburger", "Burgers", 7.50m, "Classic grilled beef cheeseburger with customizable toppings."),
            ("Classic Burger", "Burgers", 6.50m, "Traditional grilled beef burger with fresh vegetables."),
            ("Double Burger", "Burgers", 10.50m, "Double beef patty burger with melted cheese."),
            ("Chicken Burger", "Burgers", 6.90m, "Crispy breaded chicken fillet burger."),
            ("French Fries", "Fries and Snacks", 3.00m, "Golden salted crispy french fries."),
            ("Chicken Nuggets", "Fries and Snacks", 4.50m, "Six crispy golden chicken nuggets."),
            ("Coca-Cola", "Drinks", 2.00m, "Chilled Coca-Cola 330ml."),
            ("Fanta", "Drinks", 2.00m, "Chilled Fanta Orange 330ml."),
            ("Ice Cream", "Desserts", 3.50m, "Creamy vanilla soft-serve ice cream."),
            ("Chocolate Cake", "Desserts", 4.00m, "Rich layered chocolate fudge cake.")
        ];

        List<Product> existing = await dbContext.Products.ToListAsync(cancellationToken);
        Dictionary<string, Product> lookup = existing.ToDictionary(p => p.Name, StringComparer.OrdinalIgnoreCase);

        bool addedAny = false;
        foreach ((string name, string categoryName, decimal basePrice, string description) in desiredProducts)
        {
            if (lookup.ContainsKey(name))
            {
                continue;
            }

            Product product = new()
            {
                Name = name,
                CategoryId = categories[categoryName].Id,
                BasePrice = basePrice,
                Description = description,
                IsActive = true
            };

            dbContext.Products.Add(product);
            lookup[name] = product;
            addedAny = true;
        }

        if (addedAny)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        return lookup;
    }

    /// <summary>
    /// Configures Cheeseburger customization rules supporting the original 8.30 AZN example
    /// (7.50 - 0.20 Onion + 1.00 extra Cheese = 8.30 AZN) only when no rules exist yet.
    /// </summary>
    private async Task EnsureCheeseburgerIngredientsAsync(
        Product cheeseburger,
        Dictionary<string, Ingredient> ingredients,
        CancellationToken cancellationToken)
    {
        bool alreadyConfigured = await dbContext.ProductIngredients
            .AnyAsync(pi => pi.ProductId == cheeseburger.Id, cancellationToken);

        if (alreadyConfigured)
        {
            return;
        }

        ProductIngredient[] rules =
        [
            new() { ProductId = cheeseburger.Id, IngredientId = ingredients["Burger Bun"].Id, IsDefault = true, IsRequired = true, CanRemove = false, CanAdd = false, RemovalPrice = 0.00m, AdditionPrice = 0.00m },
            new() { ProductId = cheeseburger.Id, IngredientId = ingredients["Beef Patty"].Id, IsDefault = true, IsRequired = true, CanRemove = false, CanAdd = true, RemovalPrice = 0.00m, AdditionPrice = 2.50m },
            new() { ProductId = cheeseburger.Id, IngredientId = ingredients["Cheese"].Id, IsDefault = true, IsRequired = false, CanRemove = true, CanAdd = true, RemovalPrice = 0.50m, AdditionPrice = 1.00m },
            new() { ProductId = cheeseburger.Id, IngredientId = ingredients["Onion"].Id, IsDefault = true, IsRequired = false, CanRemove = true, CanAdd = false, RemovalPrice = 0.20m, AdditionPrice = 0.00m },
            new() { ProductId = cheeseburger.Id, IngredientId = ingredients["Lettuce"].Id, IsDefault = true, IsRequired = false, CanRemove = true, CanAdd = false, RemovalPrice = 0.00m, AdditionPrice = 0.00m },
            new() { ProductId = cheeseburger.Id, IngredientId = ingredients["Tomato"].Id, IsDefault = true, IsRequired = false, CanRemove = true, CanAdd = false, RemovalPrice = 0.00m, AdditionPrice = 0.00m },
            new() { ProductId = cheeseburger.Id, IngredientId = ingredients["Ketchup"].Id, IsDefault = true, IsRequired = false, CanRemove = true, CanAdd = true, RemovalPrice = 0.00m, AdditionPrice = 0.50m },
            new() { ProductId = cheeseburger.Id, IngredientId = ingredients["Mayonnaise"].Id, IsDefault = false, IsRequired = false, CanRemove = false, CanAdd = true, RemovalPrice = 0.00m, AdditionPrice = 0.50m }
        ];

        dbContext.ProductIngredients.AddRange(rules);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
