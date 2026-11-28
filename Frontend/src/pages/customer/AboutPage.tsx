import { CheckCircle2, Flame, ShieldCheck, Truck } from 'lucide-react';
import { Link } from 'react-router-dom';
import { useTranslation } from '@/stores/languageStore';

export function AboutPage() {
  const { t } = useTranslation();

  return (
    <div className="mx-auto max-w-5xl px-4 py-12 sm:px-6 lg:px-8">
      <div className="grid grid-cols-1 items-center gap-10 lg:grid-cols-2">
        <div>
          <span className="inline-flex items-center gap-1.5 rounded-full bg-[#FF5C00]/10 px-3 py-1 text-xs font-bold text-[#FF5C00]">
            <Flame className="h-3.5 w-3.5" />
            QuickBite
          </span>
          <h1 className="mt-3 text-4xl font-extrabold tracking-tight text-[#191919]">
            {t.hero.title}
          </h1>
          <p className="mt-4 text-base leading-relaxed text-[#777777]">{t.hero.subtitle}</p>
          <div className="mt-6 flex flex-wrap gap-3">
            <Link
              to="/menu"
              className="rounded-xl bg-[#FF5C00] px-5 py-3 text-sm font-bold text-white transition hover:bg-[#E04F00]"
            >
              {t.hero.viewMenu}
            </Link>
          </div>
        </div>
        <div className="overflow-hidden rounded-2xl border border-[#191919]/10 bg-white">
          <img
            src="/images/auth-kitchen.jpg"
            alt="QuickBite kitchen"
            className="h-80 w-full object-cover"
          />
        </div>
      </div>

      <div className="mt-14 grid grid-cols-1 gap-6 md:grid-cols-3">
        <div className="rounded-2xl border border-[#191919]/10 bg-white p-6">
          <ShieldCheck className="h-7 w-7 text-[#FF5C00]" />
          <h2 className="mt-3 text-lg font-bold">{t.home.benefit1Title}</h2>
          <p className="mt-1.5 text-sm text-[#777777]">{t.home.benefit1Desc}</p>
        </div>
        <div className="rounded-2xl border border-[#191919]/10 bg-white p-6">
          <CheckCircle2 className="h-7 w-7 text-[#16A34A]" />
          <h2 className="mt-3 text-lg font-bold">{t.home.benefit2Title}</h2>
          <p className="mt-1.5 text-sm text-[#777777]">{t.home.benefit2Desc}</p>
        </div>
        <div className="rounded-2xl border border-[#191919]/10 bg-white p-6">
          <Truck className="h-7 w-7 text-[#FFC83D]" />
          <h2 className="mt-3 text-lg font-bold">{t.home.benefit3Title}</h2>
          <p className="mt-1.5 text-sm text-[#777777]">{t.home.benefit3Desc}</p>
        </div>
      </div>
    </div>
  );
}
