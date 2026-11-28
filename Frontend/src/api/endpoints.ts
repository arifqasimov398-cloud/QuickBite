import { apiClient } from '@/api/client';
import type {
  AdminOrderSummaryResponse,
  AuthResponse,
  CategoryResponse,
  CreateCategoryRequest,
  CreateIngredientRequest,
  CreateOrderRequest,
  CreateProductRequest,
  GeneralSalesReportResponse,
  IngredientResponse,
  LoginRequest,
  MenuCategoryResponse,
  OrderDetailResponse,
  OrderFilterParams,
  OrderPreviewResponse,
  OrderStatus,
  OrderStatusResponse,
  OrderSummaryResponse,
  PagedResponse,
  ProductCustomizationRequest,
  ProductCustomizationResponse,
  ProductDetailResponse,
  ProductIngredientResponse,
  ProductSummaryResponse,
  PublicProductDetailResponse,
  PublicProductSummaryResponse,
  RegisterRequest,
  SalesReportFilterParams,
  TopSellingProductsReportResponse,
  UpdateCategoryRequest,
  UpdateIngredientRequest,
  UpdateProductIngredientsRequest,
  UpdateProductRequest,
  UserResponse,
} from '@/types/api';

function cleanParams<T extends object>(params?: T): Record<string, string | number | boolean> {
  if (!params) return {};
  const result: Record<string, string | number | boolean> = {};
  for (const [key, value] of Object.entries(params)) {
    if (value !== undefined && value !== null && value !== '') {
      result[key] = value as string | number | boolean;
    }
  }
  return result;
}

export const authApi = {
  register: async (payload: RegisterRequest): Promise<UserResponse> => {
    const { data } = await apiClient.post<UserResponse>('/api/auth/register', payload);
    return data;
  },
  login: async (payload: LoginRequest): Promise<AuthResponse> => {
    const { data } = await apiClient.post<AuthResponse>('/api/auth/login', payload);
    return data;
  },
  me: async (): Promise<UserResponse> => {
    const { data } = await apiClient.get<UserResponse>('/api/auth/me');
    return data;
  },
};

export const publicMenuApi = {
  getMenu: async (signal?: AbortSignal): Promise<MenuCategoryResponse[]> => {
    const { data } = await apiClient.get<MenuCategoryResponse[]>('/api/menu', { signal });
    return data;
  },
  getCategories: async (signal?: AbortSignal): Promise<CategoryResponse[]> => {
    const { data } = await apiClient.get<CategoryResponse[]>('/api/categories', { signal });
    return data;
  },
  getProducts: async (
    params?: { categoryId?: string; search?: string },
    signal?: AbortSignal,
  ): Promise<PublicProductSummaryResponse[]> => {
    const { data } = await apiClient.get<PublicProductSummaryResponse[]>('/api/products', {
      params: cleanParams(params),
      signal,
    });
    return data;
  },
  getProductById: async (id: string, signal?: AbortSignal): Promise<PublicProductDetailResponse> => {
    const { data } = await apiClient.get<PublicProductDetailResponse>(`/api/products/${id}`, { signal });
    return data;
  },
};

export const customerOrdersApi = {
  customizeProduct: async (
    productId: string,
    payload: ProductCustomizationRequest,
    signal?: AbortSignal,
  ): Promise<ProductCustomizationResponse> => {
    const { data } = await apiClient.post<ProductCustomizationResponse>(
      `/api/products/${productId}/customize`,
      payload,
      { signal },
    );
    return data;
  },
  previewOrder: async (
    payload: CreateOrderRequest,
    signal?: AbortSignal,
  ): Promise<OrderPreviewResponse> => {
    const { data } = await apiClient.post<OrderPreviewResponse>('/api/orders/preview', payload, {
      signal,
    });
    return data;
  },
  createOrder: async (payload: CreateOrderRequest): Promise<OrderDetailResponse> => {
    const { data } = await apiClient.post<OrderDetailResponse>('/api/orders', payload);
    return data;
  },
  getMyOrders: async (
    params?: OrderFilterParams,
    signal?: AbortSignal,
  ): Promise<PagedResponse<OrderSummaryResponse>> => {
    const { data } = await apiClient.get<PagedResponse<OrderSummaryResponse>>('/api/orders', {
      params: cleanParams(params),
      signal,
    });
    return data;
  },
  getMyOrderById: async (id: string, signal?: AbortSignal): Promise<OrderDetailResponse> => {
    const { data } = await apiClient.get<OrderDetailResponse>(`/api/orders/${id}`, { signal });
    return data;
  },
  cancelMyOrder: async (id: string): Promise<OrderStatusResponse> => {
    const { data } = await apiClient.patch<OrderStatusResponse>(`/api/orders/${id}/cancel`);
    return data;
  },
};

export const adminCategoriesApi = {
  getAll: async (signal?: AbortSignal): Promise<CategoryResponse[]> => {
    const { data } = await apiClient.get<CategoryResponse[]>('/api/admin/categories', { signal });
    return data;
  },
  create: async (payload: CreateCategoryRequest): Promise<CategoryResponse> => {
    const { data } = await apiClient.post<CategoryResponse>('/api/admin/categories', payload);
    return data;
  },
  update: async (id: string, payload: UpdateCategoryRequest): Promise<CategoryResponse> => {
    const { data } = await apiClient.put<CategoryResponse>(`/api/admin/categories/${id}`, payload);
    return data;
  },
  activate: async (id: string): Promise<void> => {
    await apiClient.patch(`/api/admin/categories/${id}/activate`);
  },
  deactivate: async (id: string): Promise<void> => {
    await apiClient.patch(`/api/admin/categories/${id}/deactivate`);
  },
};

