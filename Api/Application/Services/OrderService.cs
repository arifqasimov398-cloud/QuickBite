namespace QuickBite.Api.Application.Services;

/// <summary>
/// Implements order preview, order creation with automatic discounts and delivery fees via <see cref="IOrderPricingService"/>,
/// product customization reuse via <see cref="IProductCustomizationService"/>, historical snapshot capture,
/// repeatable-read atomic persistence, and customer order ownership enforcement.
/// </summary>
public sealed class OrderService(
    IOrderRepository orderRepository,
    IProductRepository productRepository,
    IUserRepository userRepository,
    IProductCustomizationService productCustomizationService,
    IOrderPricingService orderPricingService) : IOrderService
{
    private const string DefaultCurrency = "AZN";
    private const int MaxDeliveryAddressLength = 500;
    private const int DefaultPageNumber = 1;
    private const int DefaultPageSize = 20;
    private const int MaxPageSize = 100;
    private const decimal MaxSqlDecimal18Scale2 = 9_999_999_999_999_999.99m;

    /// <summary>
    /// Reuses the exact same validation, customization, and pricing pipeline as <see cref="CreateOrderAsync"/>
    /// to return a complete order pricing preview without persisting any records to the database.
    /// </summary>
    public async Task<OrderPreviewResponse> PreviewOrderAsync(
        Guid userId,
        CreateOrderRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        (User _, string? normalizedDeliveryAddress, IReadOnlyList<CreateOrderItemRequest> items) =
            await ValidateRequestAndCustomerAsync(userId, request, cancellationToken);

        HashSet<Guid> uniqueProductIds = items.Select(i => i.ProductId).ToHashSet();
        IReadOnlyList<Product> products = await productRepository.GetByIdsWithDetailsAsync(
            uniqueProductIds,
            cancellationToken);

        Dictionary<Guid, Product> productLookup = products.ToDictionary(p => p.Id);

        (List<ProductCustomizationResponse> customizations, OrderPricingResult pricing) =
            CalculateItemsAndOrderPricing(request.OrderType, items, productLookup);

        IReadOnlyList<OrderPreviewItemResponse> previewItems = customizations
            .Select(c => new OrderPreviewItemResponse(
                ProductId: c.ProductId,
                ProductName: c.ProductName,
                BasePrice: c.BasePrice,
                Quantity: c.Quantity,
                RemovedIngredients: c.RemovedIngredients,
                AddedIngredients: c.AddedIngredients,
                RemovalAmountPerUnit: c.TotalRemovalAmount,
                AdditionAmountPerUnit: c.TotalAdditionAmount,
                UnitPrice: c.CustomizedUnitPrice,
                LineTotal: c.TotalPrice))
            .ToList();

        return new OrderPreviewResponse(
            OrderType: request.OrderType,
            DeliveryAddress: normalizedDeliveryAddress,
            Items: previewItems,
            Subtotal: pricing.Subtotal,
            DiscountPercentage: pricing.DiscountPercentage,
            DiscountAmount: pricing.DiscountAmount,
            DiscountedSubtotal: pricing.DiscountedSubtotal,
            DeliveryFee: pricing.DeliveryFee,
            TotalAmount: pricing.TotalAmount,
            Currency: pricing.Currency);
    }

    /// <summary>
    /// Validates the entire order request, recalculates live item and order prices inside a SQL Server
    /// <see cref="IsolationLevel.RepeatableRead"/> transaction, and persists the complete <see cref="Order"/> aggregate
    /// atomically with immutable historical snapshots and <see cref="OrderStatus.Pending"/> status.
    /// </summary>
    public async Task<OrderDetailResponse> CreateOrderAsync(
        Guid userId,
        CreateOrderRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        (User customer, string? normalizedDeliveryAddress, IReadOnlyList<CreateOrderItemRequest> items) =
            await ValidateRequestAndCustomerAsync(userId, request, cancellationToken);

        HashSet<Guid> uniqueProductIds = items.Select(i => i.ProductId).ToHashSet();

        Order persistedOrder = await orderRepository.ExecuteInRepeatableReadTransactionAsync(async ct =>
        {
            // Load all distinct referenced products once inside the RepeatableRead transaction so concurrent
            // menu updates cannot produce internally inconsistent snapshots across items in the same order.
            IReadOnlyList<Product> products = await productRepository.GetByIdsWithDetailsAsync(uniqueProductIds, ct);
            Dictionary<Guid, Product> productLookup = products.ToDictionary(p => p.Id);

            Order order = BuildValidatedOrderAggregate(
                customer,
                request.OrderType,
                normalizedDeliveryAddress,
                items,
                productLookup);

            await orderRepository.AddAsync(order, ct);
            await orderRepository.SaveChangesAsync(ct);

            return order;
        }, cancellationToken);

        persistedOrder.User = customer;
        return MapToDetailResponse(persistedOrder);
    }

    /// <summary>
    /// Builds and validates the complete <see cref="Order"/> aggregate from a consistent product snapshot map
    /// using <see cref="IProductCustomizationService"/> and <see cref="IOrderPricingService"/>.
    /// </summary>
    public Order BuildValidatedOrderAggregate(
        User customer,
        OrderType orderType,
        string? normalizedDeliveryAddress,
        IReadOnlyList<CreateOrderItemRequest> requestedItems,
        IReadOnlyDictionary<Guid, Product> productLookup)
    {
        (List<ProductCustomizationResponse> customizations, OrderPricingResult pricing) =
            CalculateItemsAndOrderPricing(orderType, requestedItems, productLookup);

        List<OrderItem> orderItems = new(customizations.Count);

        foreach (ProductCustomizationResponse customization in customizations)
        {
            OrderItem orderItem = new()
            {
                ProductId = customization.ProductId,
                ProductNameSnapshot = customization.ProductName,
                BasePriceSnapshot = customization.BasePrice,
                Quantity = customization.Quantity,
                RemovalAmountPerUnit = customization.TotalRemovalAmount,
                AdditionAmountPerUnit = customization.TotalAdditionAmount,
                UnitPrice = customization.CustomizedUnitPrice,
                LineTotal = customization.TotalPrice
            };

            // Store non-negative per-unit price difference snapshots paired with IngredientAction.
            foreach (CustomizedIngredientAdjustmentResponse removed in customization.RemovedIngredients)
            {
                decimal absoluteDifference = Math.Abs(removed.PriceDifference);
                ValidateFitsSqlDecimal(absoluteDifference, "Ingredient removal price difference");

                orderItem.OrderItemIngredients.Add(new OrderItemIngredient
                {
                    IngredientId = removed.IngredientId,
                    IngredientNameSnapshot = removed.IngredientName,
                    Action = IngredientAction.Removed,
                    PriceDifferenceSnapshot = absoluteDifference
                });
            }

            foreach (CustomizedIngredientAdjustmentResponse added in customization.AddedIngredients)
            {
                decimal absoluteDifference = Math.Abs(added.PriceDifference);
                ValidateFitsSqlDecimal(absoluteDifference, "Ingredient addition price difference");

                orderItem.OrderItemIngredients.Add(new OrderItemIngredient
                {
                    IngredientId = added.IngredientId,
                    IngredientNameSnapshot = added.IngredientName,
                    Action = IngredientAction.Added,
                    PriceDifferenceSnapshot = absoluteDifference
                });
            }

            orderItems.Add(orderItem);
        }

        // Initial order status is always server-controlled Pending.
        return new Order
        {
            UserId = customer.Id,
            OrderType = orderType,
            Status = OrderStatus.Pending,
            DeliveryAddress = normalizedDeliveryAddress,
            Subtotal = pricing.Subtotal,
            DiscountPercentage = pricing.DiscountPercentage,
            DiscountAmount = pricing.DiscountAmount,
            DeliveryFee = pricing.DeliveryFee,
            TotalAmount = pricing.TotalAmount,
            OrderItems = orderItems
        };
    }

    /// <summary>
    /// Retrieves filtered, sorted, and server-side paginated orders belonging strictly to the authenticated customer.
    /// Enforces ownership prior to counting, sorting, and pagination.
    /// </summary>
    public async Task<PagedResponse<OrderSummaryResponse>> GetCustomerOrdersAsync(
        Guid userId,
        CustomerOrderFilterRequest filter,
        CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
        {
            throw new UnauthorizedException("Invalid authentication token.");
        }

        ArgumentNullException.ThrowIfNull(filter);

        (OrderQueryCriteria criteria, int pageNumber, int pageSize) = BuildValidatedQueryCriteria(
            fromDate: filter.FromDate,
            toDate: filter.ToDate,
            status: filter.Status,
            orderType: filter.OrderType,
            userId: userId,
            pageNumber: filter.PageNumber,
            pageSize: filter.PageSize,
            sortBy: filter.SortBy,
            sortDirection: filter.SortDirection);

        (IReadOnlyList<OrderSummaryProjection> items, int totalCount) =
            await orderRepository.GetPagedOrdersAsync(criteria, cancellationToken);

        IReadOnlyList<OrderSummaryResponse> mapped = items
            .Select(o => new OrderSummaryResponse(
                Id: o.Id,
                OrderType: o.OrderType,
                Status: o.Status,
                Subtotal: o.Subtotal,
                DiscountPercentage: o.DiscountPercentage,
                DiscountAmount: o.DiscountAmount,
                DeliveryFee: o.DeliveryFee,
                TotalAmount: o.TotalAmount,
                Currency: DefaultCurrency,
                ItemCount: o.ItemCount,
                CreatedAt: o.CreatedAt))
            .ToList();

        return PagedResponse<OrderSummaryResponse>.Create(mapped, pageNumber, pageSize, totalCount);
    }

    /// <summary>
    /// Retrieves full historical order details strictly for the owning customer.
    /// Returns 404 Not Found for nonexistent orders or orders owned by another customer.
    /// </summary>
    public async Task<OrderDetailResponse> GetCustomerOrderByIdAsync(
        Guid orderId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        Order? order = await orderRepository.GetByIdForUserWithDetailsAsync(orderId, userId, cancellationToken);
        if (order is null)
        {
            throw new NotFoundException($"Order with ID '{orderId}' was not found.");
        }

        return MapToDetailResponse(order);
    }

    /// <summary>
    /// Retrieves filtered, sorted, and server-side paginated orders across all customers for administrative review.
    /// </summary>
    public async Task<PagedResponse<AdminOrderSummaryResponse>> GetAllOrdersAsync(
        AdminOrderFilterRequest filter,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(filter);

        if (filter.CustomerId.HasValue && filter.CustomerId.Value == Guid.Empty)
        {
            throw new BadRequestException("CustomerId cannot be an empty GUID.");
        }

        (OrderQueryCriteria criteria, int pageNumber, int pageSize) = BuildValidatedQueryCriteria(
            fromDate: filter.FromDate,
            toDate: filter.ToDate,
            status: filter.Status,
            orderType: filter.OrderType,
            userId: filter.CustomerId,
            pageNumber: filter.PageNumber,
            pageSize: filter.PageSize,
            sortBy: filter.SortBy,
            sortDirection: filter.SortDirection);

        (IReadOnlyList<OrderSummaryProjection> items, int totalCount) =
            await orderRepository.GetPagedOrdersAsync(criteria, cancellationToken);

        IReadOnlyList<AdminOrderSummaryResponse> mapped = items
            .Select(o => new AdminOrderSummaryResponse(
                Id: o.Id,
                UserId: o.UserId,
                CustomerFullName: o.CustomerFullName,
                CustomerEmail: o.CustomerEmail,
                OrderType: o.OrderType,
                Status: o.Status,
                Subtotal: o.Subtotal,
                DiscountPercentage: o.DiscountPercentage,
                DiscountAmount: o.DiscountAmount,
                DeliveryFee: o.DeliveryFee,
                TotalAmount: o.TotalAmount,
                Currency: DefaultCurrency,
                ItemCount: o.ItemCount,
                CreatedAt: o.CreatedAt))
            .ToList();

        return PagedResponse<AdminOrderSummaryResponse>.Create(mapped, pageNumber, pageSize, totalCount);
    }

    /// <summary>
    /// Validates UTC date boundaries, enum filters, allowlisted sort fields/directions, and pagination bounds/overflow
    /// before constructing a strongly typed <see cref="OrderQueryCriteria"/> for the repository.
    /// </summary>
    public static (OrderQueryCriteria Criteria, int PageNumber, int PageSize) BuildValidatedQueryCriteria(
        DateOnly? fromDate,
        DateOnly? toDate,
        OrderStatus? status,
        OrderType? orderType,
        Guid? userId,
        int? pageNumber,
        int? pageSize,
        string? sortBy,
        string? sortDirection)
    {
        (DateTime? fromUtcInclusive, DateTime? toUtcExclusive) =
            UtcDateRangeValidator.ResolveUtcDateRange(fromDate, toDate);

        if (status.HasValue && !Enum.IsDefined(status.Value))
        {
            throw new BadRequestException("A valid OrderStatus filter value is required.");
        }

        if (orderType.HasValue && !Enum.IsDefined(orderType.Value))
        {
            throw new BadRequestException("A valid OrderType filter value is required.");
        }

        int resolvedPageNumber = pageNumber ?? DefaultPageNumber;
        int resolvedPageSize = pageSize ?? DefaultPageSize;

        if (resolvedPageNumber < 1)
        {
            throw new BadRequestException("PageNumber must be greater than zero.");
        }

        if (resolvedPageSize < 1 || resolvedPageSize > MaxPageSize)
        {
            throw new BadRequestException($"PageSize must be between 1 and {MaxPageSize}.");
        }

        int skip;
        try
        {
            skip = checked((resolvedPageNumber - 1) * resolvedPageSize);
        }
        catch (OverflowException)
        {
            throw new BadRequestException("Pagination offset exceeds the supported integer range.");
        }

        OrderSortField resolvedSortBy = ParseSortBy(sortBy);
        bool sortDescending = ParseSortDirectionDescending(sortDirection);

        OrderQueryCriteria criteria = new(
            FromUtcInclusive: fromUtcInclusive,
            ToUtcExclusive: toUtcExclusive,
            Status: status,
            OrderType: orderType,
            UserId: userId,
            SortBy: resolvedSortBy,
            SortDescending: sortDescending,
            Skip: skip,
            Take: resolvedPageSize);

        return (criteria, resolvedPageNumber, resolvedPageSize);
    }

    private static OrderSortField ParseSortBy(string? sortBy)
    {
        if (string.IsNullOrWhiteSpace(sortBy))
        {
            return OrderSortField.CreatedAt;
        }

        string trimmed = sortBy.Trim();
        if (trimmed.Equals("CreatedAt", StringComparison.OrdinalIgnoreCase))
        {
            return OrderSortField.CreatedAt;
        }

        if (trimmed.Equals("TotalAmount", StringComparison.OrdinalIgnoreCase))
        {
            return OrderSortField.TotalAmount;
        }

        if (trimmed.Equals("Status", StringComparison.OrdinalIgnoreCase))
        {
            return OrderSortField.Status;
        }

        if (trimmed.Equals("OrderType", StringComparison.OrdinalIgnoreCase))
        {
            return OrderSortField.OrderType;
        }

        throw new BadRequestException(
            $"Unsupported SortBy value '{trimmed}'. Allowed values are: CreatedAt, TotalAmount, Status, OrderType.");
    }

    private static bool ParseSortDirectionDescending(string? sortDirection)
    {
        if (string.IsNullOrWhiteSpace(sortDirection))
        {
            return true;
        }

        string trimmed = sortDirection.Trim();
        if (trimmed.Equals("Desc", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (trimmed.Equals("Asc", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        throw new BadRequestException(
            $"Unsupported SortDirection value '{trimmed}'. Allowed values are: Asc, Desc.");
    }

    /// <summary>
    /// Retrieves complete historical details of any order by ID for administrative review.
    /// </summary>
    public async Task<OrderDetailResponse> GetOrderByIdForAdminAsync(
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        Order? order = await orderRepository.GetByIdWithDetailsAsync(orderId, cancellationToken);
        if (order is null)
        {
            throw new NotFoundException($"Order with ID '{orderId}' was not found.");
        }

        return MapToDetailResponse(order);
    }

    /// <summary>
    /// Shared validation executed identically by both <see cref="PreviewOrderAsync"/> and <see cref="CreateOrderAsync"/>.
    /// </summary>
    private async Task<(User Customer, string? NormalizedDeliveryAddress, IReadOnlyList<CreateOrderItemRequest> Items)>
        ValidateRequestAndCustomerAsync(
            Guid userId,
            CreateOrderRequest request,
            CancellationToken cancellationToken)
    {
        if (userId == Guid.Empty)
        {
            throw new UnauthorizedException("Invalid authentication token.");
        }

        string? normalizedDeliveryAddress = ValidateOrderHeaderAndNormalizeAddress(request);

        if (request.Items is null || request.Items.Count == 0)
        {
            throw new BadRequestException("An order must contain at least one item.");
        }

        foreach (CreateOrderItemRequest item in request.Items)
        {
            if (item is null)
            {
                throw new BadRequestException("Order items cannot contain null entries.");
            }

            if (item.ProductId == Guid.Empty)
            {
                throw new BadRequestException("Every order item must specify a valid non-empty ProductId.");
            }

            if (item.Quantity <= 0)
            {
                throw new BadRequestException("Order item quantity must be a positive integer greater than zero.");
            }
        }

        User? customer = await userRepository.GetByIdAsync(userId, cancellationToken);
        if (customer is null || !customer.IsActive)
        {
            throw new UnauthorizedException("The authenticated customer account is unavailable or inactive.");
        }

        return (customer, normalizedDeliveryAddress, request.Items);
    }

    /// <summary>
    /// Evaluates every line item through <see cref="IProductCustomizationService"/> and computes order-level
    /// automatic discounts and delivery fee through <see cref="IOrderPricingService"/>.
    /// </summary>
    private (List<ProductCustomizationResponse> Customizations, OrderPricingResult Pricing)
        CalculateItemsAndOrderPricing(
            OrderType orderType,
            IReadOnlyList<CreateOrderItemRequest> requestedItems,
            IReadOnlyDictionary<Guid, Product> productLookup)
    {
        List<ProductCustomizationResponse> customizations = new(requestedItems.Count);
        decimal subtotal = 0m;

        foreach (CreateOrderItemRequest requestedItem in requestedItems)
        {
            if (!productLookup.TryGetValue(requestedItem.ProductId, out Product? product))
            {
                throw new BadRequestException($"Product with ID '{requestedItem.ProductId}' does not exist.");
            }

            if (!ProductAvailabilityRules.IsAvailable(product))
            {
                throw new BadRequestException($"Product '{product.Name}' is currently unavailable for ordering.");
            }

            ProductCustomizationResponse customization = productCustomizationService.CalculateForProduct(
                product,
                new ProductCustomizationRequest
                {
                    Quantity = requestedItem.Quantity,
                    RemovedIngredientIds = requestedItem.RemovedIngredientIds ?? [],
                    AddedIngredientIds = requestedItem.AddedIngredientIds ?? []
                });

            ValidateFitsSqlDecimal(customization.BasePrice, "Product base price");
            ValidateFitsSqlDecimal(customization.TotalRemovalAmount, "Removal amount per unit");
            ValidateFitsSqlDecimal(customization.TotalAdditionAmount, "Addition amount per unit");
            ValidateFitsSqlDecimal(customization.CustomizedUnitPrice, "Customized unit price");
            ValidateFitsSqlDecimal(customization.TotalPrice, "Order item line total");

            try
            {
                checked
                {
                    subtotal = RoundMoney(subtotal + customization.TotalPrice);
                }
            }
            catch (OverflowException)
            {
                throw new BadRequestException("Calculated order subtotal exceeds the maximum supported monetary value.");
            }

            ValidateFitsSqlDecimal(subtotal, "Order subtotal");
            customizations.Add(customization);
        }

        OrderPricingResult pricing = orderPricingService.CalculateOrderPricing(subtotal, orderType);
        return (customizations, pricing);
    }

    private static string? ValidateOrderHeaderAndNormalizeAddress(CreateOrderRequest request)
    {
        if (!Enum.IsDefined(request.OrderType))
        {
            throw new BadRequestException("A valid OrderType (DineIn, Takeaway, or Delivery) is required.");
        }

        if (request.OrderType == OrderType.Delivery)
        {
            string address = request.DeliveryAddress?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(address))
            {
                throw new BadRequestException("Delivery address is required for Delivery orders.");
            }

            if (address.Length > MaxDeliveryAddressLength)
            {
                throw new BadRequestException(
                    $"Delivery address must not exceed {MaxDeliveryAddressLength} characters.");
            }

            return address;
        }

        // Normalize delivery address to null for DineIn and Takeaway so irrelevant addresses are never stored.
        return null;
    }

    private static void ValidateFitsSqlDecimal(decimal value, string fieldName)
    {
        if (value < 0m || value > MaxSqlDecimal18Scale2)
        {
            throw new BadRequestException($"{fieldName} exceeds the supported database monetary precision.");
        }
    }

    private static decimal RoundMoney(decimal value)
    {
        return decimal.Round(value, 2, MidpointRounding.AwayFromZero);
    }

    private static OrderDetailResponse MapToDetailResponse(Order order)
    {
        IReadOnlyList<OrderItemResponse> itemResponses = order.OrderItems
            .Select(item => new OrderItemResponse(
                Id: item.Id,
                ProductId: item.ProductId,
                ProductName: item.ProductNameSnapshot,
                BasePrice: item.BasePriceSnapshot,
                Quantity: item.Quantity,
                RemovalAmountPerUnit: item.RemovalAmountPerUnit,
                AdditionAmountPerUnit: item.AdditionAmountPerUnit,
                UnitPrice: item.UnitPrice,
                LineTotal: item.LineTotal,
                Ingredients: item.OrderItemIngredients
                    .OrderBy(i => i.Action)
                    .ThenBy(i => i.IngredientNameSnapshot)
                    .Select(i => new OrderItemIngredientResponse(
                        IngredientId: i.IngredientId,
                        IngredientName: i.IngredientNameSnapshot,
                        Action: i.Action,
                        PriceDifference: i.PriceDifferenceSnapshot))
                    .ToList()))
            .ToList();

        return new OrderDetailResponse(
            Id: order.Id,
            UserId: order.UserId,
            CustomerFullName: order.User.FullName,
            CustomerEmail: order.User.Email,
            OrderType: order.OrderType,
            Status: order.Status,
            DeliveryAddress: order.DeliveryAddress,
            Subtotal: order.Subtotal,
            DiscountPercentage: order.DiscountPercentage,
            DiscountAmount: order.DiscountAmount,
            DeliveryFee: order.DeliveryFee,
            TotalAmount: order.TotalAmount,
            Currency: DefaultCurrency,
            Items: itemResponses,
            CreatedAt: order.CreatedAt,
            UpdatedAt: order.UpdatedAt);
    }
}
