import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { ArrowLeft, Check, Clock, MapPin, XCircle } from 'lucide-react';
import { motion } from 'motion/react';
import { useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { toast } from 'sonner';
import { customerOrdersApi } from '@/api/endpoints';
import { ConfirmDialog, ErrorState } from '@/components/common/StateViews';
import { OrderStatusBadge, OrderTypeBadge } from '@/components/common/StatusBadge';
import { useTranslation } from '@/stores/languageStore';
import type { OrderStatus } from '@/types/api';
import { extractApiErrorMessage, formatDateTime, formatMoney } from '@/utils/format';

const WORKFLOW_STEPS: OrderStatus[] = ['Pending', 'Confirmed', 'Preparing', 'Ready', 'Completed'];

export function OrderTrackingPage() {
  const { id } = useParams<{ id: string }>();
  const { t, locale } = useTranslation();
  const queryClient = useQueryClient();
  const [confirmCancel, setConfirmCancel] = useState(false);

  const orderQuery = useQuery({
    queryKey: ['my-order', id],
    queryFn: ({ signal }) => customerOrdersApi.getMyOrderById(id!, signal),
    enabled: Boolean(id),
    // Poll active orders every 8s and stop polling once terminal (Completed or Cancelled)
    refetchInterval: (query) => {
      const status = query.state.data?.status;
      if (!status || status === 'Completed' || status === 'Cancelled') {
        return false;
      }
      return 8000;
    },
  });

  const cancelMutation = useMutation({
    mutationFn: () => customerOrdersApi.cancelMyOrder(id!),
    onSuccess: () => {
      toast.success(t.orders.cancelledNotice);
      setConfirmCancel(false);
      queryClient.invalidateQueries({ queryKey: ['my-order', id] });
      queryClient.invalidateQueries({ queryKey: ['my-orders'] });
    },
    onError: (error) => {
      toast.error(extractApiErrorMessage(error));
      setConfirmCancel(false);
      queryClient.invalidateQueries({ queryKey: ['my-order', id] });
    },
  });

  if (orderQuery.isLoading) {
    return (
      <div className="mx-auto max-w-4xl px-4 py-12">
        <div className="h-80 animate-pulse rounded-3xl bg-white" />
      </div>
    );
  }

  if (orderQuery.isError || !orderQuery.data) {
    return (
      <div className="mx-auto max-w-3xl px-4 py-12">
        <ErrorState
          message={extractApiErrorMessage(orderQuery.error)}
          onRetry={() => orderQuery.refetch()}
        />
      </div>
    );
  }

  const order = orderQuery.data;
  const isTerminal = order.status === 'Completed' || order.status === 'Cancelled';
  const currentStepIndex = WORKFLOW_STEPS.indexOf(order.status);

  return (
    <div className="mx-auto max-w-4xl px-4 py-10 sm:px-6 lg:px-8">
      <Link
        to="/orders"
        className="inline-flex items-center gap-2 text-sm font-bold text-[#777777] hover:text-[#FF5C00]"
      >
        <ArrowLeft className="h-4 w-4" />
        {t.orders.myOrdersTitle}
      </Link>

      <div className="mt-5 rounded-3xl border border-[#191919]/10 bg-white p-6 sm:p-8">
        <div className="flex flex-wrap items-start justify-between gap-4 border-b border-[#191919]/10 pb-5">
          <div>
            <div className="flex flex-wrap items-center gap-2.5">
              <h1 className="text-2xl font-black text-[#191919]">{t.orders.trackTitle}</h1>
              <OrderStatusBadge status={order.status} />
              <OrderTypeBadge type={order.orderType} />
            </div>
            <p className="mt-1.5 font-mono text-xs text-[#777777]">
              {t.orders.orderId}: {order.id}
            </p>
            <p className="mt-0.5 text-xs text-[#777777]">
              {t.orders.createdAt}: {formatDateTime(order.createdAt, locale)}
            </p>
          </div>

          {order.status === 'Pending' && (
            <button
              type="button"
              onClick={() => setConfirmCancel(true)}
              className="inline-flex items-center gap-1.5 rounded-xl border border-[#DC2626]/35 px-4 py-2 text-xs font-bold text-[#DC2626] transition hover:bg-[#DC2626]/10"
            >
              <XCircle className="h-4 w-4" />
              {t.orders.cancelOrder}
            </button>
          )}
        </div>

        {/* Status Timeline or Cancelled State */}
        <div className="py-6">
          {order.status === 'Cancelled' ? (
            <div className="flex items-center gap-3 rounded-2xl border border-[#DC2626]/30 bg-[#DC2626]/10 p-4 text-sm font-bold text-[#DC2626]">
              <XCircle className="h-5 w-5 shrink-0" />
              <span>{t.orders.cancelledNotice}</span>
            </div>
          ) : (
            <div>
              {!isTerminal && (
                <p className="mb-4 inline-flex items-center gap-1.5 text-xs font-semibold text-[#FF5C00]">
                  <Clock className="h-3.5 w-3.5" />
                  {t.orders.livePollingActive}
                </p>
              )}
              <ol className="grid grid-cols-1 gap-3 sm:grid-cols-5">
                {WORKFLOW_STEPS.map((step, idx) => {
                  const completed = idx <= currentStepIndex;
                  const active = idx === currentStepIndex;
                  return (
                    <motion.li
                      key={step}
                      layout
                      className={`flex items-center gap-3 rounded-2xl border p-3 sm:flex-col sm:text-center ${
                        active
                          ? 'border-[#FF5C00] bg-[#FF5C00]/10'
                          : completed
                            ? 'border-[#16A34A]/30 bg-[#16A34A]/5'
                            : 'border-[#191919]/10 bg-[#FFF8ED]/50'
                      }`}
                    >
                      <span
                        className={`flex h-8 w-8 shrink-0 items-center justify-center rounded-full text-xs font-black ${
                          active
                            ? 'bg-[#FF5C00] text-white'
                            : completed
                              ? 'bg-[#16A34A] text-white'
                              : 'bg-white text-[#777777] border border-[#191919]/15'
                        }`}
                      >
                        {completed ? <Check className="h-4 w-4" /> : idx + 1}
                      </span>
                      <span
                        className={`text-xs font-bold ${
                          active
                            ? 'text-[#FF5C00]'
                            : completed
                              ? 'text-[#191919]'
                              : 'text-[#777777]'
                        }`}
                      >
                        {t.orders.status[step]}
                      </span>
                    </motion.li>
                  );
                })}
              </ol>
            </div>
          )}
        </div>

        {order.deliveryAddress && (
          <div className="mb-6 flex items-center gap-2 rounded-xl bg-[#FFF8ED] px-4 py-3 text-sm text-[#191919]">
            <MapPin className="h-4 w-4 text-[#FF5C00]" />
            <span className="font-semibold">{t.orders.deliveryAddress}:</span>
            <span>{order.deliveryAddress}</span>
          </div>
        )}

        {/* Historical Items Snapshot */}
        <div>
          <h2 className="text-sm font-extrabold uppercase tracking-wider text-[#777777]">
            {t.orders.items}
          </h2>
          <div className="mt-3 divide-y divide-[#191919]/10 rounded-2xl border border-[#191919]/10 bg-[#FFF8ED]/40 px-4">
            {order.items.map((item) => (
              <div key={item.id} className="py-3.5 text-sm">
                <div className="flex justify-between gap-2">
                  <span className="font-bold text-[#191919]">
                    {item.quantity} × {item.productName}{' '}
                    <span className="text-xs font-normal text-[#777777]">
                      ({formatMoney(item.unitPrice)} / ədəd)
                    </span>
                  </span>
                  <span className="font-extrabold text-[#191919]">{formatMoney(item.lineTotal)}</span>
                </div>
                {item.ingredients.length > 0 && (
                  <div className="mt-1.5 flex flex-wrap gap-1.5">
                    {item.ingredients.map((ing) => (
                      <span
                        key={`${item.id}-${ing.ingredientId}`}
                        className={`rounded px-2 py-0.5 text-xs font-semibold ${
                          ing.action === 'Added'
                            ? 'bg-[#16A34A]/10 text-[#16A34A]'
                            : 'bg-[#DC2626]/10 text-[#DC2626]'
                        }`}
                      >
                        {ing.action === 'Added' ? '+' : '−'} {ing.ingredientName} (
                        {formatMoney(ing.priceDifference)})
                      </span>
                    ))}
                  </div>
                )}
              </div>
            ))}
          </div>
        </div>

        {/* Historical Monetary Totals */}
        <div className="mt-6 space-y-2 border-t border-[#191919]/10 pt-5 text-sm">
          <div className="flex justify-between text-[#777777]">
            <span>{t.cart.subtotal}</span>
            <span className="font-semibold text-[#191919]">{formatMoney(order.subtotal, order.currency)}</span>
          </div>
          <div className="flex justify-between text-[#16A34A]">
            <span>
              {t.cart.discount} ({order.discountPercentage}%)
            </span>
            <span className="font-semibold">−{formatMoney(order.discountAmount, order.currency)}</span>
          </div>
          <div className="flex justify-between text-[#777777]">
            <span>{t.cart.deliveryFee}</span>
            <span className="font-semibold text-[#191919]">
              {order.deliveryFee === 0 ? t.cart.free : formatMoney(order.deliveryFee, order.currency)}
            </span>
          </div>
          <div className="flex justify-between border-t border-[#191919]/10 pt-3 text-xl font-black text-[#191919]">
            <span>{t.cart.total}</span>
            <span className="text-[#FF5C00]">{formatMoney(order.totalAmount, order.currency)}</span>
          </div>
          <p className="pt-1 text-xs text-[#777777]">{t.orders.historicalNote}</p>
        </div>
      </div>

      <ConfirmDialog
        open={confirmCancel}
        title={t.orders.cancelConfirmTitle}
        description={t.orders.cancelConfirmBody}
        confirmLabel={t.orders.cancelOrder}
        danger
        loading={cancelMutation.isPending}
        onConfirm={() => cancelMutation.mutate()}
        onCancel={() => setConfirmCancel(false)}
      />
    </div>
  );
}
