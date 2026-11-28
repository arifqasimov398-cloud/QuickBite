# QuickBite REST API Reference

Base URL (Development `http` launch profile): `http://localhost:5180`  
Interactive Scalar UI: `http://localhost:5180/scalar/v1`  
OpenAPI v1 JSON: `http://localhost:5180/openapi/v1.json`

All error responses follow RFC 7807 `ProblemDetails` (`status`, `title`, `detail`, `instance`, `traceId`).  
All monetary values use `decimal` precision (`2` decimal places, `MidpointRounding.AwayFromZero`) in `AZN`.  
All timestamps are serialized in ISO-8601 UTC (`Z`).

---

## 1. Authentication (`AuthController`)

### `POST /api/auth/register`
- **Role**: Public (`[AllowAnonymous]`) | **Rate Limit**: `auth-register` (`5/60s` Prod, `15/60s` Dev)
- **Purpose**: Registers a new `Customer` account (never allows Admin assignment; password `8` chars min, `72` UTF-8 bytes max).
- **Success**: `201 Created` | **Errors**: `400`, `409`, `429`
```json
// Request
{
  "fullName": "Aysel Mammadova",
  "email": "aysel@example.com",
  "password": "REPLACE_WITH_STRONG_PASSWORD",
  "confirmPassword": "REPLACE_WITH_STRONG_PASSWORD"
}
// Response (201 Created)
{
  "id": "019a0000-0000-7000-8000-000000000001",
  "fullName": "Aysel Mammadova",
  "email": "aysel@example.com",
  "role": "Customer",
  "isActive": true,
  "createdAt": "2026-11-28T10:00:00Z"
}
```

### `POST /api/auth/login`
- **Role**: Public (`[AllowAnonymous]`) | **Rate Limit**: `auth-login` (`10/60s` Prod, `25/60s` Dev)
- **Purpose**: Authenticates an active user with email + BCrypt password and issues an HS256 JWT Bearer token.
- **Success**: `200 OK` | **Errors**: `400`, `401`, `429`
```json
// Request
{
  "email": "aysel@example.com",
  "password": "REPLACE_WITH_STRONG_PASSWORD"
}
// Response (200 OK)
{
  "accessToken": "<jwt-bearer-token>",
  "tokenType": "Bearer",
  "expiresAt": "2026-11-28T11:00:00Z",
  "userId": "019a0000-0000-7000-8000-000000000001",
  "fullName": "Aysel Mammadova",
  "email": "aysel@example.com",
  "role": "Customer"
}
```

### `GET /api/auth/me`
- **Role**: Authenticated (`Customer` or `Admin`)
- **Purpose**: Returns current authenticated user profile extracted from JWT `sub` claim (re-verifies `IsActive` in DB).
- **Success**: `200 OK` (`UserResponse`) | **Errors**: `401`

### `GET /api/auth/customer-test` & `GET /api/auth/admin-test`
- **Role**: `Customer` / `Admin` (**Development-only**; returns `404` outside Development)
- **Purpose**: Phase 01 role-authorization verification helpers.
- **Success**: `200 OK` (`RoleTestResponse`) | **Errors**: `401`, `403`, `404`

---

## 2. Public Menu & Storefront (`CategoriesController`, `ProductsController`)

| Method | Route | Role | Purpose | Success | Errors |
| :--- | :--- | :--- | :--- | :---: | :--- |
| `GET` | `/api/categories` | Public | Lists all active categories | `200` | — |
| `GET` | `/api/categories/{id}` | Public | Returns active category by ID | `200` | `404` |
| `GET` | `/api/categories/{categoryId}/products` | Public | Returns available products in an active category | `200` | `404` |
| `GET` | `/api/products` | Public | Lists available products (`?categoryId=&search=`) | `200` | `400` |
| `GET` | `/api/products/{id}` | Public | Returns available product details & active customization options | `200` | `404` |
| `GET` | `/api/menu` | Public | Returns active categories grouped with available products | `200` | — |

---

## 3. Admin Category Management (`AdminCategoriesController`)

All routes require **`Admin`** JWT Bearer token.

| Method | Route | Purpose | Success | Errors |
| :--- | :--- | :--- | :---: | :--- |
| `GET` | `/api/admin/categories` | Lists all categories (active & inactive) | `200` | `401`, `403` |
| `GET` | `/api/admin/categories/{id}` | Gets category by ID (active or inactive) | `200` | `401`, `403`, `404` |
| `POST` | `/api/admin/categories` | Creates active category (`name`, optional `description`) | `201` | `400`, `401`, `403`, `409` |
| `PUT` | `/api/admin/categories/{id}` | Updates category `name` & `description` | `200` | `400`, `401`, `403`, `404`, `409` |
| `PATCH` | `/api/admin/categories/{id}/activate` | Idempotently activates category | `204` | `401`, `403`, `404` |
| `PATCH` | `/api/admin/categories/{id}/deactivate` | Idempotently soft-deactivates category | `204` | `401`, `403`, `404` |

