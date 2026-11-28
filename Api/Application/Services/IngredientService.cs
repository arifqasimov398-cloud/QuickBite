namespace QuickBite.Api.Application.Services;

/// <summary>
/// Implements business rules and validation logic for administrative ingredient management.
/// </summary>
public sealed class IngredientService(IIngredientRepository ingredientRepository) : IIngredientService
{
    private const int MaxNameLength = 100;
    private const int MaxDescriptionLength = 500;

    /// <summary>
    /// Retrieves ingredients for administrative views, supporting optional filtering by active or inactive status.
    /// </summary>
    public async Task<IReadOnlyList<IngredientResponse>> GetAllIngredientsAsync(
        bool? isActive = null,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Ingredient> ingredients = await ingredientRepository.GetAllIngredientsAsync(
            isActive,
            cancellationToken);

        return ingredients.Select(MapToResponse).ToList();
    }

    /// <summary>
    /// Retrieves only active ingredients available for future product configuration and customization.
    /// </summary>
    public async Task<IReadOnlyList<IngredientResponse>> GetActiveIngredientsAsync(
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Ingredient> ingredients = await ingredientRepository.GetActiveIngredientsAsync(cancellationToken);
        return ingredients.Select(MapToResponse).ToList();
    }

    /// <summary>
    /// Retrieves a single ingredient by ID, returning 404 Not Found if it does not exist.
    /// </summary>
    public async Task<IngredientResponse> GetIngredientByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        Ingredient? ingredient = await ingredientRepository.GetByIdAsync(id, cancellationToken);
        if (ingredient is null)
        {
            throw new NotFoundException($"Ingredient with ID '{id}' was not found.");
        }

        return MapToResponse(ingredient);
    }

    /// <summary>
    /// Creates a new active ingredient. Trims whitespace, rejects blank or oversized fields,
    /// and enforces case-insensitive name uniqueness at both the service and SQL Server index levels.
    /// </summary>
    public async Task<IngredientResponse> CreateIngredientAsync(
        CreateIngredientRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        (string name, string? description) = ValidateAndNormalizeInput(request.Name, request.Description);

        bool duplicateExists = await ingredientRepository.ExistsByNameAsync(name, cancellationToken);
        if (duplicateExists)
        {
            throw new ConflictException($"An ingredient named '{name}' already exists.");
        }

        // New ingredients are always active by default with server-generated Guid IDs.
        Ingredient ingredient = new()
        {
            Name = name,
            Description = description,
            IsActive = true
        };

        try
        {
            await ingredientRepository.AddAsync(ingredient, cancellationToken);
            await ingredientRepository.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsSqlUniqueViolation(ex))
        {
            // Protect against concurrent requests creating the same ingredient name simultaneously.
            throw new ConflictException($"An ingredient named '{name}' already exists.");
        }

        return MapToResponse(ingredient);
    }

    /// <summary>
    /// Updates an existing ingredient's name and description while preventing case-insensitive duplicates
    /// against other ingredients. Allows updating an ingredient without changing its own name.
    /// </summary>
    public async Task<IngredientResponse> UpdateIngredientAsync(
        Guid id,
        UpdateIngredientRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        Ingredient? ingredient = await ingredientRepository.GetByIdAsync(id, cancellationToken);
        if (ingredient is null)
        {
            throw new NotFoundException($"Ingredient with ID '{id}' was not found.");
        }

        (string name, string? description) = ValidateAndNormalizeInput(request.Name, request.Description);

        bool duplicateExists = await ingredientRepository.ExistsByNameExcludingIdAsync(name, id, cancellationToken);
        if (duplicateExists)
        {
            throw new ConflictException($"Another ingredient named '{name}' already exists.");
        }

        ingredient.Name = name;
        ingredient.Description = description;

        try
        {
            ingredientRepository.Update(ingredient);
            await ingredientRepository.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsSqlUniqueViolation(ex))
        {
            throw new ConflictException($"Another ingredient named '{name}' already exists.");
        }

        return MapToResponse(ingredient);
    }

    /// <summary>
    /// Reactivates an existing ingredient. Repeated activation calls are idempotent and succeed without error.
    /// </summary>
    public async Task ActivateIngredientAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Ingredient? ingredient = await ingredientRepository.GetByIdAsync(id, cancellationToken);
        if (ingredient is null)
        {
            throw new NotFoundException($"Ingredient with ID '{id}' was not found.");
        }

        if (ingredient.IsActive)
        {
            return;
        }

        ingredient.IsActive = true;
        ingredientRepository.Update(ingredient);
        await ingredientRepository.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Soft-deactivates an ingredient instead of physically deleting it so historical product configurations
    /// and past order customizations remain intact. Repeated deactivation calls are idempotent.
    /// </summary>
    public async Task DeactivateIngredientAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Ingredient? ingredient = await ingredientRepository.GetByIdAsync(id, cancellationToken);
        if (ingredient is null)
        {
            throw new NotFoundException($"Ingredient with ID '{id}' was not found.");
        }

        if (!ingredient.IsActive)
        {
            return;
        }

        ingredient.IsActive = false;
        ingredientRepository.Update(ingredient);
        await ingredientRepository.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Validates and trims ingredient name and optional description to prevent blank names or oversized inputs.
    /// </summary>
    private static (string Name, string? Description) ValidateAndNormalizeInput(
        string? rawName,
        string? rawDescription)
    {
        string name = rawName?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new BadRequestException("Ingredient name is required and cannot be empty or whitespace.");
        }

        if (name.Length > MaxNameLength)
        {
            throw new BadRequestException($"Ingredient name must not exceed {MaxNameLength} characters.");
        }

        string? description = string.IsNullOrWhiteSpace(rawDescription)
            ? null
            : rawDescription.Trim();

        if (description is not null && description.Length > MaxDescriptionLength)
        {
            throw new BadRequestException($"Ingredient description must not exceed {MaxDescriptionLength} characters.");
        }

        return (name, description);
    }

    private static bool IsSqlUniqueViolation(DbUpdateException exception)
    {
        return exception.InnerException is SqlException sqlException
            && (sqlException.Number == 2601 || sqlException.Number == 2627);
    }

    private static IngredientResponse MapToResponse(Ingredient ingredient)
    {
        return new IngredientResponse(
            Id: ingredient.Id,
            Name: ingredient.Name,
            Description: ingredient.Description,
            IsActive: ingredient.IsActive,
            CreatedAt: ingredient.CreatedAt,
            UpdatedAt: ingredient.UpdatedAt);
    }
}
