# QuickBite Database Documentation

## 1. Database Overview

- **Provider**: Microsoft SQL Server (`Microsoft.EntityFrameworkCore.SqlServer 10.0.15`)
- **Development Instance**: `(localdb)\MSSQLLocalDB`
- **Database Name**: `QuickBiteDb`
- **Approach**: EF Core 10 Code-First with Fluent API (`IEntityTypeConfiguration<T>`) colocated inside each entity file in `Api/Domain/Entities/`.
- **Primary Key Strategy**: Client-generated `Guid` (`Guid.CreateVersion7()` in `BaseEntity`, `ValueGeneratedNever()`) to preserve chronological ordering, minimize clustered-index page splits, and avoid exposing sequential business counts.
- **Audit Timestamps**: `BaseEntity.CreatedAt` (`datetime2`, UTC, non-nullable) and `BaseEntity.UpdatedAt` (`datetime2`, UTC, nullable) are populated automatically in `AppDbContext.ApplyAuditTimestamps()` and retain `DateTimeKind.Utc` on read via EF Core value converters.

---

## 2. Entity-Relationship Diagram

```mermaid
erDiagram
    Users {
        uniqueidentifier Id PK
        nvarchar(100) FullName
        nvarchar(256) Email UK
        nvarchar(255) PasswordHash
        nvarchar(20) Role
        bit IsActive
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }

    Categories {
        uniqueidentifier Id PK
        nvarchar(100) Name UK
        nvarchar(500) Description
        bit IsActive
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }

    Ingredients {
        uniqueidentifier Id PK
        nvarchar(100) Name UK
        nvarchar(500) Description
        bit IsActive
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }

    Products {
        uniqueidentifier Id PK
        nvarchar(150) Name
        nvarchar(1000) Description
        decimal(18_2) BasePrice
        uniqueidentifier CategoryId FK
        bit IsActive
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }

    ProductIngredients {
        uniqueidentifier Id PK
        uniqueidentifier ProductId FK
        uniqueidentifier IngredientId FK
        bit IsDefault
        bit IsRequired
        bit CanRemove
        bit CanAdd
        decimal(18_2) RemovalPrice
        decimal(18_2) AdditionPrice
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }

    Orders {
        uniqueidentifier Id PK
        uniqueidentifier UserId FK
        nvarchar(20) OrderType
        nvarchar(20) Status
        nvarchar(500) DeliveryAddress
        decimal(18_2) Subtotal
        decimal(5_2) DiscountPercentage
        decimal(18_2) DiscountAmount
        decimal(18_2) DeliveryFee
        decimal(18_2) TotalAmount
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }

    OrderItems {
        uniqueidentifier Id PK
        uniqueidentifier OrderId FK
        uniqueidentifier ProductId FK
        nvarchar(150) ProductNameSnapshot
        decimal(18_2) BasePriceSnapshot
        int Quantity
        decimal(18_2) RemovalAmountPerUnit
        decimal(18_2) AdditionAmountPerUnit
        decimal(18_2) UnitPrice
        decimal(18_2) LineTotal
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }

    OrderItemIngredients {
        uniqueidentifier Id PK
        uniqueidentifier OrderItemId FK
        uniqueidentifier IngredientId FK
        nvarchar(100) IngredientNameSnapshot
        nvarchar(20) Action
        decimal(18_2) PriceDifferenceSnapshot
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }

    Users ||--o{ Orders : "places (Restrict)"
    Categories ||--o{ Products : "contains (Restrict)"
    Products ||--o{ ProductIngredients : "configures (Cascade)"
    Ingredients ||--o{ ProductIngredients : "used in (Restrict)"
    Orders ||--o{ OrderItems : "contains (Cascade)"
    Products ||--o{ OrderItems : "referenced by (Restrict)"
    OrderItems ||--o{ OrderItemIngredients : "customizes (Cascade)"
    Ingredients ||--o{ OrderItemIngredients : "snapshot of (Restrict)"
```

---

## 3. Entities, Actual Columns, Types & Constraints

### 3.1 `Users` (`Api/Domain/Entities/User.cs`)
| Column | SQL Type | Nullable | Constraints / Notes |
| :--- | :--- | :---: | :--- |
| `Id` | `uniqueidentifier` | No | `PK`, `Guid.CreateVersion7()` |
| `FullName` | `nvarchar(100)` | No | Trimmed display name |
| `Email` | `nvarchar(256)` | No | Normalized lowercase; unique index `IX_Users_Email` |
| `PasswordHash` | `nvarchar(255)` | No | Salted BCrypt hash (never returned in API responses) |
| `Role` | `nvarchar(20)` | No | Enum string: `Customer`, `Admin` |
| `IsActive` | `bit` | No | Default `true` |
| `CreatedAt` | `datetime2` | No | UTC |
| `UpdatedAt` | `datetime2` | Yes | UTC |

