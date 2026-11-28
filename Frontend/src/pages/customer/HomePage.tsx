import { useQuery } from '@tanstack/react-query';
import {
  ArrowRight,
  BadgePercent,
  CheckCircle2,
  ChefHat,
  Flame,
  Layers,
  ShieldCheck,
  Sparkles,
  Truck,
} from 'lucide-react';
import { motion } from 'motion/react';
import { Link } from 'react-router-dom';
import { publicMenuApi } from '@/api/endpoints';
import { EmptyState, ErrorState, LoadingSkeletonGrid } from '@/components/common/StateViews';
import { useTranslation } from '@/stores/languageStore';
import { extractApiErrorMessage, formatMoney, resolveProductImage } from '@/utils/format';

export function HomePage() {
  const { t } = useTranslation();

  const menuQuery = useQuery({
    queryKey: ['public-menu'],
    queryFn: ({ signal }) => publicMenuApi.getMenu(signal),
    staleTime: 60_000,
  });

  const categories = menuQuery.data ?? [];
  const featuredProducts = categories
    .flatMap((c) => c.products.map((p) => ({ ...p, categoryName: c.categoryName })))
    .slice(0, 6);

  const firstBurger = featuredProducts.find((p) => p.name.toLowerCase().includes('burger')) ?? featuredProducts[0];

  return (
    <div>
      {/* HERO SECTION */}
      <section className="relative overflow-hidden border-b border-[#191919]/10 bg-[#FFF8ED]">
        <div className="mx-auto grid max-w-7xl grid-cols-1 items-center gap-10 px-4 py-12 sm:px-6 md:py-18 lg:grid-cols-12 lg:px-8">
          <motion.div
            initial={{ opacity: 0, y: 18 }}
            animate={{ opacity: 1, y: 0 }}
            transition={{ duration: 0.35 }}
            className="lg:col-span-6"
          >
            <span className="inline-flex items-center gap-2 rounded-full border border-[#FF5C00]/25 bg-white px-3.5 py-1.5 text-xs font-bold text-[#FF5C00]">
              <Flame className="h-3.5 w-3.5 fill-[#FFC83D] text-[#FF5C00]" />
              {t.hero.badge}
            </span>

            <h1 className="mt-5 text-4xl font-black leading-[1.06] tracking-tight text-[#191919] sm:text-5xl lg:text-6xl">
              {t.hero.title}
            </h1>

            <p className="mt-5 max-w-xl text-base leading-relaxed text-[#777777] sm:text-lg">
              {t.hero.subtitle}
            </p>

            <div className="mt-8 flex flex-wrap items-center gap-3.5">
              <Link
                to="/menu"
                className="inline-flex items-center gap-2 rounded-xl bg-[#FF5C00] px-6 py-3.5 text-sm font-bold text-white shadow-sm transition hover:bg-[#E04F00]"
              >
                {t.hero.orderNow}
                <ArrowRight className="h-4 w-4" />
              </Link>
              <Link
                to={firstBurger ? `/products/${firstBurger.id}` : '/menu'}
                className="inline-flex items-center gap-2 rounded-xl border border-[#191919]/15 bg-white px-6 py-3.5 text-sm font-bold text-[#191919] transition hover:border-[#FF5C00] hover:text-[#FF5C00]"
              >
                {t.hero.viewMenu}
              </Link>
            </div>

            <div className="mt-8 flex flex-wrap gap-2.5 text-xs font-bold">
              <span className="rounded-lg bg-[#FFC83D]/35 px-3 py-1.5 text-[#191919]">
                {t.hero.discountPill1}
              </span>
              <span className="rounded-lg bg-[#FF5C00]/15 px-3 py-1.5 text-[#B53D00]">
                {t.hero.discountPill2}
              </span>
              <span className="rounded-lg bg-[#16A34A]/15 px-3 py-1.5 text-[#16A34A]">
                {t.hero.freeDeliveryPill}
              </span>
            </div>
          </motion.div>

          <motion.div
            initial={{ opacity: 0, scale: 0.96 }}
            animate={{ opacity: 1, scale: 1 }}
            transition={{ duration: 0.4, delay: 0.08 }}
            className="relative lg:col-span-6"
          >
            <div className="relative overflow-hidden rounded-3xl border border-[#191919]/10 bg-white p-3 shadow-lg">
              <img
                src="/images/hero-burger.jpg"
                alt="QuickBite Artisanal Double Cheeseburger"
                className="aspect-[4/3] w-full rounded-2xl object-cover"
              />
              <div className="absolute bottom-6 left-6 rounded-2xl border border-[#191919]/10 bg-white/95 px-4 py-3 shadow-md">
                <p className="text-[11px] font-bold uppercase tracking-wider text-[#777777]">
                  QuickBite Customizer
                </p>
                <p className="text-sm font-extrabold text-[#191919]">
                  Cheeseburger <span className="text-[#FF5C00]">7.50 AZN</span>
                </p>
              </div>
              <div className="absolute right-6 top-6 rounded-xl bg-[#FFC83D] px-3 py-1.5 text-xs font-black text-[#191919] shadow-sm">
                −15% · 50+ AZN
              </div>
            </div>
          </motion.div>
        </div>
      </section>

      {/* POPULAR CATEGORIES */}
      <section className="mx-auto max-w-7xl px-4 py-14 sm:px-6 lg:px-8">
        <div className="flex flex-wrap items-end justify-between gap-4">
          <div>
            <h2 className="text-2xl font-extrabold tracking-tight text-[#191919] sm:text-3xl">
              {t.home.categoriesTitle}
            </h2>
            <p className="mt-1.5 text-sm text-[#777777]">{t.home.categoriesSubtitle}</p>
          </div>
          <Link
            to="/menu"
            className="inline-flex items-center gap-1.5 text-sm font-bold text-[#FF5C00] hover:underline"
          >
            {t.home.viewAllMenu}
            <ArrowRight className="h-4 w-4" />
          </Link>
        </div>

        <div className="mt-7">
          {menuQuery.isLoading ? (
            <LoadingSkeletonGrid count={4} />
          ) : menuQuery.isError ? (
            <ErrorState
              message={extractApiErrorMessage(menuQuery.error)}
              onRetry={() => menuQuery.refetch()}
            />
          ) : categories.length === 0 ? (
            <EmptyState title={t.menu.emptyTitle} description={t.menu.emptyDesc} />
          ) : (
            <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-4">
              {categories.map((cat) => (
                <Link
                  key={cat.categoryId}
                  to={`/menu?category=${cat.categoryId}`}
                  className="group flex items-center gap-4 rounded-2xl border border-[#191919]/10 bg-white p-4 transition hover:-translate-y-0.5 hover:border-[#FF5C00]/50 hover:shadow-md"
                >
                  <img
                    src={resolveProductImage(cat.categoryName, cat.categoryName)}
                    alt={cat.categoryName}
                    className="h-16 w-16 shrink-0 rounded-xl object-cover bg-[#FFF8ED]"
                  />
                  <div className="min-w-0">
                    <h3 className="truncate text-base font-extrabold text-[#191919] group-hover:text-[#FF5C00]">
                      {cat.categoryName}
                    </h3>
                    <p className="mt-0.5 text-xs font-medium text-[#777777]">
                      {cat.products.length} {t.admin.products.toLowerCase()}
                    </p>
                  </div>
                </Link>
              ))}
            </div>
          )}
        </div>
      </section>

      {/* FEATURED MENU PRODUCTS (LIVE API) */}
      <section className="border-y border-[#191919]/10 bg-white">
        <div className="mx-auto max-w-7xl px-4 py-14 sm:px-6 lg:px-8">
          <div className="flex flex-wrap items-end justify-between gap-4">
            <div>
              <h2 className="text-2xl font-extrabold tracking-tight text-[#191919] sm:text-3xl">
                {t.home.featuredTitle}
              </h2>
              <p className="mt-1.5 text-sm text-[#777777]">{t.home.featuredSubtitle}</p>
            </div>
            <Link
              to="/menu"
              className="inline-flex items-center gap-1.5 rounded-xl border border-[#191919]/15 px-4 py-2 text-sm font-bold text-[#191919] transition hover:border-[#FF5C00] hover:text-[#FF5C00]"
            >
              {t.home.viewAllMenu}
              <ArrowRight className="h-4 w-4" />
            </Link>
          </div>

          <div className="mt-7">
            {menuQuery.isLoading ? (
              <LoadingSkeletonGrid count={6} />
            ) : featuredProducts.length === 0 ? (
              <EmptyState title={t.menu.emptyTitle} description={t.menu.emptyDesc} />
            ) : (
              <div className="grid grid-cols-1 gap-6 sm:grid-cols-2 lg:grid-cols-3">
                {featuredProducts.map((product) => (
                  <motion.article
                    key={product.id}
                    whileHover={{ y: -3 }}
                    transition={{ duration: 0.16 }}
                    className="flex flex-col overflow-hidden rounded-2xl border border-[#191919]/10 bg-[#FFF8ED]/50"
                  >
                    <Link to={`/products/${product.id}`} className="block overflow-hidden bg-[#FFF8ED]">
                      <img
                        src={resolveProductImage(product.name, product.categoryName)}
                        alt={product.name}
                        className="aspect-[16/10] w-full object-cover transition duration-300 hover:scale-103"
                      />
                    </Link>
                    <div className="flex flex-1 flex-col p-5">
                      <span className="text-[11px] font-bold uppercase tracking-wider text-[#FF5C00]">
                        {product.categoryName}
                      </span>
                      <h3 className="mt-1 text-lg font-extrabold text-[#191919]">{product.name}</h3>
                      {product.description && (
                        <p className="mt-1 line-clamp-2 text-sm text-[#777777]">{product.description}</p>
                      )}
                      <div className="mt-auto flex items-center justify-between pt-4">
                        <span className="text-lg font-black text-[#191919]">
                          {formatMoney(product.basePrice)}
                        </span>
                        <Link
                          to={`/products/${product.id}`}
                          className="rounded-xl bg-[#FF5C00] px-4 py-2 text-xs font-bold text-white transition hover:bg-[#E04F00]"
                        >
                          {t.menu.customize}
                        </Link>
                      </div>
                    </div>
                  </motion.article>
                ))}
              </div>
            )}
          </div>
        </div>
      </section>

      {/* INTERACTIVE BURGER BUILDER SPOTLIGHT */}
      <section className="mx-auto max-w-7xl px-4 py-14 sm:px-6 lg:px-8">
        <div className="grid grid-cols-1 items-center gap-8 overflow-hidden rounded-3xl bg-[#191919] p-8 text-white sm:p-12 lg:grid-cols-12">
          <div className="lg:col-span-7">
            <span className="inline-flex items-center gap-1.5 rounded-full bg-[#FF5C00]/20 px-3 py-1 text-xs font-bold text-[#FFC83D]">
              <Layers className="h-3.5 w-3.5" />
              Burger Builder
            </span>
            <h2 className="mt-3 text-3xl font-extrabold tracking-tight sm:text-4xl">
              {t.home.builderTitle}
            </h2>
            <p className="mt-3 max-w-xl text-sm leading-relaxed text-neutral-300 sm:text-base">
              {t.home.builderDesc}
            </p>
            <Link
              to={firstBurger ? `/products/${firstBurger.id}` : '/menu'}
              className="mt-6 inline-flex items-center gap-2 rounded-xl bg-[#FF5C00] px-6 py-3 text-sm font-bold text-white transition hover:bg-[#E04F00]"
            >
              {t.home.builderCta}
              <ArrowRight className="h-4 w-4" />
            </Link>
          </div>
          <div className="lg:col-span-5">
            <img
              src="/images/cheeseburger.jpg"
              alt="Customizable Cheeseburger"
              className="aspect-[4/3] w-full rounded-2xl object-cover"
            />
          </div>
        </div>
      </section>

      {/* AUTOMATIC DISCOUNTS & DELIVERY RULES */}
      <section className="mx-auto max-w-7xl px-4 py-8 sm:px-6 lg:px-8">
        <h2 className="text-2xl font-extrabold tracking-tight text-[#191919] sm:text-3xl">
          {t.home.offersTitle}
        </h2>
        <div className="mt-6 grid grid-cols-1 gap-5 md:grid-cols-3">
          <div className="rounded-2xl border border-[#191919]/10 bg-white p-6">
            <div className="flex h-11 w-11 items-center justify-center rounded-xl bg-[#FFC83D]/30 text-[#191919]">
              <BadgePercent className="h-6 w-6" />
            </div>
            <h3 className="mt-4 text-lg font-extrabold">{t.home.offer1Title}</h3>
            <p className="mt-1.5 text-sm text-[#777777]">{t.home.offer1Desc}</p>
          </div>
          <div className="rounded-2xl border border-[#FF5C00]/30 bg-white p-6">
            <div className="flex h-11 w-11 items-center justify-center rounded-xl bg-[#FF5C00]/15 text-[#FF5C00]">
              <Sparkles className="h-6 w-6" />
            </div>
            <h3 className="mt-4 text-lg font-extrabold">{t.home.offer2Title}</h3>
            <p className="mt-1.5 text-sm text-[#777777]">{t.home.offer2Desc}</p>
          </div>
          <div className="rounded-2xl border border-[#16A34A]/30 bg-white p-6">
            <div className="flex h-11 w-11 items-center justify-center rounded-xl bg-[#16A34A]/15 text-[#16A34A]">
              <Truck className="h-6 w-6" />
            </div>
            <h3 className="mt-4 text-lg font-extrabold">{t.home.offer3Title}</h3>
            <p className="mt-1.5 text-sm text-[#777777]">{t.home.offer3Desc}</p>
          </div>
        </div>
      </section>

      {/* HOW IT WORKS & BENEFITS */}
      <section className="mx-auto max-w-7xl px-4 py-14 sm:px-6 lg:px-8">
        <h2 className="text-2xl font-extrabold tracking-tight text-[#191919] sm:text-3xl">
          {t.home.howItWorksTitle}
        </h2>
        <div className="mt-6 grid grid-cols-1 gap-5 md:grid-cols-3">
          {[
            { icon: ChefHat, title: t.home.step1Title, desc: t.home.step1Desc },
            { icon: BadgePercent, title: t.home.step2Title, desc: t.home.step2Desc },
            { icon: CheckCircle2, title: t.home.step3Title, desc: t.home.step3Desc },
          ].map((step) => {
            const Icon = step.icon;
            return (
              <div key={step.title} className="rounded-2xl border border-[#191919]/10 bg-white p-6">
                <Icon className="h-6 w-6 text-[#FF5C00]" />
                <h3 className="mt-3 text-base font-extrabold">{step.title}</h3>
                <p className="mt-1.5 text-sm text-[#777777]">{step.desc}</p>
              </div>
            );
          })}
        </div>

        <div className="mt-12 rounded-3xl border border-[#FF5C00]/25 bg-[#FFC83D]/25 p-8 sm:flex sm:items-center sm:justify-between">
          <div>
            <div className="inline-flex items-center gap-1.5 text-xs font-bold uppercase tracking-wider text-[#FF5C00]">
              <ShieldCheck className="h-4 w-4" />
              {t.home.benefitsTitle}
            </div>
            <h2 className="mt-1 text-2xl font-extrabold text-[#191919]">{t.home.ctaTitle}</h2>
            <p className="mt-1 text-sm text-[#777777]">{t.home.ctaDesc}</p>
          </div>
          <Link
            to="/menu"
            className="mt-5 inline-flex shrink-0 items-center gap-2 rounded-xl bg-[#FF5C00] px-6 py-3 text-sm font-bold text-white transition hover:bg-[#E04F00] sm:mt-0"
          >
            {t.home.ctaButton}
            <ArrowRight className="h-4 w-4" />
          </Link>
        </div>
      </section>
    </div>
  );
}
