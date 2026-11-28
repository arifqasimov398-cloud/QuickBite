import { Lock, Minus, Plus, RotateCcw } from 'lucide-react';
import { AnimatePresence, motion } from 'motion/react';
import type { PublicProductIngredientResponse } from '@/types/api';
import { useTranslation } from '@/stores/languageStore';
import { formatMoney } from '@/utils/format';

interface BurgerVisualBuilderProps {
  productName: string;
  ingredients: PublicProductIngredientResponse[];
  removedIds: string[];
  addedIds: string[];
  onToggleRemove: (ingredientId: string) => void;
  onToggleAdd: (ingredientId: string) => void;
}

interface LayerStyle {
  label: string;
  bg: string;
  border: string;
  height: string;
  order: number;
  rounded: string;
}

function resolveVisualLayer(name: string): LayerStyle | null {
  const lower = name.toLowerCase();
  if (lower.includes('bun')) {
    return {
      label: name,
      bg: 'bg-[#E59E4B]',
      border: 'border-[#C67D2E]',
      height: 'h-7',
      order: 0,
      rounded: 'rounded-t-full rounded-b-md',
    };
  }
  if (lower.includes('lettuce') || lower.includes('kahı')) {
    return {
      label: name,
      bg: 'bg-[#3EA34B]',
      border: 'border-[#2E7E38]',
      height: 'h-3.5',
      order: 2,
      rounded: 'rounded-full',
    };
  }
  if (lower.includes('tomato') || lower.includes('pomidor')) {
    return {
      label: name,
      bg: 'bg-[#E03E2D]',
      border: 'border-[#B62B1D]',
      height: 'h-3.5',
      order: 3,
      rounded: 'rounded-md',
    };
  }
  if (lower.includes('onion') || lower.includes('soğan')) {
    return {
      label: name,
      bg: 'bg-[#A84A78]',
      border: 'border-[#7E3158]',
      height: 'h-3',
      order: 4,
      rounded: 'rounded-full',
    };
  }
  if (lower.includes('cheese') || lower.includes('pendir')) {
    return {
      label: name,
      bg: 'bg-[#FFC83D]',
      border: 'border-[#D99B00]',
      height: 'h-3.5',
      order: 5,
      rounded: 'rounded-sm',
    };
  }
  if (lower.includes('patty') || lower.includes('beef') || lower.includes('chicken') || lower.includes('ət')) {
    return {
      label: name,
      bg: 'bg-[#6A3623]',
      border: 'border-[#4A2214]',
      height: 'h-6',
      order: 6,
      rounded: 'rounded-xl',
    };
  }
  if (lower.includes('ketchup') || lower.includes('mayo') || lower.includes('sauce') || lower.includes('sous')) {
    return {
      label: name,
      bg: 'bg-[#FF5C00]',
      border: 'border-[#CC4900]',
      height: 'h-2.5',
      order: 1,
      rounded: 'rounded-full',
    };
  }
  return null;
}

