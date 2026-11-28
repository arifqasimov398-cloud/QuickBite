import { useQuery } from '@tanstack/react-query';
import { Plus, Search, SlidersHorizontal } from 'lucide-react';
import { motion } from 'motion/react';
import { useEffect, useState } from 'react';
import { Link, useSearchParams } from 'react-router-dom';
import { toast } from 'sonner';
import { publicMenuApi } from '@/api/endpoints';
import { EmptyState, ErrorState, LoadingSkeletonGrid } from '@/components/common/StateViews';
import { useCartStore } from '@/stores/cartStore';
import { useTranslation } from '@/stores/languageStore';
import type { PublicProductSummaryResponse } from '@/types/api';
import { extractApiErrorMessage, formatMoney, resolveProductImage } from '@/utils/format';

export function MenuPage() {
  const { t } = useTranslation();
  const [searchParams, setSearchParams] = useSearchParams();
  const selectedCategory = searchParams.get('category') ?? '';
  const [searchInput, setSearchInput] = useState(searchParams.get('search') ?? '');
  const [debouncedSearch, setDebouncedSearch] = useState(searchInput);

  const addItem = useCartStore((s) => s.addItem);
  const openDrawer = useCartStore((s) => s.openDrawer);

  useEffect(() => {
    const timer = window.setTimeout(() => setDebouncedSearch(searchInput.trim()), 280);
    return () => window.clearTimeout(timer);
  }, [searchInput]);

  const categoriesQuery = useQuery({
    queryKey: ['public-categories'],
    queryFn: ({ signal }) => publicMenuApi.getCategories(signal),
    staleTime: 60_000,
  });

  const productsQuery = useQuery({
    queryKey: ['public-products', selectedCategory, debouncedSearch],
    queryFn: ({ signal }) =>
      publicMenuApi.getProducts(
        {
          categoryId: selectedCategory || undefined,
          search: debouncedSearch || undefined,
        },
        signal,
      ),
  });

  const handleCategoryChange = (catId: string) => {
    const next = new URLSearchParams(searchParams);
    if (catId) {
      next.set('category', catId);
    } else {
      next.delete('category');
    }
    setSearchParams(next);
  };

  const handleQuickAdd = (product: PublicProductSummaryResponse) => {
    addItem({
      productId: product.id,
      productName: product.name,
      categoryName: product.categoryName,
      basePrice: product.basePrice,
      quantity: 1,
      removedIngredientIds: [],
      addedIngredientIds: [],
      removedIngredients: [],
      addedIngredients: [],
      estimatedUnitPrice: product.basePrice,
    });
    toast.success(`${product.name} — ${t.product.addedSuccess}`);
    openDrawer();
  };

  return (
    <div className="mx-auto max-w-7xl px-4 py-10 sm:px-6 lg:px-8">
      <div className="flex flex-col justify-between gap-4 md:flex-row md:items-end">
        <div>
          <h1 className="text-3xl font-black tracking-tight text-[#191919] sm:text-4xl">
            {t.menu.title}
          </h1>
          <p className="mt-1.5 text-sm text-[#777777]">{t.menu.subtitle}</p>
        </div>

        {/* Search input */}
        <div className="relative w-full md:w-80">
          <Search className="pointer-events-none absolute left-3.5 top-3.5 h-4 w-4 text-[#777777]" />
          <input
            type="search"
            value={searchInput}
            onChange={(e) => setSearchInput(e.target.value)}
            placeholder={t.menu.searchPlaceholder}
            aria-label={t.menu.searchPlaceholder}
            className="w-full rounded-xl border border-[#191919]/15 bg-white py-2.5 pl-10 pr-4 text-sm text-[#191919] focus:border-[#FF5C00] focus:outline-none"
          />
        </div>
      </div>

      {/* Category Filter Pills */}
      <div className="mt-6 flex flex-wrap items-center gap-2" role="tablist" aria-label="Menu categories">
        <button
          type="button"
          role="tab"
          aria-selected={selectedCategory === ''}
          onClick={() => handleCategoryChange('')}
          className={`rounded-xl px-4 py-2 text-sm font-bold transition ${
            selectedCategory === ''
              ? 'bg-[#FF5C00] text-white'
              : 'border border-[#191919]/12 bg-white text-[#191919] hover:border-[#FF5C00]'
          }`}
        >
          {t.menu.allCategories}
        </button>
        {(categoriesQuery.data ?? []).map((cat) => (
          <button
            key={cat.id}
            type="button"
            role="tab"
            aria-selected={selectedCategory === cat.id}
            onClick={() => handleCategoryChange(cat.id)}
            className={`rounded-xl px-4 py-2 text-sm font-bold transition ${
              selectedCategory === cat.id
                ? 'bg-[#FF5C00] text-white'
                : 'border border-[#191919]/12 bg-white text-[#191919] hover:border-[#FF5C00]'
            }`}
          >
            {cat.name}
          </button>
        ))}
      </div>

      {/* Product Grid */}
      <div className="mt-8">
        {productsQuery.isLoading ? (
          <LoadingSkeletonGrid count={6} />
        ) : productsQuery.isError ? (
          <ErrorState
            message={extractApiErrorMessage(productsQuery.error)}
            onRetry={() => productsQuery.refetch()}
          />
        ) : (productsQuery.data ?? []).length === 0 ? (
          <EmptyState title={t.menu.emptyTitle} description={t.menu.emptyDesc} />
        ) : (
          <div className="grid grid-cols-1 gap-6 sm:grid-cols-2 lg:grid-cols-3">
            {(productsQuery.data ?? []).map((product) => (
              <motion.article
                key={product.id}
                whileHover={{ y: -3 }}
                transition={{ duration: 0.16 }}
                className="flex flex-col overflow-hidden rounded-2xl border border-[#191919]/10 bg-white shadow-xs"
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
                  <h2 className="mt-1 text-lg font-extrabold text-[#191919]">{product.name}</h2>
                  {product.description && (
                    <p className="mt-1 line-clamp-2 text-sm text-[#777777]">{product.description}</p>
                  )}

                  <div className="mt-auto pt-5">
                    <div className="mb-3 flex items-baseline justify-between">
                      <span className="text-xl font-black text-[#191919]">
                        {formatMoney(product.basePrice)}
                      </span>
                    </div>
                    <div className="grid grid-cols-2 gap-2">
                      <Link
                        to={`/products/${product.id}`}
                        className="inline-flex items-center justify-center gap-1.5 rounded-xl border border-[#191919]/15 bg-[#FFF8ED] px-3 py-2.5 text-xs font-bold text-[#191919] transition hover:border-[#FF5C00] hover:text-[#FF5C00]"
                      >
                        <SlidersHorizontal className="h-3.5 w-3.5" />
                        {t.menu.customize}
                      </Link>
                      <button
                        type="button"
                        onClick={() => handleQuickAdd(product)}
                        className="inline-flex items-center justify-center gap-1.5 rounded-xl bg-[#FF5C00] px-3 py-2.5 text-xs font-bold text-white transition hover:bg-[#E04F00]"
                      >
                        <Plus className="h-3.5 w-3.5" />
                        {t.menu.addToCart}
                      </button>
                    </div>
                  </div>
                </div>
              </motion.article>
            ))}
          </div>
        )}
      </div>
    </div>
  );
}
