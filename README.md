# QuickBite — Fast Food Ordering REST API (Phase 01)

## 1. Project Overview

**QuickBite** is a fast food restaurant ordering and menu management REST API built with **.NET 10** and **C# 14**.

**Phase 01** delivers the clean architectural foundation and complete user authentication/authorization system:
- Customer self-registration and credential login.
- BCrypt password hashing with UTF-8 byte-length validation.
- Signed JWT Bearer authentication and strict token validation.
- Role-based authorization (`Customer` and `Admin`) with idempotent Admin seeding.
- Centralized RFC 7807 `ProblemDetails` error handling.
- ASP.NET Core OpenAPI + Scalar interactive documentation (`/scalar/v1`).

> **Scope note**: Business modules (Categories, Ingredients, Products, Orders, Discounts, Delivery, Reports) are intentionally excluded from Phase 01 and will be implemented in subsequent phases.

---

## 2. Technology Stack

| Component | Technology / Version |
| :--- | :--- |
| **Runtime & SDK** | `.NET 10` (`net10.0`, pinned via `global.json` to SDK `10.0.404`) |
| **Language** | `C# 14` |
| **Solution Format** | `.slnx` (`QuickBite.slnx`) |
| **Web Framework** | ASP.NET Core Web API (Controllers) |
| **ORM & Database** | Entity Framework Core `10.0.15` + MS SQL Server (`MSSQLLocalDB`, database `QuickBiteDb`) |
| **Password Hashing** | `BCrypt.Net-Next` `4.2.0` (work factor `12`) |
| **Authentication** | `Microsoft.AspNetCore.Authentication.JwtBearer` `10.0.15` |
| **API Documentation** | `Microsoft.AspNetCore.OpenApi` `10.0.15` + `Scalar.AspNetCore` `2.21.0` |

---

## 3. Architecture Explanation

QuickBite uses a single ASP.NET Core Web API project (`Api/Api.csproj`) structured with a **folder-based layered architecture**:

```text
QuickBite.slnx
global.json
.gitignore
README.md
Api/
├── Api.csproj
├── GlobalUsing.cs
├── Program.cs
├── appsettings.json
├── appsettings.Development.json
├── Application/
│   ├── Controllers/          # Thin HTTP controllers (never access AppDbContext directly)
│   ├── DTOs/
│   │   ├── Auth/             # Immutable record request/response DTOs
│   │   └── Users/
│   ├── Interfaces/           # Service contracts (IAuthService)
│   └── Services/             # Business logic & validation rules (AuthService)
├── Domain/
│   ├── BaseEntity.cs         # Abstract entity with Guid Id (UUIDv7) + UTC CreatedAt/UpdatedAt
│   ├── Entities/             # Domain entities + colocated IEntityTypeConfiguration<T>
│   └── Enums/                # UserRole (Customer, Admin)
├── Persistence/
│   ├── AppDbContext.cs       # EF Core DbContext + automatic UTC audit timestamps
│   ├── Migrations/           # EF Core Code First migrations (InitialCreate)
│   └── Repositories/
│       ├── Interfaces/       # IGenericRepository<T>, IUserRepository
│       └── Implementations/  # GenericRepository<T>, UserRepository
└── Infrastructure/
    ├── Authentication/       # JwtSettings, IJwtTokenService, JwtTokenService
    ├── Security/             # IPasswordHasher, BCryptPasswordHasher
    └── Configuration/        # AdminSeeder, Options validation, GlobalExceptionHandler, OpenAPI
```

---

## 4. Configuration & Secret Management

Committed `Api/appsettings.json` and `Api/appsettings.Development.json` contain **placeholders only**. Real credentials are **never** hardcoded in C# code or committed to Git.

Required settings are validated at startup (`ValidateOnStart()`); missing, placeholder, or weak values prevent the application from starting.

### Option A: .NET User Secrets (Recommended for Local Development)

Run the following Windows PowerShell commands from the workspace root (`Fast Food Ordering API`):

```powershell
# 1. Set SQL Server LocalDB connection string
dotnet user-secrets --project Api/Api.csproj set "ConnectionStrings:DefaultConnection" "Server=(localdb)\MSSQLLocalDB;Database=QuickBiteDb;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True"

# 2. Generate and store a strong 256-bit+ JWT signing key
$bytes = New-Object byte[] 48
[System.Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
dotnet user-secrets --project Api/Api.csproj set "JwtSettings:SecretKey" ([Convert]::ToBase64String($bytes))

# 3. Configure initial Admin seed credentials
dotnet user-secrets --project Api/Api.csproj set "AdminSeedSettings:Email" "admin@quickbite.local"
dotnet user-secrets --project Api/Api.csproj set "AdminSeedSettings:Password" "YourStrongAdminPassword123!"
dotnet user-secrets --project Api/Api.csproj set "AdminSeedSettings:FullName" "QuickBite System Administrator"
```

### Option B: Git-Ignored Local Override (`Api/appsettings.Local.json`)

You may alternatively create `Api/appsettings.Local.json` (already excluded by `.gitignore`) or supply environment variables (`ConnectionStrings__DefaultConnection`, `JwtSettings__SecretKey`, `AdminSeedSettings__Password`).

---

## 5. SQL Server Setup Instructions

Development uses **MS SQL Server LocalDB (`MSSQLLocalDB`)** with database name **`QuickBiteDb`**.

Check and start LocalDB in Windows PowerShell:

```powershell
sqllocaldb info
sqllocaldb start MSSQLLocalDB
```

> EF Core Code First migrations manage the database schema. `EnsureCreated` is never used.

---

## 6. Windows PowerShell Commands (Restore, Build & Migrations)

Run all commands from the workspace root (`Fast Food Ordering API`):

```powershell
# Restore NuGet packages
dotnet restore QuickBite.slnx

# Build the solution
dotnet build QuickBite.slnx

# Install dotnet-ef globally (if not already installed)
dotnet tool install --global dotnet-ef --version 10.0.15

# Or update an existing dotnet-ef installation
dotnet tool update --global dotnet-ef --version 10.0.15

# Create the initial migration (already created in Phase 01)
dotnet ef migrations add InitialCreate --project Api/Api.csproj --startup-project Api/Api.csproj --output-dir Persistence/Migrations

# Apply migrations to QuickBiteDb
dotnet ef database update --project Api/Api.csproj --startup-project Api/Api.csproj
```

---

## 7. Application Startup Commands

Start the API in Development mode using Windows PowerShell:

```powershell
# HTTP profile (http://localhost:5180)
dotnet run --project Api/Api.csproj --launch-profile http

# HTTPS profile (https://localhost:7180; http://localhost:5180)
dotnet run --project Api/Api.csproj --launch-profile https
```

---

## 8. Scalar API Documentation

When running in the **Development** environment:

- **Scalar UI**: `http://localhost:5180/scalar/v1` (or `https://localhost:7180/scalar/v1`)
- **OpenAPI v1 JSON**: `http://localhost:5180/openapi/v1.json`

Scalar is configured with the OpenAPI **Bearer (JWT)** security scheme so protected endpoints can be tested interactively. Swagger UI is intentionally not installed.

---

## 9. Authentication Testing Instructions

1. Open `/scalar/v1` in your browser while the API is running.
2. Call **`POST /api/auth/register`** to create a new `Customer` account (`201 Created`).
3. Call **`POST /api/auth/login`** with your customer email/password (or the seeded Admin credentials) to obtain an `accessToken` (`200 OK`).
4. In Scalar's **Authentication / Bearer** field, paste the `accessToken` value.
5. Call **`GET /api/auth/me`** to retrieve the authenticated user's safe profile (`200 OK`).
6. Test role-based authorization using the **temporary development test endpoints**:
   - **`GET /api/auth/customer-test`** — `200 OK` for `Customer`, `403 Forbidden` for `Admin`, `401 Unauthorized` when unauthenticated.
   - **`GET /api/auth/admin-test`** — `200 OK` for `Admin`, `403 Forbidden` for `Customer`, `401 Unauthorized` when unauthenticated.

---

## 10. Example Request JSON Bodies

### `POST /api/auth/register`

```json
{
  "fullName": "Aysel Mammadova",
  "email": "aysel.mammadova@example.com",
  "password": "StrongPassword123!",
  "confirmPassword": "StrongPassword123!"
}
```

### `POST /api/auth/login`

```json
{
  "email": "aysel.mammadova@example.com",
  "password": "StrongPassword123!"
}
```

### Protected Endpoints (`GET /api/auth/me`, `GET /api/auth/customer-test`, `GET /api/auth/admin-test`)

```http
Authorization: Bearer <your-jwt-access-token>
```

---

## 11. Security Notes