export function BurgerVisualBuilder({
  productName,
  ingredients,
  removedIds,
  addedIds,
  onToggleRemove,
  onToggleAdd,
}: BurgerVisualBuilderProps) {
  const { t } = useTranslation();

  const isBurgerProduct =
    productName.toLowerCase().includes('burger') &&
    ingredients.some((i) => i.ingredientName.toLowerCase().includes('bun') || i.ingredientName.toLowerCase().includes('patty'));

  // Build active visual layers strictly from actual backend ingredients
  const activeLayers: Array<{ id: string; style: LayerStyle; isExtra?: boolean }> = [];
  if (isBurgerProduct) {
    const hasBun = ingredients.some((i) => i.ingredientName.toLowerCase().includes('bun'));
    for (const ing of ingredients) {
      const style = resolveVisualLayer(ing.ingredientName);
      if (!style) continue;
      if (ing.ingredientName.toLowerCase().includes('bun')) continue; // Rendered as top + bottom bun

      const isRemoved = removedIds.includes(ing.ingredientId);
      const isAdded = addedIds.includes(ing.ingredientId);

      if (ing.isDefault && !isRemoved) {
        activeLayers.push({ id: `${ing.ingredientId}-std`, style });
      }
      if (isAdded) {
        activeLayers.push({
          id: `${ing.ingredientId}-extra`,
          style: { ...style, label: `+ ${ing.ingredientName}` },
          isExtra: true,
        });
      }
    }
    activeLayers.sort((a, b) => a.style.order - b.style.order);

    if (hasBun) {
      activeLayers.unshift({
        id: 'top-bun',
        style: {
          label: 'Burger Bun (Top)',
          bg: 'bg-[#E59E4B]',
          border: 'border-[#C67D2E]',
          height: 'h-10',
          order: -1,
          rounded: 'rounded-t-[2.5rem] rounded-b-lg',
        },
      });
      activeLayers.push({
        id: 'bottom-bun',
        style: {
          label: 'Burger Bun (Base)',
          bg: 'bg-[#D98E3A]',
          border: 'border-[#B87122]',
          height: 'h-6',
          order: 99,
          rounded: 'rounded-t-md rounded-b-2xl',
        },
      });
    }
  }

  const defaultIngredients = ingredients.filter((i) => i.isDefault);
  const optionalAddOns = ingredients.filter((i) => !i.isDefault && i.canAdd);

  return (
    <div className="space-y-6">
      {isBurgerProduct && activeLayers.length > 0 && (
        <div className="rounded-2xl border border-[#191919]/10 bg-[#FFF8ED] p-5">
          <div className="mb-3 flex items-center justify-between">
            <span className="text-xs font-bold uppercase tracking-wider text-[#777777]">
              Interactive Burger Layers
            </span>
            <span className="text-xs font-semibold text-[#FF5C00]">
              {activeLayers.length} layers
            </span>
          </div>
          <div className="mx-auto flex max-w-[260px] flex-col items-center gap-1.5 py-2">
            <AnimatePresence initial={false}>
              {activeLayers.map((layer) => (
                <motion.div
                  key={layer.id}
                  layout
                  initial={{ opacity: 0, scale: 0.85, y: -10 }}
                  animate={{ opacity: 1, scale: 1, y: 0 }}
                  exit={{ opacity: 0, scale: 0.85, x: 24 }}
                  transition={{ duration: 0.18 }}
                  title={layer.style.label}
                  className={`relative flex w-full items-center justify-center border shadow-xs ${layer.style.bg} ${layer.style.border} ${layer.style.height} ${layer.style.rounded}`}
                >
                  <span className="truncate px-2 text-[10px] font-bold tracking-wide text-white drop-shadow-xs">
                    {layer.style.label}
                  </span>
                </motion.div>
              ))}
            </AnimatePresence>
          </div>
        </div>
      )}

      {/* Standard / Default ingredients */}
      {defaultIngredients.length > 0 && (
        <div>
          <h3 className="mb-3 text-sm font-bold uppercase tracking-wider text-[#777777]">
            {t.product.standardIngredients}
          </h3>
          <div className="space-y-2.5">
            {defaultIngredients.map((ing) => {
              const isRemoved = removedIds.includes(ing.ingredientId);
              const isAdded = addedIds.includes(ing.ingredientId);

              return (
                <div
                  key={ing.ingredientId}
                  className={`flex flex-wrap items-center justify-between gap-3 rounded-xl border p-3.5 transition ${
                    isRemoved
                      ? 'border-[#DC2626]/30 bg-[#DC2626]/5'
                      : isAdded
                        ? 'border-[#16A34A]/35 bg-[#16A34A]/5'
                        : 'border-[#191919]/10 bg-white'
                  }`}
                >
                  <div className="min-w-0 flex-1">
                    <div className="flex flex-wrap items-center gap-2">
                      <span
                        className={`text-sm font-bold ${
                          isRemoved ? 'text-[#777777] line-through' : 'text-[#191919]'
                        }`}
                      >
                        {ing.ingredientName}
                      </span>
                      {ing.isRequired && (
                        <span className="inline-flex items-center gap-1 rounded-md bg-[#191919] px-2 py-0.5 text-[11px] font-semibold text-white">
                          <Lock className="h-3 w-3" />
                          {t.product.requiredLock}
                        </span>
                      )}
                      {isRemoved && (
                        <span className="rounded-md bg-[#DC2626]/15 px-2 py-0.5 text-[11px] font-semibold text-[#DC2626]">
                          {t.product.removedTag}
                        </span>
                      )}
                      {isAdded && (
                        <span className="rounded-md bg-[#16A34A]/15 px-2 py-0.5 text-[11px] font-semibold text-[#16A34A]">
                          +1 {t.product.addedTag}
                        </span>
                      )}
                    </div>
                  </div>

                  <div className="flex items-center gap-2">
                    {!ing.isRequired && ing.canRemove && (
                      <button
                        type="button"
                        onClick={() => onToggleRemove(ing.ingredientId)}
                        aria-pressed={isRemoved}
                        className={`inline-flex items-center gap-1.5 rounded-lg border px-3 py-1.5 text-xs font-semibold transition ${
                          isRemoved
                            ? 'border-[#191919]/20 bg-white text-[#191919] hover:bg-[#FFF8ED]'
                            : 'border-[#DC2626]/30 bg-white text-[#DC2626] hover:bg-[#DC2626]/10'
                        }`}
                      >
                        {isRemoved ? (
                          <>
                            <RotateCcw className="h-3.5 w-3.5" />
                            Restore
                          </>
                        ) : (
                          <>
                            <Minus className="h-3.5 w-3.5" />
                            {ing.removalPrice > 0 ? `−${formatMoney(ing.removalPrice)}` : 'Remove'}
                          </>
                        )}
                      </button>
                    )}

                    {ing.canAdd && (
                      <button
                        type="button"
                        onClick={() => onToggleAdd(ing.ingredientId)}
                        aria-pressed={isAdded}
                        className={`inline-flex items-center gap-1.5 rounded-lg border px-3 py-1.5 text-xs font-semibold transition ${
                          isAdded
                            ? 'border-[#16A34A] bg-[#16A34A] text-white'
                            : 'border-[#16A34A]/40 bg-white text-[#16A34A] hover:bg-[#16A34A]/10'
                        }`}
                      >
                        <Plus className="h-3.5 w-3.5" />
                        +{formatMoney(ing.additionPrice)}
                      </button>
                    )}
                  </div>
                </div>
              );
            })}
          </div>
        </div>
      )}

      {/* Optional non-default add-ons */}
      {optionalAddOns.length > 0 && (
        <div>
          <h3 className="mb-3 text-sm font-bold uppercase tracking-wider text-[#777777]">
            {t.product.addableIngredients}
          </h3>
          <div className="grid grid-cols-1 gap-2.5 sm:grid-cols-2">
            {optionalAddOns.map((ing) => {
              const isAdded = addedIds.includes(ing.ingredientId);
              return (
                <button
                  key={ing.ingredientId}
                  type="button"
                  onClick={() => onToggleAdd(ing.ingredientId)}
                  aria-pressed={isAdded}
                  className={`flex items-center justify-between rounded-xl border p-3.5 text-left transition ${
                    isAdded
                      ? 'border-[#FF5C00] bg-[#FF5C00]/10'
                      : 'border-[#191919]/10 bg-white hover:border-[#FF5C00]/40'
                  }`}
                >
                  <span className="text-sm font-bold text-[#191919]">{ing.ingredientName}</span>
                  <span
                    className={`inline-flex items-center gap-1 rounded-lg px-2.5 py-1 text-xs font-bold ${
                      isAdded ? 'bg-[#FF5C00] text-white' : 'bg-[#FFF8ED] text-[#FF5C00]'
                    }`}
                  >
                    <Plus className="h-3.5 w-3.5" />
                    {formatMoney(ing.additionPrice)}
                  </span>
                </button>
              );
            })}
          </div>
        </div>
      )}
    </div>
  );
}
