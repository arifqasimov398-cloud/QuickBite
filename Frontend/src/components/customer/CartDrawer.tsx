import { Minus, Plus, ShoppingBag, Trash2, X, Pencil } from 'lucide-react';
import { AnimatePresence, motion } from 'motion/react';
import { Link, useNavigate } from 'react-router-dom';
import { computeEstimatedPricing, useCartStore } from '@/stores/cartStore';
import { useTranslation } from '@/stores/languageStore';
import { formatMoney, resolveProductImage } from '@/utils/format';

export function CartDrawer() {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const items = useCartStore((s) => s.items);
  const isOpen = useCartStore((s) => s.isDrawerOpen);
  const closeDrawer = useCartStore((s) => s.closeDrawer);
  const updateQuantity = useCartStore((s) => s.updateQuantity);
  const removeItem = useCartStore((s) => s.removeItem);

  const pricing = computeEstimatedPricing(items, 'Delivery');

  return (
    <AnimatePresence>
      {isOpen && (
        <div
          className="fixed inset-0 z-50 flex justify-end"
          role="dialog"
          aria-modal="true"
          aria-label={t.cart.title}
        >
          <motion.div
            initial={{ opacity: 0 }}
            animate={{ opacity: 1 }}
            exit={{ opacity: 0 }}
            className="fixed inset-0 bg-black/50"
            onClick={closeDrawer}
          />
          <motion.aside
            initial={{ x: '100%' }}
            animate={{ x: 0 }}
            exit={{ x: '100%' }}
            transition={{ type: 'spring', damping: 28, stiffness: 320 }}
            className="relative z-10 flex h-full w-full max-w-md flex-col bg-[#FFF8ED] shadow-2xl"
          >
            <div className="flex items-center justify-between border-b border-[#191919]/10 bg-white px-5 py-4">
              <div className="flex items-center gap-2.5">
                <ShoppingBag className="h-5 w-5 text-[#FF5C00]" />
                <h2 className="text-lg font-bold text-[#191919]">{t.cart.title}</h2>
                <span className="rounded-lg bg-[#FFF8ED] px-2 py-0.5 text-xs font-bold text-[#FF5C00]">
                  {items.reduce((sum, i) => sum + i.quantity, 0)}
                </span>
              </div>
              <button
                type="button"
                onClick={closeDrawer}
                aria-label={t.common.close}
                className="rounded-lg p-2 text-[#777777] transition hover:bg-[#FFF8ED] hover:text-[#191919]"
              >
                <X className="h-5 w-5" />
              </button>
            </div>

            {items.length === 0 ? (
              <div className="flex flex-1 flex-col items-center justify-center px-6 text-center">
                <div className="mb-4 flex h-16 w-16 items-center justify-center rounded-2xl bg-white text-[#FF5C00] shadow-sm">
                  <ShoppingBag className="h-8 w-8" />
                </div>
                <p className="text-base font-bold text-[#191919]">{t.cart.emptyTitle}</p>
                <p className="mt-1 text-sm text-[#777777]">{t.cart.emptyDesc}</p>
                <button
                  type="button"
                  onClick={() => {
                    closeDrawer();
                    navigate('/menu');
                  }}
                  className="mt-5 rounded-xl bg-[#FF5C00] px-5 py-2.5 text-sm font-semibold text-white transition hover:bg-[#E04F00]"
                >
                  {t.cart.browseMenu}
                </button>
              </div>
            ) : (
              <>
                <div className="flex-1 space-y-3 overflow-y-auto p-4">
                  {items.map((item) => (
                    <div
                      key={item.key}
                      className="rounded-2xl border border-[#191919]/10 bg-white p-3.5 shadow-xs"
                    >
                      <div className="flex gap-3">
                        <img
                          src={resolveProductImage(item.productName, item.categoryName)}
                          alt={item.productName}
                          className="h-16 w-16 shrink-0 rounded-xl object-cover bg-[#FFF8ED]"
                        />
                        <div className="min-w-0 flex-1">
                          <div className="flex items-start justify-between gap-2">
                            <h3 className="truncate text-sm font-bold text-[#191919]">
                              {item.productName}
                            </h3>
                            <button
                              type="button"
                              onClick={() => removeItem(item.key)}
                              aria-label={t.cart.remove}
                              className="text-[#777777] transition hover:text-[#DC2626]"
                            >
                              <Trash2 className="h-4 w-4" />
                            </button>
                          </div>

                          {(item.removedIngredients.length > 0 || item.addedIngredients.length > 0) && (
                            <div className="mt-1 flex flex-wrap gap-1">
                              {item.removedIngredients.map((rem) => (
                                <span
                                  key={rem.ingredientId}
                                  className="rounded bg-[#DC2626]/10 px-1.5 py-0.5 text-[11px] font-medium text-[#DC2626]"
                                >
                                  − {rem.ingredientName}
                                </span>
                              ))}
                              {item.addedIngredients.map((add) => (
                                <span
                                  key={add.ingredientId}
                                  className="rounded bg-[#16A34A]/10 px-1.5 py-0.5 text-[11px] font-medium text-[#16A34A]"
                                >
                                  + {add.ingredientName}
                                </span>
                              ))}
                            </div>
                          )}

                          <div className="mt-2.5 flex items-center justify-between">
                            <div className="inline-flex items-center gap-1 rounded-lg border border-[#191919]/15 bg-[#FFF8ED] p-0.5">
                              <button
                                type="button"
                                aria-label="Decrease quantity"
                                onClick={() => updateQuantity(item.key, item.quantity - 1)}
                                className="flex h-7 w-7 items-center justify-center rounded-md text-[#191919] transition hover:bg-white"
                              >
                                <Minus className="h-3.5 w-3.5" />
                              </button>
                              <span className="min-w-[1.5rem] text-center text-xs font-bold">
                                {item.quantity}
                              </span>
                              <button
                                type="button"
                                aria-label="Increase quantity"
                                onClick={() => updateQuantity(item.key, item.quantity + 1)}
                                className="flex h-7 w-7 items-center justify-center rounded-md text-[#191919] transition hover:bg-white"
                              >
                                <Plus className="h-3.5 w-3.5" />
                              </button>
                            </div>

                            <div className="flex items-center gap-2.5">
                              <Link
                                to={`/products/${item.productId}?editKey=${encodeURIComponent(item.key)}`}
                                onClick={closeDrawer}
                                className="inline-flex items-center gap-1 text-xs font-medium text-[#777777] hover:text-[#FF5C00]"
                              >
                                <Pencil className="h-3 w-3" />
                                {t.cart.edit}
                              </Link>
                              <span className="text-sm font-bold text-[#191919]">
                                {formatMoney(item.estimatedUnitPrice * item.quantity)}
                              </span>
                            </div>
                          </div>
                        </div>
                      </div>
                    </div>
                  ))}
                </div>

                <div className="border-t border-[#191919]/10 bg-white p-5">
                  <div className="space-y-1.5 text-sm">
                    <div className="flex justify-between text-[#777777]">
                      <span>{t.cart.subtotal}</span>
                      <span className="font-semibold text-[#191919]">{formatMoney(pricing.subtotal)}</span>
                    </div>
                    {pricing.discountAmount > 0 && (
                      <div className="flex justify-between text-[#16A34A]">
                        <span>
                          {t.cart.discount} ({pricing.discountPercentage}%)
                        </span>
                        <span className="font-semibold">−{formatMoney(pricing.discountAmount)}</span>
                      </div>
                    )}
                    <div className="flex justify-between text-[#777777]">
                      <span>{t.cart.deliveryFee}</span>
                      <span className="font-semibold text-[#191919]">
                        {pricing.deliveryFee === 0 ? t.cart.free : formatMoney(pricing.deliveryFee)}
                      </span>
                    </div>
                    <div className="flex justify-between border-t border-[#191919]/10 pt-2 text-base font-extrabold text-[#191919]">
                      <span>{t.cart.total}</span>
                      <span className="text-[#FF5C00]">{formatMoney(pricing.totalAmount)}</span>
                    </div>
                  </div>

                  <p className="mt-2 text-[11px] text-[#777777]">{t.cart.estimateNote}</p>

                  <div className="mt-4 grid grid-cols-1 gap-2">
                    <button
                      type="button"
                      onClick={() => {
                        closeDrawer();
                        navigate('/checkout');
                      }}
                      className="w-full rounded-xl bg-[#FF5C00] px-4 py-3 text-sm font-bold text-white transition hover:bg-[#E04F00]"
                    >
                      {t.cart.proceedToCheckout}
                    </button>
                    <button
                      type="button"
                      onClick={() => {
                        closeDrawer();
                        navigate('/cart');
                      }}
                      className="w-full rounded-xl border border-[#191919]/15 px-4 py-2.5 text-sm font-semibold text-[#191919] transition hover:bg-[#FFF8ED]"
                    >
                      {t.cart.viewFullCart}
                    </button>
                  </div>
                </div>
              </>
            )}
          </motion.aside>
        </div>
      )}
    </AnimatePresence>
  );
}