- **BCrypt Hashing**: Passwords are hashed using BCrypt (work factor `12`). Passwords shorter than 8 characters or longer than 72 UTF-8 bytes (BCrypt's maximum non-truncated input size) are rejected.
- **Mass Assignment Protection**: Registration ignores client-supplied roles or status fields and always creates active `Customer` accounts.
- **No Account Enumeration**: `POST /api/auth/login` returns the same generic `401 Unauthorized` error (`"Invalid email or password."`) for unknown emails, wrong passwords, and inactive accounts.
- **IDOR Prevention**: `GET /api/auth/me` extracts the user ID solely from validated JWT claims (`sub`) and re-verifies account active status against the database.
- **Race-Condition Safe Email Uniqueness**: Enforced in both `AuthService` and SQL Server unique index `IX_Users_Email` (`409 Conflict`).
- **Safe Responses & Error Handling**: `PasswordHash` is never returned in any DTO; centralized `GlobalExceptionHandler` returns RFC 7807 `ProblemDetails` without exposing stack traces or database internals.
- **Secret Hygiene**: `.gitignore` excludes local secret override files; secrets are never logged.

---

## 12. Phase 01 Completion Checklist

- [x] `.NET 10` (`net10.0`), `C# 14`, `global.json`, and `QuickBite.slnx` configured
- [x] Folder-based layered architecture created without extra class libraries
- [x] `BaseEntity` (`Guid` UUIDv7, automatic UTC `CreatedAt`/`UpdatedAt`) implemented
- [x] `User` entity, `UserRole` enum, and colocated `UserConfiguration` (`IX_Users_Email`) implemented
- [x] `AppDbContext`, `IGenericRepository<T>`, `GenericRepository<T>`, `IUserRepository`, and `UserRepository` implemented
- [x] `BCryptPasswordHasher` (work factor `12`, 72-byte UTF-8 check) and `JwtTokenService` implemented
- [x] `POST /api/auth/register`, `POST /api/auth/login`, `GET /api/auth/me` implemented
- [x] Temporary role test endpoints `GET /api/auth/customer-test` and `GET /api/auth/admin-test` implemented
- [x] Idempotent `AdminSeeder` via `AdminSeederHostedService` implemented
- [x] Centralized `ProblemDetails` error handling (`GlobalExceptionHandler` + JWT `401`/`403` events) implemented
- [x] ASP.NET Core OpenAPI + Scalar (`/scalar/v1`) with Bearer authentication configured
- [x] `InitialCreate` EF Core migration created and applied to SQL Server LocalDB (`QuickBiteDb`)
- [x] Automated end-to-end verification executed and passed (`18/18`)


---

## Phase 02: Category Management

### 1. Phase 02 Overview

**Phase 02** extends QuickBite with full **Category Management** while preserving all Phase 01 authentication, authorization, and database records:
- Public read-only endpoints for anonymous visitors and customers to browse active menu categories.
- Admin-only CRUD and soft activation/deactivation endpoints protected by JWT + `Admin` role authorization.
- Case-insensitive unique category names enforced in both `CategoryService` and SQL Server (`IX_Categories_Name`).

---

### 2. Category Entity Design

Defined in `Api/Domain/Entities/Category.cs` (including colocated `CategoryConfiguration : IEntityTypeConfiguration<Category>`), inheriting from `BaseEntity`:

| Column | SQL Type | Constraints / Indexes |
| :--- | :--- | :--- |
| `Id` | `uniqueidentifier` | Primary Key (`ValueGeneratedNever`, server-generated UUIDv7) |
| `Name` | `nvarchar(100)` | Required, Collation `SQL_Latin1_General_CP1_CI_AS`, Unique Index `IX_Categories_Name` |
| `Description` | `nvarchar(500)` | Nullable |
| `IsActive` | `bit` | Required, Default `true`, Index `IX_Categories_IsActive` |
| `CreatedAt` | `datetime2` | Required (UTC, managed by `AppDbContext`) |
| `UpdatedAt` | `datetime2` | Nullable (UTC, managed by `AppDbContext`) |

Table name: **`Categories`**.

---

### 3. Category Business Rules

- **Creation**: `Name` is required, trimmed, non-blank, max `100` chars; `Description` is optional, trimmed (`null` if blank), max `500` chars; case-insensitive uniqueness enforced (`409 Conflict` including SQL Server error `2601`/`2627`); new categories default to `IsActive = true` with server-generated `Guid` IDs; clients cannot supply `Id`, `IsActive`, `CreatedAt`, or `UpdatedAt`.
- **Update**: Category must exist (`404 Not Found`); validates `Name`/`Description`; allows saving without changing its own name while blocking case-insensitive duplicates against other categories (`409 Conflict`); updates UTC `UpdatedAt`.
- **Deactivation & Activation**: Soft-delete only (`IsActive = false` / `true`) via dedicated `PATCH` endpoints (`204 No Content`), idempotent on repeated calls, returns `404 Not Found` for nonexistent IDs. Deactivated categories immediately disappear from public endpoints (`GET /api/categories` and `GET /api/categories/{id}` -> `404`) while remaining visible to Admins.

---

### 4. Category Endpoint Documentation

| Method | Route | Access | Status Codes | Description |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/api/categories` | Public (`[AllowAnonymous]`) | `200` | Returns active categories ordered by name |
| `GET` | `/api/categories/{id}` | Public (`[AllowAnonymous]`) | `200`, `404` | Returns a single active category (`404` if inactive or missing) |
| `GET` | `/api/admin/categories` | Admin (`[Authorize(Roles = "Admin")]`) | `200`, `401`, `403` | Returns all categories (active and inactive) |
| `GET` | `/api/admin/categories/{id}` | Admin | `200`, `401`, `403`, `404` | Returns any category by ID |
| `POST` | `/api/admin/categories` | Admin | `201`, `400`, `401`, `403`, `409` | Creates a new active category |
| `PUT` | `/api/admin/categories/{id}` | Admin | `200`, `400`, `401`, `403`, `404`, `409` | Updates an existing category |
| `PATCH` | `/api/admin/categories/{id}/deactivate` | Admin | `204`, `401`, `403`, `404` | Soft-deactivates a category (idempotent) |
| `PATCH` | `/api/admin/categories/{id}/activate` | Admin | `204`, `401`, `403`, `404` | Reactivates a category (idempotent) |

---

### 5. Example Category JSON Requests

#### `POST /api/admin/categories`

```json
{
  "name": "Burgers",
  "description": "Flame-grilled beef and chicken burgers."
}
```

#### `PUT /api/admin/categories/{id}`

```json
{
  "name": "Signature Burgers",
  "description": "Chef-crafted flame-grilled burgers."
}
```

---

### 6. Phase 02 Migration Commands (Windows PowerShell)

```powershell
# Create Category migration (already created as 20261128071126_AddCategories)
dotnet ef migrations add AddCategories --project Api/Api.csproj --startup-project Api/Api.csproj --output-dir Persistence/Migrations

# Apply pending migrations to QuickBiteDb without touching existing user records
dotnet ef database update --project Api/Api.csproj --startup-project Api/Api.csproj
```

---

### 7. Scalar Testing Instructions for Categories

1. Start the API (`dotnet run --project Api/Api.csproj --launch-profile http`) and open `http://localhost:5180/scalar/v1`.
2. Test `GET /api/categories` without a token to verify anonymous public access (`200 OK`).
3. Login as Admin via `POST /api/auth/login` and paste the JWT `accessToken` into Scalar's **Bearer** authentication box.
4. Test `POST /api/admin/categories`, `GET /api/admin/categories`, `PUT /api/admin/categories/{id}`, `PATCH /api/admin/categories/{id}/deactivate`, and `PATCH /api/admin/categories/{id}/activate`.
5. Login as a `Customer` and confirm `/api/admin/categories` returns `403 Forbidden`.

---

### 8. Phase 02 Automated Test Results

All **22/22** required verification scenarios were executed against the compiled API and `QuickBiteDb` SQL Server database:
- **PASSED**: `22 / 22` (Build `0 Warning / 0 Error`, `AddCategories` migration created & applied, Public GET active categories, Admin CRUD + activate/deactivate, hidden deactivated categories on public endpoints, visible inactive categories for Admin, exact & case-insensitive `409 Conflict`, blank/whitespace/>100 name & >500 description `400 Bad Request`, nonexistent ID `404 Not Found`, unauthenticated `401`, Customer `403`, Phase 01 Register/Login/Me intact, existing user records unchanged, Scalar/OpenAPI verified).
- **FAILED**: `0` | **BLOCKED**: `0`.

---

### 9. Future Product Relationship Requirements

In the upcoming **Product Management** phase:
- Each `Product` will reference a `Category` via a required `CategoryId` foreign key (`Category 1 : N Products`) configured with `DeleteBehavior.Restrict` so categories referenced by products cannot be physically deleted.
- Soft-deactivating a category (`IsActive = false`) preserves historical product and order references while hiding that category (and optionally its public listing) from storefront endpoints.
- New products will only be assignable to active categories.


---

## Phase 03: Ingredient Management

### 1. Phase 03 Overview

**Phase 03** adds Admin-only **Ingredient Management** to QuickBite while preserving all Phase 01 (Authentication & Authorization) and Phase 02 (Category Management) functionality and existing database records:
- Create, retrieve (all, active-only, inactive-only, or by ID), update, activate, and soft-deactivate ingredients.
- Strict Admin-only role authorization on all `/api/admin/ingredients` endpoints.
- Case-insensitive unique ingredient names enforced in both `IngredientService` and SQL Server (`IX_Ingredients_Name`).
- Intentionally omits global pricing and customization flags from `Ingredient` so each product can configure its own pricing/rules in the future `ProductIngredient` entity.

---

### 2. Ingredient Entity Design

Defined in `Api/Domain/Entities/Ingredient.cs` (including colocated `IngredientConfiguration : IEntityTypeConfiguration<Ingredient>`), inheriting from `BaseEntity`:

| Column | SQL Type | Constraints / Indexes |
| :--- | :--- | :--- |
| `Id` | `uniqueidentifier` | Primary Key (`ValueGeneratedNever`, server-generated UUIDv7) |
| `Name` | `nvarchar(100)` | Required, Collation `SQL_Latin1_General_CP1_CI_AS`, Unique Index `IX_Ingredients_Name` |
| `Description` | `nvarchar(500)` | Nullable |
| `IsActive` | `bit` | Required, Default `true`, Index `IX_Ingredients_IsActive` |
| `CreatedAt` | `datetime2` | Required (UTC, managed by `AppDbContext`) |
| `UpdatedAt` | `datetime2` | Nullable (UTC, managed by `AppDbContext`) |

Table name: **`Ingredients`**.

---

### 3. Ingredient Business Rules

- **Creation**: `Name` is required, trimmed, non-blank, max `100` chars; `Description` is optional, trimmed (`null` if blank), max `500` chars; case-insensitive uniqueness enforced (`409 Conflict` including SQL Server error `2601`/`2627`); new ingredients default to `IsActive = true` with server-generated `Guid` IDs; clients cannot supply `Id`, `IsActive`, `CreatedAt`, or `UpdatedAt`.
- **Update**: Ingredient must exist (`404 Not Found`); validates `Name`/`Description`; allows saving without changing its own name while blocking case-insensitive duplicates against other ingredients (`409 Conflict`); updates UTC `UpdatedAt`.
- **Deactivation & Activation**: Admin-only soft-delete (`IsActive = false` / `true`) via dedicated `PATCH` endpoints (`204 No Content`), idempotent on repeated calls, returns `404 Not Found` for nonexistent IDs. Ingredients are never physically deleted so future orders preserve historical references.

---

### 4. Ingredient Endpoint Documentation

All endpoints are hosted in `IngredientController` and strictly protected by `[Authorize(Roles = "Admin")]`:

| Method | Route | Access | Status Codes | Description |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/api/admin/ingredients?isActive={bool?}` | Admin | `200`, `401`, `403` | Returns all ingredients, with optional `?isActive=true` / `?isActive=false` filter |
| `GET` | `/api/admin/ingredients/{id}` | Admin | `200`, `401`, `403`, `404` | Returns details for a specific ingredient |
| `POST` | `/api/admin/ingredients` | Admin | `201`, `400`, `401`, `403`, `409` | Creates a new active ingredient |
| `PUT` | `/api/admin/ingredients/{id}` | Admin | `200`, `400`, `401`, `403`, `404`, `409` | Updates an existing ingredient |
| `PATCH` | `/api/admin/ingredients/{id}/activate` | Admin | `204`, `401`, `403`, `404` | Reactivates an ingredient (idempotent) |
| `PATCH` | `/api/admin/ingredients/{id}/deactivate` | Admin | `204`, `401`, `403`, `404` | Soft-deactivates an ingredient (idempotent) |

---

### 5. Example Ingredient JSON Requests

#### `POST /api/admin/ingredients`

```json
{
  "name": "Cheese",
  "description": "Aged cheddar slice"
}
```

#### `PUT /api/admin/ingredients/{id}`

```json
{
  "name": "Cheddar Cheese",
  "description": "Melted sharp cheddar slice"
}
```

---

### 6. Phase 03 Migration Commands (Windows PowerShell)

```powershell
# Create Ingredient migration (already created as 20261128071845_AddIngredients)
dotnet ef migrations add AddIngredients --project Api/Api.csproj --startup-project Api/Api.csproj --output-dir Persistence/Migrations

# Apply pending migrations to QuickBiteDb while preserving Users and Categories
dotnet ef database update --project Api/Api.csproj --startup-project Api/Api.csproj
```

---

### 7. Scalar Testing Instructions for Ingredients

1. Start the API (`dotnet run --project Api/Api.csproj --launch-profile http`) and open `http://localhost:5180/scalar/v1`.
2. Authenticate as Admin via `POST /api/auth/login` and paste the JWT `accessToken` into Scalar's **Bearer** authentication field.
3. Test `POST /api/admin/ingredients`, `GET /api/admin/ingredients`, `GET /api/admin/ingredients?isActive=true`, `GET /api/admin/ingredients?isActive=false`, `GET /api/admin/ingredients/{id}`, `PUT /api/admin/ingredients/{id}`, `PATCH /api/admin/ingredients/{id}/deactivate`, and `PATCH /api/admin/ingredients/{id}/activate`.
4. Verify that unauthenticated requests return `401 Unauthorized` and `Customer` tokens return `403 Forbidden`.

---

### 8. Phase 03 Automated Test Results

All **26/26** verification scenarios were executed against the compiled API and `QuickBiteDb` SQL Server database using temporary isolated test data (Burger Bun, Beef Patty, Cheese, Onion, Tomato, Lettuce, Pickles, Ketchup, Mayonnaise, Bacon — cleaned up after verification):
- **PASSED**: `26 / 26` (Build `0 Warning / 0 Error`, `AddIngredients` migration created & applied, Admin create/get-all/get-by-id/update/deactivate/reactivate, `?isActive=true` and `?isActive=false` filters, exact & case-insensitive `409 Conflict`, blank/whitespace/>100 name & >500 description `400 Bad Request`, nonexistent ID `404`, unauthenticated `401`, Customer `403`, idempotent repeat activate/deactivate, Phase 01 Register/Login/JWT intact, Phase 02 Category endpoints intact, existing DB records unchanged, Scalar/OpenAPI verified).
- **FAILED**: `0` | **BLOCKED**: `0`.

---

### 9. Future `ProductIngredient` Relationship & Customization Requirements

The future `ProductIngredient` entity (to be implemented in Product Management, Product Customization, and Order Management phases) will model per-product ingredient configuration with:
- `ProductId`, `IngredientId`
- `IsDefault`, `IsRequired`, `CanRemove`, `CanAdd`
- `RemovalPrice` (`decimal`), `AdditionPrice` (`decimal`)

Planned domain business rules:
1. Only active and permitted ingredients can be added to a product.
2. Only removable default ingredients can be removed.
3. Required ingredients cannot be removed.
4. A product with an unavailable mandatory ingredient cannot be ordered.
5. `AdditionPrice` and `RemovalPrice` must use `decimal`.
6. Price differences cannot be negative.
7. Customized product prices cannot become negative.
8. Duplicate ingredient additions are prohibited.
9. Duplicate ingredient removals are prohibited.
10. The same ingredient cannot be added and removed simultaneously.
11. Historical order ingredient names and prices must remain unchanged after menu updates.


---

## Phase 04: Product Management & ProductIngredient Relationships

### 1. Phase 04 Overview

**Phase 04** adds **Product Management**, **ProductIngredient** customization configuration, and **Public Storefront Menu** endpoints to QuickBite while preserving all Phase 01, Phase 02, and Phase 03 features and existing database records:
- Admin product CRUD, activation/deactivation (new products start inactive until configured and activated), and atomic product-ingredient composition management.
- Product-specific ingredient flags (`IsDefault`, `IsRequired`, `CanRemove`, `CanAdd`) and prices (`RemovalPrice`, `AdditionPrice`) stored exclusively on `ProductIngredient`.
- Centralized availability evaluation (`ProductAvailabilityRules`) reused across Admin views, Public storefront endpoints, and future Phase 05 Order Management.
- Public anonymous endpoints for browsing available products, filtering by category/search, inspecting customization options, and fetching the grouped menu.

---

### 2. Product & ProductIngredient Entities

#### `Product` (`Api/Domain/Entities/Product.cs`, table `Products`)

| Column | SQL Type | Constraints / Indexes |
| :--- | :--- | :--- |
| `Id` | `uniqueidentifier` | Primary Key (`ValueGeneratedNever`, server-generated UUIDv7) |
| `Name` | `nvarchar(150)` | Required, Collation `SQL_Latin1_General_CP1_CI_AS` |
| `Description` | `nvarchar(1000)` | Nullable |
| `BasePrice` | `decimal(18,2)` | Required, Check `CK_Products_BasePrice_NonNegative` (`[BasePrice] >= 0`) |
| `CategoryId` | `uniqueidentifier` | Required FK -> `Categories(Id)` (`DeleteBehavior.Restrict`), Index `IX_Products_CategoryId` |
| `IsActive` | `bit` | Required, Default `false` (`ValueGeneratedNever`), Index `IX_Products_IsActive` |
| `CreatedAt` / `UpdatedAt` | `datetime2` | UTC audit timestamps managed by `AppDbContext` |

Unique composite index: **`IX_Products_CategoryId_Name`** (case-insensitive unique product names per category).

#### `ProductIngredient` (`Api/Domain/Entities/ProductIngredient.cs`, table `ProductIngredients`)

| Column | SQL Type | Constraints / Indexes |
| :--- | :--- | :--- |
| `Id` | `uniqueidentifier` | Primary Key (`ValueGeneratedNever`, server-generated UUIDv7) |
| `ProductId` | `uniqueidentifier` | Required FK -> `Products(Id)` (`DeleteBehavior.Cascade`) |
| `IngredientId` | `uniqueidentifier` | Required FK -> `Ingredients(Id)` (`DeleteBehavior.Restrict`) |
| `IsDefault` / `IsRequired` / `CanRemove` / `CanAdd` | `bit` | Required flags |
| `RemovalPrice` | `decimal(18,2)` | Required, Check `CK_ProductIngredients_RemovalPrice_NonNegative` (`[RemovalPrice] >= 0`) |
| `AdditionPrice` | `decimal(18,2)` | Required, Check `CK_ProductIngredients_AdditionPrice_NonNegative` (`[AdditionPrice] >= 0`) |
| `CreatedAt` / `UpdatedAt` | `datetime2` | UTC audit timestamps |

Unique composite index: **`IX_ProductIngredients_ProductId_IngredientId`**.

---

### 3. Entity Relationships

- `Category` `1 : N` `Product` (`DeleteBehavior.Restrict` — referenced categories cannot be physically deleted).
- `Product` `1 : N` `ProductIngredient` (`DeleteBehavior.Cascade`).
- `Ingredient` `1 : N` `ProductIngredient` (`DeleteBehavior.Restrict` — referenced ingredients cannot be physically deleted).
- `Product` `M : N` `Ingredient` via `ProductIngredient`.

All endpoints return dedicated DTO records to avoid circular JSON serialization.

---

### 4. Centralized Product Availability Rules (`ProductAvailabilityRules`)

A product is publicly available (`IsAvailable == true`) if and only if:
1. The product itself is active (`Product.IsActive == true`).
2. Its owning category is active (`Category.IsActive == true`).
3. Every **required** ingredient (`IsRequired == true`) is active.
4. Every **default** ingredient (`IsDefault == true`, including optional defaults) is active.

Optional add-ons (`IsDefault == false && CanAdd == true`) that become inactive do **not** make the product unavailable; they are automatically omitted from public `GET /api/products/{id}` customization options.

---

### 5. Product & Ingredient Configuration Rules

- New products always start inactive (`IsActive = false`) until explicitly activated via `PATCH /api/admin/products/{id}/activate`.
- All monetary values (`BasePrice`, `RemovalPrice`, `AdditionPrice`) must be non-negative `decimal` values with at most **2 decimal places**.
- Product assignment requires an existing, active category.
- Product ingredient updates (`PUT /api/admin/products/{id}/ingredients`) validate all items before executing an atomic SQL Server transaction:
  - Duplicate `IngredientId` entries -> `400 Bad Request`.
  - Nonexistent `IngredientId` -> `400 Bad Request`.
  - Newly assigned inactive ingredients -> `400 Bad Request`.
  - Contradictory flags (`IsRequired && CanRemove`, `IsRequired && !IsDefault`, `!IsDefault && CanRemove`, `!IsDefault && !CanAdd`) -> `400 Bad Request`.
  - Negative or >2-decimal-place `RemovalPrice`/`AdditionPrice` -> `400 Bad Request`.
  - Non-zero `RemovalPrice` when `CanRemove == false`, or non-zero `AdditionPrice` when `CanAdd == false` -> `400 Bad Request`.
  - Total removable default discounts (`Sum(RemovalPrice)` where `IsDefault && CanRemove`) exceeding `Product.BasePrice` -> `400 Bad Request`.
  - Any validation error rolls back / aborts before persisting so existing product ingredients are never partially modified.

---

### 6. Phase 04 Endpoint Documentation

#### Admin Endpoints (`AdminProductsController` — `[Authorize(Roles = "Admin")]`)

| Method | Route | Status Codes | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/admin/products?categoryId=&isActive=&search=` | `200`, `401`, `403` | Lists all products with computed `isAvailable` |
| `GET` | `/api/admin/products/{id}` | `200`, `401`, `403`, `404` | Returns full product details and all configured ingredients |
| `POST` | `/api/admin/products` | `201`, `400`, `401`, `403`, `409` | Creates a new inactive product |
| `PUT` | `/api/admin/products/{id}` | `200`, `400`, `401`, `403`, `404`, `409` | Updates product details |
| `PATCH` | `/api/admin/products/{id}/activate` | `204`, `400`, `401`, `403`, `404` | Activates a product (idempotent) |
| `PATCH` | `/api/admin/products/{id}/deactivate` | `204`, `401`, `403`, `404` | Soft-deactivates a product (idempotent) |
| `GET` | `/api/admin/products/{id}/ingredients` | `200`, `401`, `403`, `404` | Lists configured ingredient rules for a product |
| `PUT` | `/api/admin/products/{id}/ingredients` | `200`, `400`, `401`, `403`, `404` | Atomically replaces product ingredient configuration |

#### Public Menu Endpoints (`ProductsController` — `[AllowAnonymous]`)

| Method | Route | Status Codes | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/products?categoryId=&search=` | `200` | Returns active and available products |
| `GET` | `/api/products/{id}` | `200`, `404` | Returns available product details and active customization options (`404` if unavailable) |
| `GET` | `/api/categories/{categoryId}/products` | `200`, `404` | Returns available products for an active category (`404` if category missing/inactive) |
| `GET` | `/api/menu` | `200` | Returns active categories grouped with their available products |

---

### 7. Example JSON Requests (Cheeseburger — 7.50 AZN)

#### `POST /api/admin/products`

```json
{
  "name": "Cheeseburger",
  "description": "Classic flame-grilled beef cheeseburger",
  "basePrice": 7.50,
  "categoryId": "<burgers-category-guid>"
}
```

#### `PUT /api/admin/products/{id}/ingredients`

```json
{
  "ingredients": [
    {
      "ingredientId": "<burger-bun-guid>",
      "isDefault": true,
      "isRequired": true,
      "canRemove": false,
      "canAdd": false,
      "removalPrice": 0.00,
      "additionPrice": 0.00
    },
    {
      "ingredientId": "<beef-patty-guid>",
      "isDefault": true,
      "isRequired": true,
      "canRemove": false,
      "canAdd": false,
      "removalPrice": 0.00,
      "additionPrice": 0.00
    },
    {
      "ingredientId": "<onion-guid>",
      "isDefault": true,
      "isRequired": false,
      "canRemove": true,
      "canAdd": false,
      "removalPrice": 0.20,
      "additionPrice": 0.00
    },
    {
      "ingredientId": "<cheese-guid>",
      "isDefault": true,
      "isRequired": false,
      "canRemove": true,
      "canAdd": true,
      "removalPrice": 0.50,
      "additionPrice": 1.00
    },
    {
      "ingredientId": "<bacon-guid>",
      "isDefault": false,
      "isRequired": false,
      "canRemove": false,
      "canAdd": true,
      "removalPrice": 0.00,
      "additionPrice": 1.50
    }
  ]
}
```

---

### 8. Phase 04 Migration Commands (Windows PowerShell)

```powershell
# Create migration (already created as 20261128073100_AddProductsAndProductIngredients)
dotnet ef migrations add AddProductsAndProductIngredients --project Api/Api.csproj --startup-project Api/Api.csproj --output-dir Persistence/Migrations

# Apply migration to QuickBiteDb while preserving all existing tables and records
dotnet ef database update --project Api/Api.csproj --startup-project Api/Api.csproj
```

---

### 9. Scalar Testing Instructions for Products & Menu

1. Start the API (`dotnet run --project Api/Api.csproj --launch-profile http`) and open `http://localhost:5180/scalar/v1`.
2. Authenticate as Admin via `POST /api/auth/login` and paste the JWT `accessToken` into Scalar's **Bearer** field.
3. Create a category (`Burgers`), create ingredients (`Burger Bun`, `Beef Patty`, `Onion`, `Cheese`, `Bacon`), create `Cheeseburger` (`7.50`), assign ingredients via `PUT /api/admin/products/{id}/ingredients`, and activate via `PATCH /api/admin/products/{id}/activate`.
4. Test `GET /api/menu`, `GET /api/products`, `GET /api/products?search=cheese`, `GET /api/categories/{categoryId}/products`, and `GET /api/products/{id}` without authentication.

---

### 10. Phase 04 Automated Test Results

All **42 / 42** verification scenarios were executed against the compiled API and `QuickBiteDb` SQL Server database using isolated temporary test data (cleaned up afterward):
- **PASSED**: `42 / 42`
- **FAILED**: `0`
- **BLOCKED**: `0`

---

### 11. Future Phase 05 Requirements (Product Customization & Pricing Engine)

Phase 05 will build directly on `Product`, `ProductIngredient`, and `ProductAvailabilityRules` to implement:
- Customer ingredient customization validation (rejecting duplicate additions/removals, simultaneous add+remove of the same ingredient, removal of required/non-removable items, addition of inactive/non-addable items).
- Server-side customized unit price calculation (`BasePrice - Sum(RemovalPrice) + Sum(AdditionPrice)`) with non-negative price guarantees and 2-decimal-place `decimal` arithmetic.
- Order item snapshot preservation so future menu price/name changes never alter historical orders.


---

## Phase 05: Product Customization & Price Calculation

### 1. Phase 05 Overview

**Phase 05** implements **Product Customization Preview** and **Server-Authoritative Customized Price Calculation** without adding unnecessary database tables or persisting preview selections:
- Customers can remove permitted default ingredients, add permitted active ingredients (including extra portions of default ingredients), select a positive quantity, and preview the final composition and price in **AZN**.
- Reuses existing `Product`, `Category`, `Ingredient`, `ProductIngredient`, and centralized `ProductAvailabilityRules` from Phase 04.
- Implemented in `IProductCustomizationService` / `ProductCustomizationService` so the upcoming **Order Service** can call it directly in-process without making HTTP requests.

---

### 2. Product Customization Business Rules

- **Availability**: Reuses `ProductAvailabilityRules.IsAvailable` — nonexistent, inactive, inactive-category, or missing/inactive required/default ingredient products return `404 Not Found`.
- **Quantity**: Must be a positive integer (`>= 1`); zero, negative, fractional, and out-of-range values return `400 Bad Request`.
- **Removals**: Allowed only when the ingredient belongs to the product, `IsDefault == true`, `IsRequired == false`, and `CanRemove == true`.
- **Additions**: Allowed only when the ingredient belongs to the product, `Ingredient.IsActive == true`, and `CanAdd == true`. Adding a default ingredient with `CanAdd == true` produces `Quantity = 2` in `FinalIngredients`.
- **Duplicates & Conflicts**: Duplicate IDs within `RemovedIngredientIds` or `AddedIngredientIds`, `Guid.Empty`, or the same ID in both collections are rejected with `400 Bad Request` (never silently stripped).
- **Server Price Authority**: `ProductCustomizationRequest` uses `[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]`, rejecting client-supplied `basePrice`, `unitPrice`, `totalPrice`, `discount`, or `userId` with `400 Bad Request`.
- **No Persistence**: Preview calls never insert, update, or delete database rows.

---

### 3. Customization Endpoint

| Method | Route | Access | Status Codes | Description |
| :--- | :--- | :--- | :--- | :--- |
| `POST` | `/api/products/{id}/customize` | Customer (`[Authorize(Roles = "Customer")]`) | `200`, `400`, `401`, `403`, `404` | Validates customization selections and returns server-calculated unit & total prices in `AZN` |

---

### 4. Price Calculation Formula & Cheeseburger Example

All calculations use `decimal` with `checked` arithmetic (catching `OverflowException` -> `400 Bad Request`) and `MidpointRounding.AwayFromZero` to 2 decimal places:

```text
TotalRemovalAmount  = Sum(RemovalPrice of removed default ingredients)
TotalAdditionAmount = Sum(AdditionPrice of added active ingredients)
CustomizedUnitPrice = BasePrice - TotalRemovalAmount + TotalAdditionAmount   (>= 0.00)
TotalPrice          = CustomizedUnitPrice * Quantity                         (>= 0.00)
```

#### Mandatory Cheeseburger Example (`Quantity = 2`, remove `Onion`, add extra `Cheese`)

- `BasePrice` = `7.50 AZN`
- `TotalRemovalAmount` = `0.20 AZN` (`Onion`)
- `TotalAdditionAmount` = `1.00 AZN` (extra `Cheese` -> `Quantity = 2` in `finalIngredients`)
- `CustomizedUnitPrice` = `7.50 - 0.20 + 1.00 = 8.30 AZN`
- `TotalPrice` = `8.30 * 2 = 16.60 AZN`

#### Standard Cheeseburger Example (`Quantity = 2`, no customizations)

- `CustomizedUnitPrice` = `7.50 AZN`, `TotalPrice` = `15.00 AZN`

---

### 5. Request & Response Examples

#### Request (`POST /api/products/{id}/customize`)

```json
{
  "quantity": 2,
  "removedIngredientIds": ["<onion-ingredient-guid>"],
  "addedIngredientIds": ["<cheese-ingredient-guid>"]
}
```

#### Response (`200 OK`)

```json
{
  "productId": "<cheeseburger-guid>",
  "productName": "Cheeseburger",
  "basePrice": 7.50,
  "quantity": 2,
  "standardIngredients": [
    { "ingredientId": "<beef-patty-guid>", "ingredientName": "Beef Patty", "quantity": 1, "priceDifference": 0.00 },
    { "ingredientId": "<burger-bun-guid>", "ingredientName": "Burger Bun", "quantity": 1, "priceDifference": 0.00 },
    { "ingredientId": "<cheese-guid>", "ingredientName": "Cheese", "quantity": 1, "priceDifference": 0.00 },
    { "ingredientId": "<onion-guid>", "ingredientName": "Onion", "quantity": 1, "priceDifference": 0.00 }
  ],
  "removedIngredients": [
    { "ingredientId": "<onion-guid>", "ingredientName": "Onion", "priceDifference": -0.20 }
  ],
  "addedIngredients": [
    { "ingredientId": "<cheese-guid>", "ingredientName": "Cheese", "priceDifference": 1.00 }
  ],
  "finalIngredients": [
    { "ingredientId": "<beef-patty-guid>", "ingredientName": "Beef Patty", "quantity": 1, "priceDifference": 0.00 },
    { "ingredientId": "<burger-bun-guid>", "ingredientName": "Burger Bun", "quantity": 1, "priceDifference": 0.00 },
    { "ingredientId": "<cheese-guid>", "ingredientName": "Cheese", "quantity": 2, "priceDifference": 1.00 }
  ],
  "totalRemovalAmount": 0.20,
  "totalAdditionAmount": 1.00,
  "customizedUnitPrice": 8.30,
  "totalPrice": 16.60,
  "currency": "AZN"
}
```

---

### 6. Authorization, Validation Errors & Scalar Testing

- **Authorization**: Requires a valid **Customer** JWT Bearer token. Missing/invalid/expired JWT -> `401 Unauthorized`; `Admin` token -> `403 Forbidden`.
- **Validation Errors (`400 Bad Request`, RFC 7807 `ProblemDetails`)**: Quantity `<= 0`, fractional/out-of-range quantity, removing required/non-default/non-removable ingredients, adding prohibited/inactive/nonexistent/other-product ingredients, duplicate or conflicting selections, `Guid.Empty`, client-supplied price/unknown fields, negative calculated price, or monetary overflow.
- **Scalar Testing**: Open `http://localhost:5180/scalar/v1`, authenticate with a **Customer** JWT token from `POST /api/auth/login`, inspect available ingredients via `GET /api/products/{id}`, and test `POST /api/products/{id}/customize`.

---

### 7. Phase 05 Automated Test Results

All **45 / 45** scenarios were executed (`1` build check + `3` `.NET 10` unit tests for internal negative-price, rounding, and monetary-overflow invariants + `41` live HTTP & SQL Server integration tests against `QuickBiteDb`):
- **PASSED**: `45 / 45`
- **FAILED**: `0`
- **BLOCKED**: `0`
- **Database migrations added**: None required (read-only calculation reusing Phase 01–04 schema).

---

### 8. Future Order Service Integration Requirements

- `OrderService` will invoke `IProductCustomizationService.CalculateCustomizationAsync` directly in-process when creating orders.
- A customization preview is **not** a price lock or reservation — `OrderService` must always revalidate live product availability, ingredient rules, and current prices at order creation time and never trust client-submitted totals.
- Persisted `OrderItem` and `OrderItemIngredient` records must store **historical snapshots** of product names, base prices, customized unit prices, ingredient names, and price differences so later menu updates never alter completed orders.


---

## Phase 06: Order Management

### 1. Phase 06 Overview

**Phase 06** implements customer **Order Management** with immutable historical price/name snapshots, strict customer ownership validation, Admin order inspection, and repeatable-read atomic persistence:
- Entities: `Order`, `OrderItem`, `OrderItemIngredient` and enums `OrderStatus`, `OrderType`, `IngredientAction` (serialized as readable strings via `JsonStringEnumConverter`).
- Supports multiple products, multiple quantities, and multiple lines of the same product with different customizations inside a single order.
- Reuses `IProductCustomizationService` and `ProductAvailabilityRules` directly without duplicating validation or pricing logic.
- Guards `POST /api/orders` to **Development-only** (`503 Service Unavailable` outside Development) until Phase 07 finalizes automatic discounts and delivery fees.

---

### 2. Order Entities & Enums

- **Enums**:
  - `OrderStatus`: `Pending`, `Confirmed`, `Preparing`, `Ready`, `Completed`, `Cancelled` (all new orders start `Pending`).
  - `OrderType`: `DineIn`, `Takeaway`, `Delivery`.
  - `IngredientAction`: `Added`, `Removed`.
- **`Order` (`Orders`)**: `UserId` (FK -> `Users`, `Restrict`), `OrderType` (`nvarchar(20)`), `Status` (`nvarchar(20)`, default `Pending`), `DeliveryAddress` (`nvarchar(500)`, nullable), `Subtotal`, `DiscountPercentage` (`decimal(5,2)`, check `0..100`), `DiscountAmount`, `DeliveryFee`, `TotalAmount` (`decimal(18,2)`, non-negative checks), indexes on `UserId`, `Status`, `OrderType`, `CreatedAt`.
- **`OrderItem` (`OrderItems`)**: `OrderId` (FK -> `Orders`, `Cascade`), `ProductId` (FK -> `Products`, `Restrict`), `ProductNameSnapshot` (`nvarchar(150)`), `BasePriceSnapshot`, `Quantity` (check `> 0`), `RemovalAmountPerUnit`, `AdditionAmountPerUnit`, `UnitPrice`, `LineTotal` (`decimal(18,2)`, non-negative checks), indexes on `OrderId`, `ProductId` (intentionally non-unique so the same product can appear on multiple lines with distinct customizations).
- **`OrderItemIngredient` (`OrderItemIngredients`)**: `OrderItemId` (FK -> `OrderItems`, `Cascade`), `IngredientId` (FK -> `Ingredients`, `Restrict`), `IngredientNameSnapshot` (`nvarchar(100)`), `Action` (`nvarchar(20)`), `PriceDifferenceSnapshot` (`decimal(18,2)`, non-negative check), unique composite index `IX_OrderItemIngredients_OrderItemId_IngredientId`.

---

### 3. Entity Relationships

- `User 1 : N Order` (`DeleteBehavior.Restrict`)
- `Order 1 : N OrderItem` (`DeleteBehavior.Cascade`)
- `Product 1 : N OrderItem` (`DeleteBehavior.Restrict`)
- `OrderItem 1 : N OrderItemIngredient` (`DeleteBehavior.Cascade`)
- `Ingredient 1 : N OrderItemIngredient` (`DeleteBehavior.Restrict`)

---

### 4. Order Creation, Ownership, Snapshot & Atomic Transaction Rules

- **Order Type & Address Validation**: `Delivery` requires a non-blank trimmed address (`<= 500` chars); `DineIn` and `Takeaway` normalize `DeliveryAddress` to `null`; undefined `OrderType` values return `400 Bad Request`.
- **Server Authority**: `CreateOrderRequest` and `CreateOrderItemRequest` disallow unmapped JSON fields (`[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]`), rejecting client-supplied prices, `Status`, or `UserId` with `400 Bad Request`.
- **Historical Snapshots**: Product names, base prices, customized unit prices, line totals, ingredient names, actions, and non-negative per-unit price differences are captured at order time. Subsequent menu renames, price updates, or deactivations never alter or hide historical orders.
- **Customer Ownership**: `UserId` is always read from JWT claims. `GET /api/orders` returns only the caller's orders; `GET /api/orders/{id}` queries by both `OrderId` and authenticated `UserId`, returning `404 Not Found` if missing or owned by another customer.
- **Atomic & Consistent Transactions**: `OrderRepository.ExecuteInRepeatableReadTransactionAsync` wraps batched menu loading (`GetByIdsWithDetailsAsync`), validation, and aggregate persistence in a SQL Server `IsolationLevel.RepeatableRead` transaction — preventing partial orders on failure and preventing concurrent menu updates from producing inconsistent snapshots across items in the same order.

---

### 5. Phase 06 Endpoint Documentation

| Method | Route | Access | Status Codes | Description |
| :--- | :--- | :--- | :--- | :--- |
| `POST` | `/api/orders` | Customer (Dev-only until Phase 07) | `201`, `400`, `401`, `403`, `503` | Creates a new `Pending` order atomically with snapshots |
| `GET` | `/api/orders` | Customer | `200`, `401`, `403` | Lists authenticated customer's own orders (newest-first) |
| `GET` | `/api/orders/{id}` | Customer | `200`, `401`, `403`, `404` | Returns customer's own order details (`404` for other users' orders) |
| `GET` | `/api/admin/orders` | Admin | `200`, `401`, `403` | Lists all orders across all customers |
| `GET` | `/api/admin/orders/{id}` | Admin | `200`, `401`, `403`, `404` | Returns complete historical details for any order |

