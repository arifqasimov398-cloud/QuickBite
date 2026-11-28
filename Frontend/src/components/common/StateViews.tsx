import { AlertTriangle, RefreshCw, UtensilsCrossed } from 'lucide-react';
import { AnimatePresence, motion } from 'motion/react';
import type { ReactNode } from 'react';
import { useTranslation } from '@/stores/languageStore';

export function LoadingSkeletonGrid({ count = 6 }: { count?: number }) {
  return (
    <div className="grid grid-cols-1 gap-6 sm:grid-cols-2 lg:grid-cols-3" aria-busy="true">
      {Array.from({ length: count }).map((_, idx) => (
        <div
          key={idx}
          className="overflow-hidden rounded-2xl border border-[#191919]/10 bg-white p-4 animate-pulse"
        >
          <div className="mb-4 h-44 w-full rounded-xl bg-[#F7ECDA]" />
          <div className="mb-2 h-5 w-2/3 rounded bg-[#F7ECDA]" />
          <div className="mb-4 h-4 w-full rounded bg-[#F7ECDA]/70" />
          <div className="flex items-center justify-between">
            <div className="h-6 w-20 rounded bg-[#F7ECDA]" />
            <div className="h-9 w-24 rounded-lg bg-[#F7ECDA]" />
          </div>
        </div>
      ))}
    </div>
  );
}

export function EmptyState({
  title,
  description,
  action,
  icon,
}: {
  title: string;
  description?: string;
  action?: ReactNode;
  icon?: ReactNode;
}) {
  return (
    <div className="flex flex-col items-center justify-center rounded-2xl border border-dashed border-[#191919]/20 bg-white px-6 py-14 text-center">
      <div className="mb-4 flex h-14 w-14 items-center justify-center rounded-2xl bg-[#FFF8ED] text-[#FF5C00]">
        {icon ?? <UtensilsCrossed className="h-7 w-7" />}
      </div>
      <h3 className="text-lg font-bold text-[#191919]">{title}</h3>
      {description && <p className="mt-1.5 max-w-md text-sm text-[#777777]">{description}</p>}
      {action && <div className="mt-5">{action}</div>}
    </div>
  );
}

export function ErrorState({
  message,
  onRetry,
}: {
  message: string;
  onRetry?: () => void;
}) {
  const { t } = useTranslation();
  return (
    <div
      role="alert"
      className="flex flex-col items-center justify-center rounded-2xl border border-[#DC2626]/25 bg-white px-6 py-12 text-center"
    >
      <div className="mb-3 flex h-12 w-12 items-center justify-center rounded-xl bg-[#DC2626]/10 text-[#DC2626]">
        <AlertTriangle className="h-6 w-6" />
      </div>
      <h3 className="text-base font-bold text-[#191919]">{t.common.errorTitle}</h3>
      <p className="mt-1.5 max-w-lg text-sm text-[#777777]">{message}</p>
      {onRetry && (
        <button
          type="button"
          onClick={onRetry}
          className="mt-5 inline-flex items-center gap-2 rounded-xl bg-[#FF5C00] px-4 py-2.5 text-sm font-semibold text-white transition hover:bg-[#E04F00]"
        >
          <RefreshCw className="h-4 w-4" />
          {t.common.retry}
        </button>
      )}
    </div>
  );
}

export function ConfirmDialog({
  open,
  title,
  description,
  confirmLabel,
  cancelLabel,
  danger = false,
  loading = false,
  onConfirm,
  onCancel,
}: {
  open: boolean;
  title: string;
  description: string;
  confirmLabel?: string;
  cancelLabel?: string;
  danger?: boolean;
  loading?: boolean;
  onConfirm: () => void;
  onCancel: () => void;
}) {
  const { t } = useTranslation();
  return (
    <AnimatePresence>
      {open && (
        <div
          className="fixed inset-0 z-50 flex items-center justify-center p-4"
          role="dialog"
          aria-modal="true"
          aria-labelledby="confirm-dialog-title"
        >
          <motion.div
            initial={{ opacity: 0 }}
            animate={{ opacity: 1 }}
            exit={{ opacity: 0 }}
            className="fixed inset-0 bg-black/50"
            onClick={onCancel}
          />
          <motion.div
            initial={{ opacity: 0, scale: 0.96, y: 8 }}
            animate={{ opacity: 1, scale: 1, y: 0 }}
            exit={{ opacity: 0, scale: 0.96, y: 8 }}
            transition={{ duration: 0.16 }}
            className="relative z-10 w-full max-w-md rounded-2xl border border-[#191919]/10 bg-white p-6 shadow-xl"
          >
            <h3 id="confirm-dialog-title" className="text-lg font-bold text-[#191919]">
              {title}
            </h3>
            <p className="mt-2 text-sm text-[#777777]">{description}</p>
            <div className="mt-6 flex justify-end gap-3">
              <button
                type="button"
                disabled={loading}
                onClick={onCancel}
                className="rounded-xl border border-[#191919]/15 px-4 py-2 text-sm font-semibold text-[#191919] transition hover:bg-[#FFF8ED] disabled:opacity-50"
              >
                {cancelLabel ?? t.common.cancel}
              </button>
              <button
                type="button"
                disabled={loading}
                onClick={onConfirm}
                className={`rounded-xl px-4 py-2 text-sm font-semibold text-white transition disabled:opacity-50 ${
                  danger ? 'bg-[#DC2626] hover:bg-red-700' : 'bg-[#FF5C00] hover:bg-[#E04F00]'
                }`}
              >
                {loading ? t.common.loading : confirmLabel ?? t.common.confirm}
              </button>
            </div>
          </motion.div>
        </div>
      )}
    </AnimatePresence>
  );
}
