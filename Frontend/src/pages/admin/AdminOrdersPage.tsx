import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { ArrowRight, Eye, X, XCircle } from 'lucide-react';
import { useState } from 'react';
import { toast } from 'sonner';
import { adminOrdersApi } from '@/api/endpoints';
import { ConfirmDialog, EmptyState, ErrorState } from '@/components/common/StateViews';
import { OrderStatusBadge, OrderTypeBadge } from '@/components/common/StatusBadge';
import { useTranslation } from '@/stores/languageStore';
import type { OrderFilterParams, OrderStatus, OrderType } from '@/types/api';
import { extractApiErrorMessage, formatDateTime, formatMoney } from '@/utils/format';

const NEXT_STATUS: Partial<Record<OrderStatus, OrderStatus>> = {
  Pending: 'Confirmed',
  Confirmed: 'Preparing',
  Preparing: 'Ready',
  Ready: 'Completed',
};

export function AdminOrdersPage() {
  const { t, locale } = useTranslation();
  const queryClient = useQueryClient();

  const [statusFilter, setStatusFilter] = useState<OrderStatus | ''>('');
  const [orderTypeFilter, setOrderTypeFilter] = useState<OrderType | ''>('');
  const [fromDate, setFromDate] = useState('');
  const [toDate, setToDate] = useState('');
  const [sortBy, setSortBy] = useState<NonNullable<OrderFilterParams['sortBy']>>('CreatedAt');
  const [sortDirection, setSortDirection] = useState<'Asc' | 'Desc'>('Desc');
  const [pageNumber, setPageNumber] = useState(1);

  const [selectedOrderId, setSelectedOrderId] = useState<string | null>(null);
  const [cancelTargetId, setCancelTargetId] = useState<string | null>(null);

  const ordersQuery = useQuery({
    queryKey: ['admin-orders', statusFilter, orderTypeFilter, fromDate, toDate, sortBy, sortDirection, pageNumber],
    queryFn: ({ signal }) =>
      adminOrdersApi.getAll(
        {
          status: statusFilter || undefined,
          orderType: orderTypeFilter || undefined,
          fromDate: fromDate || undefined,
          toDate: toDate || undefined,
          sortBy,
          sortDirection,
          pageNumber,
          pageSize: 15,
        },
        signal,
      ),
  });

  const detailQuery = useQuery({
    queryKey: ['admin-order-detail', selectedOrderId],
    queryFn: ({ signal }) => adminOrdersApi.getById(selectedOrderId!, signal),
    enabled: Boolean(selectedOrderId),
  });

  const refreshOrders = () => {
    queryClient.invalidateQueries({ queryKey: ['admin-orders'] });
    queryClient.invalidateQueries({ queryKey: ['admin-order-detail'] });
    queryClient.invalidateQueries({ queryKey: ['admin-sales-summary'] });
    queryClient.invalidateQueries({ queryKey: ['admin-top-products'] });
  };

  const advanceMutation = useMutation({
    mutationFn: ({ id, status }: { id: string; status: OrderStatus }) =>
      adminOrdersApi.updateStatus(id, status),
    onSuccess: (res) => {
      toast.success(`Status: ${t.orders.status[res.previousStatus]} → ${t.orders.status[res.currentStatus]}`);
      refreshOrders();
    },
    onError: (err) => {
      toast.error(extractApiErrorMessage(err));
      refreshOrders();
    },
  });

  const cancelMutation = useMutation({
    mutationFn: (id: string) => adminOrdersApi.cancel(id),
    onSuccess: () => {
      toast.success(t.orders.cancelledNotice);
      setCancelTargetId(null);
      refreshOrders();
    },
    onError: (err) => {
      toast.error(extractApiErrorMessage(err));
      setCancelTargetId(null);
      refreshOrders();
    },
  });

  const data = ordersQuery.data;

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-2xl font-black text-[#191919] sm:text-3xl">{t.admin.orders}</h1>
        <p className="mt-1 text-sm text-[#777777]">
          Pending → Confirmed → Preparing → Ready → Completed
        </p>
      </div>

      {/* Filters */}
      <div className="grid grid-cols-1 gap-3 rounded-2xl border border-[#191919]/10 bg-white p-4 sm:grid-cols-2 lg:grid-cols-6">
        <select
          aria-label="Status filter"
          value={statusFilter}
          onChange={(e) => {
            setStatusFilter(e.target.value as OrderStatus | '');
            setPageNumber(1);
          }}
          className="rounded-xl border border-[#191919]/15 px-3 py-2 text-xs font-semibold"
        >
          <option value="">Bütün statuslar</option>
          {(['Pending', 'Confirmed', 'Preparing', 'Ready', 'Completed', 'Cancelled'] as OrderStatus[]).map((st) => (
            <option key={st} value={st}>
              {t.orders.status[st]}
            </option>
          ))}
        </select>

        <select
          aria-label="Order type filter"
          value={orderTypeFilter}
          onChange={(e) => {
            setOrderTypeFilter(e.target.value as OrderType | '');
            setPageNumber(1);
          }}
          className="rounded-xl border border-[#191919]/15 px-3 py-2 text-xs font-semibold"
        >
          <option value="">Bütün növlər</option>
          {(['DineIn', 'Takeaway', 'Delivery'] as OrderType[]).map((ot) => (
            <option key={ot} value={ot}>
              {t.orders.types[ot]}
            </option>
          ))}
        </select>

        <input
          type="date"
          aria-label={t.admin.fromDate}
          value={fromDate}
          onChange={(e) => {
            setFromDate(e.target.value);
            setPageNumber(1);
          }}
          className="rounded-xl border border-[#191919]/15 px-3 py-2 text-xs font-semibold"
        />

        <input
          type="date"
          aria-label={t.admin.toDate}
          value={toDate}
          onChange={(e) => {
            setToDate(e.target.value);
            setPageNumber(1);
          }}
          className="rounded-xl border border-[#191919]/15 px-3 py-2 text-xs font-semibold"
        />

        <select
          aria-label="Sort field"
          value={sortBy}
          onChange={(e) => setSortBy(e.target.value as NonNullable<OrderFilterParams['sortBy']>)}
          className="rounded-xl border border-[#191919]/15 px-3 py-2 text-xs font-semibold"
        >
          <option value="CreatedAt">Tarixə görə</option>
          <option value="TotalAmount">Məbləğə görə</option>
          <option value="Status">Statusa görə</option>
          <option value="OrderType">Növə görə</option>
        </select>

        <select
          aria-label="Sort direction"
          value={sortDirection}
          onChange={(e) => setSortDirection(e.target.value as 'Asc' | 'Desc')}
          className="rounded-xl border border-[#191919]/15 px-3 py-2 text-xs font-semibold"
        >
          <option value="Desc">Azalan (Desc)</option>
          <option value="Asc">Artan (Asc)</option>
        </select>
      </div>

      {/* Table */}
      {ordersQuery.isLoading ? (
        <div className="h-64 animate-pulse rounded-2xl bg-white" />
      ) : ordersQuery.isError ? (
        <ErrorState message={extractApiErrorMessage(ordersQuery.error)} onRetry={() => ordersQuery.refetch()} />
      ) : !data || data.items.length === 0 ? (
        <EmptyState title={t.orders.noOrders} />
      ) : (
        <div className="overflow-hidden rounded-2xl border border-[#191919]/10 bg-white">
          <div className="overflow-x-auto">
            <table className="w-full text-left text-sm">
              <thead className="border-b border-[#191919]/10 bg-[#FFF8ED]/70 text-xs font-bold uppercase text-[#777777]">
                <tr>
                  <th className="px-4 py-3">Müştəri</th>
                  <th className="px-4 py-3">{t.orders.orderType}</th>
                  <th className="px-4 py-3">Status</th>
                  <th className="px-4 py-3">{t.cart.total}</th>
                  <th className="px-4 py-3">{t.orders.createdAt}</th>
                  <th className="px-4 py-3 text-right">Əməliyyatlar</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-[#191919]/10">
                {data.items.map((ord) => {
                  const next = NEXT_STATUS[ord.status];
                  const canCancel = ord.status === 'Pending' || ord.status === 'Confirmed';

                  return (
                    <tr key={ord.id} className="hover:bg-[#FFF8ED]/40">
                      <td className="px-4 py-3">
                        <p className="font-bold text-[#191919]">{ord.customerFullName}</p>
                        <p className="text-xs text-[#777777]">{ord.customerEmail}</p>
                      </td>
                      <td className="px-4 py-3">
                        <OrderTypeBadge type={ord.orderType} />
                      </td>
                      <td className="px-4 py-3">
                        <OrderStatusBadge status={ord.status} />
                      </td>
                      <td className="px-4 py-3 font-extrabold text-[#191919]">
                        {formatMoney(ord.totalAmount, ord.currency)}
                      </td>
                      <td className="px-4 py-3 text-xs text-[#777777]">
                        {formatDateTime(ord.createdAt, locale)}
                      </td>
                      <td className="px-4 py-3">
                        <div className="flex flex-wrap justify-end gap-1.5">
                          <button
                            type="button"
                            onClick={() => setSelectedOrderId(ord.id)}
                            className="inline-flex items-center gap-1 rounded-lg border border-[#191919]/15 px-2.5 py-1.5 text-xs font-bold hover:bg-[#FFF8ED]"
                          >
                            <Eye className="h-3.5 w-3.5" />
                            Detal
                          </button>

                          {next && (
                            <button
                              type="button"
                              disabled={advanceMutation.isPending}
                              onClick={() => advanceMutation.mutate({ id: ord.id, status: next })}
                              className="inline-flex items-center gap-1 rounded-lg bg-[#FF5C00] px-2.5 py-1.5 text-xs font-bold text-white hover:bg-[#E04F00] disabled:opacity-50"
                            >
                              <ArrowRight className="h-3.5 w-3.5" />
                              {t.orders.status[next]}
                            </button>
                          )}

                          {canCancel && (
                            <button
                              type="button"
                              onClick={() => setCancelTargetId(ord.id)}
                              className="inline-flex items-center gap-1 rounded-lg border border-[#DC2626]/30 px-2.5 py-1.5 text-xs font-bold text-[#DC2626] hover:bg-[#DC2626]/10"
                            >
                              <XCircle className="h-3.5 w-3.5" />
                              {t.admin.cancel}
                            </button>
                          )}
                        </div>
                      </td>
                    </tr>
                  );
                })}
              </tbody>
            </table>
          </div>

          {data.totalPages > 1 && (
            <div className="flex items-center justify-between border-t border-[#191919]/10 px-4 py-3">
              <button
                type="button"
                disabled={!data.hasPreviousPage}
                onClick={() => setPageNumber((p) => Math.max(1, p - 1))}
                className="rounded-lg border border-[#191919]/15 px-3 py-1.5 text-xs font-bold disabled:opacity-40"
              >
                {t.common.previous}
              </button>
              <span className="text-xs font-semibold text-[#777777]">
                {t.common.page} {data.pageNumber} {t.common.of} {data.totalPages} ({data.totalCount})
              </span>
              <button
                type="button"
                disabled={!data.hasNextPage}
                onClick={() => setPageNumber((p) => p + 1)}
                className="rounded-lg border border-[#191919]/15 px-3 py-1.5 text-xs font-bold disabled:opacity-40"
              >
                {t.common.next}
              </button>
            </div>
          )}
        </div>
      )}

      {/* Order Details Slide-over Drawer */}
      {selectedOrderId && (
        <div className="fixed inset-0 z-50 flex justify-end" role="dialog" aria-modal="true">
          <div className="fixed inset-0 bg-black/50" onClick={() => setSelectedOrderId(null)} />
          <div className="relative z-10 flex h-full w-full max-w-lg flex-col overflow-y-auto bg-white p-6 shadow-2xl">
            <div className="flex items-center justify-between border-b border-[#191919]/10 pb-4">
              <h2 className="text-lg font-extrabold text-[#191919]">{t.orders.orderDetails}</h2>
              <button
                type="button"
                onClick={() => setSelectedOrderId(null)}
                aria-label={t.common.close}
                className="rounded-lg p-1.5 text-[#777777] hover:bg-[#FFF8ED]"
              >
                <X className="h-5 w-5" />
              </button>
            </div>

            {detailQuery.isLoading ? (
              <div className="mt-6 h-48 animate-pulse rounded-2xl bg-[#FFF8ED]" />
            ) : detailQuery.data ? (
              <div className="mt-5 space-y-5 text-sm">
                <div className="flex flex-wrap items-center gap-2">
                  <OrderStatusBadge status={detailQuery.data.status} />
                  <OrderTypeBadge type={detailQuery.data.orderType} />
                </div>

                <div className="rounded-xl bg-[#FFF8ED] p-4 space-y-1">
                  <p className="font-bold text-[#191919]">{detailQuery.data.customerFullName}</p>
                  <p className="text-xs text-[#777777]">{detailQuery.data.customerEmail}</p>
                  {detailQuery.data.deliveryAddress && (
                    <p className="pt-1 text-xs font-semibold text-[#191919]">
                      Ünvan: {detailQuery.data.deliveryAddress}
                    </p>
                  )}
                </div>

                <div className="divide-y divide-[#191919]/10 rounded-xl border border-[#191919]/10 px-4">
                  {detailQuery.data.items.map((item) => (
                    <div key={item.id} className="py-3">
                      <div className="flex justify-between font-bold">
                        <span>
                          {item.quantity} × {item.productName}
                        </span>
                        <span>{formatMoney(item.lineTotal)}</span>
                      </div>
                      {item.ingredients.length > 0 && (
                        <p className="mt-1 text-xs text-[#777777]">
                          {item.ingredients
                            .map((ing) => `${ing.action === 'Added' ? '+' : '−'} ${ing.ingredientName} (${formatMoney(ing.priceDifference)})`)
                            .join(', ')}
                        </p>
                      )}
                    </div>
                  ))}
                </div>

                <div className="space-y-1.5 border-t border-[#191919]/10 pt-4">
                  <div className="flex justify-between text-[#777777]">
                    <span>{t.cart.subtotal}</span>
                    <span>{formatMoney(detailQuery.data.subtotal)}</span>
                  </div>
                  <div className="flex justify-between text-[#16A34A]">
                    <span>{t.cart.discount} ({detailQuery.data.discountPercentage}%)</span>
                    <span>−{formatMoney(detailQuery.data.discountAmount)}</span>
                  </div>
                  <div className="flex justify-between text-[#777777]">
                    <span>{t.cart.deliveryFee}</span>
                    <span>{formatMoney(detailQuery.data.deliveryFee)}</span>
                  </div>
                  <div className="flex justify-between pt-2 text-base font-black text-[#FF5C00]">
                    <span>{t.cart.total}</span>
                    <span>{formatMoney(detailQuery.data.totalAmount)}</span>
                  </div>
                </div>
              </div>
            ) : null}
          </div>
        </div>
      )}

      <ConfirmDialog
        open={cancelTargetId !== null}
        title={t.orders.cancelConfirmTitle}
        description="Pending və ya Confirmed statuslu sifariş ləğv ediləcək."
        confirmLabel={t.orders.cancelOrder}
        danger
        loading={cancelMutation.isPending}
        onConfirm={() => cancelTargetId && cancelMutation.mutate(cancelTargetId)}
        onCancel={() => setCancelTargetId(null)}
      />
    </div>
  );
}
