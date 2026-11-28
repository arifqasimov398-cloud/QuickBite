namespace QuickBite.Api.Application.Services;

/// <summary>
/// Implements business rules and validation logic for menu category management.
/// </summary>
public sealed class CategoryService(ICategoryRepository categoryRepository) : ICategoryService
{
    private const int MaxNameLength = 100;
    private const int MaxDescriptionLength = 500;

    /// <summary>
    /// Retrieves only active categories so deactivated categories remain hidden from customers and anonymous visitors.
    /// </summary>
    public async Task<IReadOnlyList<CategoryResponse>> GetActiveCategoriesAsync(
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Category> categories = await categoryRepository.GetActiveCategoriesAsync(cancellationToken);
        return categories.Select(MapToResponse).ToList();
    }

    /// <summary>
    /// Retrieves all categories, including deactivated ones, so administrators can audit and reactivate them.
    /// </summary>
    public async Task<IReadOnlyList<CategoryResponse>> GetAllCategoriesAsync(
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Category> categories = await categoryRepository.GetAllCategoriesAsync(cancellationToken);
        return categories.Select(MapToResponse).ToList();
    }

    /// <summary>
    /// Retrieves a category by ID. Enforces public visibility rules by returning 404 when a non-admin caller
    /// requests a deactivated category.
    /// </summary>
    public async Task<CategoryResponse> GetCategoryByIdAsync(
        Guid id,
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        Category? category = await categoryRepository.GetByIdAsync(id, cancellationToken);
        if (category is null || (!includeInactive && !category.IsActive))
        {
            throw new NotFoundException($"Category with ID '{id}' was not found.");
        }

        return MapToResponse(category);
    }

    /// <summary>
    /// Creates a new active category. Trims whitespace, enforces length constraints, rejects blank names,
    /// and prevents case-insensitive duplicate names at both the service and SQL Server index levels.
    /// </summary>
    public async Task<CategoryResponse> CreateCategoryAsync(
        CreateCategoryRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        (string name, string? description) = ValidateAndNormalizeInput(request.Name, request.Description);

        bool duplicateExists = await categoryRepository.ExistsByNameAsync(name, cancellationToken);
        if (duplicateExists)
        {
            throw new ConflictException($"A category named '{name}' already exists.");
        }

        // Always activate newly created categories and generate IDs on the server.
        Category category = new()
        {
            Name = name,
            Description = description,
            IsActive = true
        };

        try
        {
            await categoryRepository.AddAsync(category, cancellationToken);
            await categoryRepository.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsSqlUniqueViolation(ex))
        {
            // Safeguard against concurrent requests inserting the same category name simultaneously.
            throw new ConflictException($"A category named '{name}' already exists.");
        }

        return MapToResponse(category);
    }

    /// <summary>
    /// Updates an existing category's name and description. Allows saving the category without changing its own name
    /// while preventing case-insensitive collisions with any other category.
    /// </summary>
    public async Task<CategoryResponse> UpdateCategoryAsync(
        Guid id,
        UpdateCategoryRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        Category? category = await categoryRepository.GetByIdAsync(id, cancellationToken);
        if (category is null)
        {
            throw new NotFoundException($"Category with ID '{id}' was not found.");
        }

        (string name, string? description) = ValidateAndNormalizeInput(request.Name, request.Description);

        bool duplicateExists = await categoryRepository.ExistsByNameExcludingIdAsync(name, id, cancellationToken);
        if (duplicateExists)
        {
            throw new ConflictException($"Another category named '{name}' already exists.");
        }

        category.Name = name;
        category.Description = description;

        try
        {
            categoryRepository.Update(category);
            await categoryRepository.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsSqlUniqueViolation(ex))
        {
            throw new ConflictException($"Another category named '{name}' already exists.");
        }

        return MapToResponse(category);
    }

    /// <summary>
    /// Soft-deactivates a category instead of physically deleting it so future products and historical orders
    /// keep referential integrity. Repeated deactivation requests are idempotent.
    /// </summary>
    public async Task DeactivateCategoryAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Category? category = await categoryRepository.GetByIdAsync(id, cancellationToken);
        if (category is null)
        {
            throw new NotFoundException($"Category with ID '{id}' was not found.");
        }

        if (!category.IsActive)
        {
            return;
        }

        category.IsActive = false;
        categoryRepository.Update(category);
        await categoryRepository.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Reactivates a previously deactivated category. Repeated activation requests are idempotent.
    /// </summary>
    public async Task ActivateCategoryAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Category? category = await categoryRepository.GetByIdAsync(id, cancellationToken);
        if (category is null)
        {
            throw new NotFoundException($"Category with ID '{id}' was not found.");
        }

        if (category.IsActive)
        {
            return;
        }

        category.IsActive = true;
        categoryRepository.Update(category);
        await categoryRepository.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Trims and validates category name and optional description against domain constraints
    /// so whitespace-only names or oversized text cannot enter the database.
    /// </summary>
    private static (string Name, string? Description) ValidateAndNormalizeInput(
        string? rawName,
        string? rawDescription)
    {
        string name = rawName?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new BadRequestException("Category name is required and cannot be empty or whitespace.");
        }

        if (name.Length > MaxNameLength)
        {
            throw new BadRequestException($"Category name must not exceed {MaxNameLength} characters.");
        }

        string? description = string.IsNullOrWhiteSpace(rawDescription)
            ? null
            : rawDescription.Trim();

        if (description is not null && description.Length > MaxDescriptionLength)
        {
            throw new BadRequestException($"Category description must not exceed {MaxDescriptionLength} characters.");
        }

        return (name, description);
    }

    private static bool IsSqlUniqueViolation(DbUpdateException exception)
    {
        return exception.InnerException is SqlException sqlException
            && (sqlException.Number == 2601 || sqlException.Number == 2627);
    }

    private static CategoryResponse MapToResponse(Category category)
    {
        return new CategoryResponse(
            Id: category.Id,
            Name: category.Name,
            Description: category.Description,
            IsActive: category.IsActive,
            CreatedAt: category.CreatedAt,
            UpdatedAt: category.UpdatedAt);
    }
}
