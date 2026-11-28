namespace QuickBite.Api.Application.DTOs.Products;

/// <summary>
/// Represents an individual ingredient removal or addition adjustment and its per-unit monetary impact.
/// </summary>
/// <param name="IngredientId">The unique identifier of the ingredient.</param>
/// <param name="IngredientName">The display name of the ingredient.</param>
/// <param name="PriceDifference">Signed monetary difference per unit (negative for removals, positive for additions).</param>
public sealed record CustomizedIngredientAdjustmentResponse(
    Guid IngredientId,
    string IngredientName,
    decimal PriceDifference);

/// <summary>
/// Represents an ingredient present in the standard or final customized product composition,
/// including portion quantity (e.g., 2 when extra cheese is added on top of default cheese).
/// </summary>
/// <param name="IngredientId">The unique identifier of the ingredient.</param>
/// <param name="IngredientName">The display name of the ingredient.</param>
/// <param name="Quantity">The portion count per product unit (1 for standard/added, 2 for default plus extra).</param>
/// <param name="PriceDifference">Net per-unit monetary difference contributed by this ingredient.</param>
public sealed record CustomizedIngredientItemResponse(
    Guid IngredientId,
    string IngredientName,
    int Quantity,
    decimal PriceDifference);

/// <summary>
/// Complete server-calculated customization preview suitable for customer display
/// and direct reuse by the future Order Service when capturing historical order item snapshots.
/// </summary>
public sealed record ProductCustomizationResponse(
    Guid ProductId,
    string ProductName,
    decimal BasePrice,
    int Quantity,
    IReadOnlyList<CustomizedIngredientItemResponse> StandardIngredients,
    IReadOnlyList<CustomizedIngredientAdjustmentResponse> RemovedIngredients,
    IReadOnlyList<CustomizedIngredientAdjustmentResponse> AddedIngredients,
    IReadOnlyList<CustomizedIngredientItemResponse> FinalIngredients,
    decimal TotalRemovalAmount,
    decimal TotalAdditionAmount,
    decimal CustomizedUnitPrice,
    decimal TotalPrice,
    string Currency);
