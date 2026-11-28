namespace QuickBite.Api.Application.Services;

/// <summary>
/// Implements product lifecycle management, validation rules, and public menu queries.
/// </summary>
public sealed class ProductService(
    IProductRepository productRepository,
    ICategoryRepository categoryRepository) : IProductService
{
    private const int MaxNameLength = 150;
    private const int MaxDescriptionLength = 1000;

    /// <summary>
    /// Retrieves all products with computed availability for administrative views.
    /// </summary>
    public async Task<IReadOnlyList<ProductSummaryResponse>> GetAllProductsAsync(
        Guid? categoryId = null,
        bool? isActive = null,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Product> products = await productRepository.GetAllWithDetailsAsync(
            categoryId,
            isActive,
            search,
            cancellationToken);

        return products.Select(MapToSummaryResponse).ToList();
    }

    /// <summary>
    /// Retrieves complete product details (including inactive ingredients) for administrative management.
    /// </summary>
    public async Task<ProductDetailResponse> GetProductByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        Product? product = await productRepository.GetByIdWithDetailsAsync(
            id,
            trackChanges: false,
            cancellationToken);

        if (product is null)
        {
            throw new NotFoundException($"Product with ID '{id}' was not found.");
        }

        return MapToDetailResponse(product);
    }

    /// <summary>
    /// Creates a new product after validating name, description, monetary precision, active category existence,
    /// and case-insensitive uniqueness within the selected category.
    /// New products start inactive (<c>IsActive = false</c>) so incomplete products are never exposed publicly.
    /// </summary>
    public async Task<ProductDetailResponse> CreateProductAsync(
        CreateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        (string name, string? description) = ValidateNameAndDescription(request.Name, request.Description);
        ValidateBasePrice(request.BasePrice);
        Category category = await EnsureActiveCategoryExistsAsync(request.CategoryId, cancellationToken);

        bool duplicateExists = await productRepository.ExistsByNameInCategoryAsync(
            name,
            category.Id,
            cancellationToken);

        if (duplicateExists)
        {
            throw new ConflictException($"A product named '{name}' already exists in category '{category.Name}'.");
        }

        // Products remain inactive until their ingredient rules are configured and Admin explicitly activates them.
        Product product = new()
        {
            Name = name,
            Description = description,
            BasePrice = request.BasePrice,
            CategoryId = category.Id,
            IsActive = false
        };

        try
        {
            await productRepository.AddAsync(product, cancellationToken);
            await productRepository.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsSqlUniqueViolation(ex))
        {
            throw new ConflictException($"A product named '{name}' already exists in category '{category.Name}'.");
        }

        product.Category = category;
        return MapToDetailResponse(product);
    }

    /// <summary>
    /// Updates an existing product's editable fields while enforcing active category assignment,
    /// per-category name uniqueness, and ensuring the new base price still covers configured removal discounts.
    /// </summary>
    public async Task<ProductDetailResponse> UpdateProductAsync(
        Guid id,
        UpdateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        Product? product = await productRepository.GetByIdWithDetailsAsync(
            id,
            trackChanges: true,
            cancellationToken);

        if (product is null)
        {
            throw new NotFoundException($"Product with ID '{id}' was not found.");
        }

        (string name, string? description) = ValidateNameAndDescription(request.Name, request.Description);
        ValidateBasePrice(request.BasePrice);
        Category category = await EnsureActiveCategoryExistsAsync(request.CategoryId, cancellationToken);

        // Ensure lowering BasePrice cannot cause total removable ingredient discounts to yield a negative customized price.
        decimal totalRemovableDiscount = product.ProductIngredients
            .Where(pi => pi.IsDefault && pi.CanRemove)
            .Sum(pi => pi.RemovalPrice);

        if (totalRemovableDiscount > request.BasePrice)
        {
            throw new BadRequestException(
                $"Base price ({request.BasePrice:F2}) cannot be lower than the total removable ingredient discounts ({totalRemovableDiscount:F2}).");
        }

        bool duplicateExists = await productRepository.ExistsByNameInCategoryExcludingIdAsync(
            name,
            category.Id,
            id,
            cancellationToken);

        if (duplicateExists)
        {
            throw new ConflictException($"Another product named '{name}' already exists in category '{category.Name}'.");
        }

        product.Name = name;
        product.Description = description;
        product.BasePrice = request.BasePrice;
        product.CategoryId = category.Id;

        try
        {
            await productRepository.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsSqlUniqueViolation(ex))
        {
            throw new ConflictException($"Another product named '{name}' already exists in category '{category.Name}'.");
        }

        Product refreshed = (await productRepository.GetByIdWithDetailsAsync(id, false, cancellationToken))!;
        return MapToDetailResponse(refreshed);
    }

    /// <summary>
    /// Activates an existing product so it can appear on public menu endpoints when its category and required/default
    /// ingredients are active. Repeated activation calls are idempotent.
    /// </summary>
    public async Task ActivateProductAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Product? product = await productRepository.GetByIdWithDetailsAsync(
            id,
            trackChanges: true,
            cancellationToken);

        if (product is null)
        {
            throw new NotFoundException($"Product with ID '{id}' was not found.");
        }

        if (!product.Category.IsActive)
        {
            throw new BadRequestException("Cannot activate a product belonging to an inactive category.");
        }

        if (product.IsActive)
        {
            return;
        }

        product.IsActive = true;
        await productRepository.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Soft-deactivates an existing product so it disappears from public menu endpoints while preserving historical data.
    /// Repeated deactivation calls are idempotent.
    /// </summary>
    public async Task DeactivateProductAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Product? product = await productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            throw new NotFoundException($"Product with ID '{id}' was not found.");
        }

        if (!product.IsActive)
        {
            return;
        }

        product.IsActive = false;
        productRepository.Update(product);
        await productRepository.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Retrieves active and available products for public storefront listings, supporting category and search filters.
    /// </summary>
    public async Task<IReadOnlyList<PublicProductSummaryResponse>> GetPublicProductsAsync(
        Guid? categoryId = null,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Product> products = await productRepository.GetAvailableProductsAsync(
            categoryId,
            search,
            cancellationToken);

        return products.Select(MapToPublicSummaryResponse).ToList();
    }

    /// <summary>
    /// Retrieves public product details including standard ingredients and active customization options.
    /// Returns 404 Not Found when the product does not exist or is currently unavailable, and omits inactive optional add-ons.
    /// </summary>
    public async Task<PublicProductDetailResponse> GetPublicProductByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        Product? product = await productRepository.GetByIdWithDetailsAsync(
            id,
            trackChanges: false,
            cancellationToken);

        if (product is null || !ProductAvailabilityRules.IsAvailable(product))
        {
            throw new NotFoundException($"Product with ID '{id}' was not found.");
        }

        // Exclude inactive optional add-ons so customers are never offered unavailable customizations.
        IReadOnlyList<PublicProductIngredientResponse> publicIngredients = product.ProductIngredients
            .Where(pi => pi.Ingredient.IsActive)
            .OrderByDescending(pi => pi.IsDefault)
            .ThenBy(pi => pi.Ingredient.Name)
            .Select(pi => new PublicProductIngredientResponse(
                IngredientId: pi.IngredientId,
                IngredientName: pi.Ingredient.Name,
                IsDefault: pi.IsDefault,
                IsRequired: pi.IsRequired,
                CanRemove: pi.CanRemove,
                CanAdd: pi.CanAdd,
                RemovalPrice: pi.RemovalPrice,
                AdditionPrice: pi.AdditionPrice))
            .ToList();

        return new PublicProductDetailResponse(
            Id: product.Id,
            Name: product.Name,
            Description: product.Description,
            BasePrice: product.BasePrice,
            CategoryId: product.CategoryId,
            CategoryName: product.Category.Name,
            Ingredients: publicIngredients);
    }

    /// <summary>
    /// Retrieves available products belonging to a specific active category.
    /// Returns 404 Not Found if the category does not exist or is inactive.
    /// </summary>
    public async Task<IReadOnlyList<PublicProductSummaryResponse>> GetPublicProductsByCategoryAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        Category? category = await categoryRepository.GetByIdAsync(categoryId, cancellationToken);
        if (category is null || !category.IsActive)
        {
            throw new NotFoundException($"Category with ID '{categoryId}' was not found.");
        }

        IReadOnlyList<Product> products = await productRepository.GetAvailableProductsAsync(
            categoryId: categoryId,
            search: null,
            cancellationToken: cancellationToken);

        return products.Select(MapToPublicSummaryResponse).ToList();
    }

    /// <summary>
    /// Builds the public menu by grouping currently available products under their active categories
    /// using two flat queries to eliminate N+1 database round-trips.
    /// </summary>
    public async Task<IReadOnlyList<MenuCategoryResponse>> GetPublicMenuAsync(
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Category> activeCategories = await categoryRepository.GetActiveCategoriesAsync(cancellationToken);
        IReadOnlyList<Product> availableProducts = await productRepository.GetAvailableProductsAsync(
            cancellationToken: cancellationToken);

        ILookup<Guid, PublicProductSummaryResponse> productsByCategory = availableProducts
            .Select(MapToPublicSummaryResponse)
            .ToLookup(p => p.CategoryId);

        return activeCategories
            .Select(category => new MenuCategoryResponse(
                CategoryId: category.Id,
                CategoryName: category.Name,
                CategoryDescription: category.Description,
                Products: productsByCategory[category.Id].ToList()))
            .ToList();
    }

    /// <summary>
    /// Trims and validates product name and optional description against maximum length rules.
    /// </summary>
    private static (string Name, string? Description) ValidateNameAndDescription(
        string? rawName,
        string? rawDescription)
    {
        string name = rawName?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new BadRequestException("Product name is required and cannot be empty or whitespace.");
        }

        if (name.Length > MaxNameLength)
        {
            throw new BadRequestException($"Product name must not exceed {MaxNameLength} characters.");
        }

        string? description = string.IsNullOrWhiteSpace(rawDescription)
            ? null
            : rawDescription.Trim();

        if (description is not null && description.Length > MaxDescriptionLength)
        {
            throw new BadRequestException($"Product description must not exceed {MaxDescriptionLength} characters.");
        }

        return (name, description);
    }

    /// <summary>
    /// Ensures base price is non-negative and contains at most two decimal places.
    /// </summary>
    private static void ValidateBasePrice(decimal basePrice)
    {
        if (basePrice < 0m)
        {
            throw new BadRequestException("Base price cannot be negative.");
        }

        if (!ProductAvailabilityRules.HasValidMonetaryPrecision(basePrice))
        {
            throw new BadRequestException("Base price cannot contain more than two decimal places.");
        }
    }

    /// <summary>
    /// Verifies that the target category exists and is active before assigning a product to it.
    /// </summary>
    private async Task<Category> EnsureActiveCategoryExistsAsync(
        Guid categoryId,
        CancellationToken cancellationToken)
    {
        if (categoryId == Guid.Empty)
        {
            throw new BadRequestException("A valid CategoryId is required.");
        }

        Category? category = await categoryRepository.GetByIdAsync(categoryId, cancellationToken);
        if (category is null)
        {
            throw new BadRequestException($"Category with ID '{categoryId}' does not exist.");
        }

        if (!category.IsActive)
        {
            throw new BadRequestException($"Category '{category.Name}' is inactive and cannot accept products.");
        }

        return category;
    }

    private static bool IsSqlUniqueViolation(DbUpdateException exception)
    {
        return exception.InnerException is SqlException sqlException
            && (sqlException.Number == 2601 || sqlException.Number == 2627);
    }

    private static ProductSummaryResponse MapToSummaryResponse(Product product)
    {
        return new ProductSummaryResponse(
            Id: product.Id,
            Name: product.Name,
            Description: product.Description,
            BasePrice: product.BasePrice,
            CategoryId: product.CategoryId,
            CategoryName: product.Category.Name,
            IsActive: product.IsActive,
            IsAvailable: ProductAvailabilityRules.IsAvailable(product));
    }

    private static PublicProductSummaryResponse MapToPublicSummaryResponse(Product product)
    {
        return new PublicProductSummaryResponse(
            Id: product.Id,
            Name: product.Name,
            Description: product.Description,
            BasePrice: product.BasePrice,
            CategoryId: product.CategoryId,
            CategoryName: product.Category.Name);
    }

    private static ProductDetailResponse MapToDetailResponse(Product product)
    {
        IReadOnlyList<ProductIngredientResponse> ingredients = product.ProductIngredients
            .OrderByDescending(pi => pi.IsDefault)
            .ThenBy(pi => pi.Ingredient.Name)
            .Select(pi => new ProductIngredientResponse(
                IngredientId: pi.IngredientId,
                IngredientName: pi.Ingredient.Name,
                IsActive: pi.Ingredient.IsActive,
                IsDefault: pi.IsDefault,
                IsRequired: pi.IsRequired,
                CanRemove: pi.CanRemove,
                CanAdd: pi.CanAdd,
                RemovalPrice: pi.RemovalPrice,
                AdditionPrice: pi.AdditionPrice))
            .ToList();

        return new ProductDetailResponse(
            Id: product.Id,
            Name: product.Name,
            Description: product.Description,
            BasePrice: product.BasePrice,
            CategoryId: product.CategoryId,
            CategoryName: product.Category.Name,
            IsActive: product.IsActive,
            IsAvailable: ProductAvailabilityRules.IsAvailable(product),
            Ingredients: ingredients,
            CreatedAt: product.CreatedAt,
            UpdatedAt: product.UpdatedAt);
    }
}
