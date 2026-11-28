import { zodResolver } from '@hookform/resolvers/zod';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { Pencil, Plus, Power, Search, X } from 'lucide-react';
import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { toast } from 'sonner';
import { adminIngredientsApi } from '@/api/endpoints';
import { ConfirmDialog, EmptyState, ErrorState } from '@/components/common/StateViews';
import { ingredientSchema, type IngredientFormValues } from '@/schemas/validation';
import { useTranslation } from '@/stores/languageStore';
import type { IngredientResponse } from '@/types/api';
import { extractApiErrorMessage } from '@/utils/format';

export function AdminIngredientsPage() {
  const { t } = useTranslation();
  const queryClient = useQueryClient();

  const [statusFilter, setStatusFilter] = useState<'all' | 'active' | 'inactive'>('all');
  const [search, setSearch] = useState('');
  const [modalOpen, setModalOpen] = useState(false);
  const [editing, setEditing] = useState<IngredientResponse | null>(null);
  const [toggleTarget, setToggleTarget] = useState<IngredientResponse | null>(null);

  const isActiveParam = statusFilter === 'all' ? undefined : statusFilter === 'active';

  const ingredientsQuery = useQuery({
    queryKey: ['admin-ingredients', statusFilter],
    queryFn: ({ signal }) => adminIngredientsApi.getAll(isActiveParam, signal),
  });

  const {
    register,
    handleSubmit,
    reset,
    formState: { errors },
  } = useForm<IngredientFormValues>({
    resolver: zodResolver(ingredientSchema),
  });

  const openCreate = () => {
    setEditing(null);
    reset({ name: '', description: '' });
    setModalOpen(true);
  };

  const openEdit = (ing: IngredientResponse) => {
    setEditing(ing);
    reset({ name: ing.name, description: ing.description ?? '' });
    setModalOpen(true);
  };

  const saveMutation = useMutation({
    mutationFn: (values: IngredientFormValues) =>
      editing
        ? adminIngredientsApi.update(editing.id, { name: values.name, description: values.description || null })
        : adminIngredientsApi.create({ name: values.name, description: values.description || null }),
    onSuccess: () => {
      toast.success(editing ? 'İnqrediyent yeniləndi.' : 'Yeni inqrediyent yaradıldı.');
      setModalOpen(false);
      queryClient.invalidateQueries({ queryKey: ['admin-ingredients'] });
    },
    onError: (err) => toast.error(extractApiErrorMessage(err)),
  });

  const toggleMutation = useMutation({
    mutationFn: (ing: IngredientResponse) =>
      ing.isActive ? adminIngredientsApi.deactivate(ing.id) : adminIngredientsApi.activate(ing.id),
    onSuccess: () => {
      toast.success('İnqrediyent statusu yeniləndi.');
      setToggleTarget(null);
      queryClient.invalidateQueries({ queryKey: ['admin-ingredients'] });
    },
    onError: (err) => {
      toast.error(extractApiErrorMessage(err));
      setToggleTarget(null);
    },
  });

  const filtered = (ingredientsQuery.data ?? []).filter((i) =>
    search.trim() ? i.name.toLowerCase().includes(search.trim().toLowerCase()) : true,
  );

  return (
    <div className="space-y-6">
      <div className="flex flex-wrap items-center justify-between gap-4">
        <h1 className="text-2xl font-black text-[#191919] sm:text-3xl">{t.admin.ingredients}</h1>
        <div className="flex flex-wrap items-center gap-2.5">
          <div className="relative">
            <Search className="pointer-events-none absolute left-3 top-2.5 h-3.5 w-3.5 text-[#777777]" />
            <input
              type="search"
              value={search}
              onChange={(e) => setSearch(e.target.value)}
              placeholder="Axtar..."
              className="rounded-xl border border-[#191919]/15 bg-white py-2 pl-8 pr-3 text-xs font-semibold"
            />
          </div>
          <select
            aria-label="Filter ingredients"
            value={statusFilter}
            onChange={(e) => setStatusFilter(e.target.value as 'all' | 'active' | 'inactive')}
            className="rounded-xl border border-[#191919]/15 bg-white px-3 py-2 text-xs font-semibold"
          >
            <option value="all">Hamısı</option>
            <option value="active">Aktiv</option>
            <option value="inactive">Deaktiv</option>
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

      {ingredientsQuery.isLoading ? (
        <div className="h-56 animate-pulse rounded-2xl bg-white" />
      ) : ingredientsQuery.isError ? (
        <ErrorState message={extractApiErrorMessage(ingredientsQuery.error)} onRetry={() => ingredientsQuery.refetch()} />
      ) : filtered.length === 0 ? (
        <EmptyState title="İnqrediyent tapılmadı" />
      ) : (
        <div className="overflow-hidden rounded-2xl border border-[#191919]/10 bg-white">
          <div className="overflow-x-auto">
            <table className="w-full text-left text-sm">
              <thead className="border-b border-[#191919]/10 bg-[#FFF8ED]/70 text-xs font-bold uppercase text-[#777777]">
                <tr>
                  <th className="px-4 py-3">Ad</th>
                  <th className="px-4 py-3">Təsvir</th>
                  <th className="px-4 py-3">Status</th>
                  <th className="px-4 py-3 text-right">Əməliyyatlar</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-[#191919]/10">
                {filtered.map((ing) => (
                  <tr key={ing.id} className="hover:bg-[#FFF8ED]/40">
                    <td className="px-4 py-3 font-bold text-[#191919]">{ing.name}</td>
                    <td className="px-4 py-3 text-xs text-[#777777]">{ing.description ?? '—'}</td>
                    <td className="px-4 py-3">
                      <span
                        className={`inline-flex rounded-lg px-2.5 py-0.5 text-xs font-bold ${
                          ing.isActive
                            ? 'bg-[#16A34A]/15 text-[#16A34A]'
                            : 'bg-neutral-200 text-neutral-600'
                        }`}
                      >
                        {ing.isActive ? t.profile.active : t.profile.inactive}
                      </span>
                    </td>
                    <td className="px-4 py-3">
                      <div className="flex justify-end gap-2">
                        <button
                          type="button"
                          onClick={() => openEdit(ing)}
                          className="inline-flex items-center gap-1 rounded-lg border border-[#191919]/15 px-2.5 py-1.5 text-xs font-bold hover:bg-[#FFF8ED]"
                        >
                          <Pencil className="h-3.5 w-3.5" />
                          {t.admin.edit}
                        </button>
                        <button
                          type="button"
                          onClick={() => setToggleTarget(ing)}
                          className={`inline-flex items-center gap-1 rounded-lg border px-2.5 py-1.5 text-xs font-bold ${
                            ing.isActive
                              ? 'border-[#DC2626]/30 text-[#DC2626] hover:bg-[#DC2626]/10'
                              : 'border-[#16A34A]/30 text-[#16A34A] hover:bg-[#16A34A]/10'
                          }`}
                        >
                          <Power className="h-3.5 w-3.5" />
                          {ing.isActive ? t.admin.deactivate : t.admin.activate}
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

      {modalOpen && (
        <div className="fixed inset-0 z-50 flex items-center justify-center p-4" role="dialog" aria-modal="true">
          <div className="fixed inset-0 bg-black/50" onClick={() => setModalOpen(false)} />
          <div className="relative z-10 w-full max-w-md rounded-2xl bg-white p-6 shadow-xl">
            <div className="flex items-center justify-between">
              <h2 className="text-lg font-extrabold">{editing ? editing.name : t.admin.create}</h2>
              <button type="button" onClick={() => setModalOpen(false)} aria-label={t.common.close}>
                <X className="h-5 w-5 text-[#777777]" />
              </button>
            </div>
            <form onSubmit={handleSubmit((v) => saveMutation.mutate(v))} className="mt-4 space-y-4">
              <div>
                <label htmlFor="ing-name" className="mb-1 block text-xs font-bold">
                  Ad *
                </label>
                <input
                  id="ing-name"
                  {...register('name')}
                  className="w-full rounded-xl border border-[#191919]/15 px-3 py-2.5 text-sm focus:border-[#FF5C00] focus:outline-none"
                />
                {errors.name && <p className="mt-1 text-xs text-[#DC2626]">{errors.name.message}</p>}
              </div>
              <div>
                <label htmlFor="ing-desc" className="mb-1 block text-xs font-bold">
                  Təsvir
                </label>
                <textarea
                  id="ing-desc"
                  rows={3}
                  {...register('description')}
                  className="w-full rounded-xl border border-[#191919]/15 px-3 py-2.5 text-sm focus:border-[#FF5C00] focus:outline-none"
                />
              </div>
              <div className="flex justify-end gap-2 pt-2">
                <button
                  type="button"
                  onClick={() => setModalOpen(false)}
                  className="rounded-xl border border-[#191919]/15 px-4 py-2 text-xs font-bold"
                >
                  {t.admin.cancel}
                </button>
                <button
                  type="submit"
                  disabled={saveMutation.isPending}
                  className="rounded-xl bg-[#FF5C00] px-4 py-2 text-xs font-bold text-white hover:bg-[#E04F00]"
                >
                  {t.admin.save}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}

      <ConfirmDialog
        open={toggleTarget !== null}
        title={toggleTarget?.isActive ? t.admin.deactivate : t.admin.activate}
        description={`${toggleTarget?.name} statusu dəyişdiriləcək.`}
        danger={toggleTarget?.isActive}
        loading={toggleMutation.isPending}
        onConfirm={() => toggleTarget && toggleMutation.mutate(toggleTarget)}
        onCancel={() => setToggleTarget(null)}
      />
    </div>
  );
}