### 3.2 `Categories` (`Api/Domain/Entities/Category.cs`)
| Column | SQL Type | Nullable | Constraints / Notes |
| :--- | :--- | :---: | :--- |
| `Id` | `uniqueidentifier` | No | `PK` |
| `Name` | `nvarchar(100)` | No | `SQL_Latin1_General_CP1_CI_AS`; unique index `IX_Categories_Name` |
| `Description` | `nvarchar(500)` | Yes | Optional |
| `IsActive` | `bit` | No | Default `true`; indexed `IX_Categories_IsActive` |
| `CreatedAt` | `datetime2` | No | UTC |
| `UpdatedAt` | `datetime2` | Yes | UTC |

### 3.3 `Ingredients` (`Api/Domain/Entities/Ingredient.cs`)
| Column | SQL Type | Nullable | Constraints / Notes |
| :--- | :--- | :---: | :--- |
| `Id` | `uniqueidentifier` | No | `PK` |
| `Name` | `nvarchar(100)` | No | `SQL_Latin1_General_CP1_CI_AS`; unique index `IX_Ingredients_Name` |
| `Description` | `nvarchar(500)` | Yes | Optional |
| `IsActive` | `bit` | No | Default `true`; indexed `IX_Ingredients_IsActive` |
| `CreatedAt` | `datetime2` | No | UTC |
| `UpdatedAt` | `datetime2` | Yes | UTC |

### 3.4 `Products` (`Api/Domain/Entities/Product.cs`)
| Column | SQL Type | Nullable | Constraints / Notes |
| :--- | :--- | :---: | :--- |
| `Id` | `uniqueidentifier` | No | `PK` |
| `Name` | `nvarchar(150)` | No | `SQL_Latin1_General_CP1_CI_AS`; unique per category `IX_Products_CategoryId_Name` |
| `Description` | `nvarchar(1000)` | Yes | Optional |
| `BasePrice` | `decimal(18,2)` | No | `CK_Products_BasePrice_NonNegative` (`>= 0`) |
| `CategoryId` | `uniqueidentifier` | No | `FK -> Categories(Id)` (`NO_ACTION`/Restrict); indexed `IX_Products_CategoryId` |
| `IsActive` | `bit` | No | Default `false` (`ValueGeneratedNever`); indexed `IX_Products_IsActive` |
| `CreatedAt` | `datetime2` | No | UTC |
| `UpdatedAt` | `datetime2` | Yes | UTC |

### 3.5 `ProductIngredients` (`Api/Domain/Entities/ProductIngredient.cs`)
| Column | SQL Type | Nullable | Constraints / Notes |
| :--- | :--- | :---: | :--- |
| `Id` | `uniqueidentifier` | No | `PK` |
| `ProductId` | `uniqueidentifier` | No | `FK -> Products(Id)` (`CASCADE`) |
| `IngredientId` | `uniqueidentifier` | No | `FK -> Ingredients(Id)` (`NO_ACTION`/Restrict) |
| `IsDefault` | `bit` | No | Included in standard product |
| `IsRequired` | `bit` | No | Mandatory (must be default, cannot be removable) |
| `CanRemove` | `bit` | No | Customer may remove when default & not required |
| `CanAdd` | `bit` | No | Customer may add an extra portion |
| `RemovalPrice` | `decimal(18,2)` | No | `CK_ProductIngredients_RemovalPrice_NonNegative` (`>= 0`) |
| `AdditionPrice` | `decimal(18,2)` | No | `CK_ProductIngredients_AdditionPrice_NonNegative` (`>= 0`) |
| `CreatedAt` | `datetime2` | No | UTC |
| `UpdatedAt` | `datetime2` | Yes | UTC |
| *(Unique Index)* | — | — | `IX_ProductIngredients_ProductId_IngredientId` (`ProductId, IngredientId`) |

