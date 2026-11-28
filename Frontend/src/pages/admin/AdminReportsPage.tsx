import { useQuery } from '@tanstack/react-query';
import { Download } from 'lucide-react';
import { useState } from 'react';
import { Bar, BarChart, CartesianGrid, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts';
import { adminReportsApi } from '@/api/endpoints';
import { EmptyState, ErrorState } from '@/components/common/StateViews';
import { useTranslation } from '@/stores/languageStore';
import { extractApiErrorMessage, formatMoney } from '@/utils/format';

export function AdminReportsPage() {
  const { t } = useTranslation();
  const [fromDate, setFromDate] = useState('');
  const [toDate, setToDate] = useState('');
  const [applied, setApplied] = useState<{ fromDate?: string; toDate?: string }>({});

  const summaryQuery = useQuery({
    queryKey: ['report-summary', applied],
    queryFn: ({ signal }) => adminReportsApi.getSalesSummary(applied, signal),
  });

  const topQuery = useQuery({
    queryKey: ['report-top', applied],
    queryFn: ({ signal }) => adminReportsApi.getTopSellingProducts(applied, signal),
  });

  const summary = summaryQuery.data;
  const topItems = topQuery.data?.items ?? [];

  const handleExportCsv = () => {
    if (!summary) return;
    const lines = [
      'Section,Metric,Value',
      `Summary,FromDate,${summary.fromDate ?? 'ALL'}`,
      `Summary,ToDate,${summary.toDate ?? 'ALL'}`,
      `Summary,TotalOrders,${summary.totalOrders}`,
      `Summary,CompletedOrders,${summary.completedOrders}`,
      `Summary,CancelledOrders,${summary.cancelledOrders}`,
      `Summary,ActiveOrders,${summary.activeOrders}`,
      `Summary,TotalRevenue,${summary.totalRevenue.toFixed(2)} ${summary.currency}`,
      `Summary,AverageOrderAmount,${summary.averageOrderAmount.toFixed(2)} ${summary.currency}`,
      '',
      'Rank,ProductName,TotalQuantitySold,TotalProductRevenue,OrderCount',
      ...topItems.map(
        (i) =>
          `${i.rank},"${i.productName.replace(/"/g, '""')}",${i.totalQuantitySold},${i.totalProductRevenue.toFixed(2)},${i.orderCount}`,
      ),
    ];
    const blob = new Blob([lines.join('\n')], { type: 'text/csv;charset=utf-8;' });
    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = `quickbite-sales-report-${summary.fromDate ?? 'all'}-${summary.toDate ?? 'all'}.csv`;
    link.click();
    URL.revokeObjectURL(url);
  };

  return (
    <div className="space-y-6">
      <div className="flex flex-wrap items-end justify-between gap-4">
        <div>
          <h1 className="text-2xl font-black text-[#191919] sm:text-3xl">{t.admin.reports}</h1>
          <p className="mt-1 text-sm text-[#777777]">
            Yalnız Completed sifarişlərin tarixi TotalAmount dəyərləri əsasında
          </p>
        </div>

        <div className="flex flex-wrap items-end gap-2">
          <div>
            <label htmlFor="rep-from" className="block text-[11px] font-bold text-[#777777]">
              {t.admin.fromDate}
            </label>
            <input
              id="rep-from"
              type="date"
              value={fromDate}
              onChange={(e) => setFromDate(e.target.value)}
              className="rounded-xl border border-[#191919]/15 bg-white px-3 py-1.5 text-xs font-semibold"
            />
          </div>
          <div>
            <label htmlFor="rep-to" className="block text-[11px] font-bold text-[#777777]">
              {t.admin.toDate}
            </label>
            <input
              id="rep-to"
              type="date"
              value={toDate}
              onChange={(e) => setToDate(e.target.value)}
              className="rounded-xl border border-[#191919]/15 bg-white px-3 py-1.5 text-xs font-semibold"
            />
          </div>
          <button
            type="button"
            onClick={() => setApplied({ fromDate: fromDate || undefined, toDate: toDate || undefined })}
            className="rounded-xl bg-[#FF5C00] px-4 py-2 text-xs font-bold text-white hover:bg-[#E04F00]"
          >
            {t.admin.applyFilter}
          </button>
          <button
            type="button"
            disabled={!summary}
            onClick={handleExportCsv}
            className="inline-flex items-center gap-1.5 rounded-xl border border-[#191919]/15 bg-white px-3.5 py-2 text-xs font-bold text-[#191919] hover:bg-[#FFF8ED] disabled:opacity-40"
          >
            <Download className="h-3.5 w-3.5" />
            {t.admin.exportCsv}
          </button>
        </div>
      </div>

      {summaryQuery.isError ? (
        <ErrorState message={extractApiErrorMessage(summaryQuery.error)} onRetry={() => summaryQuery.refetch()} />
      ) : (
        <div className="grid grid-cols-2 gap-4 lg:grid-cols-6">
          {[
            { label: t.admin.totalOrders, val: summary?.totalOrders ?? 0 },
            { label: t.admin.completedOrders, val: summary?.completedOrders ?? 0 },
            { label: t.admin.activeOrders, val: summary?.activeOrders ?? 0 },
            { label: t.admin.cancelledOrders, val: summary?.cancelledOrders ?? 0 },
            { label: t.admin.totalRevenue, val: formatMoney(summary?.totalRevenue ?? 0) },
            { label: t.admin.averageOrder, val: formatMoney(summary?.averageOrderAmount ?? 0) },
          ].map((k) => (
            <div key={k.label} className="rounded-2xl border border-[#191919]/10 bg-white p-4">
              <p className="text-[11px] font-bold uppercase text-[#777777]">{k.label}</p>
              <p className="mt-2 text-xl font-black text-[#191919]">{k.val}</p>
            </div>
          ))}
        </div>
      )}

      {/* Top 5 Products Table & Chart */}
      <div className="grid grid-cols-1 gap-6 lg:grid-cols-2">
        <div className="rounded-2xl border border-[#191919]/10 bg-white p-5">
          <h2 className="text-base font-extrabold text-[#191919]">{t.admin.topProducts}</h2>
          {topQuery.isError ? (
            <ErrorState message={extractApiErrorMessage(topQuery.error)} onRetry={() => topQuery.refetch()} />
          ) : topItems.length === 0 ? (
            <div className="mt-4">
              <EmptyState title="Seçilmiş aralıqda tamamlanmış satış yoxdur" />
            </div>
          ) : (
            <div className="mt-4 h-64 w-full">
              <ResponsiveContainer width="100%" height="100%">
                <BarChart data={topItems}>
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

        <div className="rounded-2xl border border-[#191919]/10 bg-white p-5">
          <h2 className="text-base font-extrabold text-[#191919]">Top 5 Detallı Cədvəl</h2>
          {topItems.length === 0 ? (
            <div className="mt-4">
              <EmptyState title="Məlumat yoxdur" />
            </div>
          ) : (
            <div className="mt-4 overflow-x-auto">
              <table className="w-full text-left text-sm">
                <thead className="border-b border-[#191919]/10 text-xs font-bold uppercase text-[#777777]">
                  <tr>
                    <th className="py-2 pr-3">#</th>
                    <th className="py-2 pr-3">Məhsul</th>
                    <th className="py-2 pr-3">Say</th>
                    <th className="py-2 pr-3">Sifariş</th>
                    <th className="py-2 text-right">Gəlir</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-[#191919]/10">
                  {topItems.map((item) => (
                    <tr key={item.productId}>
                      <td className="py-2.5 pr-3 font-black text-[#FF5C00]">{item.rank}</td>
                      <td className="py-2.5 pr-3 font-bold text-[#191919]">{item.productName}</td>
                      <td className="py-2.5 pr-3 font-semibold">{item.totalQuantitySold}</td>
                      <td className="py-2.5 pr-3 text-[#777777]">{item.orderCount}</td>
                      <td className="py-2.5 text-right font-extrabold">
                        {formatMoney(item.totalProductRevenue)}
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </div>
      </div>
    </div>
  );
}
