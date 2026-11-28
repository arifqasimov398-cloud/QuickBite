namespace QuickBite.Api.Application.Services;

/// <summary>
/// Implements product customization validation and decimal price calculation rules.
/// Reuses <see cref="ProductAvailabilityRules"/> so preview and future order creation enforce identical availability rules.
/// </summary>
public sealed class ProductCustomizationService(IProductRepository productRepository) : IProductCustomizationService
{
    private const string DefaultCurrency = "AZN";

    /// <summary>
    /// Retrieves the product with its category and ingredient composition, verifies public availability
    /// via <see cref="ProductAvailabilityRules.IsAvailable"/>, and computes the complete customization result.
    /// Throws <see cref="NotFoundException"/> (404) when the product does not exist or is unavailable.
    /// </summary>
    public async Task<ProductCustomizationResponse> CalculateCustomizationAsync(
        Guid productId,
        ProductCustomizationRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        Product? product = await productRepository.GetByIdWithDetailsAsync(
            productId,
            trackChanges: false,
            cancellationToken);

        if (product is null || !ProductAvailabilityRules.IsAvailable(product))
        {
            throw new NotFoundException($"Product with ID '{productId}' was not found or is currently unavailable.");
        }

        return CalculateForProduct(product, request);
    }

    /// <summary>
    /// Validates quantity, duplicate/conflicting ingredient selections, removal permissions, addition permissions,
    /// and computes exact decimal monetary totals using <see cref="MidpointRounding.AwayFromZero"/> with overflow protection.
    /// </summary>
    public ProductCustomizationResponse CalculateForProduct(
        Product product,
        ProductCustomizationRequest request)
    {
        ArgumentNullException.ThrowIfNull(product);
        ArgumentNullException.ThrowIfNull(request);

        if (request.Quantity <= 0)
        {
            throw new BadRequestException("Quantity must be a positive integer greater than zero.");
        }

        if (product.BasePrice < 0m)
        {
            throw new BadRequestException("Product base price cannot be negative.");
        }

        IReadOnlyList<Guid> removedIds = request.RemovedIngredientIds ?? [];
        IReadOnlyList<Guid> addedIds = request.AddedIngredientIds ?? [];

        // Validate duplicates, Guid.Empty values, and conflicting add+remove selections upfront
        // without silently discarding invalid client input.
        HashSet<Guid> removedSet = ValidateSelectionSet(removedIds, "RemovedIngredientIds");
        HashSet<Guid> addedSet = ValidateSelectionSet(addedIds, "AddedIngredientIds");

        foreach (Guid id in removedSet)
        {
            if (addedSet.Contains(id))
            {
                throw new BadRequestException(
                    $"Ingredient '{id}' cannot be both added and removed in the same customization request.");
            }
        }

        Dictionary<Guid, ProductIngredient> configByIngredientId = product.ProductIngredients
            .ToDictionary(pi => pi.IngredientId);

        List<ProductIngredient> validatedRemovals = ValidateRemovals(removedSet, configByIngredientId);
        List<ProductIngredient> validatedAdditions = ValidateAdditions(addedSet, configByIngredientId);

        (decimal totalRemovalAmount, decimal totalAdditionAmount, decimal customizedUnitPrice, decimal totalPrice) =
            CalculateMonetaryTotals(product.BasePrice, validatedRemovals, validatedAdditions, request.Quantity);

        IReadOnlyList<CustomizedIngredientItemResponse> standardIngredients = product.ProductIngredients
            .Where(pi => pi.IsDefault)
            .OrderBy(pi => pi.Ingredient.Name)
            .Select(pi => new CustomizedIngredientItemResponse(
                IngredientId: pi.IngredientId,
                IngredientName: pi.Ingredient.Name,
                Quantity: 1,
                PriceDifference: 0.00m))
            .ToList();

        IReadOnlyList<CustomizedIngredientAdjustmentResponse> removedResponses = validatedRemovals
            .OrderBy(pi => pi.Ingredient.Name)
            .Select(pi => new CustomizedIngredientAdjustmentResponse(
                IngredientId: pi.IngredientId,
                IngredientName: pi.Ingredient.Name,
                PriceDifference: RoundMoney(-pi.RemovalPrice)))
            .ToList();

        IReadOnlyList<CustomizedIngredientAdjustmentResponse> addedResponses = validatedAdditions
            .OrderBy(pi => pi.Ingredient.Name)
            .Select(pi => new CustomizedIngredientAdjustmentResponse(
                IngredientId: pi.IngredientId,
                IngredientName: pi.Ingredient.Name,
                PriceDifference: RoundMoney(pi.AdditionPrice)))
            .ToList();

        IReadOnlyList<CustomizedIngredientItemResponse> finalIngredients = BuildFinalIngredients(
            product.ProductIngredients,
            removedSet,
            addedSet);

        return new ProductCustomizationResponse(
            ProductId: product.Id,
            ProductName: product.Name,
            BasePrice: RoundMoney(product.BasePrice),
            Quantity: request.Quantity,
            StandardIngredients: standardIngredients,
            RemovedIngredients: removedResponses,
            AddedIngredients: addedResponses,
            FinalIngredients: finalIngredients,
            TotalRemovalAmount: totalRemovalAmount,
            TotalAdditionAmount: totalAdditionAmount,
            CustomizedUnitPrice: customizedUnitPrice,
            TotalPrice: totalPrice,
            Currency: DefaultCurrency);
    }