---

### 6. Example JSON Request (`POST /api/orders` — Subtotal `34.10 AZN`)

```json
{
  "orderType": "Delivery",
  "deliveryAddress": "28 May Street 14, Baku",
  "items": [
    {
      "productId": "<cheeseburger-guid>",
      "quantity": 2,
      "removedIngredientIds": ["<onion-guid>"],
      "addedIngredientIds": ["<cheese-guid>"]
    },
    {
      "productId": "<cheeseburger-guid>",
      "quantity": 1,
      "removedIngredientIds": [],
      "addedIngredientIds": []
    },
    {
      "productId": "<crispy-fries-guid>",
      "quantity": 2,
      "removedIngredientIds": [],
      "addedIngredientIds": []
    }
  ]
}
```

- Line 1: Customized Cheeseburger `(7.50 - 0.20 + 1.00) * 2 = 16.60 AZN`
- Line 2: Standard Cheeseburger `7.50 * 1 = 7.50 AZN`
- Line 3: Crispy Fries `5.00 * 2 = 10.00 AZN`
- **Subtotal**: `34.10 AZN` (Phase 06 temporary `DiscountAmount = 0.00`, `DeliveryFee = 0.00`, `TotalAmount = 34.10 AZN`).

---

### 7. Phase 06 Migration Commands & Scalar Testing

