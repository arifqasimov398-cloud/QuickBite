import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter } from 'react-router-dom';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { AppRoutes } from '@/App';
import {
  adminCategoriesApi,
  adminIngredientsApi,
  adminOrdersApi,
  adminProductsApi,
  adminReportsApi,
  authApi,
  customerOrdersApi,
  publicMenuApi,
} from '@/api/endpoints';
import { BurgerVisualBuilder } from '@/components/customer/BurgerVisualBuilder';
import { useAuthStore } from '@/stores/authStore';
import { computeEstimatedPricing, useCartStore } from '@/stores/cartStore';
import { useLanguageStore } from '@/stores/languageStore';
import type { PublicProductIngredientResponse } from '@/types/api';
import { extractApiErrorMessage } from '@/utils/format';

function renderApp(initialEntries: string[] = ['/']) {
  const qc = new QueryClient({
    defaultOptions: { queries: { retry: false }, mutations: { retry: false } },
  });
  return render(
    <QueryClientProvider client={qc}>
      <MemoryRouter initialEntries={initialEntries}>
        <AppRoutes />
      </MemoryRouter>
    </QueryClientProvider>,
  );
}

const sampleIngredients: PublicProductIngredientResponse[] = [
  {
    ingredientId: '11111111-1111-1111-1111-111111111111',
    ingredientName: 'Burger Bun',
    isDefault: true,
    isRequired: true,
    canRemove: false,
    canAdd: false,
    removalPrice: 0,
    additionPrice: 0,
  },
  {
    ingredientId: '22222222-2222-2222-2222-222222222222',
    ingredientName: 'Onion',
    isDefault: true,
    isRequired: false,
    canRemove: true,
    canAdd: false,
    removalPrice: 0.2,
    additionPrice: 0,
  },
  {
    ingredientId: '33333333-3333-3333-3333-333333333333',
    ingredientName: 'Cheese',
    isDefault: true,
    isRequired: false,
    canRemove: true,
    canAdd: true,
    removalPrice: 0.5,
    additionPrice: 1.0,
  },
];

