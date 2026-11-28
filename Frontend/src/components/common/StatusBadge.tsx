import type { OrderStatus, OrderType } from '@/types/api';
import { useTranslation } from '@/stores/languageStore';

const STATUS_STYLES: Record<OrderStatus, string> = {
  Pending: 'bg-[#FFC83D]/25 text-[#9A5B00] border-[#FFC83D]',
  Confirmed: 'bg-[#FF5C00]/15 text-[#B53D00] border-[#FF5C00]/40',
  Preparing: 'bg-amber-100 text-amber-900 border-amber-300',
  Ready: 'bg-emerald-100 text-emerald-800 border-emerald-300',
  Completed: 'bg-[#16A34A]/15 text-[#16A34A] border-[#16A34A]/30',
  Cancelled: 'bg-[#DC2626]/10 text-[#DC2626] border-[#DC2626]/30',
};

export function OrderStatusBadge({ status }: { status: OrderStatus }) {
  const { t } = useTranslation();
  return (
    <span
      className={`inline-flex items-center rounded-lg border px-2.5 py-0.5 text-xs font-semibold ${STATUS_STYLES[status]}`}
    >
      {t.orders.status[status]}
    </span>
  );
}

export function OrderTypeBadge({ type }: { type: OrderType }) {
  const { t } = useTranslation();
  return (
    <span className="inline-flex items-center rounded-lg border border-[#191919]/15 bg-[#FFF8ED] px-2.5 py-0.5 text-xs font-medium text-[#191919]">
      {t.orders.types[type]}
    </span>
  );
}