```powershell
# Create migration (already created as 20261128075434_AddOrders)
dotnet ef migrations add AddOrders --project Api/Api.csproj --startup-project Api/Api.csproj --output-dir Persistence/Migrations

# Apply migration to QuickBiteDb preserving all existing data
dotnet ef database update --project Api/Api.csproj --startup-project Api/Api.csproj
```

- Open `http://localhost:5180/scalar/v1` in Development, login as a Customer via `POST /api/auth/login`, paste the JWT Bearer token, create an order via `POST /api/orders`, inspect it via `GET /api/orders` and `GET /api/orders/{id}`, and switch to an Admin JWT token to inspect `GET /api/admin/orders` and `GET /api/admin/orders/{id}`.

---

### 8. Phase 06 Automated Test Results

All **58 / 58** scenarios were executed (`1` build check + `1` migration creation check + `4` `.NET 10` unit/transaction/concurrency/production-guard tests + `52` live HTTP & SQL Server integration tests):
- **PASSED**: `58 / 58`
- **FAILED**: `0`
- **BLOCKED**: `0`

---

### 9. Temporary Phase 06 Pricing Limitations, Phase 07 & Future Phase 08 Requirements

- **Temporary Limitation**: During Phase 06, `DevelopmentOrderPricingCalculator` sets `DiscountPercentage = 0`, `DiscountAmount = 0`, and `DeliveryFee = 0`, and `POST /api/orders` returns `503 Service Unavailable` outside Development.
- **Phase 07 Pricing Engine** (replaces `IOrderPricingCalculator` implementation and enables production order creation):
  - Subtotal `< 30 AZN`: `0%` discount; `30.00–49.99 AZN`: `10%` discount; `>= 50.00 AZN`: `15%` discount.
  - Delivery fee: `2.50 AZN` for `Delivery` orders when pre-discount subtotal `< 50.00 AZN`; `0.00 AZN` (free delivery) when pre-discount subtotal `>= 50.00 AZN`; `0.00 AZN` for `DineIn` and `Takeaway`.
  - Final total: `Subtotal - DiscountAmount + DeliveryFee`.