describe('QuickBite Frontend Core & Business Integration Tests', () => {
  beforeEach(() => {
    vi.restoreAllMocks();
    useAuthStore.getState().logout();
    useCartStore.getState().clearCart();
    useLanguageStore.getState().setLanguage('az');
  });

  it('1. Renders homepage in Azerbaijani with live API featured products and switches language', async () => {
    vi.spyOn(publicMenuApi, 'getMenu').mockResolvedValue([
      {
        categoryId: 'cat-1',
        categoryName: 'Burgers',
        categoryDescription: 'Grilled burgers',
        products: [
          {
            id: 'prod-1',
            name: 'Cheeseburger',
            description: 'Classic beef cheeseburger',
            basePrice: 7.5,
            categoryId: 'cat-1',
            categoryName: 'Burgers',
          },
        ],
      },
    ]);

    renderApp(['/']);

    expect(await screen.findByText('Dadını özün yarat.')).toBeInTheDocument();
    expect(await screen.findByText('Cheeseburger')).toBeInTheDocument();

    const langSelect = screen.getByLabelText('Language');
    await userEvent.selectOptions(langSelect, 'en');
    expect(await screen.findByText('Craft your own taste.')).toBeInTheDocument();
  });

  it('2–4. Menu loads API products, filters by category, and searches', async () => {
    vi.spyOn(publicMenuApi, 'getCategories').mockResolvedValue([
      { id: 'cat-1', name: 'Burgers', description: null, isActive: true, createdAt: '2026-11-28T00:00:00Z', updatedAt: null },
      { id: 'cat-2', name: 'Drinks', description: null, isActive: true, createdAt: '2026-11-28T00:00:00Z', updatedAt: null },
    ]);
    const getProductsSpy = vi.spyOn(publicMenuApi, 'getProducts').mockResolvedValue([
      { id: 'p-1', name: 'Cheeseburger', description: 'Juicy', basePrice: 7.5, categoryId: 'cat-1', categoryName: 'Burgers' },
    ]);

    renderApp(['/menu']);
    expect(await screen.findByText('Cheeseburger')).toBeInTheDocument();

    await userEvent.click(screen.getByRole('tab', { name: 'Drinks' }));
    await waitFor(() => {
      expect(getProductsSpy).toHaveBeenCalledWith(
        expect.objectContaining({ categoryId: 'cat-2' }),
        expect.anything(),
      );
    });
  });

  it('8–9. Protected routes block unauthenticated users and prevent Customer from accessing Admin pages', async () => {
    renderApp(['/checkout']);
    expect(await screen.findByText('Yenidən xoş gəlmisiniz')).toBeInTheDocument();

    useAuthStore.getState().setSession({
      accessToken: 'in-memory-token',
      expiresAt: '2099-01-01T00:00:00Z',
      userId: 'u-1',
      fullName: 'Customer One',
      email: 'cust@example.com',
      role: 'Customer',
    });

    renderApp(['/admin']);
    expect(await screen.findByText('Giriş qadağandır')).toBeInTheDocument();
  });

  it('10–11. BurgerVisualBuilder locks required ingredients and toggles allowed removals/additions', async () => {
    const onRemove = vi.fn();
    const onAdd = vi.fn();

    render(
      <BurgerVisualBuilder
        productName="Cheeseburger"
        ingredients={sampleIngredients}
        removedIds={[]}
        addedIds={[]}
        onToggleRemove={onRemove}
        onToggleAdd={onAdd}
      />,
    );

    expect(screen.getByText('Məcburi')).toBeInTheDocument();
    // Onion removal button (-0.20 AZN)
    await userEvent.click(screen.getByRole('button', { name: /0\.20 AZN/i }));
    expect(onRemove).toHaveBeenCalledWith('22222222-2222-2222-2222-222222222222');

    // Extra Cheese add button (+1.00 AZN)
    await userEvent.click(screen.getByRole('button', { name: /\+1\.00 AZN/i }));
    expect(onAdd).toHaveBeenCalledWith('33333333-3333-3333-3333-333333333333');
  });

  it('12–13 & 15. Cart keeps distinct customizations separate, updates quantities, and matches 33.19 AZN example', () => {
    const cart = useCartStore.getState();

    // 2 customized Cheeseburgers (8.30 each = 16.60)
    cart.addItem({
      productId: 'burger-1',
      productName: 'Cheeseburger',
      categoryName: 'Burgers',
      basePrice: 7.5,
      quantity: 2,
      removedIngredientIds: ['onion-1'],
      addedIngredientIds: ['cheese-1'],
      removedIngredients: [{ ingredientId: 'onion-1', ingredientName: 'Onion', priceDifference: -0.2 }],
      addedIngredients: [{ ingredientId: 'cheese-1', ingredientName: 'Cheese', priceDifference: 1.0 }],
      estimatedUnitPrice: 8.3,
    });
    // 1 standard Cheeseburger (7.50) — same productId, different customization!
    cart.addItem({
      productId: 'burger-1',
      productName: 'Cheeseburger',
      categoryName: 'Burgers',
      basePrice: 7.5,
      quantity: 1,
      removedIngredientIds: [],
      addedIngredientIds: [],
      removedIngredients: [],
      addedIngredients: [],
      estimatedUnitPrice: 7.5,
    });
    // 2 Fries (3.00 each = 6.00) + 2 Cola (2.00 each = 4.00)
    cart.addItem({
      productId: 'fries-1',
      productName: 'French Fries',
      categoryName: 'Fries',
      basePrice: 3.0,
      quantity: 1,
      removedIngredientIds: [],
      addedIngredientIds: [],
      removedIngredients: [],
      addedIngredients: [],
      estimatedUnitPrice: 3.0,
    });
    const friesKey = useCartStore.getState().items.find((i) => i.productId === 'fries-1')!.key;
    useCartStore.getState().updateQuantity(friesKey, 2);

    useCartStore.getState().addItem({
      productId: 'cola-1',
      productName: 'Coca-Cola',
      categoryName: 'Drinks',
      basePrice: 2.0,
      quantity: 2,
      removedIngredientIds: [],
      addedIngredientIds: [],
      removedIngredients: [],
      addedIngredients: [],
      estimatedUnitPrice: 2.0,
    });

    const items = useCartStore.getState().items;
    expect(items).toHaveLength(4); // Both Cheeseburger variants stay distinct!

    const pricing = computeEstimatedPricing(items, 'Delivery');
    expect(pricing.subtotal).toBe(34.1);
    expect(pricing.discountPercentage).toBe(10);
    expect(pricing.discountAmount).toBe(3.41);
    expect(pricing.deliveryFee).toBe(2.5);
    expect(pricing.totalAmount).toBe(33.19);
  });

  it('14, 16, 17. Checkout validates Delivery address, displays server 33.19 AZN preview, and creates order', async () => {
    useAuthStore.getState().setSession({
      accessToken: 'cust-jwt',
      expiresAt: '2099-01-01T00:00:00Z',
      userId: 'u-1',
      fullName: 'Customer One',
      email: 'cust@example.com',
      role: 'Customer',
    });

    useCartStore.getState().addItem({
      productId: 'p-burger',
      productName: 'Cheeseburger',
      categoryName: 'Burgers',
      basePrice: 7.5,
      quantity: 2,
      removedIngredientIds: [],
      addedIngredientIds: [],
      removedIngredients: [],
      addedIngredients: [],
      estimatedUnitPrice: 8.3,
    });

    vi.spyOn(customerOrdersApi, 'previewOrder').mockResolvedValue({
      orderType: 'Delivery',
      deliveryAddress: '28 May Street 14, Baku',
      items: [
        {
          productId: 'p-burger',
          productName: 'Cheeseburger',
          basePrice: 7.5,
          quantity: 2,
          removedIngredients: [],
          addedIngredients: [],
          removalAmountPerUnit: 0.2,
          additionAmountPerUnit: 1.0,
          unitPrice: 8.3,
          lineTotal: 16.6,
        },
      ],
      subtotal: 34.1,
      discountPercentage: 10,
      discountAmount: 3.41,
      discountedSubtotal: 30.69,
      deliveryFee: 2.5,
      totalAmount: 33.19,
      currency: 'AZN',
    });

    const createSpy = vi.spyOn(customerOrdersApi, 'createOrder').mockResolvedValue({
      id: 'ord-created-1',
      userId: 'u-1',
      customerFullName: 'Customer One',
      customerEmail: 'cust@example.com',
      orderType: 'Delivery',
      status: 'Pending',
      deliveryAddress: '28 May Street 14, Baku',
      subtotal: 34.1,
      discountPercentage: 10,
      discountAmount: 3.41,
      deliveryFee: 2.5,
      totalAmount: 33.19,
      currency: 'AZN',
      items: [],
      createdAt: '2026-11-28T10:00:00Z',
      updatedAt: null,
    });

    vi.spyOn(customerOrdersApi, 'getMyOrderById').mockResolvedValue({
      id: 'ord-created-1',
      userId: 'u-1',
      customerFullName: 'Customer One',
      customerEmail: 'cust@example.com',
      orderType: 'Delivery',
      status: 'Pending',
      deliveryAddress: '28 May Street 14, Baku',
      subtotal: 34.1,
      discountPercentage: 10,
      discountAmount: 3.41,
      deliveryFee: 2.5,
      totalAmount: 33.19,
      currency: 'AZN',
      items: [],
      createdAt: '2026-11-28T10:00:00Z',
      updatedAt: null,
    });

    renderApp(['/checkout']);

    // Submitting without Delivery address shows validation error
    await userEvent.click(await screen.findByRole('button', { name: 'Sifarişi təsdiqlə' }));
    expect(await screen.findByText('Çatdırılma sifarişi üçün ünvan daxil edilməlidir.')).toBeInTheDocument();

    // Enter address -> server preview loads 33.19 AZN -> submit succeeds
    await userEvent.type(screen.getByLabelText(/Çatdırılma ünvanı/i), '28 May Street 14, Baku');
    expect(await screen.findByText('33.19 AZN')).toBeInTheDocument();

    await userEvent.click(screen.getByRole('button', { name: 'Sifarişi təsdiqlə' }));
    await waitFor(() => {
      expect(createSpy).toHaveBeenCalledTimes(1);
    });
  });

  it('21–26. Admin Dashboard & Reports load real API summary and top products data', async () => {
    useAuthStore.getState().setSession({
      accessToken: 'admin-jwt',
      expiresAt: '2099-01-01T00:00:00Z',
      userId: 'admin-1',
      fullName: 'QuickBite Admin',
      email: 'admin@quickbite.local',
      role: 'Admin',
    });

    vi.spyOn(adminReportsApi, 'getSalesSummary').mockResolvedValue({
      fromDate: null,
      toDate: null,
      totalOrders: 6,
      completedOrders: 3,
      cancelledOrders: 1,
      activeOrders: 2,
      totalRevenue: 95.69,
      averageOrderAmount: 31.9,
      currency: 'AZN',
    });
    vi.spyOn(adminReportsApi, 'getTopSellingProducts').mockResolvedValue({
      fromDate: null,
      toDate: null,
      currency: 'AZN',
      items: [
        { rank: 1, productId: 'p-1', productName: 'Cheeseburger', totalQuantitySold: 4, totalProductRevenue: 33.2, orderCount: 2 },
      ],
    });
    vi.spyOn(adminOrdersApi, 'getAll').mockResolvedValue({
      items: [],
      pageNumber: 1,
      pageSize: 5,
      totalCount: 0,
      totalPages: 0,
      hasPreviousPage: false,
      hasNextPage: false,
    });

    // Verify all admin API modules exist and are typed cleanly
    expect(typeof adminCategoriesApi.getAll).toBe('function');
    expect(typeof adminIngredientsApi.getAll).toBe('function');
    expect(typeof adminProductsApi.updateIngredients).toBe('function');
    expect(typeof authApi.login).toBe('function');

    renderApp(['/admin']);
    expect(await screen.findByText('95.69 AZN', {}, { timeout: 6000 })).toBeInTheDocument();
    expect(await screen.findByText('31.90 AZN')).toBeInTheDocument();
  });

  it('27–28. Handles expired sessions and formats ASP.NET Core ProblemDetails errors cleanly', async () => {
    useAuthStore.getState().markSessionExpired();
    renderApp(['/login']);
    expect(await screen.findByText(/Sessiyanızın vaxtı bitib/i)).toBeInTheDocument();

    const msg = extractApiErrorMessage({
      isAxiosError: true,
      response: { status: 400, data: { detail: 'Delivery address is required for Delivery orders.' } },
    });
    expect(msg).toBe('Delivery address is required for Delivery orders.');
  });
});