### 3.6 `Orders` (`Api/Domain/Entities/Order.cs`)
| Column | SQL Type | Nullable | Constraints / Notes |
| :--- | :--- | :---: | :--- |
| `Id` | `uniqueidentifier` | No | `PK` |
| `UserId` | `uniqueidentifier` | No | `FK -> Users(Id)` (`NO_ACTION`/Restrict) |
| `OrderType` | `nvarchar(20)` | No | Enum string: `DineIn`, `Takeaway`, `Delivery` |
| `Status` | `nvarchar(20)` | No | Enum string: `Pending`, `Confirmed`, `Preparing`, `Ready`, `Completed`, `Cancelled` |
| `DeliveryAddress` | `nvarchar(500)` | Yes | Required for `Delivery`; `NULL` for `DineIn` and `Takeaway` |
| `Subtotal` | `decimal(18,2)` | No | `CK_Orders_Subtotal_NonNegative` (`>= 0`) |
| `DiscountPercentage` | `decimal(5,2)` | No | `CK_Orders_DiscountPercentage_Range` (`0..100`) |
| `DiscountAmount` | `decimal(18,2)` | No | `CK_Orders_DiscountAmount_NonNegative` (`>= 0`) |
| `DeliveryFee` | `decimal(18,2)` | No | `CK_Orders_DeliveryFee_NonNegative` (`>= 0`) |
| `TotalAmount` | `decimal(18,2)` | No | `CK_Orders_TotalAmount_NonNegative` (`>= 0`) |
| `CreatedAt` | `datetime2` | No | UTC |
| `UpdatedAt` | `datetime2` | Yes | UTC |

### 3.7 `OrderItems` (`Api/Domain/Entities/OrderItem.cs`)
| Column | SQL Type | Nullable | Constraints / Notes |
| :--- | :--- | :---: | :--- |
| `Id` | `uniqueidentifier` | No | `PK` |
| `OrderId` | `uniqueidentifier` | No | `FK -> Orders(Id)` (`CASCADE`); indexed `IX_OrderItems_OrderId` |
| `ProductId` | `uniqueidentifier` | No | `FK -> Products(Id)` (`NO_ACTION`/Restrict); non-unique index `IX_OrderItems_ProductId` (allows same product multiple lines with different customizations) |
| `ProductNameSnapshot` | `nvarchar(150)` | No | Captured product name at ordering time |
| `BasePriceSnapshot` | `decimal(18,2)` | No | `CK_OrderItems_BasePriceSnapshot_NonNegative` |
| `Quantity` | `int` | No | `CK_OrderItems_Quantity_Positive` (`> 0`) |
| `RemovalAmountPerUnit` | `decimal(18,2)` | No | `CK_OrderItems_RemovalAmountPerUnit_NonNegative` |
| `AdditionAmountPerUnit` | `decimal(18,2)` | No | `CK_OrderItems_AdditionAmountPerUnit_NonNegative` |
| `UnitPrice` | `decimal(18,2)` | No | `CK_OrderItems_UnitPrice_NonNegative` |
| `LineTotal` | `decimal(18,2)` | No | `CK_OrderItems_LineTotal_NonNegative` |
| `CreatedAt` | `datetime2` | No | UTC |
| `UpdatedAt` | `datetime2` | Yes | UTC |

### 3.8 `OrderItemIngredients` (`Api/Domain/Entities/OrderItemIngredient.cs`)
| Column | SQL Type | Nullable | Constraints / Notes |
| :--- | :--- | :---: | :--- |
| `Id` | `uniqueidentifier` | No | `PK` |
| `OrderItemId` | `uniqueidentifier` | No | `FK -> OrderItems(Id)` (`CASCADE`) |
| `IngredientId` | `uniqueidentifier` | No | `FK -> Ingredients(Id)` (`NO_ACTION`/Restrict) |
| `IngredientNameSnapshot` | `nvarchar(100)` | No | Captured ingredient name at ordering time |
| `Action` | `nvarchar(20)` | No | Enum string: `Added`, `Removed` |
| `PriceDifferenceSnapshot` | `decimal(18,2)` | No | `CK_OrderItemIngredients_PriceDifferenceSnapshot_NonNegative` (`>= 0`) |
| `CreatedAt` | `datetime2` | No | UTC |
| `UpdatedAt` | `datetime2` | Yes | UTC |
| *(Unique Index)* | — | — | `IX_OrderItemIngredients_OrderItemId_IngredientId` (`OrderItemId, IngredientId`) |

---

## 4. Indexes Summary