- **Phase 08 Status Transitions**: Will implement valid `OrderStatus` state-machine transitions (`Pending -> Confirmed -> Preparing -> Ready -> Completed`) and cancellation rules (`Cancelled`).


---

## Phase 07: Automatic Discounts, Delivery Fees & Order Preview

### 1. Phase 07 Overview

**Phase 07** replaces the temporary Phase 06 development pricing stub with QuickBite's complete **Order Pricing Engine** and **Order Preview** endpoint, lifting the temporary Development-only guard on `POST /api/orders`:
- Pure synchronous `IOrderPricingService` / `OrderPricingService` shared identically by `POST /api/orders/preview` and `POST /api/orders`.
- Automatic tiered discounts (`0%`, `10%`, `15%`) evaluated on the pre-discount subtotal.
- Delivery fee (`2.50 AZN`) and free delivery (`>= 50.00 AZN` pre-discount subtotal) rules.
- Non-persisted Customer order preview endpoint (`POST /api/orders/preview`).

---

### 2. Order Pricing Service (`IOrderPricingService` / `OrderPricingService`)

Registered as a stateless `Singleton` in DI (`Api/Application/Services/OrderPricingService.cs`) with zero dependency on controllers or `AppDbContext`:
- `CalculateDiscountPercentage(decimal subtotal)`
- `CalculateDiscountAmount(decimal subtotal, decimal discountPercentage)`
- `CalculateDeliveryFee(decimal subtotal, OrderType orderType)`
- `CalculateTotalAmount(decimal subtotal, decimal discountAmount, decimal deliveryFee)`
- `CalculateOrderPricing(decimal subtotal, OrderType orderType)` -> returns `OrderPricingResult` (`Subtotal`, `DiscountPercentage`, `DiscountAmount`, `DiscountedSubtotal`, `DeliveryFee`, `TotalAmount`, `Currency: "AZN"`).

---

### 3. Automatic Discount & Delivery Fee Rules

#### Automatic Discount Tiers (Pre-Discount `Subtotal`, Never Combined)
- `Subtotal < 30.00 AZN` -> **`0%`**
- `30.00 AZN <= Subtotal < 50.00 AZN` -> **`10%`**
- `Subtotal >= 50.00 AZN` -> **`15%`**

#### Delivery Fee Rules (Evaluated on Pre-Discount `Subtotal`, Never Discounted)
- **`DineIn` / `Takeaway`**: `DeliveryFee = 0.00 AZN`, `DeliveryAddress` normalized to `null`.
- **`Delivery`**: `DeliveryAddress` mandatory (trimmed, non-blank, max `500` chars).
  - Pre-discount `Subtotal < 50.00 AZN` -> `DeliveryFee = 2.50 AZN`.
  - Pre-discount `Subtotal >= 50.00 AZN` -> **`0.00 AZN` (Free Delivery)** even if `DiscountedSubtotal < 50.00 AZN`.

---

### 4. Final Price Calculation Formula & Monetary Rounding Policy

Exact 10-step server-side sequence using `decimal` with `checked` arithmetic and `MidpointRounding.AwayFromZero` to 2 decimal places (`decimal(18,2)` range validation + overflow protection):

```text
1. UnitPrice           = BasePrice - RemovalAmountPerUnit + AdditionAmountPerUnit
2. LineTotal           = UnitPrice * Quantity
3. Subtotal            = Sum(LineTotal)
4. DiscountPercentage  = 0 | 10 | 15 (from Subtotal)
5. DiscountAmount      = Round(Subtotal * DiscountPercentage / 100, 2, AwayFromZero)
6. DiscountedSubtotal  = Round(Subtotal - DiscountAmount, 2, AwayFromZero)
7. DeliveryFee         = 0.00 (DineIn/Takeaway or Delivery Subtotal >= 50.00) | 2.50 (Delivery Subtotal < 50.00)
8. TotalAmount         = Round(Subtotal - DiscountAmount + DeliveryFee, 2, AwayFromZero)
```

---

### 5. Complete Order Examples

#### Example A — Complete 4-Item Order (`33.19 AZN` Delivery / `30.69 AZN` DineIn & Takeaway)
- Cheeseburger (remove Onion `-0.20`, add Cheese `+1.00`): `8.30 * 2 = 16.60 AZN`
- Standard Cheeseburger: `7.50 * 1 = 7.50 AZN`
- French Fries: `3.00 * 2 = 6.00 AZN`
- Coca-Cola: `2.00 * 2 = 4.00 AZN`
- **Subtotal**: `34.10 AZN` -> **Discount (`10%`)**: `3.41 AZN` -> **DiscountedSubtotal**: `30.69 AZN`
- **Delivery**: `DeliveryFee = 2.50 AZN` -> **TotalAmount = `33.19 AZN`**
- **DineIn / Takeaway**: `DeliveryFee = 0.00 AZN` -> **TotalAmount = `30.69 AZN`**

#### Example B — Free Delivery Threshold (`50.00 AZN` Pre-Discount Delivery)
- **Subtotal**: `50.00 AZN` -> **Discount (`15%`)**: `7.50 AZN` -> **DiscountedSubtotal**: `42.50 AZN`
- **DeliveryFee**: `0.00 AZN` (pre-discount `Subtotal >= 50.00 AZN`) -> **TotalAmount = `42.50 AZN`**

---

### 6. Order Preview Endpoint & Example JSON

| Method | Route | Access | Status Codes | Description |
| :--- | :--- | :--- | :--- | :--- |
| `POST` | `/api/orders/preview` | Customer (`[Authorize(Roles = "Customer")]`) | `200`, `400`, `401`, `403` | Non-persisted pricing preview reusing `CreateOrderRequest` (omits `OrderId` and `Status`) |
| `POST` | `/api/orders` | Customer (`[Authorize(Roles = "Customer")]`) | `201`, `400`, `401`, `403`, `409` | Atomically persists `Pending` order with full Phase 07 pricing (now enabled in all environments) |

#### Example `POST /api/orders/preview` Request

```json
{
  "orderType": "Delivery",
  "deliveryAddress": "Nizami St 50, Baku",
  "items": [
    {
      "productId": "<cheeseburger-guid>",
      "quantity": 2,
      "removedIngredientIds": ["<onion-guid>"],
      "addedIngredientIds": ["<cheese-guid>"]
    },
    {
      "productId": "<cheeseburger-guid>",
      "quantity": 1,
      "removedIngredientIds": [],
      "addedIngredientIds": []
    },
    {
      "productId": "<french-fries-guid>",
      "quantity": 2,
      "removedIngredientIds": [],
      "addedIngredientIds": []
    },
    {
      "productId": "<coca-cola-guid>",
      "quantity": 2,
      "removedIngredientIds": [],
      "addedIngredientIds": []
    }
  ]
}
```

#### Example `POST /api/orders/preview` Response (`200 OK`)

```json
{
  "orderType": "Delivery",
  "deliveryAddress": "Nizami St 50, Baku",
  "items": [ "...4 item pricing breakdowns..." ],
  "subtotal": 34.10,
  "discountPercentage": 10,
  "discountAmount": 3.41,
  "discountedSubtotal": 30.69,
  "deliveryFee": 2.50,
  "totalAmount": 33.19,
  "currency": "AZN"
}
```

---

### 7. Historical Pricing, Scalar Testing & Automated Test Results

- **Historical Pricing**: Persisted `Subtotal`, `DiscountPercentage`, `DiscountAmount`, `DeliveryFee`, `TotalAmount`, product snapshots, and ingredient snapshots are returned directly on order reads and are never recalculated after menu or rule changes. No temporary Phase 06 orders remained in the database.
- **Database Changes**: None required (Phase 06 `Orders` table already contains all five monetary/percentage columns with check constraints).
- **Scalar Testing**: Open `http://localhost:5180/scalar/v1`, authorize with a **Customer** JWT token, test `POST /api/orders/preview` for `Delivery`, `DineIn`, and `Takeaway`, then submit `POST /api/orders` and confirm identical totals are persisted.
- **Automated Test Results**: **`60 / 60 PASSED`** (`1` build check + `26` `.NET 10` unit tests + `33` live HTTP & SQL Server integration tests), **`0 FAILED`**, **`0 BLOCKED`**.

---

### 8. Future Phase 08 Requirements

Phase 08 will implement:
- Admin order status transitions (`Pending -> Confirmed -> Preparing -> Ready -> Completed`) with strict state-machine validation.
- Order cancellation rules (`Cancelled`) for permitted states and roles.
- Order filtering, pagination, and operational reporting foundations.


---

## Phase 08: Order Status Management & Cancellation

### 1. Phase 08 Overview

**Phase 08** implements QuickBite's **Order Status Workflow** and **Role-Based Cancellation** with atomic concurrency protection and zero schema changes:
- Centralized `IOrderStatusService` / `OrderStatusService` governing all permitted and forbidden status transitions.
- Admin status progression (`PATCH /api/admin/orders/{id}/status`) and Admin cancellation (`PATCH /api/admin/orders/{id}/cancel`).
- Customer self-service cancellation for own `Pending` orders (`PATCH /api/orders/{id}/cancel`, no body required).
- Atomic conditional SQL status updates (`OrderRepository.TryUpdateStatusAsync`) guaranteeing concurrent stale requests cannot both succeed.
- Consistent ISO-8601 UTC (`Z`) serialization for all `BaseEntity.CreatedAt` and `UpdatedAt` timestamps via `AppDbContext` value converters.

---

### 2. Order Status Workflow & Complete Transition Matrix

**Primary Workflow**: `Pending -> Confirmed -> Preparing -> Ready -> Completed`  
**Cancellation Paths**: `Pending -> Cancelled` (Customer or Admin), `Confirmed -> Cancelled` (Admin only)  
**Terminal Statuses**: `Completed` and `Cancelled` (no outgoing transitions permitted; repeated same-status updates return `409 Conflict`).

| Current \ Target | Pending | Confirmed | Preparing | Ready | Completed | Cancelled |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: |
| **Pending** | `409` | **Allowed (Admin)** | `409` | `409` | `409` | **Allowed (Admin & Customer)** |
| **Confirmed** | `409` | `409` | **Allowed (Admin)** | `409` | `409` | **Allowed (Admin only)** |
| **Preparing** | `409` | `409` | `409` | **Allowed (Admin)** | `409` | `409` |
| **Ready** | `409` | `409` | `409` | `409` | **Allowed (Admin)** | `409` |
| **Completed** *(terminal)* | `409` | `409` | `409` | `409` | `409` | `409` |
| **Cancelled** *(terminal)* | `409` | `409` | `409` | `409` | `409` | `409` |

---

### 3. Role, Cancellation, Terminal & Concurrency Rules

- **Admin Status Transitions**: Must progress one stage at a time; skipping stages, moving backwards, repeating the current status, or leaving `Completed`/`Cancelled` returns `409 Conflict`. Undefined/missing/null/invalid status strings return `400 Bad Request`.
- **Admin Cancellation**: Reuses `OrderStatusService.UpdateOrderStatusAsync(..., OrderStatus.Cancelled)` — permitted only from `Pending` or `Confirmed`; `Preparing`, `Ready`, `Completed`, and `Cancelled` return `409 Conflict`.
- **Customer Cancellation**: Permitted **only** for the customer's own `Pending` orders (`Pending -> Cancelled`). Customer identity is extracted strictly from JWT claims; nonexistent or other customers' orders return `404 Not Found`; non-Pending own orders return `409 Conflict`.
- **Historical Integrity**: Cancellation never physically deletes `Order`, `OrderItem`, or `OrderItemIngredient` rows and never alters `CreatedAt` or stored historical prices.
- **Concurrency Protection**: `OrderRepository.TryUpdateStatusAsync` executes an atomic SQL conditional update (`UPDATE Orders SET Status = @new, UpdatedAt = @utc WHERE Id = @id AND Status = @expected [AND UserId = @userId]`). Under concurrent requests reading the same stale `Pending` row (e.g., Admin confirm vs Customer cancel, or duplicate Admin confirms), SQL Server row locking guarantees exactly one succeeds (`200 OK`) and the losing request receives `409 Conflict` without requiring a schema migration.

---

### 4. Phase 08 Endpoint Documentation

| Method | Route | Access | Status Codes | Description |
| :--- | :--- | :--- | :--- | :--- |
| `PATCH` | `/api/admin/orders/{id}/status` | Admin | `200`, `400`, `401`, `403`, `404`, `409` | Advances or cancels an order along valid workflow stages |
| `PATCH` | `/api/admin/orders/{id}/cancel` | Admin | `200`, `400`, `401`, `403`, `404`, `409` | Cancels a `Pending` or `Confirmed` order (no body required) |
| `PATCH` | `/api/orders/{id}/cancel` | Customer | `200`, `400`, `401`, `403`, `404`, `409` | Cancels authenticated customer's own `Pending` order (no body required) |

---

