import { zodResolver } from '@hookform/resolvers/zod';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { Pencil, Plus, Power, SlidersHorizontal, Trash2, X } from 'lucide-react';
import { useState } from 'react';
import { useForm, type Resolver } from 'react-hook-form';
import { toast } from 'sonner';
import { adminCategoriesApi, adminIngredientsApi, adminProductsApi } from '@/api/endpoints';
import { ConfirmDialog, EmptyState, ErrorState } from '@/components/common/StateViews';
import { productSchema, type ProductFormValues } from '@/schemas/validation';
import { useTranslation } from '@/stores/languageStore';
import type { ProductIngredientRequest, ProductSummaryResponse } from '@/types/api';
import { extractApiErrorMessage, formatMoney } from '@/utils/format';

export function AdminProductsPage() {
  const { t } = useTranslation();
  const queryClient = useQueryClient();

  const [categoryFilter, setCategoryFilter] = useState('');
  const [productModalOpen, setProductModalOpen] = useState(false);
  const [editingProduct, setEditingProduct] = useState<ProductSummaryResponse | null>(null);
  const [toggleTarget, setToggleTarget] = useState<ProductSummaryResponse | null>(null);

  // Ingredient config editor state
  const [configProduct, setConfigProduct] = useState<ProductSummaryResponse | null>(null);
  const [configRows, setConfigRows] = useState<ProductIngredientRequest[]>([]);

  const categoriesQuery = useQuery({
    queryKey: ['admin-categories'],
    queryFn: ({ signal }) => adminCategoriesApi.getAll(signal),
  });

  const ingredientsQuery = useQuery({
    queryKey: ['admin-ingredients-all'],
    queryFn: ({ signal }) => adminIngredientsApi.getAll(undefined, signal),
  });

  const productsQuery = useQuery({
    queryKey: ['admin-products', categoryFilter],
    queryFn: ({ signal }) =>
      adminProductsApi.getAll({ categoryId: categoryFilter || undefined }, signal),
  });

  const {
    register,
    handleSubmit,
    reset,
    formState: { errors },
  } = useForm<ProductFormValues>({
    resolver: zodResolver(productSchema) as Resolver<ProductFormValues>,
  });

  const openCreate = () => {
    setEditingProduct(null);
    const firstActiveCat = (categoriesQuery.data ?? []).find((c) => c.isActive)?.id ?? '';
    reset({ name: '', description: '', basePrice: 0, categoryId: firstActiveCat });
    setProductModalOpen(true);
  };

  const openEdit = (p: ProductSummaryResponse) => {
    setEditingProduct(p);
    reset({
      name: p.name,
      description: p.description ?? '',
      basePrice: p.basePrice,
      categoryId: p.categoryId,
    });
    setProductModalOpen(true);
  };

  const openIngredientEditor = async (p: ProductSummaryResponse) => {
    try {
      const existing = await adminProductsApi.getIngredients(p.id);
      setConfigRows(
        existing.map((item) => ({
          ingredientId: item.ingredientId,
          isDefault: item.isDefault,
          isRequired: item.isRequired,
          canRemove: item.canRemove,
          canAdd: item.canAdd,
          removalPrice: item.removalPrice,
          additionPrice: item.additionPrice,
        })),
      );
      setConfigProduct(p);
    } catch (err) {
      toast.error(extractApiErrorMessage(err));
    }
  };

  const saveProductMutation = useMutation({
    mutationFn: (values: ProductFormValues) =>
      editingProduct
        ? adminProductsApi.update(editingProduct.id, {
            name: values.name,
            description: values.description || null,
            basePrice: values.basePrice,
            categoryId: values.categoryId,
          })
        : adminProductsApi.create({
            name: values.name,
            description: values.description || null,
            basePrice: values.basePrice,
            categoryId: values.categoryId,
          }),
    onSuccess: () => {
      toast.success(editingProduct ? 'Məhsul yeniləndi.' : 'Yeni məhsul yaradıldı (deaktiv statusda).');
      setProductModalOpen(false);
      queryClient.invalidateQueries({ queryKey: ['admin-products'] });
      queryClient.invalidateQueries({ queryKey: ['public-menu'] });
    },
    onError: (err) => toast.error(extractApiErrorMessage(err)),
  });

  const toggleProductMutation = useMutation({
    mutationFn: (p: ProductSummaryResponse) =>
      p.isActive ? adminProductsApi.deactivate(p.id) : adminProductsApi.activate(p.id),
    onSuccess: () => {
      toast.success('Məhsul statusu yeniləndi.');
      setToggleTarget(null);
      queryClient.invalidateQueries({ queryKey: ['admin-products'] });
      queryClient.invalidateQueries({ queryKey: ['public-menu'] });
    },
    onError: (err) => {
      toast.error(extractApiErrorMessage(err));
      setToggleTarget(null);
    },
  });

  const saveIngredientsMutation = useMutation({
    mutationFn: () => adminProductsApi.updateIngredients(configProduct!.id, { ingredients: configRows }),
    onSuccess: () => {
      toast.success('Məhsul inqrediyent qaydaları yadda saxlanıldı.');
      setConfigProduct(null);
      queryClient.invalidateQueries({ queryKey: ['admin-products'] });
      queryClient.invalidateQueries({ queryKey: ['public-product'] });
    },
    onError: (err) => toast.error(extractApiErrorMessage(err)),
  });

  const updateRow = (index: number, patch: Partial<ProductIngredientRequest>) => {
    setConfigRows((prev) =>
      prev.map((row, idx) => {
        if (idx !== index) return row;
        const next = { ...row, ...patch };
        // Keep UI flags consistent with backend business invariants
        if (next.isRequired) {
          next.isDefault = true;
          next.canRemove = false;
          next.removalPrice = 0;
        }
        if (!next.isDefault) {
          next.isRequired = false;
          next.canRemove = false;
          next.removalPrice = 0;
        }
        if (!next.canRemove) {
          next.removalPrice = 0;
        }
        if (!next.canAdd) {
          next.additionPrice = 0;
        }
        return next;
      }),
    );
  };

  const addConfigRow = () => {
    const used = new Set(configRows.map((r) => r.ingredientId));
    const available = (ingredientsQuery.data ?? []).find((i) => i.isActive && !used.has(i.id));
    if (!available) {
      toast.error('Əlavə edilə biləcək aktiv inqrediyent qalmadı.');
      return;
    }
    setConfigRows((prev) => [
      ...prev,
      {
        ingredientId: available.id,
        isDefault: true,
        isRequired: false,
        canRemove: true,
        canAdd: false,
        removalPrice: 0,
        additionPrice: 0,
      },
    ]);
  };

  const activeCategories = (categoriesQuery.data ?? []).filter((c) => c.isActive);
  const allIngredients = ingredientsQuery.data ?? [];

  return (
    <div className="space-y-6">
      <div className="flex flex-wrap items-center justify-between gap-4">
        <h1 className="text-2xl font-black text-[#191919] sm:text-3xl">{t.admin.products}</h1>
        <div className="flex flex-wrap items-center gap-2.5">
          <select
            aria-label="Filter products by category"
            value={categoryFilter}
            onChange={(e) => setCategoryFilter(e.target.value)}
            className="rounded-xl border border-[#191919]/15 bg-white px-3 py-2 text-xs font-semibold"
          >
            <option value="">Bütün kateqoriyalar</option>
            {(categoriesQuery.data ?? []).map((cat) => (
              <option key={cat.id} value={cat.id}>
                {cat.name}
              </option>
            ))}
          </select>
          <button
            type="button"
            onClick={openCreate}
            className="inline-flex items-center gap-1.5 rounded-xl bg-[#FF5C00] px-4 py-2 text-xs font-bold text-white hover:bg-[#E04F00]"
          >
            <Plus className="h-4 w-4" />
            {t.admin.create}
          </button>
        </div>
      </div>

      {productsQuery.isLoading ? (
        <div className="h-64 animate-pulse rounded-2xl bg-white" />
      ) : productsQuery.isError ? (
        <ErrorState message={extractApiErrorMessage(productsQuery.error)} onRetry={() => productsQuery.refetch()} />
      ) : (productsQuery.data ?? []).length === 0 ? (
        <EmptyState title="Məhsul tapılmadı" />
      ) : (
        <div className="overflow-hidden rounded-2xl border border-[#191919]/10 bg-white">
          <div className="overflow-x-auto">
            <table className="w-full text-left text-sm">
              <thead className="border-b border-[#191919]/10 bg-[#FFF8ED]/70 text-xs font-bold uppercase text-[#777777]">
                <tr>
                  <th className="px-4 py-3">Məhsul</th>
                  <th className="px-4 py-3">Kateqoriya</th>
                  <th className="px-4 py-3">Baza Qiymət</th>
                  <th className="px-4 py-3">Status</th>
                  <th className="px-4 py-3 text-right">Əməliyyatlar</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-[#191919]/10">
                {(productsQuery.data ?? []).map((p) => (
                  <tr key={p.id} className="hover:bg-[#FFF8ED]/40">
                    <td className="px-4 py-3">
                      <p className="font-bold text-[#191919]">{p.name}</p>
                      {p.description && <p className="text-xs text-[#777777]">{p.description}</p>}
                    </td>
                    <td className="px-4 py-3 text-xs font-semibold text-[#777777]">{p.categoryName}</td>
                    <td className="px-4 py-3 font-extrabold text-[#191919]">{formatMoney(p.basePrice)}</td>
                    <td className="px-4 py-3">
                      <span
                        className={`inline-flex rounded-lg px-2.5 py-0.5 text-xs font-bold ${
                          p.isAvailable
                            ? 'bg-[#16A34A]/15 text-[#16A34A]'
                            : p.isActive
                              ? 'bg-[#FFC83D]/30 text-[#9A5B00]'
                              : 'bg-neutral-200 text-neutral-600'
                        }`}
                      >
                        {p.isAvailable ? 'Mövcud' : p.isActive ? 'Aktiv (Əlçatmaz)' : 'Deaktiv'}
                      </span>
                    </td>
                    <td className="px-4 py-3">
                      <div className="flex flex-wrap justify-end gap-1.5">
                        <button
                          type="button"
                          onClick={() => openIngredientEditor(p)}
                          className="inline-flex items-center gap-1 rounded-lg border border-[#FF5C00]/35 bg-[#FFF8ED] px-2.5 py-1.5 text-xs font-bold text-[#FF5C00] hover:bg-[#FF5C00] hover:text-white"
                        >
                          <SlidersHorizontal className="h-3.5 w-3.5" />
                          {t.admin.configureIngredients}
                        </button>
                        <button
                          type="button"
                          onClick={() => openEdit(p)}
                          className="inline-flex items-center gap-1 rounded-lg border border-[#191919]/15 px-2.5 py-1.5 text-xs font-bold hover:bg-[#FFF8ED]"
                        >
                          <Pencil className="h-3.5 w-3.5" />
                          {t.admin.edit}
                        </button>
                        <button
                          type="button"
                          onClick={() => setToggleTarget(p)}
                          className={`inline-flex items-center gap-1 rounded-lg border px-2.5 py-1.5 text-xs font-bold ${
                            p.isActive
                              ? 'border-[#DC2626]/30 text-[#DC2626] hover:bg-[#DC2626]/10'
                              : 'border-[#16A34A]/30 text-[#16A34A] hover:bg-[#16A34A]/10'
                          }`}
                        >
                          <Power className="h-3.5 w-3.5" />
                          {p.isActive ? t.admin.deactivate : t.admin.activate}
                        </button>
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}

      {/* Create / Edit Product Modal */}
      {productModalOpen && (
        <div className="fixed inset-0 z-50 flex items-center justify-center p-4" role="dialog" aria-modal="true">
          <div className="fixed inset-0 bg-black/50" onClick={() => setProductModalOpen(false)} />
          <div className="relative z-10 w-full max-w-md rounded-2xl bg-white p-6 shadow-xl">
            <div className="flex items-center justify-between">
              <h2 className="text-lg font-extrabold">{editingProduct ? editingProduct.name : t.admin.create}</h2>
              <button type="button" onClick={() => setProductModalOpen(false)} aria-label={t.common.close}>
                <X className="h-5 w-5 text-[#777777]" />
              </button>
            </div>
            <form onSubmit={handleSubmit((v) => saveProductMutation.mutate(v))} className="mt-4 space-y-4">
              <div>
                <label htmlFor="prod-name" className="mb-1 block text-xs font-bold">Ad *</label>
                <input
                  id="prod-name"
                  {...register('name')}
                  className="w-full rounded-xl border border-[#191919]/15 px-3 py-2.5 text-sm"
                />
                {errors.name && <p className="mt-1 text-xs text-[#DC2626]">{errors.name.message}</p>}
              </div>
              <div>
                <label htmlFor="prod-cat" className="mb-1 block text-xs font-bold">Aktiv Kateqoriya *</label>
                <select
                  id="prod-cat"
                  {...register('categoryId')}
                  className="w-full rounded-xl border border-[#191919]/15 px-3 py-2.5 text-sm"
                >
                  {activeCategories.map((c) => (
                    <option key={c.id} value={c.id}>
                      {c.name}
                    </option>
                  ))}
                </select>
                {errors.categoryId && <p className="mt-1 text-xs text-[#DC2626]">{errors.categoryId.message}</p>}
              </div>
              <div>
                <label htmlFor="prod-price" className="mb-1 block text-xs font-bold">Baza Qiymət (AZN) *</label>
                <input
                  id="prod-price"
                  type="number"
                  step="0.01"
                  min="0"
                  {...register('basePrice')}
                  className="w-full rounded-xl border border-[#191919]/15 px-3 py-2.5 text-sm"
                />
                {errors.basePrice && <p className="mt-1 text-xs text-[#DC2626]">{errors.basePrice.message}</p>}
              </div>
              <div>
                <label htmlFor="prod-desc" className="mb-1 block text-xs font-bold">Təsvir</label>
                <textarea
                  id="prod-desc"
                  rows={2}
                  {...register('description')}
                  className="w-full rounded-xl border border-[#191919]/15 px-3 py-2.5 text-sm"
                />
              </div>
              <div className="flex justify-end gap-2 pt-2">
                <button
                  type="button"
                  onClick={() => setProductModalOpen(false)}
                  className="rounded-xl border border-[#191919]/15 px-4 py-2 text-xs font-bold"
                >
                  {t.admin.cancel}
                </button>
                <button
                  type="submit"
                  disabled={saveProductMutation.isPending}
                  className="rounded-xl bg-[#FF5C00] px-4 py-2 text-xs font-bold text-white"
                >
                  {t.admin.save}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}

      {/* Dedicated Product Ingredient Configuration Editor Modal */}
      {configProduct && (
        <div className="fixed inset-0 z-50 flex items-center justify-center p-4" role="dialog" aria-modal="true">
          <div className="fixed inset-0 bg-black/50" onClick={() => setConfigProduct(null)} />
          <div className="relative z-10 flex max-h-[90vh] w-full max-w-4xl flex-col rounded-2xl bg-white p-6 shadow-2xl">
            <div className="flex items-center justify-between border-b border-[#191919]/10 pb-4">
              <div>
                <h2 className="text-lg font-extrabold text-[#191919]">
                  {configProduct.name} — {t.admin.configureIngredients}
                </h2>
                <p className="text-xs text-[#777777]">
                  Baza qiymət: {formatMoney(configProduct.basePrice)}
                </p>
              </div>
              <button type="button" onClick={() => setConfigProduct(null)} aria-label={t.common.close}>
                <X className="h-5 w-5 text-[#777777]" />
              </button>
            </div>

            <div className="mt-4 flex-1 overflow-auto">
              <table className="w-full text-left text-xs">
                <thead className="border-b border-[#191919]/10 bg-[#FFF8ED] font-bold uppercase text-[#777777]">
                  <tr>
                    <th className="p-2.5">İnqrediyent</th>
                    <th className="p-2.5 text-center">Default</th>
                    <th className="p-2.5 text-center">Məcburi</th>
                    <th className="p-2.5 text-center">Çıxarıla bilər</th>
                    <th className="p-2.5">Çıxarma (AZN)</th>
                    <th className="p-2.5 text-center">Əlavə edilə bilər</th>
                    <th className="p-2.5">Əlavə (AZN)</th>
                    <th className="p-2.5" />
                  </tr>
                </thead>
                <tbody className="divide-y divide-[#191919]/10">
                  {configRows.map((row, idx) => (
                    <tr key={`${row.ingredientId}-${idx}`}>
                      <td className="p-2">
                        <select
                          aria-label="Ingredient"
                          value={row.ingredientId}
                          onChange={(e) => updateRow(idx, { ingredientId: e.target.value })}
                          className="rounded-lg border border-[#191919]/15 px-2 py-1.5 font-semibold"
                        >
                          {allIngredients.map((ing) => (
                            <option key={ing.id} value={ing.id}>
                              {ing.name} {!ing.isActive ? '(Deaktiv)' : ''}
                            </option>
                          ))}
                        </select>
                      </td>
                      <td className="p-2 text-center">
                        <input
                          type="checkbox"
                          checked={row.isDefault}
                          onChange={(e) => updateRow(idx, { isDefault: e.target.checked })}
                        />
                      </td>
                      <td className="p-2 text-center">
                        <input
                          type="checkbox"
                          checked={row.isRequired}
                          onChange={(e) => updateRow(idx, { isRequired: e.target.checked })}
                        />
                      </td>
                      <td className="p-2 text-center">
                        <input
                          type="checkbox"
                          disabled={!row.isDefault || row.isRequired}
                          checked={row.canRemove}
                          onChange={(e) => updateRow(idx, { canRemove: e.target.checked })}
                        />
                      </td>
                      <td className="p-2">
                        <input
                          type="number"
                          step="0.05"
                          min="0"
                          disabled={!row.canRemove}
                          value={row.removalPrice}
                          onChange={(e) => updateRow(idx, { removalPrice: Number(e.target.value) || 0 })}
                          className="w-20 rounded-lg border border-[#191919]/15 px-2 py-1 disabled:bg-neutral-100"
                        />
                      </td>
                      <td className="p-2 text-center">
                        <input
                          type="checkbox"
                          checked={row.canAdd}
                          onChange={(e) => updateRow(idx, { canAdd: e.target.checked })}
                        />
                      </td>
                      <td className="p-2">
                        <input
                          type="number"
                          step="0.05"
                          min="0"
                          disabled={!row.canAdd}
                          value={row.additionPrice}
                          onChange={(e) => updateRow(idx, { additionPrice: Number(e.target.value) || 0 })}
                          className="w-20 rounded-lg border border-[#191919]/15 px-2 py-1 disabled:bg-neutral-100"
                        />
                      </td>
                      <td className="p-2 text-right">
                        <button
                          type="button"
                          onClick={() => setConfigRows((prev) => prev.filter((_, i) => i !== idx))}
                          aria-label="Remove row"
                          className="text-[#DC2626] hover:opacity-75"
                        >
                          <Trash2 className="h-4 w-4" />
                        </button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>

              <button
                type="button"
                onClick={addConfigRow}
                className="mt-3 inline-flex items-center gap-1 rounded-xl border border-dashed border-[#FF5C00] px-3 py-2 text-xs font-bold text-[#FF5C00] hover:bg-[#FFF8ED]"
              >
                <Plus className="h-3.5 w-3.5" />
                İnqrediyent sətri əlavə et
              </button>
            </div>

            <div className="mt-5 flex justify-end gap-2 border-t border-[#191919]/10 pt-4">
              <button
                type="button"
                onClick={() => setConfigProduct(null)}
                className="rounded-xl border border-[#191919]/15 px-4 py-2 text-xs font-bold"
              >
                {t.admin.cancel}
              </button>
              <button
                type="button"
                disabled={saveIngredientsMutation.isPending}
                onClick={() => saveIngredientsMutation.mutate()}
                className="rounded-xl bg-[#FF5C00] px-5 py-2 text-xs font-bold text-white hover:bg-[#E04F00]"
              >
                {t.admin.save}
              </button>
            </div>
          </div>
        </div>
      )}

      <ConfirmDialog
        open={toggleTarget !== null}
        title={toggleTarget?.isActive ? t.admin.deactivate : t.admin.activate}
        description={`${toggleTarget?.name} statusu dəyişdiriləcək.`}
        danger={toggleTarget?.isActive}
        loading={toggleProductMutation.isPending}
        onConfirm={() => toggleTarget && toggleProductMutation.mutate(toggleTarget)}
        onCancel={() => setToggleTarget(null)}
      />
    </div>
  );
}
