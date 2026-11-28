namespace QuickBite.Api.Application.Services;

/// <summary>
/// Implements product ingredient composition validation and atomic persistence rules.
/// </summary>
public sealed class ProductIngredientService(
    IProductRepository productRepository,
    IProductIngredientRepository productIngredientRepository) : IProductIngredientService
{
    /// <summary>
    /// Retrieves all configured ingredient rules for the specified product.
    /// </summary>
    public async Task<IReadOnlyList<ProductIngredientResponse>> GetProductIngredientsAsync(
        Guid productId,
        CancellationToken cancellationToken = default)
    {
        bool productExists = await productRepository.ExistsAsync(productId, cancellationToken);
        if (!productExists)
        {
            throw new NotFoundException($"Product with ID '{productId}' was not found.");
        }

        IReadOnlyList<ProductIngredient> items = await productIngredientRepository.GetByProductIdAsync(
            productId,
            cancellationToken);

        return items.Select(MapToResponse).ToList();
    }

    /// <summary>
    /// Validates every ingredient rule before atomically replacing a product's ingredient composition.
    /// Rejects duplicate ingredient assignments, nonexistent ingredients, newly assigned inactive ingredients,
    /// contradictory flags (required+removable, required+non-default, non-default+removable),
    /// negative or overly precise prices, and total removal discounts exceeding the product's base price.
    /// </summary>
    public async Task<IReadOnlyList<ProductIngredientResponse>> UpdateProductIngredientsAsync(
        Guid productId,
        UpdateProductIngredientsRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        Product? product = await productRepository.GetByIdWithDetailsAsync(
            productId,
            trackChanges: false,
            cancellationToken);

        if (product is null)
        {
            throw new NotFoundException($"Product with ID '{productId}' was not found.");
        }

        IReadOnlyList<ProductIngredientRequest> requestedItems = request.Ingredients ?? [];

        // Reject duplicate ingredient entries within the same configuration payload.
        HashSet<Guid> requestedIds = [];
        foreach (ProductIngredientRequest item in requestedItems)
        {
            if (item.IngredientId == Guid.Empty)
            {
                throw new BadRequestException("Every ingredient assignment must specify a valid IngredientId.");
            }

            if (!requestedIds.Add(item.IngredientId))
            {
                throw new BadRequestException(
                    $"Duplicate ingredient assignment detected for IngredientId '{item.IngredientId}'.");
            }
        }

        // Load all referenced ingredients in a single query to avoid N+1 database calls.
        IReadOnlyList<Ingredient> loadedIngredients = await productIngredientRepository.GetIngredientsByIdsAsync(
            requestedIds,
            cancellationToken);

        Dictionary<Guid, Ingredient> ingredientLookup = loadedIngredients.ToDictionary(i => i.Id);
        HashSet<Guid> existingAssignedIds = product.ProductIngredients.Select(pi => pi.IngredientId).ToHashSet();

        decimal totalRemovableDiscount = 0m;
        List<ProductIngredient> entitiesToSave = new(requestedItems.Count);

        foreach (ProductIngredientRequest item in requestedItems)
        {
            if (!ingredientLookup.TryGetValue(item.IngredientId, out Ingredient? ingredient))
            {
                throw new BadRequestException($"Ingredient with ID '{item.IngredientId}' does not exist.");
            }

            // Prevent newly assigning an inactive ingredient while allowing existing historical entries to be retained.
            bool isNewAssignment = !existingAssignedIds.Contains(item.IngredientId);
            if (isNewAssignment && !ingredient.IsActive)
            {
                throw new BadRequestException(
                    $"Inactive ingredient '{ingredient.Name}' cannot be newly assigned to a product.");
            }

            ValidateIngredientFlagsAndPrices(item, ingredient.Name);

            if (item.IsDefault && item.CanRemove)
            {
                totalRemovableDiscount += item.RemovalPrice;
            }

            entitiesToSave.Add(new ProductIngredient
            {
                ProductId = product.Id,
                IngredientId = item.IngredientId,
                IsDefault = item.IsDefault,
                IsRequired = item.IsRequired,
                CanRemove = item.CanRemove,
                CanAdd = item.CanAdd,
                RemovalPrice = item.RemovalPrice,
                AdditionPrice = item.AdditionPrice
            });
        }

        // Guard against configurations where removing all removable default ingredients would yield a negative price.
        if (totalRemovableDiscount > product.BasePrice)
        {
            throw new BadRequestException(
                $"Total removable ingredient discounts ({totalRemovableDiscount:F2}) cannot exceed the product base price ({product.BasePrice:F2}).");
        }

        await productIngredientRepository.ReplaceProductIngredientsAsync(
            product.Id,
            entitiesToSave,
            cancellationToken);

        IReadOnlyList<ProductIngredient> updated = await productIngredientRepository.GetByProductIdAsync(
            product.Id,
            cancellationToken);

        return updated.Select(MapToResponse).ToList();
    }

    /// <summary>
    /// Enforces domain invariants on ingredient customization flags and addition/removal prices.
    /// </summary>
    private static void ValidateIngredientFlagsAndPrices(ProductIngredientRequest item, string ingredientName)
    {
        if (item.IsRequired && !item.IsDefault)
        {
            throw new BadRequestException(
                $"Ingredient '{ingredientName}' cannot be marked as required unless it is also a default ingredient.");
        }

        if (item.IsRequired && item.CanRemove)
        {
            throw new BadRequestException(
                $"Ingredient '{ingredientName}' cannot be both required and removable.");
        }

        if (!item.IsDefault && item.CanRemove)
        {
            throw new BadRequestException(
                $"Non-default ingredient '{ingredientName}' cannot be marked as removable.");
        }

        if (!item.IsDefault && !item.CanAdd)
        {
            throw new BadRequestException(
                $"Ingredient '{ingredientName}' must be either a default ingredient or an addable extra.");
        }

        if (item.RemovalPrice < 0m)
        {
            throw new BadRequestException($"RemovalPrice for ingredient '{ingredientName}' cannot be negative.");
        }

        if (item.AdditionPrice < 0m)
        {
            throw new BadRequestException($"AdditionPrice for ingredient '{ingredientName}' cannot be negative.");
        }

        if (!ProductAvailabilityRules.HasValidMonetaryPrecision(item.RemovalPrice))
        {
            throw new BadRequestException(
                $"RemovalPrice for ingredient '{ingredientName}' cannot have more than two decimal places.");
        }

        if (!ProductAvailabilityRules.HasValidMonetaryPrecision(item.AdditionPrice))
        {
            throw new BadRequestException(
                $"AdditionPrice for ingredient '{ingredientName}' cannot have more than two decimal places.");
        }

        if (!item.CanRemove && item.RemovalPrice != 0m)
        {
            throw new BadRequestException(
                $"RemovalPrice for ingredient '{ingredientName}' must be 0.00 when CanRemove is false.");
        }

        if (!item.CanAdd && item.AdditionPrice != 0m)
        {
            throw new BadRequestException(
                $"AdditionPrice for ingredient '{ingredientName}' must be 0.00 when CanAdd is false.");
        }
    }

    private static ProductIngredientResponse MapToResponse(ProductIngredient pi)
    {
        return new ProductIngredientResponse(
            IngredientId: pi.IngredientId,
            IngredientName: pi.Ingredient.Name,
            IsActive: pi.Ingredient.IsActive,
            IsDefault: pi.IsDefault,
            IsRequired: pi.IsRequired,
            CanRemove: pi.CanRemove,
            CanAdd: pi.CanAdd,
            RemovalPrice: pi.RemovalPrice,
            AdditionPrice: pi.AdditionPrice);
    }
}
