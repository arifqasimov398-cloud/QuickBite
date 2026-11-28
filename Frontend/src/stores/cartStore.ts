import { create } from 'zustand';
import { persist } from 'zustand/middleware';

export interface CartIngredientMeta {
  ingredientId: string;
  ingredientName: string;
  priceDifference: number;
}

export interface CartItem {
  /** Deterministic key combining productId + sorted removedIds + sorted addedIds. */
  key: string;
  productId: string;
  productName: string;
  categoryName: string;
  basePrice: number;
  quantity: number;
  removedIngredientIds: string[];
  addedIngredientIds: string[];
  removedIngredients: CartIngredientMeta[];
  addedIngredients: CartIngredientMeta[];
  estimatedUnitPrice: number;
}

export function buildCartItemKey(
  productId: string,
  removedIngredientIds: string[],
  addedIngredientIds: string[],
): string {
  const rem = [...removedIngredientIds].sort().join(',');
  const add = [...addedIngredientIds].sort().join(',');
  return `${productId}::R[${rem}]::A[${add}]`;
}

interface CartState {
  items: CartItem[];
  isDrawerOpen: boolean;
  addItem: (item: Omit<CartItem, 'key'>) => void;
  updateQuantity: (key: string, quantity: number) => void;
  replaceItem: (oldKey: string, nextItem: Omit<CartItem, 'key'>) => void;
  removeItem: (key: string) => void;
  clearCart: () => void;
  openDrawer: () => void;
  closeDrawer: () => void;
}

export const useCartStore = create<CartState>()(
  persist(
    (set) => ({
      items: [],
      isDrawerOpen: false,

      addItem: (item) =>
        set((state) => {
          const sortedRemoved = [...item.removedIngredientIds].sort();
          const sortedAdded = [...item.addedIngredientIds].sort();
          const key = buildCartItemKey(item.productId, sortedRemoved, sortedAdded);
          const existing = state.items.find((i) => i.key === key);

          if (existing) {
            return {
              items: state.items.map((i) =>
                i.key === key
                  ? {
                      ...i,
                      quantity: i.quantity + item.quantity,
                      estimatedUnitPrice: item.estimatedUnitPrice,
                    }
                  : i,
              ),
            };
          }

          return {
            items: [
              ...state.items,
              {
                ...item,
                removedIngredientIds: sortedRemoved,
                addedIngredientIds: sortedAdded,
                key,
              },
            ],
          };
        }),

      updateQuantity: (key, quantity) =>
        set((state) => {
          if (quantity <= 0) {
            return { items: state.items.filter((i) => i.key !== key) };
          }
          return {
            items: state.items.map((i) => (i.key === key ? { ...i, quantity } : i)),
          };
        }),

      replaceItem: (oldKey, nextItem) =>
        set((state) => {
          const sortedRemoved = [...nextItem.removedIngredientIds].sort();
          const sortedAdded = [...nextItem.addedIngredientIds].sort();
          const newKey = buildCartItemKey(nextItem.productId, sortedRemoved, sortedAdded);

          const withoutOld = state.items.filter((i) => i.key !== oldKey);
          const collision = withoutOld.find((i) => i.key === newKey);

          if (collision) {
            return {
              items: withoutOld.map((i) =>
                i.key === newKey
                  ? {
                      ...i,
                      quantity: i.quantity + nextItem.quantity,
                      estimatedUnitPrice: nextItem.estimatedUnitPrice,
                    }
                  : i,
              ),
            };
          }

          return {
            items: [
              ...withoutOld,
              {
                ...nextItem,
                removedIngredientIds: sortedRemoved,
                addedIngredientIds: sortedAdded,
                key: newKey,
              },
            ],
          };
        }),

      removeItem: (key) =>
        set((state) => ({
          items: state.items.filter((i) => i.key !== key),
        })),

      clearCart: () => set({ items: [] }),

      openDrawer: () => set({ isDrawerOpen: true }),
      closeDrawer: () => set({ isDrawerOpen: false }),
    }),
    {
      name: 'quickbite_cart_v1',
      partialize: (state) => ({ items: state.items }),
    },
  ),
);

export function computeEstimatedPricing(items: CartItem[], orderType: 'DineIn' | 'Takeaway' | 'Delivery' = 'Delivery') {
  const subtotal = Number(
    items.reduce((acc, item) => acc + item.estimatedUnitPrice * item.quantity, 0).toFixed(2),
  );
  const discountPercentage = subtotal >= 50 ? 15 : subtotal >= 30 ? 10 : 0;
  const discountAmount = Number(((subtotal * discountPercentage) / 100).toFixed(2));
  const discountedSubtotal = Number((subtotal - discountAmount).toFixed(2));
  const deliveryFee =
    orderType === 'Delivery' && subtotal > 0 && subtotal < 50 ? 2.5 : 0;
  const totalAmount = Number((discountedSubtotal + deliveryFee).toFixed(2));

  return {
    subtotal,
    discountPercentage,
    discountAmount,
    discountedSubtotal,
    deliveryFee,
    totalAmount,
  };
}
