import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { getApiErrorMessage } from '../api/client';
import { getCows, getFarm, getMilkingRecords, getSupplies } from '../api/sigmo';
import { Alert } from '../components/Alert';
import { PageHeader } from '../components/PageHeader';
import { shiftLabels } from '../types/domain';
import type { Cow, Farm, MilkingRecord, Supply } from '../types/domain';

function StatCard({ label, value, hint }: { label: string; value: string; hint?: string }) {
  return (
    <div className="rounded-2xl border border-brand-sand bg-brand-milk p-5 shadow-sm dark:border-brand-primary dark:bg-[#2a1f1a]">
      <p className="text-xs font-semibold uppercase tracking-wide text-brand-dark/60 dark:text-brand-cream/60">
        {label}
      </p>
      <p className="mt-2 font-display text-2xl font-bold text-brand-primary dark:text-brand-accent">
        {value}
      </p>
      {hint ? <p className="mt-1 text-xs text-brand-dark/60 dark:text-brand-cream/60">{hint}</p> : null}
    </div>
  );
}

export function DashboardPage() {
  const [farm, setFarm] = useState<Farm | null>(null);
  const [cows, setCows] = useState<Cow[]>([]);
  const [records, setRecords] = useState<MilkingRecord[]>([]);
  const [supplies, setSupplies] = useState<Supply[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let cancelled = false;

    async function load() {
      try {
        const [farmData, cowsData, recordsData, suppliesData] = await Promise.all([
          getFarm(),
          getCows(),
          getMilkingRecords(),
          getSupplies(),
        ]);

        if (!cancelled) {
          setFarm(farmData);
          setCows(cowsData);
          setRecords(recordsData);
          setSupplies(suppliesData);
        }
      } catch (loadError) {
        if (!cancelled) {
          setError(getApiErrorMessage(loadError));
        }
      } finally {
        if (!cancelled) {
          setLoading(false);
        }
      }
    }

    void load();

    return () => {
      cancelled = true;
    };
  }, []);

  if (loading) {
    return <p className="text-sm text-brand-dark/70 dark:text-brand-cream/70">Cargando panel…</p>;
  }

  if (error) {
    return (
      <Alert tone="error" title="No se pudo cargar el panel">
        {error}
      </Alert>
    );
  }

  const withheldCows = cows.filter((cow) => cow.isMilkWithheld);
  const lowStockSupplies = supplies.filter((supply) => supply.isLowStock);
  const totalLiters = records.reduce((total, record) => total + record.liters, 0);

  return (
    <>
      <PageHeader
        title="Panel de control"
        subtitle="Resumen operativo, sanitario y de inventario de la finca."
      />

      <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
        <StatCard label="Vacas registradas" value={String(cows.length)} hint={`${withheldCows.length} en retiro sanitario`} />
        <StatCard label="Ordeños registrados" value={String(records.length)} hint="Histórico de la finca" />
        <StatCard label="Leche acumulada" value={`${totalLiters.toFixed(2)} L`} hint="Total de registros" />
        <StatCard label="Insumos en alerta" value={String(lowStockSupplies.length)} hint="Stock bajo o agotado" />
      </div>

      <div className="mt-6 grid gap-6 lg:grid-cols-3">
        <section className="rounded-2xl border border-brand-sand bg-brand-milk p-6 shadow-sm dark:border-brand-primary dark:bg-[#2a1f1a] lg:col-span-1">
          <h2 className="text-sm font-semibold uppercase tracking-wide text-brand-dark/60 dark:text-brand-cream/60">
            Finca activa
          </h2>
          {farm ? (
            <div className="mt-4 space-y-3 text-sm">
              <p className="font-display text-xl font-bold text-brand-primary dark:text-brand-accent">
                {farm.name}
              </p>
              <p className="text-brand-dark/70 dark:text-brand-cream/70">{farm.location}</p>
              <dl className="space-y-2 border-t border-brand-sand pt-3 dark:border-brand-primary">
                <div className="flex justify-between gap-3">
                  <dt className="text-brand-dark/70 dark:text-brand-cream/70">Propietario</dt>
                  <dd className="text-right font-medium text-brand-dark dark:text-brand-cream">{farm.ownerName}</dd>
                </div>
                <div className="flex justify-between gap-3">
                  <dt className="text-brand-dark/70 dark:text-brand-cream/70">Área</dt>
                  <dd className="text-right font-medium text-brand-dark dark:text-brand-cream">{farm.areaHectares} ha</dd>
                </div>
                <div className="flex justify-between gap-3">
                  <dt className="text-brand-dark/70 dark:text-brand-cream/70">Tenant</dt>
                  <dd className="text-right font-mono text-xs text-brand-dark/60 dark:text-brand-cream/60">{farm.id.slice(0, 8)}…</dd>
                </div>
              </dl>
            </div>
          ) : (
            <p className="mt-4 text-sm text-brand-dark/70 dark:text-brand-cream/70">No hay finca configurada.</p>
          )}
        </section>

        <section className="rounded-2xl border border-brand-sand bg-brand-milk p-6 shadow-sm dark:border-brand-primary dark:bg-[#2a1f1a] lg:col-span-2">
          <div className="flex items-center justify-between gap-3">
            <h2 className="text-sm font-semibold uppercase tracking-wide text-brand-dark/60 dark:text-brand-cream/60">
              Últimos ordeños
            </h2>
            <Link
              to="/orden"
              className="text-sm font-medium text-brand-accent transition hover:text-brand-primary dark:hover:text-brand-cream"
            >
              Registrar ordeño →
            </Link>
          </div>

          {records.length === 0 ? (
            <p className="mt-4 text-sm text-brand-dark/70 dark:text-brand-cream/70">Aún no hay ordeños registrados.</p>
          ) : (
            <div className="mt-4 overflow-x-auto">
              <table className="min-w-full text-sm">
                <thead>
                  <tr className="border-b border-brand-sand text-left text-xs uppercase tracking-wide text-brand-dark/60 dark:border-brand-primary dark:text-brand-cream/60">
                    <th className="pb-2 pr-4 font-semibold">Arete</th>
                    <th className="pb-2 pr-4 font-semibold">Turno</th>
                    <th className="pb-2 pr-4 font-semibold">Litros</th>
                    <th className="pb-2 font-semibold">Fecha</th>
                  </tr>
                </thead>
                <tbody>
                  {records.slice(0, 5).map((record) => (
                    <tr key={record.id} className="border-b border-brand-sand/60 last:border-0 dark:border-brand-primary/60">
                      <td className="py-2 pr-4 font-medium text-brand-dark dark:text-brand-cream">{record.earTag}</td>
                      <td className="py-2 pr-4 text-brand-dark/70 dark:text-brand-cream/70">{shiftLabels[record.shift]}</td>
                      <td className="py-2 pr-4 text-brand-dark/70 dark:text-brand-cream/70">{record.liters.toFixed(2)} L</td>
                      <td className="py-2 text-brand-dark/60 dark:text-brand-cream/60">
                        {new Date(record.milkedAt).toLocaleString('es-VE')}
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </section>
      </div>

      {withheldCows.length > 0 || lowStockSupplies.length > 0 ? (
        <div className="mt-6 grid gap-4 lg:grid-cols-2">
          {withheldCows.length > 0 ? (
            <Alert tone="warning" title="Vacas en retiro antibiótico">
              <ul className="list-inside list-disc space-y-1">
                {withheldCows.map((cow) => (
                  <li key={cow.id}>
                    <span className="font-medium">{cow.earTag}</span> — {cow.name}. Su leche no puede
                    mezclarse al tanque.
                  </li>
                ))}
              </ul>
            </Alert>
          ) : null}

          {lowStockSupplies.length > 0 ? (
            <Alert tone="error" title="Insumos con stock bajo">
              <ul className="list-inside list-disc space-y-1">
                {lowStockSupplies.map((supply) => (
                  <li key={supply.id}>
                    <span className="font-medium">{supply.name}</span>: {supply.currentStock}{' '}
                    {supply.unit} (mínimo {supply.minimumStock}).
                  </li>
                ))}
              </ul>
            </Alert>
          ) : null}
        </div>
      ) : null}
    </>
  );
}