### 5. Example JSON Request & Response

#### Request (`PATCH /api/admin/orders/{id}/status`)

```json
{
  "status": "Confirmed"
}
```

#### Response (`200 OK` — returned by all 3 status/cancel endpoints)

```json
{
  "orderId": "<order-guid>",
  "previousStatus": "Pending",
  "currentStatus": "Confirmed",
  "updatedAt": "2026-11-28T08:30:34.0718621Z"
}
```

---

### 6. Scalar Testing Instructions & Automated Test Results

- Open `http://localhost:5180/scalar/v1` in Development:
  - As a **Customer**, create an order (`POST /api/orders`), verify it starts `Pending`, and test `PATCH /api/orders/{id}/cancel`.
  - As an **Admin**, step another order through `Confirmed -> Preparing -> Ready -> Completed` via `PATCH /api/admin/orders/{id}/status`, verify skipped/backwards/terminal transitions return `409 Conflict`, and test `PATCH /api/admin/orders/{id}/cancel` on `Pending`/`Confirmed` orders.
- **Database Changes**: None required (atomic conditional SQL update operates on the existing Phase 06 `Orders` table).
- **Automated Test Results**:
  - **60 / 60** numbered scenarios **PASSED** (`1` build check + `3` unit/real-SQL-concurrency tests `#2, #57, #58` + `56` live HTTP & SQL Server tests).
  - **Exhaustive 36-cell transition matrix** (`6 x 6` Admin transitions: `6` allowed, `30` rejected with `409`, plus `6`-state Customer cancellation check) **PASSED**.
  - **FAILED**: `0` | **BLOCKED**: `0`.

---

### 7. Future Phase 09 Requirements

Phase 09 will introduce:
- Advanced Admin/Customer order filtering (by status, order type, date range, customer) and pagination.
- Sales reports and operational analytics (revenue summaries, completed vs cancelled breakdowns, top-selling products, discount and delivery fee totals) computed strictly from persisted historical order snapshots.


---

## Phase 09: Order Filtering, Sorting & Server-Side Pagination

### 1. Phase 09 Overview

**Phase 09** upgrades `GET /api/admin/orders` and `GET /api/orders` with server-side **filtering, sorting, and pagination**, backed by optimized SQL Server composite indexes (`OptimizeOrderQueries`):
- Admin filtering by UTC date range (`fromDate`, `toDate`), `status`, `orderType`, and optional `customerId`.
- Customer filtering by UTC date range, `status`, and `orderType` with strict JWT ownership isolation (supplying `customerId` or `userId` returns `400 Bad Request`).
- Strongly typed allowlisted sorting (`CreatedAt`, `TotalAmount`, `Status`, `OrderType` + `Asc`/`Desc`) with deterministic secondary `Id` tie-breaking.
- Server-side `COUNT(*)` + SQL `OFFSET ... FETCH NEXT` pagination returning `PagedResponse<T>`.

---

### 2. Intentional API Response Contract Change

- `GET /api/orders` now returns **`PagedResponse<OrderSummaryResponse>`** instead of a plain array.
- `GET /api/admin/orders` now returns **`PagedResponse<AdminOrderSummaryResponse>`** instead of a plain array.
- All other endpoints (`POST /api/orders`, `POST /api/orders/preview`, `GET /api/orders/{id}`, `GET /api/admin/orders/{id}`, status & cancel endpoints) preserve their exact existing contracts.

#### `PagedResponse<T>` Structure

```json
{
  "items": [ "...page slice..." ],
  "pageNumber": 1,
  "pageSize": 20,
  "totalCount": 42,
  "totalPages": 3,
  "hasPreviousPage": false,
  "hasNextPage": true
}
```

---

### 3. Date Interval & UTC Filtering Policy

- All date filters operate strictly against **`Order.CreatedAt`** in **UTC** (never `UpdatedAt`, never implicit local server timezone).
- Format: ISO **`YYYY-MM-DD`** (`DateOnly`).
- `fromDate` is inclusive (`CreatedAt >= fromDate 00:00:00 UTC`).
- `toDate` is inclusive at the calendar-day level via exclusive next-day boundary (`CreatedAt < (toDate + 1 day) 00:00:00 UTC`). For example, `fromDate=2026-11-01&toDate=2026-11-30` includes `2026-11-30T23:59:59Z` and excludes `2026-12-01T00:00:00Z`.
- Rejects malformed/impossible dates (e.g., `2026-02-30`), `fromDate > toDate`, and `toDate = 9999-12-31` boundary overflow (`400 Bad Request`).

---

### 4. Sorting, Pagination & Security Rules

- **Sorting Allowlist** (`SortBy` / `SortDirection`, case-insensitive; default `CreatedAt Desc`):
  - `CreatedAt`, `TotalAmount`, `Status` (sorted by enum declaration order: `Pending < Confirmed < Preparing < Ready < Completed < Cancelled`), `OrderType` (sorted by enum declaration order: `DineIn < Takeaway < Delivery`).
  - Deterministic secondary sort by `Order.Id` guarantees stable pagination across equal sort values.
  - Unsupported fields/directions or SQL injection strings return `400 Bad Request`.
- **Pagination**: Defaults `PageNumber = 1`, `PageSize = 20`; `PageSize` range `1–100`; rejects `<= 0`, `> 100`, fractional values, and `(PageNumber - 1) * PageSize` integer overflow (`400 Bad Request`). Requesting a page past `TotalPages` returns `200 OK` with empty `items: []` and accurate `totalCount`.
- **Ownership & Security**: Customer ownership (`UserId == jwtUserId`) is applied in SQL **before** `CountAsync`, sorting, and `Skip/Take` so `totalCount` never leaks global order volume. `GET /api/orders` rejects `customerId` and `userId` query parameters (`400`).

---

### 5. Query Parameter Examples

```http
GET /api/admin/orders?status=Completed&orderType=Delivery&fromDate=2026-11-01&toDate=2026-11-30&pageNumber=1&pageSize=20&sortBy=TotalAmount&sortDirection=Desc
GET /api/admin/orders?customerId=<customer-guid>&sortBy=Status&sortDirection=Asc
GET /api/orders?fromDate=2026-11-01&toDate=2026-11-30&status=Pending&pageNumber=1&pageSize=10
```

---

### 6. Database Index Optimization (`OptimizeOrderQueries`)

Migration `20261128084231_OptimizeOrderQueries` replaced the three single-column indexes (`IX_Orders_UserId`, `IX_Orders_Status`, `IX_Orders_OrderType`) with three left-prefix composite indexes while retaining `IX_Orders_CreatedAt`:
- `IX_Orders_UserId_CreatedAt` (`UserId, CreatedAt`) — serves Customer order lists + date filtering/sorting in a single index seek.
- `IX_Orders_Status_CreatedAt` (`Status, CreatedAt`) — serves Admin status + date filtering/sorting.
- `IX_Orders_OrderType_CreatedAt` (`OrderType, CreatedAt`) — serves Admin order-type + date filtering/sorting.
- `IX_Orders_CreatedAt` (`CreatedAt`) — serves unfiltered chronological listing.

No duplicate indexes were created; all existing records and prior migrations were preserved.

```powershell
dotnet ef migrations add OptimizeOrderQueries --project Api/Api.csproj --startup-project Api/Api.csproj --output-dir Persistence/Migrations
dotnet ef database update --project Api/Api.csproj --startup-project Api/Api.csproj
```

---

### 7. Scalar Testing & Automated Test Results

- Open `http://localhost:5180/scalar/v1` in Development, authorize as **Admin** (`GET /api/admin/orders`) or **Customer** (`GET /api/orders`), and test combined query parameters, sorting, and pagination metadata.
- **Automated Test Results**:
  - **60 / 60** mandatory scenarios **PASSED** (`1` build check + `59` live HTTP & SQL Server tests).
  - **Additional checks PASSED**: EF Core generated SQL verified (`WHERE`, `ORDER BY`, `OFFSET`, `FETCH NEXT`), empty DB returns `200 OK` (`0` items, `TotalCount = 0`), deterministic secondary `Id` tie-breaker on equal values (`#38`), SQL injection attempts rejected (`400`), pagination & date boundary arithmetic overflow rejected (`400`), historical orders remain filterable after menu deactivation.
  - **FAILED**: `0` | **BLOCKED**: `0`.

---

### 8. Future Phase 10 Requirements (Sales Reports)

Phase 10 will build on the indexed `Orders`, `OrderItems`, and `OrderItemIngredients` historical snapshots to deliver Admin sales reports:
- Date-bounded UTC revenue summaries (gross subtotal, total discounts, delivery fees, net revenue, completed vs cancelled counts).
- Breakdown by order type (`DineIn`, `Takeaway`, `Delivery`) and top-selling products/ingredients computed strictly from historical snapshots without modifying persisted records.


---

## Phase 10: Sales Reports & Restaurant Analytics

### 1. Phase 10 Overview

**Phase 10** implements read-only, server-side SQL Server **Sales Reports and Restaurant Analytics** for QuickBite administrators without creating any redundant report tables or modifying persisted order records:
- **General Sales Summary** (`GET /api/admin/reports/sales-summary`) — order status counts, completed-only revenue, and completed-only average order amount.
- **Top 5 Best-Selling Products** (`GET /api/admin/reports/top-selling-products`) — ranked best-selling menu items across completed orders.
- Shared UTC date-interval validator (`UtcDateRangeValidator`) reused across both `OrderService` and `ReportService`.
- Strict Admin-only JWT authorization (`[Authorize(Roles = "Admin")]`) with zero customer PII exposure.

---

### 2. Report Repository & Report Service

- **`IReportRepository` / `ReportRepository`** (`Api/Persistence/Repositories/Implementations/ReportRepository.cs`, `Scoped`):
  - `GetSalesSummaryAsync`: Executes a **single atomic conditional-aggregation SQL query** (`COUNT_BIG` + `SUM(CASE WHEN Status = 'Completed' THEN TotalAmount ELSE 0 END)`) directly in SQL Server using `AsNoTracking()`. Never loads individual orders into memory and guarantees `TotalOrders == CompletedOrders + CancelledOrders + ActiveOrders` even during concurrent status transitions.
  - `GetTopSellingProductsAsync`: Executes server-side `GROUP BY ProductId` with `SUM(CAST(Quantity AS bigint))` (preventing 32-bit integer overflow on large historical volumes) and `SUM(LineTotal)`, ordered by `TotalQuantitySold DESC, TotalProductRevenue DESC, ProductId ASC` with SQL `TOP (5)`. Distinct `OrderCount` and latest `ProductNameSnapshot` are resolved strictly for the top `<= 5` `ProductId`s in SQL Server.
- **`IReportService` / `ReportService`** (`Api/Application/Services/ReportService.cs`, `Scoped`):
  - Validates optional UTC date intervals via `UtcDateRangeValidator.ResolveUtcDateRange`.
  - Applies exact `decimal` arithmetic and `MidpointRounding.AwayFromZero` monetary rounding (`CalculateAverageOrderAmount` safely returns `0.00 AZN` when `CompletedOrders == 0`).
  - Assigns 1-based sequential `Rank` (`1..N`) to Top 5 items and formats responses in `"AZN"`.

---

### 3. General Sales Report Metrics, Order Classifications & Formulas

#### Order Status Classification
- **Completed**: `OrderStatus.Completed`
- **Cancelled**: `OrderStatus.Cancelled`
- **Active**: `Pending`, `Confirmed`, `Preparing`, `Ready`
- **Invariant**: `TotalOrders == CompletedOrders + CancelledOrders + ActiveOrders`

#### Revenue & Average Order Amount Formulas
- **TotalRevenue**: `SUM(Order.TotalAmount)` strictly for `Completed` orders (using historical post-discount, post-delivery-fee `TotalAmount` snapshots — never `Subtotal`, never `Cancelled` or `Active` orders).
- **AverageOrderAmount**:
  - When `CompletedOrders == 0`: **`0.00 AZN`** (zero-division guard; never divides by `TotalOrders`).
  - When `CompletedOrders > 0`: `Round(TotalRevenue / CompletedOrders, 2, MidpointRounding.AwayFromZero)`.

#### Worked Example (6 Orders -> `95.69 AZN` Revenue / `31.90 AZN` Average)
- Completed Orders (`3`): `33.19 + 42.50 + 20.00 = 95.69 AZN`
- Cancelled Orders (`1`): `50.00 AZN` *(excluded from revenue)*
- Active Orders (`2`): Pending `15.00 AZN` + Preparing `25.00 AZN` *(excluded from revenue)*
- Result: `TotalOrders = 6`, `CompletedOrders = 3`, `CancelledOrders = 1`, `ActiveOrders = 2`, `TotalRevenue = 95.69 AZN`, `AverageOrderAmount = 95.69 / 3 = 31.90 AZN`.

---

### 4. Top 5 Best-Selling Products & Historical Snapshot Policy

