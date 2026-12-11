import { useEffect, useState, type FormEvent } from 'react';
import { getApiErrorMessage } from '../api/client';
import { consumeSupply, getSupplies } from '../api/sigmo';
import { Alert } from '../components/Alert';
import { PageHeader } from '../components/PageHeader';
import type { Supply } from '../types/domain';

const fieldClass =
  'w-full rounded-lg border border-brand-sand bg-brand-milk px-3 py-2 text-sm text-brand-dark shadow-sm outline-none transition focus:border-brand-accent focus:ring-2 focus:ring-brand-accent/30 dark:border-brand-primary dark:bg-[#3e2723] dark:text-brand-cream';

const labelClass = 'mb-1.5 block text-sm font-medium text-brand-dark dark:text-brand-cream';

export function SuppliesPage() {
  const [supplies, setSupplies] = useState<Supply[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [message, setMessage] = useState<string | null>(null);

  const [supplyId, setSupplyId] = useState('');
  const [quantity, setQuantity] = useState('');
  const [saving, setSaving] = useState(false);

  useEffect(() => {
    let cancelled = false;

    getSupplies()
      .then((data) => {
        if (!cancelled) {
          setSupplies(data);
          setSupplyId((current) => current || data[0]?.id || '');
        }
      })
      .catch((loadError: unknown) => {
        if (!cancelled) {
          setError(getApiErrorMessage(loadError));
        }
      })
      .finally(() => {
        if (!cancelled) {
          setLoading(false);
        }
      });

    return () => {
      cancelled = true;
    };
  }, []);

  async function handleConsume(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setError(null);
    setMessage(null);

    if (!supplyId) {
      setError('Selecciona un insumo.');
      return;
    }

    setSaving(true);

    try {
      const updated = await consumeSupply(supplyId, Number(quantity));

      setSupplies((current) => current.map((item) => (item.id === updated.id ? updated : item)));
      setQuantity('');
      setMessage(
        `Consumo registrado: ${updated.name} quedó con ${updated.currentStock} ${updated.unit}.`,
      );
    } catch (consumeError) {
      setError(getApiErrorMessage(consumeError));
    } finally {
      setSaving(false);
    }
  }

  const selectedSupply = supplies.find((supply) => supply.id === supplyId);

  return (
    <>
      <PageHeader
        title="Insumos"
        subtitle="Inventario de medicamentos y concentrados con validación de stock disponible."
      />

      {error ? (
        <div className="mb-4">
          <Alert tone="error" title="No se pudo descontar el insumo">
            {error}
          </Alert>
        </div>
      ) : null}

      {message ? (
        <div className="mb-4">
          <Alert tone="success">{message}</Alert>
        </div>
      ) : null}

      <div className="grid gap-6 lg:grid-cols-3">
        <section className="rounded-2xl border border-brand-sand bg-brand-milk p-6 shadow-sm dark:border-brand-primary dark:bg-[#2a1f1a] lg:col-span-1">
          <h2 className="text-sm font-semibold uppercase tracking-wide text-brand-dark/60 dark:text-brand-cream/60">
            Descontar stock
          </h2>

          <form className="mt-4 space-y-4" onSubmit={handleConsume}>
            <div>
              <label htmlFor="supply" className={labelClass}>
                Insumo
              </label>
              <select
                id="supply"
                className={fieldClass}
                value={supplyId}
                onChange={(event) => setSupplyId(event.target.value)}
                required
              >
                {supplies.map((supply) => (
                  <option key={supply.id} value={supply.id}>
                    {supply.name} ({supply.currentStock} {supply.unit})
                  </option>
                ))}
              </select>
              {selectedSupply ? (
                <p className="mt-2 text-xs text-brand-dark/60 dark:text-brand-cream/60">
                  Disponible: {selectedSupply.currentStock} {selectedSupply.unit} · Mínimo:{' '}
                  {selectedSupply.minimumStock}
                </p>
              ) : null}
            </div>

            <div>
              <label htmlFor="quantity" className={labelClass}>
                Cantidad a consumir
              </label>
              <input
                id="quantity"
                type="number"
                min="0.01"
                step="0.01"
                className={fieldClass}
                value={quantity}
                onChange={(event) => setQuantity(event.target.value)}
                placeholder="10"
                required
              />
            </div>

            <button
              type="submit"
              disabled={saving || supplies.length === 0}
              className="w-full rounded-lg bg-brand-primary px-4 py-2 text-sm font-semibold text-white transition hover:bg-brand-dark disabled:cursor-not-allowed disabled:opacity-60"
            >
              {saving ? 'Descontando…' : 'Descontar del inventario'}
            </button>
          </form>
        </section>

        <section className="rounded-2xl border border-brand-sand bg-brand-milk shadow-sm dark:border-brand-primary dark:bg-[#2a1f1a] lg:col-span-2">
          <div className="border-b border-brand-sand px-6 py-4 dark:border-brand-primary">
            <h2 className="text-sm font-semibold uppercase tracking-wide text-brand-dark/60 dark:text-brand-cream/60">
              Inventario ({supplies.length})
            </h2>
          </div>

          {loading ? (
            <p className="px-6 py-8 text-sm text-brand-dark/70 dark:text-brand-cream/70">Cargando insumos…</p>
          ) : supplies.length === 0 ? (
            <p className="px-6 py-8 text-sm text-brand-dark/70 dark:text-brand-cream/70">
              No hay insumos registrados.
            </p>
          ) : (
            <div className="overflow-x-auto">
              <table className="min-w-full text-sm">
                <thead className="bg-brand-cream dark:bg-brand-dark">
                  <tr className="border-b border-brand-sand text-left text-xs uppercase tracking-wide text-brand-dark/60 dark:border-brand-primary dark:text-brand-cream/60">
                    <th className="px-6 py-3 font-semibold">Insumo</th>
                    <th className="px-4 py-3 font-semibold">Stock</th>
                    <th className="px-4 py-3 font-semibold">Mínimo</th>
                    <th className="px-4 py-3 font-semibold">Costo unit.</th>
                    <th className="px-6 py-3 font-semibold">Estado</th>
                  </tr>
                </thead>
                <tbody>
                  {supplies.map((supply) => (
                    <tr
                      key={supply.id}
                      className="border-b border-brand-sand/60 last:border-0 odd:bg-brand-milk odd:dark:bg-[#2a1f1a] dark:border-brand-primary/60"
                    >
                      <td className="px-6 py-3 font-medium text-brand-dark dark:text-brand-cream">{supply.name}</td>
                      <td className="px-4 py-3 text-brand-dark/80 dark:text-brand-cream/80">
                        {supply.currentStock} {supply.unit}
                      </td>
                      <td className="px-4 py-3 text-brand-dark/60 dark:text-brand-cream/60">
                        {supply.minimumStock} {supply.unit}
                      </td>
                      <td className="px-4 py-3 text-brand-dark/60 dark:text-brand-cream/60">${supply.unitCost.toFixed(2)}</td>
                      <td className="px-6 py-3">
                        {supply.isLowStock ? (
                          <span className="inline-flex items-center gap-1.5 rounded-full bg-red-50 px-2.5 py-1 text-xs font-medium text-red-700 dark:bg-red-950/40 dark:text-red-300">
                            <span className="h-1.5 w-1.5 rounded-full bg-red-500" />
                            Stock bajo
                          </span>
                        ) : (
                          <span className="inline-flex items-center gap-1.5 rounded-full bg-emerald-50 px-2.5 py-1 text-xs font-medium text-emerald-700 dark:bg-emerald-950/40 dark:text-emerald-300">
                            <span className="h-1.5 w-1.5 rounded-full bg-emerald-500" />
                            Disponible
                          </span>
                        )}
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </section>
      </div>
    </>
  );
}
