import { useQuery } from '@tanstack/react-query';
import { ArrowLeft, CheckCircle2, Minus, Plus, ShoppingBag } from 'lucide-react';
import { useMemo, useState } from 'react';
import { Link, useNavigate, useParams, useSearchParams } from 'react-router-dom';
import { toast } from 'sonner';
import { customerOrdersApi, publicMenuApi } from '@/api/endpoints';
import { ErrorState } from '@/components/common/StateViews';
import { BurgerVisualBuilder } from '@/components/customer/BurgerVisualBuilder';
import { useAuthStore } from '@/stores/authStore';
import { useCartStore } from '@/stores/cartStore';
import { useTranslation } from '@/stores/languageStore';
import { extractApiErrorMessage, formatMoney, resolveProductImage } from '@/utils/format';

export function ProductDetailPage() {
  const { id } = useParams<{ id: string }>();
  const [searchParams] = useSearchParams();
  const editKey = searchParams.get('editKey');
  const navigate = useNavigate();
  const { t } = useTranslation();

  const user = useAuthStore((s) => s.user);
  const cartItems = useCartStore((s) => s.items);
  const addItem = useCartStore((s) => s.addItem);
  const replaceItem = useCartStore((s) => s.replaceItem);
  const openDrawer = useCartStore((s) => s.openDrawer);

  const editingItem = editKey ? cartItems.find((i) => i.key === editKey) : undefined;

  const [quantity, setQuantity] = useState(editingItem?.quantity ?? 1);
  const [removedIds, setRemovedIds] = useState<string[]>(editingItem?.removedIngredientIds ?? []);
  const [addedIds, setAddedIds] = useState<string[]>(editingItem?.addedIngredientIds ?? []);

  const productQuery = useQuery({
    queryKey: ['public-product', id],
    queryFn: ({ signal }) => publicMenuApi.getProductById(id!, signal),
    enabled: Boolean(id),
  });

  const product = productQuery.data;

  // Authoritative server customization preview whenever signed in as Customer
  const serverCustomizeQuery = useQuery({
    queryKey: ['customize-preview', id, quantity, [...removedIds].sort().join(','), [...addedIds].sort().join(',')],
    queryFn: ({ signal }) =>
      customerOrdersApi.customizeProduct(
        id!,
        {
          quantity,
          removedIngredientIds: removedIds,
          addedIngredientIds: addedIds,
        },
        signal,
      ),
    enabled: Boolean(id && product && user?.role === 'Customer'),
    retry: false,
  });

  const toggleRemove = (ingredientId: string) => {
    const rule = product?.ingredients.find((i) => i.ingredientId === ingredientId);
    if (!rule || rule.isRequired || !rule.canRemove) return;

    // Prevent simultaneous add & remove of the same ingredient
    setAddedIds((prev) => prev.filter((x) => x !== ingredientId));
    setRemovedIds((prev) =>
      prev.includes(ingredientId) ? prev.filter((x) => x !== ingredientId) : [...prev, ingredientId],
    );
  };

  const toggleAdd = (ingredientId: string) => {
    const rule = product?.ingredients.find((i) => i.ingredientId === ingredientId);
    if (!rule || !rule.canAdd) return;

    // Prevent simultaneous add & remove of the same ingredient
    setRemovedIds((prev) => prev.filter((x) => x !== ingredientId));
    setAddedIds((prev) =>
      prev.includes(ingredientId) ? prev.filter((x) => x !== ingredientId) : [...prev, ingredientId],
    );
  };

  const estimated = useMemo(() => {
    if (!product) {
      return { removalAmount: 0, additionAmount: 0, unitPrice: 0, totalPrice: 0 };
    }
    const removalAmount = removedIds.reduce((sum, rid) => {
      const rule = product.ingredients.find((i) => i.ingredientId === rid);
      return sum + (rule ? rule.removalPrice : 0);
    }, 0);
    const additionAmount = addedIds.reduce((sum, aid) => {
      const rule = product.ingredients.find((i) => i.ingredientId === aid);
      return sum + (rule ? rule.additionPrice : 0);
    }, 0);
    const unitPrice = Math.max(0, Number((product.basePrice - removalAmount + additionAmount).toFixed(2)));
    const totalPrice = Number((unitPrice * quantity).toFixed(2));
    return { removalAmount, additionAmount, unitPrice, totalPrice };
  }, [product, removedIds, addedIds, quantity]);

  const activeSummary = serverCustomizeQuery.data
    ? {
        removalAmount: serverCustomizeQuery.data.totalRemovalAmount,
        additionAmount: serverCustomizeQuery.data.totalAdditionAmount,
        unitPrice: serverCustomizeQuery.data.customizedUnitPrice,
        totalPrice: serverCustomizeQuery.data.totalPrice,
        isAuthoritative: true,
      }
    : { ...estimated, isAuthoritative: false };

  const handleSaveToCart = () => {
    if (!product) return;

    const removedMeta = removedIds.map((rid) => {
      const ing = product.ingredients.find((i) => i.ingredientId === rid)!;
      return {
        ingredientId: rid,
        ingredientName: ing.ingredientName,
        priceDifference: -ing.removalPrice,
      };
    });
    const addedMeta = addedIds.map((aid) => {
      const ing = product.ingredients.find((i) => i.ingredientId === aid)!;
      return {
        ingredientId: aid,
        ingredientName: ing.ingredientName,
        priceDifference: ing.additionPrice,
      };
    });

    const nextPayload = {
      productId: product.id,
      productName: product.name,
      categoryName: product.categoryName,
      basePrice: product.basePrice,
      quantity,
      removedIngredientIds: removedIds,
      addedIngredientIds: addedIds,
      removedIngredients: removedMeta,
      addedIngredients: addedMeta,
      estimatedUnitPrice: activeSummary.unitPrice,
    };

    if (editKey && editingItem) {
      replaceItem(editKey, nextPayload);
      toast.success(t.product.updateCartItem);
      navigate('/cart');
    } else {
      addItem(nextPayload);
      toast.success(`${product.name} — ${t.product.addedSuccess}`);
      openDrawer();
    }
  };

  if (productQuery.isLoading) {
    return (
      <div className="mx-auto max-w-6xl px-4 py-12 sm:px-6 lg:px-8">
        <div className="h-96 animate-pulse rounded-3xl bg-white" />
      </div>
    );
  }

  if (productQuery.isError || !product) {
    return (
      <div className="mx-auto max-w-3xl px-4 py-12">
        <ErrorState
          message={extractApiErrorMessage(productQuery.error)}
          onRetry={() => productQuery.refetch()}
        />
      </div>
    );
  }

  return (
    <div className="mx-auto max-w-6xl px-4 py-8 sm:px-6 lg:px-8">
      <Link
        to="/menu"
        className="inline-flex items-center gap-2 text-sm font-bold text-[#777777] hover:text-[#FF5C00]"
      >
        <ArrowLeft className="h-4 w-4" />
        {t.product.backToMenu}
      </Link>

      <div className="mt-6 grid grid-cols-1 gap-8 lg:grid-cols-12">
        {/* Left: Photo + Description + Ingredients Builder */}
        <div className="space-y-6 lg:col-span-7">
          <div className="overflow-hidden rounded-3xl border border-[#191919]/10 bg-white">
            <img
              src={resolveProductImage(product.name, product.categoryName)}
              alt={product.name}
              className="aspect-[16/10] w-full object-cover"
            />
            <div className="p-6">
              <span className="text-xs font-bold uppercase tracking-wider text-[#FF5C00]">
                {product.categoryName}
              </span>
              <div className="mt-1 flex flex-wrap items-baseline justify-between gap-2">
                <h1 className="text-3xl font-black text-[#191919]">{product.name}</h1>
                <span className="text-xl font-black text-[#FF5C00]">
                  {formatMoney(product.basePrice)}
                </span>
              </div>
              {product.description && (
                <p className="mt-2 text-sm leading-relaxed text-[#777777]">{product.description}</p>
              )}
            </div>
          </div>

          {product.ingredients.length > 0 && (
            <div className="rounded-3xl border border-[#191919]/10 bg-white p-6">
              <BurgerVisualBuilder
                productName={product.name}
                ingredients={product.ingredients}
                removedIds={removedIds}
                addedIds={addedIds}
                onToggleRemove={toggleRemove}
                onToggleAdd={toggleAdd}
              />
            </div>
          )}
        </div>

        {/* Right: Sticky Summary Card */}
        <div className="lg:col-span-5">
          <div className="sticky top-24 rounded-3xl border border-[#191919]/10 bg-white p-6 shadow-sm">
            <h2 className="text-lg font-extrabold text-[#191919]">{t.product.summaryTitle}</h2>

            {serverCustomizeQuery.isError && (
              <div
                role="alert"
                className="mt-3 rounded-xl border border-[#DC2626]/30 bg-[#DC2626]/10 p-3 text-xs font-semibold text-[#DC2626]"
              >
                {extractApiErrorMessage(serverCustomizeQuery.error)}
              </div>
            )}

            <div className="mt-4 space-y-2.5 text-sm">
              <div className="flex justify-between">
                <span className="text-[#777777]">{t.product.basePrice}</span>
                <span className="font-semibold">{formatMoney(product.basePrice)}</span>
              </div>
              {activeSummary.removalAmount > 0 && (
                <div className="flex justify-between text-[#16A34A]">
                  <span>{t.product.removals}</span>
                  <span className="font-semibold">−{formatMoney(activeSummary.removalAmount)}</span>
                </div>
              )}
              {activeSummary.additionAmount > 0 && (
                <div className="flex justify-between text-[#FF5C00]">
                  <span>{t.product.additions}</span>
                  <span className="font-semibold">+{formatMoney(activeSummary.additionAmount)}</span>
                </div>
              )}
              <div className="flex justify-between border-t border-[#191919]/10 pt-2.5">
                <span className="font-semibold text-[#191919]">{t.product.unitPrice}</span>
                <span className="font-extrabold text-[#191919]">
                  {formatMoney(activeSummary.unitPrice)}
                </span>
              </div>
            </div>

            {/* Quantity selector */}
            <div className="mt-5 flex items-center justify-between rounded-xl border border-[#191919]/10 bg-[#FFF8ED] p-3">
              <span className="text-sm font-bold text-[#191919]">{t.product.quantity}</span>
              <div className="inline-flex items-center gap-2">
                <button
                  type="button"
                  aria-label="Decrease quantity"
                  onClick={() => setQuantity((q) => Math.max(1, q - 1))}
                  className="flex h-9 w-9 items-center justify-center rounded-lg bg-white text-[#191919] shadow-xs transition hover:text-[#FF5C00]"
                >
                  <Minus className="h-4 w-4" />
                </button>
                <span className="min-w-[2rem] text-center text-base font-black">{quantity}</span>
                <button
                  type="button"
                  aria-label="Increase quantity"
                  onClick={() => setQuantity((q) => q + 1)}
                  className="flex h-9 w-9 items-center justify-center rounded-lg bg-white text-[#191919] shadow-xs transition hover:text-[#FF5C00]"
                >
                  <Plus className="h-4 w-4" />
                </button>
              </div>
            </div>

            <div className="mt-5 flex items-baseline justify-between border-t border-[#191919]/10 pt-4">
              <span className="text-base font-extrabold text-[#191919]">{t.product.estimatedTotal}</span>
              <span className="text-2xl font-black text-[#FF5C00]">
                {formatMoney(activeSummary.totalPrice)}
              </span>
            </div>

            {activeSummary.isAuthoritative ? (
              <p className="mt-2 inline-flex items-center gap-1.5 text-xs font-semibold text-[#16A34A]">
                <CheckCircle2 className="h-3.5 w-3.5" />
                {t.product.serverVerified}
              </p>
            ) : (
              <p className="mt-2 text-xs text-[#777777]">{t.product.loginForServerPrice}</p>
            )}

            <button
              type="button"
              disabled={serverCustomizeQuery.isError}
              onClick={handleSaveToCart}
              className="mt-5 inline-flex w-full items-center justify-center gap-2 rounded-xl bg-[#FF5C00] px-5 py-3.5 text-sm font-bold text-white transition hover:bg-[#E04F00] disabled:opacity-50"
            >
              <ShoppingBag className="h-4 w-4" />
              {editKey && editingItem ? t.product.updateCartItem : t.product.addToCart}
            </button>
          </div>
        </div>
      </div>
    </div>
  );
}
