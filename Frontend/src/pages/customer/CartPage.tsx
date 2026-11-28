import { useQuery } from '@tanstack/react-query';
import { AlertTriangle, Minus, Pencil, Plus, ShoppingBag, Trash2 } from 'lucide-react';
import { Link, useNavigate } from 'react-router-dom';
import { customerOrdersApi } from '@/api/endpoints';
import { EmptyState } from '@/components/common/StateViews';
import { useAuthStore } from '@/stores/authStore';
import { computeEstimatedPricing, useCartStore } from '@/stores/cartStore';
import { useTranslation } from '@/stores/languageStore';
import { formatMoney, resolveProductImage } from '@/utils/format';

export function CartPage() {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const user = useAuthStore((s) => s.user);
  const items = useCartStore((s) => s.items);
  const updateQuantity = useCartStore((s) => s.updateQuantity);
  const removeItem = useCartStore((s) => s.removeItem);
  const clearCart = useCartStore((s) => s.clearCart);

  const estimated = computeEstimatedPricing(items, 'Takeaway');

  // Authoritative server preview when Customer is authenticated
  const previewQuery = useQuery({
    queryKey: ['cart-preview', items.map((i) => `${i.key}:${i.quantity}`).join('|')],
    queryFn: ({ signal }) =>
      customerOrdersApi.previewOrder(
        {
          orderType: 'Takeaway',
          items: items.map((i) => ({
            productId: i.productId,
            quantity: i.quantity,
            removedIngredientIds: i.removedIngredientIds,
            addedIngredientIds: i.addedIngredientIds,
          })),
        },
        signal,
      ),
    enabled: Boolean(user?.role === 'Customer' && items.length > 0),
    retry: false,
  });

  const priceChanged =
    previewQuery.data !== undefined &&
    Math.abs(previewQuery.data.subtotal - estimated.subtotal) > 0.005;

  const displayPricing = previewQuery.data ?? estimated;

  return (
    <div className="mx-auto max-w-6xl px-4 py-10 sm:px-6 lg:px-8">
      <div className="flex flex-wrap items-center justify-between gap-4">
        <h1 className="text-3xl font-black text-[#191919]">{t.cart.title}</h1>
        {items.length > 0 && (
          <button
            type="button"
            onClick={clearCart}
            className="inline-flex items-center gap-1.5 rounded-xl border border-[#DC2626]/25 px-3.5 py-2 text-xs font-bold text-[#DC2626] transition hover:bg-[#DC2626]/10"
          >
            <Trash2 className="h-3.5 w-3.5" />
            {t.cart.clearCart}
          </button>
        )}
      </div>

      {items.length === 0 ? (
        <div className="mt-8">
          <EmptyState
            icon={<ShoppingBag className="h-7 w-7" />}
            title={t.cart.emptyTitle}
            description={t.cart.emptyDesc}
            action={
              <Link
                to="/menu"
                className="rounded-xl bg-[#FF5C00] px-5 py-2.5 text-sm font-bold text-white hover:bg-[#E04F00]"
              >
                {t.cart.browseMenu}
              </Link>
            }
          />
        </div>
      ) : (
        <div className="mt-8 grid grid-cols-1 gap-8 lg:grid-cols-12">
          <div className="space-y-4 lg:col-span-8">
            {(priceChanged || previewQuery.isError) && (
              <div
                role="alert"
                className="flex items-start gap-2.5 rounded-2xl border border-[#FFC83D] bg-[#FFC83D]/25 p-4 text-sm font-semibold text-[#191919]"
              >
                <AlertTriangle className="mt-0.5 h-5 w-5 shrink-0 text-[#FF5C00]" />
                <span>{t.checkout.priceChangeWarning}</span>
              </div>
            )}

            {items.map((item) => (
              <div
                key={item.key}
                className="flex flex-col gap-4 rounded-2xl border border-[#191919]/10 bg-white p-4 sm:flex-row sm:items-center"
              >
                <img
                  src={resolveProductImage(item.productName, item.categoryName)}
                  alt={item.productName}
                  className="h-24 w-full rounded-xl object-cover bg-[#FFF8ED] sm:w-28"
                />
                <div className="min-w-0 flex-1">
                  <div className="flex items-start justify-between gap-2">
                    <div>
                      <span className="text-[11px] font-bold uppercase text-[#FF5C00]">
                        {item.categoryName}
                      </span>
                      <h2 className="text-base font-extrabold text-[#191919]">{item.productName}</h2>
                    </div>
                    <button
                      type="button"
                      onClick={() => removeItem(item.key)}
                      className="text-[#777777] hover:text-[#DC2626]"
                      aria-label={t.cart.remove}
                    >
                      <Trash2 className="h-4 w-4" />
                    </button>
                  </div>

                  {(item.removedIngredients.length > 0 || item.addedIngredients.length > 0) && (
                    <div className="mt-2 flex flex-wrap gap-1.5">
                      {item.removedIngredients.map((rem) => (
                        <span
                          key={rem.ingredientId}
                          className="rounded-md bg-[#DC2626]/10 px-2 py-0.5 text-xs font-medium text-[#DC2626]"
                        >
                          − {rem.ingredientName}
                        </span>
                      ))}
                      {item.addedIngredients.map((add) => (
                        <span
                          key={add.ingredientId}
                          className="rounded-md bg-[#16A34A]/10 px-2 py-0.5 text-xs font-medium text-[#16A34A]"
                        >
                          + {add.ingredientName}
                        </span>
                      ))}
                    </div>
                  )}

                  <div className="mt-4 flex flex-wrap items-center justify-between gap-3">
                    <div className="inline-flex items-center gap-1 rounded-xl border border-[#191919]/15 bg-[#FFF8ED] p-1">
                      <button
                        type="button"
                        aria-label="Decrease quantity"
                        onClick={() => updateQuantity(item.key, item.quantity - 1)}
                        className="flex h-8 w-8 items-center justify-center rounded-lg hover:bg-white"
                      >
                        <Minus className="h-3.5 w-3.5" />
                      </button>
                      <span className="min-w-[2rem] text-center text-sm font-black">
                        {item.quantity}
                      </span>
                      <button
                        type="button"
                        aria-label="Increase quantity"
                        onClick={() => updateQuantity(item.key, item.quantity + 1)}
                        className="flex h-8 w-8 items-center justify-center rounded-lg hover:bg-white"
                      >
                        <Plus className="h-3.5 w-3.5" />
                      </button>
                    </div>

                    <div className="flex items-center gap-4">
                      <Link
                        to={`/products/${item.productId}?editKey=${encodeURIComponent(item.key)}`}
                        className="inline-flex items-center gap-1 text-xs font-bold text-[#777777] hover:text-[#FF5C00]"
                      >
                        <Pencil className="h-3.5 w-3.5" />
                        {t.cart.edit}
                      </Link>
                      <span className="text-lg font-black text-[#191919]">
                        {formatMoney(item.estimatedUnitPrice * item.quantity)}
                      </span>
                    </div>
                  </div>
                </div>
              </div>
            ))}
          </div>

          <div className="lg:col-span-4">
            <div className="sticky top-24 rounded-2xl border border-[#191919]/10 bg-white p-6">
              <h2 className="text-lg font-extrabold text-[#191919]">{t.product.summaryTitle}</h2>
              <div className="mt-4 space-y-2.5 text-sm">
                <div className="flex justify-between text-[#777777]">
                  <span>{t.cart.subtotal}</span>
                  <span className="font-bold text-[#191919]">{formatMoney(displayPricing.subtotal)}</span>
                </div>
                {displayPricing.discountAmount > 0 && (
                  <div className="flex justify-between text-[#16A34A]">
                    <span>
                      {t.cart.discount} ({displayPricing.discountPercentage}%)
                    </span>
                    <span className="font-bold">−{formatMoney(displayPricing.discountAmount)}</span>
                  </div>
                )}
                <div className="flex justify-between border-t border-[#191919]/10 pt-3 text-base font-black text-[#191919]">
                  <span>{t.cart.total}</span>
                  <span className="text-[#FF5C00]">{formatMoney(displayPricing.totalAmount)}</span>
                </div>
              </div>
              <p className="mt-2.5 text-xs text-[#777777]">{t.cart.estimateNote}</p>
              <button
                type="button"
                onClick={() => navigate('/checkout')}
                className="mt-5 w-full rounded-xl bg-[#FF5C00] py-3.5 text-sm font-bold text-white transition hover:bg-[#E04F00]"
              >
                {t.cart.proceedToCheckout}
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
