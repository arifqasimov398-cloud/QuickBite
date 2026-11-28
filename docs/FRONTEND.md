# QuickBite Frontend Documentation

## 1. Frontend Technology Stack

- **React 19** + **TypeScript 5.9** (`strict: true`)
- **Vite 8** (`@vitejs/plugin-react`)
- **Tailwind CSS 4** (`@tailwindcss/vite`) with custom QuickBite brand palette (`#FF5C00` orange, `#FFC83D` yellow, `#FFF8ED` warm cream, `#191919` dark ink, `Outfit` display headings, `Inter` body text)
- **React Router 7** (lazy-loaded route chunks + role-aware `ProtectedRoute`)
- **TanStack Query 5** (API caching, request cancellation via `AbortSignal`, periodic polling for active orders)
- **Zustand 5** (in-memory JWT auth store, persisted non-sensitive cart store, persisted `AZ / EN / TR` language store)
- **Axios** (typed API clients + Bearer JWT interceptor + 401 session-expiration handler)
- **React Hook Form + Zod** (schema-driven validation matching backend rules)
- **Motion for React** (subtle micro-interactions respecting `prefers-reduced-motion`)
- **Lucide React Icons**, **Recharts** (status distribution & Top 5 products), **Sonner** (toast notifications)
- **Vitest + React Testing Library** (automated UI & business logic tests)

---

## 2. Folder Structure

```text
Frontend/
├── public/
│   └── images/                  # 7 local editorial food & kitchen photographs
├── src/
│   ├── api/                     # Axios client (client.ts) & typed endpoint modules (endpoints.ts)
│   ├── components/
│   │   ├── common/              # BrandLogo, StatusBadge, StateViews (Skeleton, Empty, Error, ConfirmDialog)
│   │   └── customer/            # CartDrawer, BurgerVisualBuilder
│   ├── i18n/                    # AZ / EN / TR translation dictionaries (translations.ts)
│   ├── layouts/                 # CustomerLayout (sticky nav + mobile bottom nav), AdminLayout (dark collapsible sidebar)
│   ├── pages/
│   │   ├── auth/                # Split-screen LoginPage & RegisterPage
│   │   ├── common/              # 403 Forbidden & 404 NotFound pages
│   │   ├── customer/            # HomePage, MenuPage, ProductDetailPage, CartPage, CheckoutPage, MyOrdersPage, OrderTrackingPage, ProfilePage, AboutPage
│   │   └── admin/               # AdminDashboardPage, AdminOrdersPage, AdminCategoriesPage, AdminIngredientsPage, AdminProductsPage, AdminReportsPage
│   ├── routes/                  # ProtectedRoute (auth + role guards)
│   ├── schemas/                 # Zod validation schemas
│   ├── stores/                  # authStore (in-memory), cartStore, languageStore
│   ├── styles/                  # Tailwind v4 theme & base CSS
│   ├── test/                    # Vitest setup & automated integration suite
│   ├── types/                   # Exact TypeScript mirrors of backend C# record DTOs
│   ├── utils/                   # Currency/date formatting, ProblemDetails error parser, local image resolver
│   ├── App.tsx
│   └── main.tsx
├── .env.example
├── eslint.config.js
├── package.json
└── vite.config.ts
```

---

## 3. Environment Variables & Backend Integration

Copy `Frontend/.env.example` to `Frontend/.env` (no secrets are stored in frontend environment files):

```dotenv
VITE_API_BASE_URL=http://localhost:5180
```

- **Backend URL**: `http://localhost:5180` (Scalar UI: `http://localhost:5180/scalar/v1`).
- **Vite Proxy**: `vite.config.ts` proxies `/api/*` to `http://localhost:5180`.
- **Narrow Backend CORS**: `Api/appsettings.Development.json` permits only explicit local frontend origins (`http://localhost:5173`, `http://127.0.0.1:5173`, `http://localhost:4173`, `http://127.0.0.1:4173`) via `ApiSecuritySettings:AllowedCorsOrigins` — wildcard origins (`*`) are explicitly ignored.

---

## 4. Authentication & Session Behavior

- Public registration (`POST /api/auth/register`) always creates `Customer` accounts (no role picker, no public Admin registration).
- **In-Memory JWT Storage**: `authStore` stores `accessToken` strictly in RAM (never in `localStorage` or `sessionStorage`). Refreshing the browser tab clears memory and requires signing in again.
- **Role Routing**: Admin logins redirect to `/admin`; Customer logins redirect to `/menu` (or their requested protected customer route). Customer access to `/admin/*` redirects to `/403`, and backend `[Authorize]` remains the final authority.
- **Expired Sessions**: Receiving `401` on a protected endpoint clears the in-memory session and displays an expiration banner on `/login`.