- **Scope**: Strictly `OrderStatus.Completed` orders; `Cancelled` and `Active` orders are completely excluded.
- **Grouping**: Strictly grouped by **`OrderItem.ProductId`** so renaming a product never splits its sales history across multiple rows, and multiple lines of the same product inside one or more orders aggregate seamlessly.
- **Historical Product Name Snapshot Policy**: Displays the **latest `OrderItem.ProductNameSnapshot`** captured in matching `Completed` orders (`ORDER BY Order.CreatedAt DESC, OrderItem.Id DESC`). Post-order menu renames never retroactively rewrite past date-bounded reports, while cross-rename intervals merge quantities under one `ProductId` with the latest completed order's snapshot name.
- **Deactivated Products**: Inactive/deactivated products remain included in historical reports.
- **Ordering & Tie-Breaking**:
  1. `TotalQuantitySold` descending
  2. `TotalProductRevenue` descending (sum of historical `OrderItem.LineTotal`)
  3. `ProductId` ascending (deterministic tie-breaker)
- **Limit & Rank**: Maximum `5` items with 1-based sequential `Rank` (`1..5`); fewer than `5` returned when fewer distinct products were sold.

---

### 5. UTC Date Filtering Policy & Empty Report Behavior

- **UTC `CreatedAt` Only**: Optional `fromDate` and `toDate` (`YYYY-MM-DD`, ISO `DateOnly`) filter strictly on **`Order.CreatedAt`** in **UTC** (never `UpdatedAt`).
- **Boundaries**: `fromDate` is inclusive (`CreatedAt >= fromDate 00:00:00 UTC`); `toDate` includes the entire UTC calendar day via exclusive next-day boundary (`CreatedAt < (toDate + 1 day) 00:00:00 UTC`).
- **Validation (`400 Bad Request`)**: Rejects malformed dates, impossible dates (`2026-02-30`), `fromDate > toDate`, and date boundary overflow (`toDate = 9999-12-31`).
- **Empty Reports (`200 OK`)**: Empty database or date intervals with zero matching orders always return **`200 OK`** (never `404`):
  - General Sales Report returns all counts `0`, `totalRevenue: 0.00`, `averageOrderAmount: 0.00`, `currency: "AZN"`.
  - Top-Selling Products Report returns a non-null empty array `items: []`, `currency: "AZN"`.

---

### 6. Phase 10 Endpoint Documentation & Example JSON Responses

| Method | Route | Access | Status Codes | Description |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/api/admin/reports/sales-summary` | Admin (`[Authorize(Roles = "Admin")]`) | `200`, `400`, `401`, `403` | General sales summary for all history or optional `fromDate` / `toDate` |
| `GET` | `/api/admin/reports/top-selling-products` | Admin (`[Authorize(Roles = "Admin")]`) | `200`, `400`, `401`, `403` | Top 5 best-selling products across Completed orders for optional `fromDate` / `toDate` |

- **Authorization**: Missing, invalid, or expired JWT -> `401 Unauthorized`; Customer JWT -> `403 Forbidden`; Admin JWT -> `200 OK`. No customer emails, delivery addresses, or password hashes are ever included.

#### Example `GET /api/admin/reports/sales-summary?fromDate=2026-11-01&toDate=2026-11-30` (`200 OK`)

```json
{
  "fromDate": "2026-11-01",
  "toDate": "2026-11-30",
  "totalOrders": 6,
  "completedOrders": 3,
  "cancelledOrders": 1,
  "activeOrders": 2,
  "totalRevenue": 95.69,
  "averageOrderAmount": 31.90,
  "currency": "AZN"
}
```

#### Example `GET /api/admin/reports/top-selling-products?fromDate=2026-11-01&toDate=2026-11-30` (`200 OK`)

```json
{
  "fromDate": "2026-11-01",
  "toDate": "2026-11-30",
  "items": [
    {
      "rank": 1,
      "productId": "<wrap-guid>",
      "productName": "Chicken Wrap",
      "totalQuantitySold": 4,
      "totalProductRevenue": 20.00,
      "orderCount": 1
    },
    {
      "rank": 2,
      "productId": "<cola-guid>",
      "productName": "Coca-Cola",
      "totalQuantitySold": 4,
      "totalProductRevenue": 8.00,
      "orderCount": 2
    }
  ],
  "currency": "AZN"
}
```

---

### 7. Database Index Decisions, Scalar Testing & Automated Test Results

- **Database Schema & Index Decision**: No new table and no new EF Core migration were required. Existing indexes (`IX_Orders_Status_CreatedAt`, `IX_Orders_CreatedAt`, `IX_OrderItems_OrderId`, `IX_OrderItems_ProductId`) already cover both report queries directly in SQL Server.
- **Scalar Testing**: Open `http://localhost:5180/scalar/v1` in Development, login via `POST /api/auth/login` with an **Admin** account, authorize Bearer JWT, and test `GET /api/admin/reports/sales-summary` and `GET /api/admin/reports/top-selling-products` with and without `fromDate`/`toDate` parameters.
- **Automated Test Results**:
  - **Build Check (`#1`)**: `dotnet build QuickBite.slnx` — `0 Warning(s), 0 Error(s)` (**PASSED**).
  - **Unit, SQL & Concurrency Suite**: **`6 / 6 PASSED`** — DI registration (`#2`), average/zero-guard/`AwayFromZero` midpoint rounding (`#3`), EF Core server-side SQL generation verification (`COUNT_BIG`, `SUM`, `GROUP BY`, `TOP`, `BIGINT CAST`, `DISTINCT`, `ProductNameSnapshot`), large quantity (`3,000,000,000 > int.MaxValue`) without overflow, large monetary (`1,000,000,001.10 AZN`) exact precision, and concurrent status-change read consistency (`15/15` atomic reads).
  - **HTTP & SQL Server End-to-End Suite**: **`57 / 57 PASSED`** — covering all 60 mandatory Phase 10 scenarios plus ingredient/product price immutability, historical snapshot verification across renames, dynamic report updates on completion/cancellation, and zero residue after cleanup (`Users=1->1, Orders=0->0`).
  - **FAILED**: `0` | **BLOCKED**: `0`.

---

### 8. Future Phase 11 Requirements (Security Hardening, Validation & Production Polish)

Phase 11 will build upon Phases 01–10 with production hardening and quality polish:
- Rate limiting and brute-force protection on authentication endpoints, CORS policy refinement, and security response headers.
- Comprehensive validation audit, structured logging/correlation IDs, health checks, and final end-to-end production readiness verification.


---

## Phase 11: Security Hardening & End-to-End Validation

### 1. Phase 11 Overview & Project Architecture

