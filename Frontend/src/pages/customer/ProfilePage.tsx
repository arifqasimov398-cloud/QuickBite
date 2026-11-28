import { useQuery } from '@tanstack/react-query';
import { Calendar, Mail, ReceiptText, ShieldCheck, User as UserIcon } from 'lucide-react';
import { Link } from 'react-router-dom';
import { authApi } from '@/api/endpoints';
import { ErrorState } from '@/components/common/StateViews';
import { useAuthStore } from '@/stores/authStore';
import { useTranslation } from '@/stores/languageStore';
import { extractApiErrorMessage, formatDateTime } from '@/utils/format';

export function ProfilePage() {
  const { t, locale } = useTranslation();
  const cachedUser = useAuthStore((s) => s.user);
  const setUser = useAuthStore((s) => s.setUser);

  const meQuery = useQuery({
    queryKey: ['auth-me'],
    queryFn: async () => {
      const me = await authApi.me();
      setUser(me);
      return me;
    },
    initialData: cachedUser ?? undefined,
  });

  if (meQuery.isError && !meQuery.data) {
    return (
      <div className="mx-auto max-w-2xl px-4 py-12">
        <ErrorState message={extractApiErrorMessage(meQuery.error)} onRetry={() => meQuery.refetch()} />
      </div>
    );
  }

  const user = meQuery.data;
  if (!user) return null;

  return (
    <div className="mx-auto max-w-2xl px-4 py-10 sm:px-6 lg:px-8">
      <h1 className="text-3xl font-black text-[#191919]">{t.profile.title}</h1>
      <p className="mt-1 text-sm text-[#777777]">{t.profile.subtitle}</p>

      <div className="mt-6 rounded-3xl border border-[#191919]/10 bg-white p-6 sm:p-8">
        <div className="flex items-center gap-4 border-b border-[#191919]/10 pb-6">
          <div className="flex h-16 w-16 items-center justify-center rounded-2xl bg-[#FF5C00] text-2xl font-black text-white">
            {user.fullName.charAt(0).toUpperCase()}
          </div>
          <div>
            <h2 className="text-xl font-extrabold text-[#191919]">{user.fullName}</h2>
            <span className="mt-1 inline-flex rounded-lg bg-[#FFF8ED] px-2.5 py-0.5 text-xs font-bold text-[#FF5C00]">
              {user.role}
            </span>
          </div>
        </div>

        <dl className="mt-6 space-y-4 text-sm">
          <div className="flex items-center justify-between">
            <dt className="inline-flex items-center gap-2 text-[#777777]">
              <UserIcon className="h-4 w-4" /> {t.auth.fullName}
            </dt>
            <dd className="font-bold text-[#191919]">{user.fullName}</dd>
          </div>
          <div className="flex items-center justify-between">
            <dt className="inline-flex items-center gap-2 text-[#777777]">
              <Mail className="h-4 w-4" /> {t.auth.email}
            </dt>
            <dd className="font-bold text-[#191919]">{user.email}</dd>
          </div>
          <div className="flex items-center justify-between">
            <dt className="inline-flex items-center gap-2 text-[#777777]">
              <ShieldCheck className="h-4 w-4" /> {t.profile.status}
            </dt>
            <dd className="font-bold text-[#16A34A]">
              {user.isActive ? t.profile.active : t.profile.inactive}
            </dd>
          </div>
          <div className="flex items-center justify-between">
            <dt className="inline-flex items-center gap-2 text-[#777777]">
              <Calendar className="h-4 w-4" /> {t.profile.memberSince}
            </dt>
            <dd className="font-bold text-[#191919]">{formatDateTime(user.createdAt, locale)}</dd>
          </div>
        </dl>

        {user.role === 'Customer' && (
          <div className="mt-8 border-t border-[#191919]/10 pt-5">
            <Link
              to="/orders"
              className="inline-flex items-center gap-2 rounded-xl bg-[#FF5C00] px-5 py-2.5 text-sm font-bold text-white transition hover:bg-[#E04F00]"
            >
              <ReceiptText className="h-4 w-4" />
              {t.profile.viewOrders}
            </Link>
          </div>
        )}
      </div>
    </div>
  );
}
