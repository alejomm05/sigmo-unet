import { useEffect, useState, type FormEvent } from 'react';
import { getApiErrorMessage } from '../api/client';
import { createCow, getCows, setMilkWithholding } from '../api/sigmo';
import { Alert } from '../components/Alert';
import { PageHeader } from '../components/PageHeader';
import type { Cow } from '../types/domain';

const fieldClass =
  'w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm shadow-sm outline-none transition focus:border-brand-500 focus:ring-2 focus:ring-brand-100';

const labelClass = 'mb-1.5 block text-sm font-medium text-slate-700';

export function CowsPage() {
  const [cows, setCows] = useState<Cow[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [message, setMessage] = useState<string | null>(null);

  const [earTag, setEarTag] = useState('');
  const [name, setName] = useState('');
  const [birthDate, setBirthDate] = useState('');
  const [saving, setSaving] = useState(false);

  useEffect(() => {
    let cancelled = false;

    getCows()
      .then((data) => {
        if (!cancelled) {
          setCows(data);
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

  async function handleCreate(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setError(null);
    setMessage(null);
    setSaving(true);

    try {
      const cow = await createCow({
        earTag: earTag.trim(),
        name: name.trim(),
        birthDate: birthDate ? new Date(`${birthDate}T00:00:00Z`).toISOString() : null,
      });

      setCows((current) => [...current, cow].sort((a, b) => a.earTag.localeCompare(b.earTag)));
      setEarTag('');
      setName('');
      setBirthDate('');
      setMessage(`Vaca ${cow.earTag} registrada correctamente.`);
    } catch (saveError) {
      setError(getApiErrorMessage(saveError));
    } finally {
      setSaving(false);
    }
  }

  async function handleWithholding(cow: Cow) {
    setError(null);
    setMessage(null);

    try {
      const until = cow.isMilkWithheld
        ? undefined
        : new Date(Date.now() + 7 * 24 * 60 * 60 * 1000).toISOString();

      const updated = await setMilkWithholding(cow.id, !cow.isMilkWithheld, until);

      setCows((current) => current.map((item) => (item.id === updated.id ? updated : item)));
      setMessage(
        updated.isMilkWithheld
          ? `Retiro sanitario activado para ${updated.earTag} hasta ${new Date(
              updated.withholdingUntil ?? '',
            ).toLocaleDateString('es-VE')}.`
          : `Retiro sanitario finalizado para ${updated.earTag}.`,
      );
    } catch (updateError) {
      setError(getApiErrorMessage(updateError));
    }
  }

  return (
    <>
      <PageHeader
        title="Vacas"
        subtitle="Registro del rebaño y control del retiro antibiótico de leche."
      />

      {error ? (
        <div className="mb-4">
          <Alert tone="error" title="Ocurrió un problema">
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
        <section className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm lg:col-span-1">
          <h2 className="text-sm font-semibold uppercase tracking-wide text-slate-400">Nueva vaca</h2>

          <form className="mt-4 space-y-4" onSubmit={handleCreate}>
            <div>
              <label htmlFor="earTag" className={labelClass}>
                Arete
              </label>
              <input
                id="earTag"
                className={fieldClass}
                value={earTag}
                onChange={(event) => setEarTag(event.target.value)}
                placeholder="V-003"
                maxLength={50}
                required
              />
            </div>

            <div>
              <label htmlFor="cowName" className={labelClass}>
                Nombre
              </label>
              <input
                id="cowName"
                className={fieldClass}
                value={name}
                onChange={(event) => setName(event.target.value)}
                placeholder="Lucero"
                maxLength={100}
                required
              />
            </div>

            <div>
              <label htmlFor="birthDate" className={labelClass}>
                Fecha de nacimiento <span className="font-normal text-slate-400">(opcional)</span>
              </label>
              <input
                id="birthDate"
                type="date"
                className={fieldClass}
                value={birthDate}
                onChange={(event) => setBirthDate(event.target.value)}
                max={new Date().toISOString().slice(0, 10)}
              />
            </div>

            <button
              type="submit"
              disabled={saving}
              className="w-full rounded-lg bg-brand-600 px-4 py-2 text-sm font-semibold text-white transition hover:bg-brand-700 disabled:cursor-not-allowed disabled:opacity-60"
            >
              {saving ? 'Guardando…' : 'Registrar vaca'}
            </button>
          </form>
        </section>

        <section className="rounded-2xl border border-slate-200 bg-white shadow-sm lg:col-span-2">
          <div className="border-b border-slate-100 px-6 py-4">
            <h2 className="text-sm font-semibold uppercase tracking-wide text-slate-400">
              Rebaño ({cows.length})
            </h2>
          </div>

          {loading ? (
            <p className="px-6 py-8 text-sm text-slate-500">Cargando vacas…</p>
          ) : cows.length === 0 ? (
            <p className="px-6 py-8 text-sm text-slate-500">No hay vacas registradas todavía.</p>
          ) : (
            <div className="overflow-x-auto">
              <table className="min-w-full text-sm">
                <thead>
                  <tr className="border-b border-slate-100 text-left text-xs uppercase tracking-wide text-slate-400">
                    <th className="px-6 py-3 font-semibold">Arete</th>
                    <th className="px-4 py-3 font-semibold">Nombre</th>
                    <th className="px-4 py-3 font-semibold">Nacimiento</th>
                    <th className="px-4 py-3 font-semibold">Estado sanitario</th>
                    <th className="px-6 py-3 text-right font-semibold">Acción</th>
                  </tr>
                </thead>
                <tbody>
                  {cows.map((cow) => (
                    <tr key={cow.id} className="border-b border-slate-50 last:border-0">
                      <td className="px-6 py-3 font-medium text-slate-800">{cow.earTag}</td>
                      <td className="px-4 py-3 text-slate-600">{cow.name}</td>
                      <td className="px-4 py-3 text-slate-500">
                        {cow.birthDate ? new Date(cow.birthDate).toLocaleDateString('es-VE') : '—'}
                      </td>
                      <td className="px-4 py-3">
                        {cow.isMilkWithheld ? (
                          <span className="inline-flex items-center gap-1.5 rounded-full bg-red-50 px-2.5 py-1 text-xs font-medium text-red-700">
                            <span className="h-1.5 w-1.5 rounded-full bg-red-500" />
                            Retiro activo
                          </span>
                        ) : (
                          <span className="inline-flex items-center gap-1.5 rounded-full bg-emerald-50 px-2.5 py-1 text-xs font-medium text-emerald-700">
                            <span className="h-1.5 w-1.5 rounded-full bg-emerald-500" />
                            Apta para ordeño
                          </span>
                        )}
                        {cow.isMilkWithheld && cow.withholdingUntil ? (
                          <p className="mt-1 text-xs text-slate-400">
                            Hasta {new Date(cow.withholdingUntil).toLocaleDateString('es-VE')}
                          </p>
                        ) : null}
                      </td>
                      <td className="px-6 py-3 text-right">
                        <button
                          type="button"
                          onClick={() => void handleWithholding(cow)}
                          className={`rounded-lg border px-3 py-1.5 text-xs font-semibold transition ${
                            cow.isMilkWithheld
                              ? 'border-emerald-200 text-emerald-700 hover:bg-emerald-50'
                              : 'border-red-200 text-red-700 hover:bg-red-50'
                          }`}
                        >
                          {cow.isMilkWithheld ? 'Finalizar retiro' : 'Activar retiro (7 días)'}
                        </button>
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