**Phase 11** conducts a full-stack security, authorization, configuration, database integrity, concurrency, error-handling, and validation audit across all QuickBite modules (**Phases 01–10**) and applies targeted production hardening without breaking existing API contracts:
- **Architecture**: Single .NET 10 Web API project (`Api/Api.csproj`, `QuickBite.slnx`, C# 14) organized cleanly into `Domain`, `Persistence` (Generic Repository + specialized repositories, EF Core 10, SQL Server), `Application` (Controllers -> Services -> DTO `record`s; zero `AppDbContext` usage in controllers), and `Infrastructure` (JWT, BCrypt, Rate Limiting, ProblemDetails exception handling, OpenAPI/Scalar transformers).

---

### 2. Authentication Security & BCrypt Password Hashing

- **Registration & Privilege Isolation**: `POST /api/auth/register` always trims/normalizes email (`ToLowerInvariant()`), validates format and uniqueness (`IX_Users_Email`), and unconditionally assigns `Role = UserRole.Customer` and `IsActive = true`. Public requests cannot register an `Admin` or modify roles; initial administrator creation happens strictly through idempotent `AdminSeeder` startup configuration.
- **Account Enumeration Protection**: `POST /api/auth/login` returns an identical generic `401 Unauthorized` (`"Invalid email or password."`) for nonexistent emails, wrong passwords, and inactive accounts.
- **BCrypt Password Hashing (`PasswordHashingSettings`)**:
  - Passwords are never stored in plaintext and never returned in responses or logs.
  - Work factor is configurable via `PasswordHashingSettings:WorkFactor` (default `12`, valid range `10–16`, validated at startup). Existing valid BCrypt hashes remain verifiable across work-factor upgrades because each BCrypt hash embeds its own cost factor.
  - Password policy enforces **minimum 8 characters**, exact confirmation match, and explicit rejection of inputs exceeding **72 UTF-8 bytes** (`400 Bad Request`) to prevent silent BCrypt truncation.

---

### 3. JWT Configuration & Secure Local Secret Management

- **Hardened JWT Validation**: `TokenValidationParameters` enforces `RequireSignedTokens = true`, `RequireExpirationTime = true`, `ValidAlgorithms = [HS256]` (blocking `alg: none` and algorithm-confusion attacks), `ValidateIssuerSigningKey = true`, `ValidateIssuer = true`, `ValidateAudience = true`, `ValidateLifetime = true`, and `ClockSkew = TimeSpan.Zero`.
- **Configuration Validation at Startup**: `ServiceCollectionExtensions` validates non-placeholder SQL Server connection string, non-placeholder `JwtSettings:SecretKey` (`>= 32` UTF-8 bytes / 256 bits), non-empty `Issuer`/`Audience`, valid `AdminSeedSettings`, `PasswordHashingSettings`, `RateLimitingSettings`, and `ApiSecuritySettings`.
- **Secret Hygiene**: Committed `Api/appsettings.json` and `Api/appsettings.Development.json` contain `REPLACE_*` placeholders only. Real development secrets are stored in `.NET User Secrets` (`dotnet user-secrets`), untracked `Api/appsettings.Local.json` (git-ignored), or environment variables — never committed to Git and never printed in logs or reports.

---

### 4. Role-Based Authorization & Order Ownership Protection

- **Public (`[AllowAnonymous]`)**: `POST /api/auth/register`, `POST /api/auth/login`, `GET /api/categories`, `GET /api/categories/{id}`, `GET /api/products`, `GET /api/products/{id}`, `GET /api/categories/{categoryId}/products`, `GET /api/menu`.
- **Authenticated (`[Authorize]`)**: `GET /api/auth/me` (re-checks active account in DB).
- **Customer-Only (`[Authorize(Roles = "Customer")]`)**: `POST /api/products/{id}/customize`, `POST /api/orders/preview`, `POST /api/orders`, `GET /api/orders`, `GET /api/orders/{id}`, `PATCH /api/orders/{id}/cancel`.
- **Admin-Only (`[Authorize(Roles = "Admin")]`)**: Category management, Ingredient management, Product & ProductIngredient management, `GET /api/admin/orders`, `GET /api/admin/orders/{id}`, `PATCH /api/admin/orders/{id}/status`, `PATCH /api/admin/orders/{id}/cancel`, `GET /api/admin/reports/sales-summary`, `GET /api/admin/reports/top-selling-products`.
- **Temporary Dev Role Endpoints**: `GET /api/auth/customer-test` and `GET /api/auth/admin-test` return `404 Not Found` outside Development.
- **IDOR / Ownership Protection**: Customer identity is extracted exclusively from validated JWT `sub` claims. `GET /api/orders/{id}` and `PATCH /api/orders/{id}/cancel` filter by both `OrderId` and `UserId` (`404 Not Found` for other users' orders). `GET /api/orders` rejects `customerId`/`userId` query parameters (`400`) and applies `UserId` filtering before `COUNT(*)` so pagination metadata never leaks other customers' counts.

---

### 5. Validation Policies, Error Handling & HTTP Security

- **Input & Business Validation**: Strict DataAnnotations + service validation for malformed JSON, missing fields, invalid GUIDs, undefined enums, UTC date range intervals & boundary overflow (`9999-12-31`), negative prices, `> 2` decimal places, non-positive quantities, empty orders, inactive products, forbidden/duplicate ingredient modifications, blank/`> 500`-char delivery addresses, allowlisted sorting, pagination bounds/overflow, and `[JsonUnmappedMemberHandling(Disallow)]` blocking client price/status/ownership tampering.
- **Centralized Error Handling (`GlobalExceptionHandler`)**: All errors return consistent RFC 7807 `ProblemDetails` (`400`, `401`, `403`, `404`, `409`, `413`, `415`, `429`, `500`) including a safe `traceId` (`HttpContext.TraceIdentifier`). Unexpected `500` errors never expose stack traces, SQL queries, file paths, password hashes, or secrets.
- **HTTP Transport Hardening**:
  - Kestrel disables the `Server` header and enforces `ApiSecuritySettings:MaxRequestBodySizeBytes` (`1,048,576` bytes = `1 MB`, returning `413 Payload Too Large` on oversized bodies).
  - Baseline security headers applied to all responses: `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`, `Referrer-Policy: no-referrer`, plus `Cache-Control: no-store` and `Pragma: no-cache` on `/api/auth/*`.
  - Non-Development environments enforce `UseHsts()` and `UseHttpsRedirection()`; Development preserves the `http://localhost:5180` launch profile and `/scalar/v1`.
  - Structured logging records safe operational events (`UserId`, `Role`, path, status) without ever logging passwords, password hashes, Authorization headers, JWT tokens, or signing keys.

---

### 6. Rate-Limiting Configuration (`RateLimitingSettings`)

Built-in ASP.NET Core fixed-window rate limiting protects authentication endpoints, partitioned strictly by TCP `HttpContext.Connection.RemoteIpAddress` (**never trusting unverified `X-Forwarded-For` headers**):

| Policy | Endpoint | Production Default (`appsettings.json`) | Development Default (`appsettings.Development.json`) | Rationale |
| :--- | :--- | :---: | :---: | :--- |
| `auth-login` | `POST /api/auth/login` | `10` req / `60s` (`QueueLimit: 0`) | `25` req / `60s` (`QueueLimit: 0`) | Mitigates credential brute-forcing while permitting normal retries |
| `auth-register` | `POST /api/auth/register` | `5` req / `60s` (`QueueLimit: 0`) | `15` req / `60s` (`QueueLimit: 0`) | Prevents automated account spam without blocking legitimate signups |

- Exceeding a limit returns **`429 Too Many Requests`**, a standard **`Retry-After`** header (seconds), and an RFC 7807 `ProblemDetails` body with `traceId`.
- All limits are overrideable via environment variables (e.g., `RateLimitingSettings__Login__PermitLimit=3`) for isolated automated verification without disrupting regression suites.

---

### 7. Database Integrity, Concurrency Protection & Dependency Security

- **Database Integrity**: All entities use client-generated `Guid` primary keys, explicit decimal precision (`decimal(18,2)` / `decimal(5,2)`), string max lengths, SQL check constraints, case-insensitive unique indexes, and `DeleteBehavior.Restrict` on `Users -> Orders`, `Products -> OrderItems`, `Ingredients -> OrderItemIngredients`, `Categories -> Products`, and `Ingredients -> ProductIngredients` so historical orders are never cascade-deleted. No new Phase 11 schema migration was required (`6` migrations remain intact).
- **Concurrency & Transactions**: Order creation runs inside `IsolationLevel.RepeatableRead` (preventing partial orders and inconsistent menu snapshots). Order status transitions use atomic SQL conditional updates (`WHERE Id = @id AND Status = @expected [AND UserId = @userId]`), preventing stale concurrent overwrites.
- **Dependency Security Review**: `dotnet list Api/Api.csproj package --vulnerable --include-transitive` executed against NuGet (`https://api.nuget.org/v3/index.json`): **`0` vulnerable direct or transitive packages**.

---

### 8. Scalar Testing Instructions & Phase 11 Automated Test Results

- **Scalar UI**: Run `dotnet run --project Api/Api.csproj --launch-profile http` and open `http://localhost:5180/scalar/v1`. OpenAPI now selectively applies the `Bearer` security requirement only to `[Authorize]` endpoints (keeping public endpoints unlocked) and documents `429 Too Many Requests` on `/api/auth/login` and `/api/auth/register`.
- **Phase 11 Automated Test Results**:
  - **Build (`#1`)**: `dotnet build QuickBite.slnx` — `0 Warning(s), 0 Error(s)` (**PASSED**).
  - **Package Vulnerability Audit (`#76`)**: `0` vulnerable packages (**PASSED**).
  - **Phase 11 Security Unit Tests**: **`5 / 5 PASSED`** (configurable BCrypt cross-verification `#13`, startup secret rejection `#29`, `GlobalExceptionHandler` 500 hiding + `traceId` `#71`, `413` mapping, `AwayFromZero` rounding).
  - **Phase 11 Live HTTP/Security/Rate-Limit/Log-Hygiene Suite**: **`77 / 77 PASSED`** (including Development launch profile `http://localhost:5180`, `413`, `415`, `429 + Retry-After + X-Forwarded-For` spoofing resistance, log secret absence, OpenAPI per-endpoint Bearer check, and DB cleanup `Users=1->1, Orders=0->0`).
  - **Mandatory Phase 11 Checklist**: **`80 / 80 PASSED`**, **`0 FAILED`**, **`0 BLOCKED`**.
- **Phases 01–10 Regression Results**:
  - Unit / SQL / Concurrency suites: `Phase05UnitTests` (`3/3`), `Phase07UnitTests` (`26/26`), `Phase08UnitTests` (`4/4`, including 36-case transition matrix + real SQL concurrency `#67`), `Phase09SqlCheck` (`3/3`), `Phase10SqlAndUnitTests` (`6/6`) — **all PASSED**.
  - Live HTTP suites: `verify_phase01` (`18/18`), `verify_phase02` (`20/20`), `verify_phase03` (`24/24`), `verify_phase04` (`40/40`), `verify_phase05` (`41/41`), `verify_phase09` (`59/59`), `verify_phase10` (`57/57`) — **all PASSED**; `verify_phase07` (`32/33`) and `verify_phase08` (`55/56`) passed 100% of functional/pricing/status tests (each had 1 obsolete historical assertion expecting `Migrations == 5` prior to Phase 09's `OptimizeOrderQueries` migration #6).

---

### 9. Remaining Limitations & Phase 12 Requirements

**Known Remaining Limitations (honest production assessment):**
- **In-Memory Rate Limiting**: ASP.NET Core's built-in fixed-window limiter stores counters in single-instance memory; horizontally scaled multi-node deployments would require a distributed store (e.g., Redis).
- **Reverse-Proxy IP Forwarding**: Rate limiting intentionally uses raw `RemoteIpAddress` without trusting arbitrary `X-Forwarded-For` headers; behind a trusted reverse proxy/load balancer in production, explicitly configured `UseForwardedHeaders` with `KnownProxies`/`KnownNetworks` must be added.
- **Stateless JWT Revocation**: Access tokens remain valid until `ExpirationMinutes` (`60` min) except on endpoints that re-query `User.IsActive` (`/api/auth/me`, order creation/preview); instant token revocation across all endpoints would require a token denylist or short-lived tokens with refresh rotation.
- **CORS & AllowedHosts**: `AllowedHosts` is currently `"*"` in `appsettings.json` and no browser CORS policy is configured yet — production deployment must restrict `AllowedHosts` and configure an explicit frontend origin allowlist if accessed from browsers.
- **Account Lockout & Password Complexity**: Rate limiting throttles per IP, not per account across distributed IPs, and password rules currently enforce length/UTF-8 bounds without breached-password list checks.

**Phase 12 Requirements (Final Testing, Packaging & Release Readiness):**
- Dedicated xUnit/integration test project inside the solution (CI-ready `dotnet test`), health check endpoints (`/health`), production deployment checklist (`AllowedHosts`, HTTPS/reverse proxy guidance), and final release verification.


---

## Phase 12: Final Verification, Demo Data Seeder, Postman & Submission Documentation

### 1. Project Documentation Index

| Document | Description |
| :--- | :--- |
| [docs/API.md](docs/API.md) | Complete REST API reference (all 39 endpoints, roles, actual DTO request/response examples, status codes) |
| [docs/DATABASE.md](docs/DATABASE.md) | Database schema reference, Mermaid ER diagram, indexes, check constraints, snapshot & concurrency strategies |
| [docs/PROJECT_DEFENSE_AZ.md](docs/PROJECT_DEFENSE_AZ.md) | Student-friendly Azerbaijani project defense guide + 30 teacher Q&As + 5-min presentation script |
| [docs/REQUIREMENTS_CHECKLIST.md](docs/REQUIREMENTS_CHECKLIST.md) | Final requirements traceability matrix (`20 / 20` mandatory requirements verified — `100%`) |
| [docs/FINAL_REPORT.md](docs/FINAL_REPORT.md) | Complete 26-section final project report |
| [docs/QuickBite.postman_collection.json](docs/QuickBite.postman_collection.json) | Ready-to-import Postman v2.1 collection (9 folders with automatic JWT & ID capture) |
| [docs/QuickBite.local.postman_environment.json](docs/QuickBite.local.postman_environment.json) | Local Postman environment template with placeholder credentials |

---

### 2. Optional Development Demo Data Seeding (`DemoDataSeeder`)

QuickBite includes an **optional, idempotent, Development-only** menu seeder (`Api/Infrastructure/Configuration/DemoDataSeeder.cs`) that is **disabled by default** (`"DemoDataSeedSettings": { "Enabled": false }`):
- **Safety guarantees**: Never runs outside Development, never creates duplicate records, never overwrites existing menu entries, never creates demo orders, and never hardcodes demo account passwords.
- **Seeded catalog when enabled**:
  - `4` Categories: `Burgers`, `Fries and Snacks`, `Drinks`, `Desserts`
  - `8` Ingredients: `Burger Bun`, `Beef Patty`, `Cheese`, `Onion`, `Lettuce`, `Tomato`, `Ketchup`, `Mayonnaise`
  - `10` Active Products: `Cheeseburger` (`7.50 AZN`), `Classic Burger` (`6.50 AZN`), `Double Burger` (`10.50 AZN`), `Chicken Burger` (`6.90 AZN`), `French Fries` (`3.00 AZN`), `Chicken Nuggets` (`4.50 AZN`), `Coca-Cola` (`2.00 AZN`), `Fanta` (`2.00 AZN`), `Ice Cream` (`3.50 AZN`), `Chocolate Cake` (`4.00 AZN`)
  - `Cheeseburger` ingredient rules pre-configured to support the `8.30 AZN` customization (`7.50 - 0.20 Onion + 1.00 Cheese`) and `33.19 AZN` complete Delivery order example.

```powershell
# Enable Development demo menu seeding for a single run (PowerShell)
$env:DemoDataSeedSettings__Enabled="true"
dotnet run --project Api/Api.csproj --launch-profile http

# Disable again in the same terminal session
Remove-Item Env:DemoDataSeedSettings__Enabled
```

---

### 3. Importing the Postman Collection

1. Open Postman and import `docs/QuickBite.postman_collection.json` and `docs/QuickBite.local.postman_environment.json`.
2. Select the **QuickBite Local Development** environment and replace `REPLACE_WITH_LOCAL_ADMIN_PASSWORD` / `REPLACE_WITH_LOCAL_CUSTOMER_PASSWORD` locally with your development credentials.
3. Run **Authentication -> Login as Admin** and **Register Customer / Login as Customer** — tokens (`adminToken`, `customerToken`) and created IDs (`categoryId`, `ingredientId`, `productId`, `orderId`) are captured automatically.

---

### 4. Final Build, Migration & Automated Test Summary

- **SDK**: `.NET 10.0.404`
- **Debug Build (`dotnet build QuickBite.slnx`)**: `0 Warning(s), 0 Error(s)` — **PASSED**
- **Release Build (`dotnet build QuickBite.slnx -c Release`)**: `0 Warning(s), 0 Error(s)` — **PASSED**
- **Migrations**: All `6` migrations applied; `dotnet ef migrations has-pending-model-changes` -> **No pending model changes** — **PASSED**
- **Package Vulnerabilities**: `dotnet list Api/Api.csproj package --vulnerable --include-transitive` -> **`0` vulnerable packages** — **PASSED**
- **Total Automated Tests Executed**: **`546 / 546 PASSED`** (`47` Unit/SQL/Concurrency + `499` Live HTTP & SQL Server tests across Phases 01–12, including the fixed `verify_phase07` `33/33`, fixed `verify_phase08` `56/56`, `verify_phase11` `77/77`, 30-step E2E + Demo Seeder `33/33`, and 40-step Final E2E `41/41`), **`0 FAILED`**, **`0 BLOCKED`**.
- **Submission Archive**: `QuickBite_Submission.zip` (clean, excludes `bin/`, `obj/`, `.vs/`, logs, temp files, and real secrets).
- **Production Deployment Considerations**: See `docs/FINAL_REPORT.md` Section 20 for distributed rate limiting, reverse-proxy `ForwardedHeaders`, JWT revocation, `AllowedHosts`/CORS hardening, and per-account lockout guidance.


---

## Full-Stack Frontend (`Frontend/`)

QuickBite now includes a complete **React + TypeScript + Vite + Tailwind CSS** customer storefront and admin management dashboard connected directly to the .NET 10 backend (see [docs/FRONTEND.md](docs/FRONTEND.md) for full details).

### Quick Start (Full-Stack)

```powershell
# 1. Start the .NET 10 Backend API (http://localhost:5180, Scalar at /scalar/v1)
sqllocaldb start MSSQLLocalDB
$env:DemoDataSeedSettings__Enabled="true"   # optional demo menu for presentation
dotnet run --project Api/Api.csproj --launch-profile http

# 2. In a second PowerShell terminal, start the React Frontend (http://localhost:5173)
cd Frontend
npm install
npm run dev
```

### Frontend Verification Results
- `npm run build` (`tsc -b && vite build`): **PASSED (`0` errors)**
- `npm run lint` (`eslint .`): **PASSED (`0` errors, `0` warnings)**
- `npm run test` (`vitest run`): **8 / 8 PASSED**
- Live Full-Stack Integration (`Backend 5180 + Frontend 5173 + CORS + Vite Proxy + 8.30/33.19 E2E`): **7 / 7 PASSED**
- Backend Regression after narrow CORS addition (`verify_phase11.ps1`): **77 / 77 PASSED**
- **Submission Archives**:
  - Backend-only (preserved): `QuickBite_Submission.zip`
  - Full-stack (excludes `node_modules/`, `dist/`, `bin/`, `obj/`, `.vs/`, secrets): `QuickBite_FullStack_Submission.zip`