```json
// POST /api/admin/categories Request
{ "name": "Burgers", "description": "Freshly grilled burgers." }
// Response (201 Created)
{ "id": "<guid>", "name": "Burgers", "description": "Freshly grilled burgers.", "isActive": true, "createdAt": "2026-11-28T10:00:00Z", "updatedAt": null }
```

---

## 4. Admin Ingredient Management (`IngredientController`)

All routes require **`Admin`** JWT Bearer token.

| Method | Route | Purpose | Success | Errors |
| :--- | :--- | :--- | :---: | :--- |
| `GET` | `/api/admin/ingredients` | Lists all ingredients (`?isActive=true\|false`) | `200` | `401`, `403` |
| `GET` | `/api/admin/ingredients/{id}` | Gets ingredient by ID | `200` | `401`, `403`, `404` |
| `POST` | `/api/admin/ingredients` | Creates active ingredient (`name`, optional `description`) | `201` | `400`, `401`, `403`, `409` |
| `PUT` | `/api/admin/ingredients/{id}` | Updates ingredient `name` & `description` | `200` | `400`, `401`, `403`, `404`, `409` |
| `PATCH` | `/api/admin/ingredients/{id}/activate` | Idempotently activates ingredient | `204` | `401`, `403`, `404` |
| `PATCH` | `/api/admin/ingredients/{id}/deactivate` | Idempotently soft-deactivates ingredient | `204` | `401`, `403`, `404` |

---

## 5. Admin Product & Ingredient Configuration (`AdminProductsController`)

All routes require **`Admin`** JWT Bearer token.

| Method | Route | Purpose | Success | Errors |
| :--- | :--- | :--- | :---: | :--- |
| `GET` | `/api/admin/products` | Lists all products (`?categoryId=&isActive=&search=`) | `200` | `401`, `403` |
| `GET` | `/api/admin/products/{id}` | Gets product details + all ingredient rules | `200` | `401`, `403`, `404` |
| `POST` | `/api/admin/products` | Creates inactive product (`name`, `description`, `basePrice`, `categoryId`) | `201` | `400`, `401`, `403`, `409` |
| `PUT` | `/api/admin/products/{id}` | Updates product details (checks `basePrice >= totalRemovableDiscount`) | `200` | `400`, `401`, `403`, `404`, `409` |
| `PATCH` | `/api/admin/products/{id}/activate` | Activates product (category must be active) | `204` | `400`, `401`, `403`, `404` |
| `PATCH` | `/api/admin/products/{id}/deactivate` | Soft-deactivates product | `204` | `401`, `403`, `404` |
| `GET` | `/api/admin/products/{id}/ingredients` | Lists ingredient rules assigned to product | `200` | `401`, `403`, `404` |
| `PUT` | `/api/admin/products/{id}/ingredients` | Atomically replaces product ingredient customization rules | `200` | `400`, `401`, `403`, `404` |

```json
// PUT /api/admin/products/{id}/ingredients Request (Cheeseburger 8.30 AZN config)
{
  "ingredients": [
    { "ingredientId": "<bun-id>", "isDefault": true, "isRequired": true, "canRemove": false, "canAdd": false, "removalPrice": 0.00, "additionPrice": 0.00 },
    { "ingredientId": "<onion-id>", "isDefault": true, "isRequired": false, "canRemove": true, "canAdd": false, "removalPrice": 0.20, "additionPrice": 0.00 },
    { "ingredientId": "<cheese-id>", "isDefault": true, "isRequired": false, "canRemove": true, "canAdd": true, "removalPrice": 0.50, "additionPrice": 1.00 }
  ]
}
```

---

## 6. Product Customization Preview (`ProductCustomizationController`)

### `POST /api/products/{id}/customize`
- **Role**: `Customer`
- **Purpose**: Non-persisted server-authoritative customization validation and pricing calculation.
- **Success**: `200 OK` | **Errors**: `400`, `401`, `403`, `404`
```json
// Request (Cheeseburger: 7.50 - 0.20 Onion + 1.00 Cheese = 8.30 x 2 = 16.60 AZN)
{
  "quantity": 2,
  "removedIngredientIds": ["<onion-id>"],
  "addedIngredientIds": ["<cheese-id>"]
}
// Response (200 OK)
{
  "productId": "<cheeseburger-id>",
  "productName": "Cheeseburger",
  "basePrice": 7.50,
  "quantity": 2,
  "removedIngredients": [{ "ingredientId": "<onion-id>", "ingredientName": "Onion", "priceDifference": -0.20 }],
  "addedIngredients": [{ "ingredientId": "<cheese-id>", "ingredientName": "Cheese", "priceDifference": 1.00 }],
  "totalRemovalAmount": 0.20,
  "totalAdditionAmount": 1.00,
  "customizedUnitPrice": 8.30,
  "totalPrice": 16.60,
  "currency": "AZN"
}
```

---

## 7. Customer Orders (`OrderController`)

All routes require **`Customer`** JWT Bearer token. Customer identity comes strictly from JWT `sub`.