    /// <summary>
    /// Ensures a selection collection contains no <see cref="Guid.Empty"/> entries and no duplicate IDs.
    /// </summary>
    private static HashSet<Guid> ValidateSelectionSet(IReadOnlyList<Guid> ids, string fieldName)
    {
        HashSet<Guid> uniqueIds = [];

        foreach (Guid id in ids)
        {
            if (id == Guid.Empty)
            {
                throw new BadRequestException($"{fieldName} cannot contain an empty GUID.");
            }

            if (!uniqueIds.Add(id))
            {
                throw new BadRequestException($"Duplicate ingredient ID '{id}' is not allowed in {fieldName}.");
            }
        }

        return uniqueIds;
    }

    /// <summary>
    /// Verifies every requested removal belongs to the product, is a default non-required removable ingredient,
    /// and carries a non-negative removal price.
    /// </summary>
    private static List<ProductIngredient> ValidateRemovals(
        HashSet<Guid> removedSet,
        Dictionary<Guid, ProductIngredient> configByIngredientId)
    {
        List<ProductIngredient> removals = new(removedSet.Count);

        foreach (Guid ingredientId in removedSet)
        {
            if (!configByIngredientId.TryGetValue(ingredientId, out ProductIngredient? config))
            {
                throw new BadRequestException(
                    $"Ingredient '{ingredientId}' is not configured for this product and cannot be removed.");
            }

            if (!config.IsDefault)
            {
                throw new BadRequestException(
                    $"Ingredient '{config.Ingredient.Name}' is not a default ingredient and cannot be removed.");
            }

            if (config.IsRequired)
            {
                throw new BadRequestException(
                    $"Ingredient '{config.Ingredient.Name}' is required for this product and cannot be removed.");
            }

            if (!config.CanRemove)
            {
                throw new BadRequestException(
                    $"Ingredient '{config.Ingredient.Name}' cannot be removed from this product.");
            }

            if (config.RemovalPrice < 0m)
            {
                throw new BadRequestException(
                    $"RemovalPrice for ingredient '{config.Ingredient.Name}' cannot be negative.");
            }

            removals.Add(config);
        }

        return removals;
    }