export const adminIngredientsApi = {
  getAll: async (isActive?: boolean, signal?: AbortSignal): Promise<IngredientResponse[]> => {
    const { data } = await apiClient.get<IngredientResponse[]>('/api/admin/ingredients', {
      params: isActive === undefined ? {} : { isActive },
      signal,
    });
    return data;
  },
  create: async (payload: CreateIngredientRequest): Promise<IngredientResponse> => {
    const { data } = await apiClient.post<IngredientResponse>('/api/admin/ingredients', payload);
    return data;
  },
  update: async (id: string, payload: UpdateIngredientRequest): Promise<IngredientResponse> => {
    const { data } = await apiClient.put<IngredientResponse>(`/api/admin/ingredients/${id}`, payload);
    return data;
  },
  activate: async (id: string): Promise<void> => {
    await apiClient.patch(`/api/admin/ingredients/${id}/activate`);
  },
  deactivate: async (id: string): Promise<void> => {
    await apiClient.patch(`/api/admin/ingredients/${id}/deactivate`);
  },
};

export const adminProductsApi = {
  getAll: async (
    params?: { categoryId?: string; isActive?: boolean; search?: string },
    signal?: AbortSignal,
  ): Promise<ProductSummaryResponse[]> => {
    const { data } = await apiClient.get<ProductSummaryResponse[]>('/api/admin/products', {
      params: cleanParams(params),
      signal,
    });
    return data;
  },
  getById: async (id: string, signal?: AbortSignal): Promise<ProductDetailResponse> => {
    const { data } = await apiClient.get<ProductDetailResponse>(`/api/admin/products/${id}`, {
      signal,
    });
    return data;
  },
  create: async (payload: CreateProductRequest): Promise<ProductDetailResponse> => {
    const { data } = await apiClient.post<ProductDetailResponse>('/api/admin/products', payload);
    return data;
  },
  update: async (id: string, payload: UpdateProductRequest): Promise<ProductDetailResponse> => {
    const { data } = await apiClient.put<ProductDetailResponse>(`/api/admin/products/${id}`, payload);
    return data;
  },
  activate: async (id: string): Promise<void> => {
    await apiClient.patch(`/api/admin/products/${id}/activate`);
  },
  deactivate: async (id: string): Promise<void> => {
    await apiClient.patch(`/api/admin/products/${id}/deactivate`);
  },
  getIngredients: async (id: string, signal?: AbortSignal): Promise<ProductIngredientResponse[]> => {
    const { data } = await apiClient.get<ProductIngredientResponse[]>(
      `/api/admin/products/${id}/ingredients`,
      { signal },
    );
    return data;
  },
  updateIngredients: async (
    id: string,
    payload: UpdateProductIngredientsRequest,
  ): Promise<ProductIngredientResponse[]> => {
    const { data } = await apiClient.put<ProductIngredientResponse[]>(
      `/api/admin/products/${id}/ingredients`,
      payload,
    );
    return data;
  },
};

export const adminOrdersApi = {
  getAll: async (
    params?: OrderFilterParams,
    signal?: AbortSignal,
  ): Promise<PagedResponse<AdminOrderSummaryResponse>> => {
    const { data } = await apiClient.get<PagedResponse<AdminOrderSummaryResponse>>(
      '/api/admin/orders',
      {
        params: cleanParams(params),
        signal,
      },
    );
    return data;
  },
  getById: async (id: string, signal?: AbortSignal): Promise<OrderDetailResponse> => {
    const { data } = await apiClient.get<OrderDetailResponse>(`/api/admin/orders/${id}`, { signal });
    return data;
  },
  updateStatus: async (id: string, status: OrderStatus): Promise<OrderStatusResponse> => {
    const { data } = await apiClient.patch<OrderStatusResponse>(`/api/admin/orders/${id}/status`, {
      status,
    });
    return data;
  },
  cancel: async (id: string): Promise<OrderStatusResponse> => {
    const { data } = await apiClient.patch<OrderStatusResponse>(`/api/admin/orders/${id}/cancel`);
    return data;
  },
};

export const adminReportsApi = {
  getSalesSummary: async (
    params?: SalesReportFilterParams,
    signal?: AbortSignal,
  ): Promise<GeneralSalesReportResponse> => {
    const { data } = await apiClient.get<GeneralSalesReportResponse>(
      '/api/admin/reports/sales-summary',
      {
        params: cleanParams(params),
        signal,
      },
    );
    return data;
  },
  getTopSellingProducts: async (
    params?: SalesReportFilterParams,
    signal?: AbortSignal,
  ): Promise<TopSellingProductsReportResponse> => {
    const { data } = await apiClient.get<TopSellingProductsReportResponse>(
      '/api/admin/reports/top-selling-products',
      {
        params: cleanParams(params),
        signal,
      },
    );
    return data;
  },
};
