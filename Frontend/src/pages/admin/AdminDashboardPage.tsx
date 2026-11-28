import { useQuery } from '@tanstack/react-query';
import {
  ArrowRight,
  CheckCircle2,
  Clock,
  DollarSign,
  ReceiptText,
  TrendingUp,
  XCircle,
} from 'lucide-react';
import { useState } from 'react';
import { Link } from 'react-router-dom';
import {
  Bar,
  BarChart,
  CartesianGrid,
  Cell,
  Pie,
  PieChart,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from 'recharts';
import { adminOrdersApi, adminReportsApi } from '@/api/endpoints';
import { EmptyState, ErrorState } from '@/components/common/StateViews';
import { OrderStatusBadge, OrderTypeBadge } from '@/components/common/StatusBadge';
import { useTranslation } from '@/stores/languageStore';
import { extractApiErrorMessage, formatDateTime, formatMoney } from '@/utils/format';

export function AdminDashboardPage() {
  const { t, locale } = useTranslation();
  const [fromDate, setFromDate] = useState('');
  const [toDate, setToDate] = useState('');
  const [appliedFilter, setAppliedFilter] = useState<{ fromDate?: string; toDate?: string }>({});

  const summaryQuery = useQuery({
    queryKey: ['admin-sales-summary', appliedFilter],
    queryFn: ({ signal }) => adminReportsApi.getSalesSummary(appliedFilter, signal),
  });

  const topProductsQuery = useQuery({
    queryKey: ['admin-top-products', appliedFilter],
    queryFn: ({ signal }) => adminReportsApi.getTopSellingProducts(appliedFilter, signal),
  });

  const recentOrdersQuery = useQuery({
    queryKey: ['admin-recent-orders'],
    queryFn: ({ signal }) =>
      adminOrdersApi.getAll({ pageNumber: 1, pageSize: 5, sortBy: 'CreatedAt', sortDirection: 'Desc' }, signal),
  });

  const summary = summaryQuery.data;
  const topProducts = topProductsQuery.data?.items ?? [];
  const recentOrders = recentOrdersQuery.data?.items ?? [];

  const statusChartData = summary
    ? [
        { name: t.admin.completedOrders, value: summary.completedOrders, color: '#16A34A' },
        { name: t.admin.activeOrders, value: summary.activeOrders, color: '#FF5C00' },
        { name: t.admin.cancelledOrders, value: summary.cancelledOrders, color: '#DC2626' },
      ].filter((d) => d.value > 0)
    : [];

  return (
    <div className="space-y-6">
      <div className="flex flex-col justify-between gap-4 sm:flex-row sm:items-end">
        <div>
          <h1 className="text-2xl font-black text-[#191919] sm:text-3xl">{t.admin.dashboard}</h1>
          <p className="mt-1 text-sm text-[#777777]">QuickBite real-time SQL Server analytics</p>
        </div>

        <form
          onSubmit={(e) => {
            e.preventDefault();
            setAppliedFilter({ fromDate: fromDate || undefined, toDate: toDate || undefined });
          }}
          className="flex flex-wrap items-end gap-2"
        >
          <div>
            <label htmlFor="dash-from" className="block text-[11px] font-bold text-[#777777]">
              {t.admin.fromDate}
            </label>
            <input
              id="dash-from"
              type="date"
              value={fromDate}
              onChange={(e) => setFromDate(e.target.value)}
              className="rounded-xl border border-[#191919]/15 bg-white px-3 py-1.5 text-xs font-semibold"
            />
          </div>
          <div>
            <label htmlFor="dash-to" className="block text-[11px] font-bold text-[#777777]">
              {t.admin.toDate}
            </label>
            <input
              id="dash-to"
              type="date"
              value={toDate}
              onChange={(e) => setToDate(e.target.value)}
              className="rounded-xl border border-[#191919]/15 bg-white px-3 py-1.5 text-xs font-semibold"
            />
          </div>
          <button
            type="submit"
            className="rounded-xl bg-[#FF5C00] px-4 py-2 text-xs font-bold text-white hover:bg-[#E04F00]"
          >
            {t.admin.applyFilter}
          </button>
          {(appliedFilter.fromDate || appliedFilter.toDate) && (
            <button
              type="button"
              onClick={() => {
                setFromDate('');
                setToDate('');
                setAppliedFilter({});
              }}
              className="rounded-xl border border-[#191919]/15 bg-white px-3 py-2 text-xs font-bold text-[#191919]"
            >
              {t.admin.resetFilter}
            </button>
          )}
        </form>
      </div>

      {summaryQuery.isError ? (
        <ErrorState message={extractApiErrorMessage(summaryQuery.error)} onRetry={() => summaryQuery.refetch()} />
      ) : (
        <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 xl:grid-cols-3">
          {[
            { label: t.admin.totalRevenue, value: formatMoney(summary?.totalRevenue ?? 0), icon: DollarSign, accent: 'text-[#16A34A] bg-[#16A34A]/10' },
            { label: t.admin.averageOrder, value: formatMoney(summary?.averageOrderAmount ?? 0), icon: TrendingUp, accent: 'text-[#FF5C00] bg-[#FF5C00]/10' },
            { label: t.admin.totalOrders, value: String(summary?.totalOrders ?? 0), icon: ReceiptText, accent: 'text-[#191919] bg-[#FFC83D]/30' },
            { label: t.admin.completedOrders, value: String(summary?.completedOrders ?? 0), icon: CheckCircle2, accent: 'text-[#16A34A] bg-[#16A34A]/10' },
            { label: t.admin.activeOrders, value: String(summary?.activeOrders ?? 0), icon: Clock, accent: 'text-[#FF5C00] bg-[#FF5C00]/10' },
            { label: t.admin.cancelledOrders, value: String(summary?.cancelledOrders ?? 0), icon: XCircle, accent: 'text-[#DC2626] bg-[#DC2626]/10' },
          ].map((card) => {
            const Icon = card.icon;
            return (
              <div key={card.label} className="rounded-2xl border border-[#191919]/10 bg-white p-5">
                <div className="flex items-center justify-between">
                  <span className="text-xs font-bold uppercase tracking-wider text-[#777777]">
                    {card.label}
                  </span>
                  <span className={`flex h-9 w-9 items-center justify-center rounded-xl ${card.accent}`}>
                    <Icon className="h-4 w-4" />
                  </span>
                </div>
                <p className="mt-3 text-2xl font-black text-[#191919]">
                  {summaryQuery.isLoading ? '…' : card.value}
                </p>
              </div>
            );
          })}
        </div>
      )}

      {/* Charts */}
      <div className="grid grid-cols-1 gap-6 lg:grid-cols-2">
        <div className="rounded-2xl border border-[#191919]/10 bg-white p-5">
          <h2 className="text-base font-extrabold text-[#191919]">{t.admin.statusDistribution}</h2>
          {statusChartData.length === 0 ? (
            <div className="mt-4">
              <EmptyState title="0 sifariş" />
            </div>
          ) : (
            <div className="mt-4 h-64 w-full">
              <ResponsiveContainer width="100%" height="100%">
                <PieChart>
                  <Pie data={statusChartData} dataKey="value" nameKey="name" innerRadius={55} outerRadius={88} paddingAngle={3}>
                    {statusChartData.map((entry) => (
                      <Cell key={entry.name} fill={entry.color} />
                    ))}
                  </Pie>
                  <Tooltip />
                </PieChart>
              </ResponsiveContainer>
            </div>
          )}
        </div>

        <div className="rounded-2xl border border-[#191919]/10 bg-white p-5">
          <h2 className="text-base font-extrabold text-[#191919]">{t.admin.topProducts}</h2>
          {topProducts.length === 0 ? (
            <div className="mt-4">
              <EmptyState title="Tamamlanmış satış yoxdur" />
            </div>
          ) : (
            <div className="mt-4 h-64 w-full">
              <ResponsiveContainer width="100%" height="100%">
                <BarChart data={topProducts} margin={{ top: 8, right: 12, left: 0, bottom: 8 }}>
                  <CartesianGrid strokeDasharray="3 3" stroke="#eee" />
                  <XAxis dataKey="productName" tick={{ fontSize: 11 }} />
                  <YAxis allowDecimals={false} tick={{ fontSize: 11 }} />
                  <Tooltip />
                  <Bar dataKey="totalQuantitySold" name="Satılan say" fill="#FF5C00" radius={[8, 8, 0, 0]} />
                </BarChart>
              </ResponsiveContainer>
            </div>
          )}
        </div>
      </div>

      {/* Recent Orders */}
      <div className="rounded-2xl border border-[#191919]/10 bg-white p-5">
        <div className="flex items-center justify-between">
          <h2 className="text-base font-extrabold text-[#191919]">{t.admin.recentOrders}</h2>
          <Link to="/admin/orders" className="inline-flex items-center gap-1 text-xs font-bold text-[#FF5C00] hover:underline">
            {t.admin.orders} <ArrowRight className="h-3.5 w-3.5" />
          </Link>
        </div>

        {recentOrders.length === 0 ? (
          <div className="mt-4">
            <EmptyState title={t.orders.noOrders} />
          </div>
        ) : (
          <div className="mt-4 overflow-x-auto">
            <table className="w-full text-left text-sm">
              <thead>
                <tr className="border-b border-[#191919]/10 text-xs font-bold uppercase text-[#777777]">
                  <th className="py-2.5 pr-4">Müştəri</th>
                  <th className="py-2.5 pr-4">{t.orders.orderType}</th>
                  <th className="py-2.5 pr-4">Status</th>
                  <th className="py-2.5 pr-4">{t.cart.total}</th>
                  <th className="py-2.5">{t.orders.createdAt}</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-[#191919]/10">
                {recentOrders.map((ord) => (
                  <tr key={ord.id} className="hover:bg-[#FFF8ED]/50">
                    <td className="py-3 pr-4">
                      <p className="font-bold text-[#191919]">{ord.customerFullName}</p>
                      <p className="text-xs text-[#777777]">{ord.customerEmail}</p>
                    </td>
                    <td className="py-3 pr-4">
                      <OrderTypeBadge type={ord.orderType} />
                    </td>
                    <td className="py-3 pr-4">
                      <OrderStatusBadge status={ord.status} />
                    </td>
                    <td className="py-3 pr-4 font-extrabold text-[#191919]">
                      {formatMoney(ord.totalAmount, ord.currency)}
                    </td>
                    <td className="py-3 text-xs text-[#777777]">
                      {formatDateTime(ord.createdAt, locale)}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>
    </div>
  );
}
