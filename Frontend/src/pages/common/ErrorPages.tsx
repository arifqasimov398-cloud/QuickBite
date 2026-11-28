import { ShieldAlert, UtensilsCrossed } from 'lucide-react';
import { Link } from 'react-router-dom';
import { useTranslation } from '@/stores/languageStore';

export function NotFoundPage() {
  const { t } = useTranslation();
  return (
    <div className="flex min-h-[70vh] flex-col items-center justify-center px-4 text-center">
      <div className="mb-4 flex h-16 w-16 items-center justify-center rounded-2xl bg-[#FF5C00]/10 text-[#FF5C00]">
        <UtensilsCrossed className="h-8 w-8" />
      </div>
      <p className="text-sm font-extrabold tracking-widest text-[#FF5C00]">404</p>
      <h1 className="mt-1 text-3xl font-extrabold text-[#191919]">{t.common.notFoundTitle}</h1>
      <p className="mt-2 max-w-md text-sm text-[#777777]">{t.common.notFoundDesc}</p>
      <Link
        to="/"
        className="mt-6 rounded-xl bg-[#FF5C00] px-5 py-2.5 text-sm font-bold text-white transition hover:bg-[#E04F00]"
      >
        {t.common.goHome}
      </Link>
    </div>
  );
}

export function ForbiddenPage() {
  const { t } = useTranslation();
  return (
    <div className="flex min-h-[70vh] flex-col items-center justify-center px-4 text-center">
      <div className="mb-4 flex h-16 w-16 items-center justify-center rounded-2xl bg-[#DC2626]/10 text-[#DC2626]">
        <ShieldAlert className="h-8 w-8" />
      </div>
      <p className="text-sm font-extrabold tracking-widest text-[#DC2626]">403</p>
      <h1 className="mt-1 text-3xl font-extrabold text-[#191919]">{t.common.forbiddenTitle}</h1>
      <p className="mt-2 max-w-md text-sm text-[#777777]">{t.common.forbiddenDesc}</p>
      <Link
        to="/"
        className="mt-6 rounded-xl bg-[#191919] px-5 py-2.5 text-sm font-bold text-white transition hover:bg-neutral-800"
      >
        {t.common.goHome}
      </Link>
    </div>
  );
}