| Table | Index Name | Columns | Unique | Purpose |
| :--- | :--- | :--- | :---: | :--- |
| `Users` | `IX_Users_Email` | `Email` | Yes | Login lookup & concurrent duplicate registration guard |
| `Categories` | `IX_Categories_Name` | `Name` | Yes | Case-insensitive uniqueness |
| `Categories` | `IX_Categories_IsActive` | `IsActive` | No | Public active category filtering |
| `Ingredients` | `IX_Ingredients_Name` | `Name` | Yes | Case-insensitive uniqueness |
| `Ingredients` | `IX_Ingredients_IsActive` | `IsActive` | No | Active/inactive filtering |
| `Products` | `IX_Products_CategoryId_Name` | `CategoryId, Name` | Yes | Per-category case-insensitive product uniqueness |
| `Products` | `IX_Products_CategoryId` | `CategoryId` | No | Category-to-product queries |
| `Products` | `IX_Products_IsActive` | `IsActive` | No | Storefront availability queries |
| `ProductIngredients` | `IX_ProductIngredients_ProductId_IngredientId` | `ProductId, IngredientId` | Yes | Prevents duplicate ingredient configuration per product |
| `Orders` | `IX_Orders_UserId_CreatedAt` | `UserId, CreatedAt` | No | Customer order history, date range & chronological sort |
| `Orders` | `IX_Orders_Status_CreatedAt` | `Status, CreatedAt` | No | Admin status filtering & sales summary / top-selling reports |
| `Orders` | `IX_Orders_OrderType_CreatedAt` | `OrderType, CreatedAt` | No | Admin fulfillment-type filtering & chronological sort |
| `Orders` | `IX_Orders_CreatedAt` | `CreatedAt` | No | Unfiltered chronological pagination & date range reports |
| `OrderItems` | `IX_OrderItems_OrderId` | `OrderId` | No | Fast order detail line loading |
| `OrderItems` | `IX_OrderItems_ProductId` | `ProductId` | No | Top 5 best-selling product SQL aggregation (`GROUP BY ProductId`) |
| `OrderItemIngredients` | `IX_OrderItemIngredients_OrderItemId_IngredientId` | `OrderItemId, IngredientId` | Yes | Prevents duplicate modification per line item |
| `OrderItemIngredients` | `IX_OrderItemIngredients_IngredientId` | `IngredientId` | No | Foreign key lookup |

---

## 5. Migration Strategy

All schema evolution uses incremental, reversible EF Core Code-First migrations stored in `Api/Persistence/Migrations/` (`EnsureCreated()` is never used):

1. `20261128065617_InitialCreate` — `Users`
2. `20261128071126_AddCategories` — `Categories`
3. `20261128071845_AddIngredients` — `Ingredients`
4. `20261128073100_AddProductsAndProductIngredients` — `Products`, `ProductIngredients`
5. `20261128075434_AddOrders` — `Orders`, `OrderItems`, `OrderItemIngredients`
6. `20261128084231_OptimizeOrderQueries` — Composite left-prefix indexes on `Orders`

---

## 6. Historical Price Snapshot Strategy

- Orders persist `Subtotal`, `DiscountPercentage`, `DiscountAmount`, `DeliveryFee`, and `TotalAmount`.
- `OrderItems` persists `ProductNameSnapshot`, `BasePriceSnapshot`, `RemovalAmountPerUnit`, `AdditionAmountPerUnit`, `UnitPrice`, and `LineTotal`.
- `OrderItemIngredients` references `IngredientId` directly (not `ProductIngredientId`) and stores `IngredientNameSnapshot`, `Action`, and non-negative `PriceDifferenceSnapshot`.
- Menu entities use soft deactivation (`IsActive = false`) and `DeleteBehavior.Restrict` FKs, so later menu renames, price updates, or deactivations **never** mutate historical orders or past sales reports.

---

## 7. Transaction & Order Status Concurrency Strategy

- **Order Creation**: `OrderRepository.ExecuteInRepeatableReadTransactionAsync` wraps product loading, customization validation, pricing, and aggregate `SaveChangesAsync()` inside `IsolationLevel.RepeatableRead`. Any invalid line rolls back the entire transaction so zero partial rows are ever committed.
- **Order Status Updates**: `OrderRepository.TryUpdateStatusAsync` executes an atomic SQL conditional update (`UPDATE Orders SET Status = @newStatus, UpdatedAt = @utc WHERE Id = @orderId AND Status = @expectedStatus [AND UserId = @userId]`). Under concurrent requests (e.g., Admin confirm vs Customer cancel on a `Pending` order), SQL Server row-level locking guarantees exactly one succeeds (`1` row affected -> `200 OK`) while stale concurrent requests receive `0` rows affected -> `409 Conflict`.
