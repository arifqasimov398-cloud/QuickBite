export type UserRole = 'Customer' | 'Admin';
export type OrderType = 'DineIn' | 'Takeaway' | 'Delivery';
export type OrderStatus = 'Pending' | 'Confirmed' | 'Preparing' | 'Ready' | 'Completed' | 'Cancelled';
export type IngredientAction = 'Added' | 'Removed';

// Auth & User DTOs
export interface RegisterRequest {
  fullName: string;
  email: string;
  password: string;
  confirmPassword: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface AuthResponse {
  accessToken: string;
  tokenType: string;
  expiresAt: string;
  userId: string;
  fullName: string;
  email: string;
  role: UserRole;
}

export interface UserResponse {
  id: string;
  fullName: string;
  email: string;
  role: UserRole;
  isActive: boolean;
  createdAt: string;
}

// Category DTOs
export interface CategoryResponse {
  id: string;
  name: string;
  description: string | null;
  isActive: boolean;
  createdAt: string;
  updatedAt: string | null;
}

export interface CreateCategoryRequest {
  name: string;
  description?: string | null;
}

export interface UpdateCategoryRequest {
  name: string;
  description?: string | null;
}

// Ingredient DTOs
export interface IngredientResponse {
  id: string;
  name: string;
  description: string | null;
  isActive: boolean;
  createdAt: string;
  updatedAt: string | null;
}

export interface CreateIngredientRequest {
  name: string;
  description?: string | null;
}

export interface UpdateIngredientRequest {
  name: string;
  description?: string | null;
}

// Product & ProductIngredient DTOs
export interface PublicProductIngredientResponse {
  ingredientId: string;
  ingredientName: string;
  isDefault: boolean;
  isRequired: boolean;
  canRemove: boolean;
  canAdd: boolean;
  removalPrice: number;
  additionPrice: number;
}

export interface ProductIngredientResponse extends PublicProductIngredientResponse {
  isActive: boolean;
}

export interface PublicProductSummaryResponse {
  id: string;
  name: string;
  description: string | null;
  basePrice: number;
  categoryId: string;
  categoryName: string;
}

export interface ProductSummaryResponse extends PublicProductSummaryResponse {
  isActive: boolean;
  isAvailable: boolean;
}

export interface PublicProductDetailResponse {
  id: string;
  name: string;
  description: string | null;
  basePrice: number;
  categoryId: string;
  categoryName: string;
  ingredients: PublicProductIngredientResponse[];
}

export interface ProductDetailResponse {
  id: string;
  name: string;
  description: string | null;
  basePrice: number;
  categoryId: string;
  categoryName: string;
  isActive: boolean;
  isAvailable: boolean;
  ingredients: ProductIngredientResponse[];
  createdAt: string;
  updatedAt: string | null;
}

export interface MenuCategoryResponse {
  categoryId: string;
  categoryName: string;
  categoryDescription: string | null;
  products: PublicProductSummaryResponse[];
}

export interface CreateProductRequest {
  name: string;
  description?: string | null;
  basePrice: number;
  categoryId: string;
}

export interface UpdateProductRequest {
  name: string;
  description?: string | null;
  basePrice: number;
  categoryId: string;
}

export interface ProductIngredientRequest {
  ingredientId: string;
  isDefault: boolean;
  isRequired: boolean;
  canRemove: boolean;
  canAdd: boolean;
  removalPrice: number;
  additionPrice: number;
}

export interface UpdateProductIngredientsRequest {
  ingredients: ProductIngredientRequest[];
}

// Product Customization DTOs
export interface ProductCustomizationRequest {
  quantity: number;
  removedIngredientIds: string[];
  addedIngredientIds: string[];
}

export interface CustomizedIngredientAdjustmentResponse {
  ingredientId: string;
  ingredientName: string;
  priceDifference: number;
}

export interface CustomizedIngredientItemResponse {
  ingredientId: string;
  ingredientName: string;
  quantity: number;
  priceDifference: number;
}

export interface ProductCustomizationResponse {
  productId: string;
  productName: string;
  basePrice: number;
  quantity: number;
  standardIngredients: CustomizedIngredientItemResponse[];
  removedIngredients: CustomizedIngredientAdjustmentResponse[];
  addedIngredients: CustomizedIngredientAdjustmentResponse[];
  finalIngredients: CustomizedIngredientItemResponse[];
  totalRemovalAmount: number;
  totalAdditionAmount: number;
  customizedUnitPrice: number;
  totalPrice: number;
  currency: string;
}

// Order & Order Preview DTOs
export interface CreateOrderItemRequest {
  productId: string;
  quantity: number;
  removedIngredientIds: string[];
  addedIngredientIds: string[];
}

export interface CreateOrderRequest {
  orderType: OrderType;
  deliveryAddress?: string | null;
  items: CreateOrderItemRequest[];
}

export interface OrderPreviewItemResponse {
  productId: string;
  productName: string;
  basePrice: number;
  quantity: number;
  removedIngredients: CustomizedIngredientAdjustmentResponse[];
  addedIngredients: CustomizedIngredientAdjustmentResponse[];
  removalAmountPerUnit: number;
  additionAmountPerUnit: number;
  unitPrice: number;
  lineTotal: number;
}

export interface OrderPreviewResponse {
  orderType: OrderType;
  deliveryAddress: string | null;
  items: OrderPreviewItemResponse[];
  subtotal: number;
  discountPercentage: number;
  discountAmount: number;
  discountedSubtotal: number;
  deliveryFee: number;
  totalAmount: number;
  currency: string;
}

export interface OrderItemIngredientResponse {
  ingredientId: string;
  ingredientName: string;
  action: IngredientAction;
  priceDifference: number;
}

export interface OrderItemResponse {
  id: string;
  productId: string;
  productName: string;
  basePrice: number;
  quantity: number;
  removalAmountPerUnit: number;
  additionAmountPerUnit: number;
  unitPrice: number;
  lineTotal: number;
  ingredients: OrderItemIngredientResponse[];
}

export interface OrderSummaryResponse {
  id: string;
  orderType: OrderType;
  status: OrderStatus;
  subtotal: number;
  discountPercentage: number;
  discountAmount: number;
  deliveryFee: number;
  totalAmount: number;
  currency: string;
  itemCount: number;
  createdAt: string;
}

export interface AdminOrderSummaryResponse extends OrderSummaryResponse {
  userId: string;
  customerFullName: string;
  customerEmail: string;
}

export interface OrderDetailResponse {
  id: string;
  userId: string;
  customerFullName: string;
  customerEmail: string;
  orderType: OrderType;
  status: OrderStatus;
  deliveryAddress: string | null;
  subtotal: number;
  discountPercentage: number;
  discountAmount: number;
  deliveryFee: number;
  totalAmount: number;
  currency: string;
  items: OrderItemResponse[];
  createdAt: string;
  updatedAt: string | null;
}

export interface OrderStatusResponse {
  orderId: string;
  previousStatus: OrderStatus;
  currentStatus: OrderStatus;
  updatedAt: string;
}

export interface PagedResponse<T> {
  items: T[];
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface OrderFilterParams {
  fromDate?: string;
  toDate?: string;
  status?: OrderStatus | '';
  orderType?: OrderType | '';
  customerId?: string;
  pageNumber?: number;
  pageSize?: number;
  sortBy?: 'CreatedAt' | 'TotalAmount' | 'Status' | 'OrderType';
  sortDirection?: 'Asc' | 'Desc';
}

// Sales Report DTOs
export interface SalesReportFilterParams {
  fromDate?: string;
  toDate?: string;
}

export interface GeneralSalesReportResponse {
  fromDate: string | null;
  toDate: string | null;
  totalOrders: number;
  completedOrders: number;
  cancelledOrders: number;
  activeOrders: number;
  totalRevenue: number;
  averageOrderAmount: number;
  currency: string;
}

export interface TopSellingProductItemResponse {
  rank: number;
  productId: string;
  productName: string;
  totalQuantitySold: number;
  totalProductRevenue: number;
  orderCount: number;
}

export interface TopSellingProductsReportResponse {
  fromDate: string | null;
  toDate: string | null;
  items: TopSellingProductItemResponse[];
  currency: string;
}

export interface ProblemDetails {
  type?: string;
  title?: string;
  status?: number;
  detail?: string;
  instance?: string;
  traceId?: string;
  errors?: Record<string, string[]>;
}