### `POST /api/orders/preview`
- **Purpose**: Calculates item prices, automatic discounts (`0% / 10% / 15%`), and delivery fee (`2.50 AZN` or free `>= 50.00 AZN` pre-discount subtotal) without persisting any rows.
- **Success**: `200 OK` (`OrderPreviewResponse`) | **Errors**: `400`, `401`, `403`, `413`, `415`

### `POST /api/orders`
- **Purpose**: Atomically creates a `Pending` order inside `RepeatableRead` with immutable historical snapshots. Rejects client-supplied pricing/status fields (`400`).
- **Success**: `201 Created` (`OrderDetailResponse`) | **Errors**: `400`, `401`, `403`, `409`, `413`, `415`

```json
// Complete 33.19 AZN Example Request (POST /api/orders or /api/orders/preview)
{
  "orderType": "Delivery",
  "deliveryAddress": "28 May Street 14, Baku",
  "items": [
    { "productId": "<cheeseburger-id>", "quantity": 2, "removedIngredientIds": ["<onion-id>"], "addedIngredientIds": ["<cheese-id>"] },
    { "productId": "<cheeseburger-id>", "quantity": 1, "removedIngredientIds": [], "addedIngredientIds": [] },
    { "productId": "<fries-id>", "quantity": 2, "removedIngredientIds": [], "addedIngredientIds": [] },
    { "productId": "<cola-id>", "quantity": 2, "removedIngredientIds": [], "addedIngredientIds": [] }
  ]
}
// OrderPreviewResponse (200 OK)
{
  "orderType": "Delivery",
  "deliveryAddress": "28 May Street 14, Baku",
  "items": [ "...4 line items totaling 34.10 AZN..." ],
  "subtotal": 34.10,
  "discountPercentage": 10,
  "discountAmount": 3.41,
  "discountedSubtotal": 30.69,
  "deliveryFee": 2.50,
  "totalAmount": 33.19,
  "currency": "AZN"
}
```

### `GET /api/orders`
- **Purpose**: Paginated, filtered, sorted list of the authenticated customer's own orders (`?fromDate=&toDate=&status=&orderType=&pageNumber=1&pageSize=20&sortBy=CreatedAt&sortDirection=Desc`). Rejects `customerId`/`userId` (`400`).
- **Success**: `200 OK` (`PagedResponse<OrderSummaryResponse>`) | **Errors**: `400`, `401`, `403`

### `GET /api/orders/{id}`
- **Purpose**: Retrieves own order details (`404` if missing or owned by another customer).
- **Success**: `200 OK` (`OrderDetailResponse`) | **Errors**: `401`, `403`, `404`

### `PATCH /api/orders/{id}/cancel`
- **Purpose**: Cancels own `Pending` order (no body required). Returns `404` for other users' orders and `409` for non-`Pending` orders.
- **Success**: `200 OK` (`OrderStatusResponse`) | **Errors**: `400`, `401`, `403`, `404`, `409`

---

## 8. Admin Order Management (`AdminOrdersController`)

All routes require **`Admin`** JWT Bearer token.

| Method | Route | Purpose | Success | Errors |
| :--- | :--- | :--- | :---: | :--- |
| `GET` | `/api/admin/orders` | Filtered, sorted, paginated orders (`fromDate`, `toDate`, `status`, `orderType`, `customerId`, `pageNumber`, `pageSize`, `sortBy`, `sortDirection`) | `200` | `400`, `401`, `403` |
| `GET` | `/api/admin/orders/{id}` | Full historical order details for any order | `200` | `401`, `403`, `404` |
| `PATCH` | `/api/admin/orders/{id}/status` | Advances status (`Pending->Confirmed->Preparing->Ready->Completed` or `Pending/Confirmed->Cancelled`) | `200` | `400`, `401`, `403`, `404`, `409` |
| `PATCH` | `/api/admin/orders/{id}/cancel` | Cancels `Pending` or `Confirmed` order (no body required) | `200` | `400`, `401`, `403`, `404`, `409` |

```json
// PATCH /api/admin/orders/{id}/status Request
{ "status": "Confirmed" }
// Response (200 OK)
{ "orderId": "<order-id>", "previousStatus": "Pending", "currentStatus": "Confirmed", "updatedAt": "2026-11-28T10:15:00Z" }
```

---

## 9. Admin Sales Reports (`AdminReportsController`)

All routes require **`Admin`** JWT Bearer token. Optional query params: `?fromDate=YYYY-MM-DD&toDate=YYYY-MM-DD` (UTC `Order.CreatedAt`).

### `GET /api/admin/reports/sales-summary`
- **Success**: `200 OK` (`GeneralSalesReportResponse`) | **Errors**: `400`, `401`, `403`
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

### `GET /api/admin/reports/top-selling-products`
- **Success**: `200 OK` (`TopSellingProductsReportResponse`) | **Errors**: `400`, `401`, `403`
```json
{
  "fromDate": "2026-11-01",
  "toDate": "2026-11-30",
  "items": [
    {
      "rank": 1,
      "productId": "<product-id>",
      "productName": "Cheeseburger",
      "totalQuantitySold": 4,
      "totalProductRevenue": 33.20,
      "orderCount": 2
    }
  ],
  "currency": "AZN"
}
```
