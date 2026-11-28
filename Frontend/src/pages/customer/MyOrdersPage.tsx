import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { ChevronRight, ReceiptText, XCircle } from 'lucide-react';
import { useState } from 'react';
import { Link } from 'react-router-dom';
import { toast } from 'sonner';
import { customerOrdersApi } from '@/api/endpoints';
import { ConfirmDialog, EmptyState, ErrorState } from '@/components/common/StateViews';
import { OrderStatusBadge, OrderTypeBadge } from '@/components/common/StatusBadge';
import { useTranslation } from '@/stores/languageStore';
import type { OrderStatus, OrderType } from '@/types/api';
import { extractApiErrorMessage, formatDateTime, formatMoney } from '@/utils/format';

export function MyOrdersPage() {
  const { t, locale } = useTranslation();
  const queryClient = useQueryClient();

  const [statusFilter, setStatusFilter] = useState<OrderStatus | ''>('');
  const [orderTypeFilter, setOrderTypeFilter] = useState<OrderType | ''>('');
  const [pageNumber, setPageNumber] = useState(1);
  const [cancelOrderId, setCancelOrderId] = useState<string | null>(null);

  const ordersQuery = useQuery({
    queryKey: ['my-orders', statusFilter, orderTypeFilter, pageNumber],
    queryFn: ({ signal }) =>
      customerOrdersApi.getMyOrders(
        {
          status: statusFilter || undefined,
          orderType: orderTypeFilter || undefined,
          pageNumber,
          pageSize: 10,
          sortBy: 'CreatedAt',
          sortDirection: 'Desc',
        },
        signal,
      ),
  });

  const cancelMutation = useMutation({
    mutationFn: (id: string) => customerOrdersApi.cancelMyOrder(id),
    onSuccess: () => {
      toast.success(t.orders.cancelledNotice);
      setCancelOrderId(null);
      queryClient.invalidateQueries({ queryKey: ['my-orders'] });
    },
    onError: (err) => {
      toast.error(extractApiErrorMessage(err));
      setCancelOrderId(null);
      queryClient.invalidateQueries({ queryKey: ['my-orders'] });
    },
  });

  const data = ordersQuery.data;

  return (
    <div className="mx-auto max-w-5xl px-4 py-10 sm:px-6 lg:px-8">
      <div className="flex flex-wrap items-end justify-between gap-4">
        <div>
          <h1 className="text-3xl font-black text-[#191919]">{t.orders.myOrdersTitle}</h1>
          <p className="mt-1 text-sm text-[#777777]">{t.orders.myOrdersSubtitle}</p>
        </div>

        <div className="flex flex-wrap gap-2">
          <select
            aria-label="Filter by status"
            value={statusFilter}
            onChange={(e) => {
              setStatusFilter(e.target.value as OrderStatus | '');
              setPageNumber(1);
            }}
            className="rounded-xl border border-[#191919]/15 bg-white px-3 py-2 text-sm font-semibold"
          >
            <option value="">{t.menu.allCategories} (Status)</option>
            {(['Pending', 'Confirmed', 'Preparing', 'Ready', 'Completed', 'Cancelled'] as OrderStatus[]).map(
              (st) => (
                <option key={st} value={st}>
                  {t.orders.status[st]}
                </option>
              ),
            )}
          </select>

          <select
            aria-label="Filter by order type"
            value={orderTypeFilter}
            onChange={(e) => {
              setOrderTypeFilter(e.target.value as OrderType | '');
              setPageNumber(1);
            }}
            className="rounded-xl border border-[#191919]/15 bg-white px-3 py-2 text-sm font-semibold"
          >
            <option value="">{t.menu.allCategories} ({t.orders.orderType})</option>
            {(['DineIn', 'Takeaway', 'Delivery'] as OrderType[]).map((ot) => (
              <option key={ot} value={ot}>
                {t.orders.types[ot]}
              </option>
            ))}
          </select>
        </div>
      </div>

      <div className="mt-8">
        {ordersQuery.isLoading ? (
          <div className="space-y-3">
            {[1, 2, 3].map((n) => (
              <div key={n} className="h-24 animate-pulse rounded-2xl bg-white" />
            ))}
          </div>
        ) : ordersQuery.isError ? (
          <ErrorState
            message={extractApiErrorMessage(ordersQuery.error)}
            onRetry={() => ordersQuery.refetch()}
          />
        ) : !data || data.items.length === 0 ? (
          <EmptyState
            icon={<ReceiptText className="h-7 w-7" />}
            title={t.orders.noOrders}
            description={t.orders.noOrdersDesc}
            action={
              <Link
                to="/menu"
                className="rounded-xl bg-[#FF5C00] px-5 py-2.5 text-sm font-bold text-white"
              >
                {t.cart.browseMenu}
              </Link>
            }
          />
        ) : (
          <div className="space-y-3.5">
            {data.items.map((order) => (
              <div
                key={order.id}
                className="flex flex-col justify-between gap-4 rounded-2xl border border-[#191919]/10 bg-white p-5 sm:flex-row sm:items-center"
              >
                <div className="space-y-1.5">
                  <div className="flex flex-wrap items-center gap-2">
                    <OrderStatusBadge status={order.status} />
                    <OrderTypeBadge type={order.orderType} />
                    <span className="text-xs text-[#777777]">
                      {formatDateTime(order.createdAt, locale)}
                    </span>
                  </div>
                  <p className="font-mono text-xs text-[#777777]">#{order.id.slice(0, 8)}…</p>
                </div>

                <div className="flex flex-wrap items-center gap-3">
                  <span className="text-lg font-black text-[#191919]">
                    {formatMoney(order.totalAmount, order.currency)}
                  </span>

                  {order.status === 'Pending' && (
                    <button
                      type="button"
                      onClick={() => setCancelOrderId(order.id)}
                      className="inline-flex items-center gap-1 rounded-xl border border-[#DC2626]/30 px-3 py-2 text-xs font-bold text-[#DC2626] transition hover:bg-[#DC2626]/10"
                    >
                      <XCircle className="h-3.5 w-3.5" />
                      {t.orders.cancelOrder}
                    </button>
                  )}

                  <Link
                    to={`/orders/${order.id}`}
                    className="inline-flex items-center gap-1 rounded-xl bg-[#FFF8ED] px-3.5 py-2 text-xs font-bold text-[#191919] transition hover:bg-[#FF5C00] hover:text-white"
                  >
                    {t.orders.orderDetails}
                    <ChevronRight className="h-4 w-4" />
                  </Link>
                </div>
              </div>
            ))}

            {data.totalPages > 1 && (
              <div className="flex items-center justify-between pt-4">
                <button
                  type="button"
                  disabled={!data.hasPreviousPage}
                  onClick={() => setPageNumber((p) => Math.max(1, p - 1))}
                  className="rounded-xl border border-[#191919]/15 bg-white px-4 py-2 text-sm font-bold disabled:opacity-40"
                >
                  {t.common.previous}
                </button>
                <span className="text-sm font-semibold text-[#777777]">
                  {t.common.page} {data.pageNumber} {t.common.of} {data.totalPages} ({data.totalCount})
                </span>
                <button
                  type="button"
                  disabled={!data.hasNextPage}
                  onClick={() => setPageNumber((p) => p + 1)}
                  className="rounded-xl border border-[#191919]/15 bg-white px-4 py-2 text-sm font-bold disabled:opacity-40"
                >
                  {t.common.next}
                </button>
              </div>
            )}
          </div>
        )}
      </div>

      <ConfirmDialog
        open={cancelOrderId !== null}
        title={t.orders.cancelConfirmTitle}
        description={t.orders.cancelConfirmBody}
        confirmLabel={t.orders.cancelOrder}
        danger
        loading={cancelMutation.isPending}
        onConfirm={() => cancelOrderId && cancelMutation.mutate(cancelOrderId)}
        onCancel={() => setCancelOrderId(null)}
      />
    </div>
  );
}