    /// <summary>
    /// Verifies every requested addition belongs to the product, refers to an active ingredient,
    /// permits additions (<c>CanAdd == true</c>), and carries a non-negative addition price.
    /// </summary>
    private static List<ProductIngredient> ValidateAdditions(
        HashSet<Guid> addedSet,
        Dictionary<Guid, ProductIngredient> configByIngredientId)
    {
        List<ProductIngredient> additions = new(addedSet.Count);

        foreach (Guid ingredientId in addedSet)
        {
            if (!configByIngredientId.TryGetValue(ingredientId, out ProductIngredient? config))
            {
                throw new BadRequestException(
                    $"Ingredient '{ingredientId}' is not configured for this product and cannot be added.");
            }

            if (config.Ingredient is null || !config.Ingredient.IsActive)
            {
                throw new BadRequestException(
                    $"Ingredient '{config.Ingredient?.Name ?? ingredientId.ToString()}' is inactive and cannot be added.");
            }

            if (!config.CanAdd)
            {
                throw new BadRequestException(
                    $"Ingredient '{config.Ingredient.Name}' cannot be added to this product.");
            }

            if (config.AdditionPrice < 0m)
            {
                throw new BadRequestException(
                    $"AdditionPrice for ingredient '{config.Ingredient.Name}' cannot be negative.");
            }

            additions.Add(config);
        }

        return additions;
    }

    /// <summary>
    /// Performs checked decimal price arithmetic to guard against arithmetic overflow and negative prices.
    /// </summary>
    private static (decimal TotalRemovalAmount, decimal TotalAdditionAmount, decimal CustomizedUnitPrice, decimal TotalPrice)
        CalculateMonetaryTotals(
            decimal basePrice,
            List<ProductIngredient> removals,
            List<ProductIngredient> additions,
            int quantity)
    {
        try
        {
            checked
            {
                decimal totalRemoval = 0m;
                foreach (ProductIngredient removal in removals)
                {
                    totalRemoval += removal.RemovalPrice;
                }

                decimal totalAddition = 0m;
                foreach (ProductIngredient addition in additions)
                {
                    totalAddition += addition.AdditionPrice;
                }

                decimal roundedRemoval = RoundMoney(totalRemoval);
                decimal roundedAddition = RoundMoney(totalAddition);
                decimal customizedUnitPrice = RoundMoney(basePrice - roundedRemoval + roundedAddition);

                if (customizedUnitPrice < 0m)
                {
                    throw new BadRequestException("Customized unit price cannot be negative.");
                }

                decimal totalPrice = RoundMoney(customizedUnitPrice * quantity);
                if (totalPrice < 0m)
                {
                    throw new BadRequestException("Calculated total price cannot be negative.");
                }

                return (roundedRemoval, roundedAddition, customizedUnitPrice, totalPrice);
            }
        }
        catch (OverflowException)
        {
            throw new BadRequestException("Calculated monetary amount exceeds the maximum supported value.");
        }
    }

    /// <summary>
    /// Constructs the resulting per-unit ingredient composition after applying removals and additions.
    /// Default ingredients that also receive an extra addition are represented with Quantity = 2.
    /// </summary>
    private static IReadOnlyList<CustomizedIngredientItemResponse> BuildFinalIngredients(
        ICollection<ProductIngredient> configuredIngredients,
        HashSet<Guid> removedSet,
        HashSet<Guid> addedSet)
    {
        List<CustomizedIngredientItemResponse> finalItems = [];

        foreach (ProductIngredient pi in configuredIngredients)
        {
            bool isRemoved = removedSet.Contains(pi.IngredientId);
            bool isAdded = addedSet.Contains(pi.IngredientId);

            if (pi.IsDefault && !isRemoved)
            {
                int portionCount = isAdded ? 2 : 1;
                decimal priceDifference = isAdded ? RoundMoney(pi.AdditionPrice) : 0.00m;

                finalItems.Add(new CustomizedIngredientItemResponse(
                    IngredientId: pi.IngredientId,
                    IngredientName: pi.Ingredient.Name,
                    Quantity: portionCount,
                    PriceDifference: priceDifference));
            }
            else if (!pi.IsDefault && isAdded)
            {
                finalItems.Add(new CustomizedIngredientItemResponse(
                    IngredientId: pi.IngredientId,
                    IngredientName: pi.Ingredient.Name,
                    Quantity: 1,
                    PriceDifference: RoundMoney(pi.AdditionPrice)));
            }
        }

        return finalItems
            .OrderBy(i => i.IngredientName)
            .ToList();
    }

    private static decimal RoundMoney(decimal value)
    {
        return decimal.Round(value, 2, MidpointRounding.AwayFromZero);
    }
}
