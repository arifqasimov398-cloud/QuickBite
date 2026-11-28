import { zodResolver } from '@hookform/resolvers/zod';
import { useMutation, useQuery } from '@tanstack/react-query';
import { AlertCircle, CheckCircle2, Info, MapPin, ShoppingBag, Store, Truck, Utensils } from 'lucide-react';
import { useForm, useWatch } from 'react-hook-form';
import { Link, useNavigate } from 'react-router-dom';
import { toast } from 'sonner';
import { customerOrdersApi } from '@/api/endpoints';
import { EmptyState } from '@/components/common/StateViews';
import { checkoutSchema, type CheckoutFormValues } from '@/schemas/validation';
import { useCartStore } from '@/stores/cartStore';
import { useTranslation } from '@/stores/languageStore';
import type { CreateOrderRequest, OrderType } from '@/types/api';
import { extractApiErrorMessage, formatMoney } from '@/utils/format';

export function CheckoutPage() {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const items = useCartStore((s) => s.items);
  const clearCart = useCartStore((s) => s.clearCart);

  const {
    register,
    control,
    setValue,
    handleSubmit,
    formState: { errors },
  } = useForm<CheckoutFormValues>({
    resolver: zodResolver(checkoutSchema),
    defaultValues: {
      orderType: 'Delivery',
      deliveryAddress: '',
    },
  });

  const orderType = useWatch({ control, name: 'orderType' });
  const deliveryAddress = useWatch({ control, name: 'deliveryAddress' });

  const orderItemsPayload = items.map((i) => ({
    productId: i.productId,
    quantity: i.quantity,
    removedIngredientIds: i.removedIngredientIds,
    addedIngredientIds: i.addedIngredientIds,
  }));

  // Live authoritative server preview whenever orderType/address/items are valid
  const canPreview =
    items.length > 0 &&
    (orderType !== 'Delivery' || Boolean(deliveryAddress && deliveryAddress.trim().length > 0));

  const previewQuery = useQuery({
    queryKey: [
      'checkout-preview',
      orderType,
      orderType === 'Delivery' ? deliveryAddress?.trim() : '',
      items.map((i) => `${i.key}:${i.quantity}`).join('|'),
    ],
    queryFn: ({ signal }) =>
      customerOrdersApi.previewOrder(
        {
          orderType,
          deliveryAddress: orderType === 'Delivery' ? deliveryAddress?.trim() : null,
          items: orderItemsPayload,
        },
        signal,
      ),
    enabled: canPreview,
    retry: false,
  });

  const createOrderMutation = useMutation({
    mutationFn: (payload: CreateOrderRequest) => customerOrdersApi.createOrder(payload),
    onSuccess: (created) => {
      clearCart();
      toast.success(t.checkout.orderSuccess);
      navigate(`/orders/${created.id}`, { replace: true });
    },
    onError: (error) => {
      toast.error(extractApiErrorMessage(error));
    },
  });

  const onSubmit = (values: CheckoutFormValues) => {
    if (createOrderMutation.isPending || items.length === 0) return;

    // Never send client-calculated prices, discounts, status, or userId
    createOrderMutation.mutate({
      orderType: values.orderType,
      deliveryAddress: values.orderType === 'Delivery' ? values.deliveryAddress?.trim() : null,
      items: orderItemsPayload,
    });
  };

  if (items.length === 0) {
    return (
      <div className="mx-auto max-w-3xl px-4 py-12">
        <EmptyState
          icon={<ShoppingBag className="h-7 w-7" />}
          title={t.cart.emptyTitle}
          description={t.cart.emptyDesc}
          action={
            <Link
              to="/menu"
              className="rounded-xl bg-[#FF5C00] px-5 py-2.5 text-sm font-bold text-white"
            >
              {t.cart.browseMenu}
            </Link>
          }
        />
      </div>
    );
  }

  const orderTypes: Array<{ value: OrderType; label: string; icon: typeof Truck }> = [
    { value: 'DineIn', label: t.orders.types.DineIn, icon: Utensils },
    { value: 'Takeaway', label: t.orders.types.Takeaway, icon: Store },
    { value: 'Delivery', label: t.orders.types.Delivery, icon: Truck },
  ];

  return (
    <div className="mx-auto max-w-6xl px-4 py-10 sm:px-6 lg:px-8">
      <h1 className="text-3xl font-black text-[#191919]">{t.checkout.title}</h1>
      <p className="mt-1.5 text-sm text-[#777777]">{t.checkout.subtitle}</p>

      <form onSubmit={handleSubmit(onSubmit)} className="mt-8 grid grid-cols-1 gap-8 lg:grid-cols-12" noValidate>
        {/* Left: Fulfillment & Demo Notice */}
        <div className="space-y-6 lg:col-span-7">
          <div className="rounded-2xl border border-[#191919]/10 bg-white p-6">
            <h2 className="text-base font-extrabold text-[#191919]">{t.checkout.orderTypeLabel}</h2>
            <div className="mt-4 grid grid-cols-1 gap-3 sm:grid-cols-3">
              {orderTypes.map((opt) => {
                const Icon = opt.icon;
                const active = orderType === opt.value;
                return (
                  <button
                    key={opt.value}
                    type="button"
                    onClick={() => setValue('orderType', opt.value, { shouldValidate: true })}
                    aria-pressed={active}
                    className={`flex flex-col items-center gap-2 rounded-2xl border p-4 text-center transition ${
                      active
                        ? 'border-[#FF5C00] bg-[#FF5C00]/10 text-[#FF5C00]'
                        : 'border-[#191919]/12 bg-[#FFF8ED]/50 text-[#191919] hover:border-[#FF5C00]/50'
                    }`}
                  >
                    <Icon className="h-6 w-6" />
                    <span className="text-sm font-bold">{opt.label}</span>
                  </button>
                );
              })}
            </div>

            {orderType === 'Delivery' && (
              <div className="mt-5">
                <label
                  htmlFor="delivery-address"
                  className="mb-1.5 block text-sm font-bold text-[#191919]"
                >
                  {t.checkout.deliveryAddressLabel} *
                </label>
                <div className="relative">
                  <MapPin className="pointer-events-none absolute left-3.5 top-3.5 h-4 w-4 text-[#777777]" />
                  <input
                    id="delivery-address"
                    type="text"
                    {...register('deliveryAddress')}
                    placeholder={t.checkout.deliveryAddressPlaceholder}
                    className="w-full rounded-xl border border-[#191919]/15 bg-white py-3 pl-10 pr-4 text-sm text-[#191919] focus:border-[#FF5C00] focus:outline-none"
                  />
                </div>
                {errors.deliveryAddress && (
                  <p className="mt-1.5 text-xs font-semibold text-[#DC2626]">
                    {errors.deliveryAddress.message}
                  </p>
                )}
              </div>
            )}
          </div>

          <div className="flex items-start gap-3 rounded-2xl border border-[#FFC83D] bg-[#FFC83D]/20 p-5">
            <Info className="mt-0.5 h-5 w-5 shrink-0 text-[#FF5C00]" />
            <div>
              <h3 className="text-sm font-extrabold text-[#191919]">{t.checkout.demoNoticeTitle}</h3>
              <p className="mt-1 text-xs leading-relaxed text-[#777777]">{t.checkout.demoNoticeBody}</p>
            </div>
          </div>
        </div>

        {/* Right: Live Server Preview Summary */}
        <div className="lg:col-span-5">
          <div className="sticky top-24 rounded-2xl border border-[#191919]/10 bg-white p-6 shadow-sm">
            <h2 className="text-lg font-extrabold text-[#191919]">{t.checkout.summaryTitle}</h2>

            {previewQuery.isError && (
              <div
                role="alert"
                className="mt-4 flex items-start gap-2 rounded-xl border border-[#DC2626]/30 bg-[#DC2626]/10 p-3 text-xs font-semibold text-[#DC2626]"
              >
                <AlertCircle className="mt-0.5 h-4 w-4 shrink-0" />
                <span>{extractApiErrorMessage(previewQuery.error)}</span>
              </div>
            )}

            <div className="mt-4 divide-y divide-[#191919]/10">
              {(previewQuery.data?.items ?? items.map((i) => ({
                productId: i.productId,
                productName: i.productName,
                quantity: i.quantity,
                lineTotal: i.estimatedUnitPrice * i.quantity,
                removedIngredients: i.removedIngredients,
                addedIngredients: i.addedIngredients,
              }))).map((line, idx) => (
                <div key={`${line.productId}-${idx}`} className="py-3 text-sm">
                  <div className="flex justify-between gap-2">
                    <span className="font-bold text-[#191919]">
                      {line.quantity} × {line.productName}
                    </span>
                    <span className="font-bold text-[#191919]">{formatMoney(line.lineTotal)}</span>
                  </div>
                  {(line.removedIngredients.length > 0 || line.addedIngredients.length > 0) && (
                    <p className="mt-0.5 text-xs text-[#777777]">
                      {line.removedIngredients.map((r) => `−${r.ingredientName}`).join(', ')}
                      {line.removedIngredients.length > 0 && line.addedIngredients.length > 0 ? ' · ' : ''}
                      {line.addedIngredients.map((a) => `+${a.ingredientName}`).join(', ')}
                    </p>
                  )}
                </div>
              ))}
            </div>

            {previewQuery.isLoading ? (
              <div className="mt-4 space-y-2 animate-pulse">
                <div className="h-4 w-full rounded bg-[#F7ECDA]" />
                <div className="h-4 w-2/3 rounded bg-[#F7ECDA]" />
                <div className="h-6 w-full rounded bg-[#F7ECDA]" />
              </div>
            ) : previewQuery.data ? (
              <div className="mt-4 space-y-2 border-t border-[#191919]/10 pt-4 text-sm">
                <div className="flex justify-between text-[#777777]">
                  <span>{t.cart.subtotal}</span>
                  <span className="font-semibold text-[#191919]">
                    {formatMoney(previewQuery.data.subtotal)}
                  </span>
                </div>
                <div className="flex justify-between text-[#16A34A]">
                  <span>
                    {t.cart.discount} ({previewQuery.data.discountPercentage}%)
                  </span>
                  <span className="font-semibold">
                    −{formatMoney(previewQuery.data.discountAmount)}
                  </span>
                </div>
                <div className="flex justify-between text-[#777777]">
                  <span>{t.cart.deliveryFee}</span>
                  <span className="font-semibold text-[#191919]">
                    {previewQuery.data.deliveryFee === 0
                      ? t.cart.free
                      : formatMoney(previewQuery.data.deliveryFee)}
                  </span>
                </div>
                <div className="flex justify-between border-t border-[#191919]/10 pt-3 text-lg font-black text-[#191919]">
                  <span>{t.cart.total}</span>
                  <span className="text-[#FF5C00]">{formatMoney(previewQuery.data.totalAmount)}</span>
                </div>
                <p className="inline-flex items-center gap-1.5 pt-1 text-xs font-semibold text-[#16A34A]">
                  <CheckCircle2 className="h-3.5 w-3.5" />
                  {t.checkout.serverPreviewActive}
                </p>
              </div>
            ) : null}

            <button
              type="submit"
              disabled={createOrderMutation.isPending || previewQuery.isError}
              className="mt-6 w-full rounded-xl bg-[#FF5C00] py-3.5 text-sm font-bold text-white transition hover:bg-[#E04F00] disabled:opacity-50"
            >
              {createOrderMutation.isPending ? t.checkout.placingOrder : t.checkout.placeOrder}
            </button>
          </div>
        </div>
      </form>
    </div>
  );
}