---

## 5. Customer Pages, Customization & Cart Behavior

- **Homepage (`/`)**: Editorial hero ("Dadını özün yarat."), live API categories & featured products, Burger Builder highlight, exact automatic discount rules (`30 AZN+ → 10%`, `50 AZN+ → 15%`, `50 AZN+ pre-discount → Free Delivery`).
- **Menu (`/menu`)**: Debounced search, category tabs, loading skeletons, error retry, quick add & customize actions.
- **Product Details & Interactive Burger Builder (`/products/:id`)**: Animated visual layer stack synced to actual backend ingredients, lock icon on required ingredients, prevents duplicate or simultaneous add+remove, and calls `POST /api/products/{id}/customize` for authoritative server pricing when signed in as a Customer.
- **Shopping Cart (`/cart` + Slide-Out Drawer)**: Frontend Zustand store persisted under `quickbite_cart_v1` (non-sensitive items only; no backend Cart table). Different customizations of the same product are keyed separately (`productId::R[...]::A[...]`). Calls `POST /api/orders/preview` for authoritative server totals and alerts users if prices/availability changed.
- **Checkout (`/checkout`)**: `Restoranda` (`DineIn`), `Özüm götürəcəyəm` (`Takeaway`), `Çatdırılma` (`Delivery`, mandatory address). Live server preview before submission; never sends client prices/discounts/status; clearly states demo ordering without online payments.
- **Order Tracking & History (`/orders`, `/orders/:id`, `/profile`)**: 5-stage status progress timeline (`Gözləmədə → Təsdiqləndi → Hazırlanır → Hazırdır → Tamamlandı`), automatic 8-second TanStack Query polling for active orders (stops on `Completed`/`Cancelled`), Customer cancel for `Pending` orders with confirmation dialog.

---

## 6. Admin Pages

- **Dashboard (`/admin`)**: Live 6-card sales KPI grid, UTC date filter, Recharts Order Status Distribution pie chart, Recharts Top 5 Products bar chart, Recent Orders table.
- **Orders (`/admin/orders`)**: Date/status/type filters, sorting, pagination, slide-over details drawer with historical snapshots, legal single-step status progression buttons, `Pending`/`Confirmed` cancellation with confirmation dialog, and 409 conflict auto-refresh.
- **Categories (`/admin/categories`)** & **Ingredients (`/admin/ingredients`)**: Full CRUD modals, active/inactive filtering, and soft activate/deactivate confirmation dialogs.
- **Products (`/admin/products`)**: Full CRUD + dedicated **Product Ingredient Configuration Editor** modal (`IsDefault`, `IsRequired`, `CanRemove`, `CanAdd`, `RemovalPrice`, `AdditionPrice`) respecting all backend invariants.
- **Sales Reports (`/admin/reports`)**: Date-filtered `sales-summary` and `top-selling-products`, Recharts bar chart, ranked table, empty state handling, and client-side CSV export of retrieved report data.

---

## 7. Startup & Testing Instructions (Windows PowerShell)

```powershell
# Terminal 1 — Start Backend API (http://localhost:5180)
sqllocaldb start MSSQLLocalDB
dotnet run --project Api/Api.csproj --launch-profile http

# Terminal 2 — Install & Start Frontend (http://localhost:5173)
cd Frontend
npm install
npm run dev

# Frontend Production Build, Lint & Automated Tests
npm run build
npm run lint
npm run test
```

---

## 8. Known Limitations

- **In-Memory Session Persistence**: Because the backend intentionally omits refresh tokens and the frontend avoids storing JWTs in `localStorage`, refreshing the browser page requires logging in again.
- **Local Image Mapping**: Product images are mapped locally on the frontend (`Frontend/public/images/*.jpg`) without adding image columns to the SQL Server schema.
- **Browser E2E (Playwright)**: Automated UI/component tests were executed with Vitest + React Testing Library (`8 / 8 PASSED`), and live full-stack HTTP integration against both Vite (`5173`) and .NET API (`5180`) was executed (`7 / 7 PASSED`); headless Playwright browser automation was not installed separately in this offline/OneDrive workspace.
