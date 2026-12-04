import { useEffect, useState, type FormEvent } from 'react';
import { Link } from 'react-router-dom';
import { getApiErrorMessage } from '../api/client';
import { getCows, getMilkingRecords, registerMilking } from '../api/sigmo';
import { Alert } from '../components/Alert';
import { PageHeader } from '../components/PageHeader';
import { shiftLabels, systemTypeLabels } from '../types/domain';
import type { Cow, MilkingRecord, MilkingShift, MilkingSystemType } from '../types/domain';

const fieldClass =
  'w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm shadow-sm outline-none transition focus:border-brand-500 focus:ring-2 focus:ring-brand-100';

const labelClass = 'mb-1.5 block text-sm font-medium text-slate-700';

export function MilkingPage() {
  const [cows, setCows] = useState<Cow[]>([]);
  const [records, setRecords] = useState<MilkingRecord[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [message, setMessage] = useState<string | null>(null);

  const [cowId, setCowId] = useState('');
  const [shift, setShift] = useState<MilkingShift>('Morning');
  const [systemType, setSystemType] = useState<MilkingSystemType>('Mechanical');
  const [liters, setLiters] = useState('');
  const [notes, setNotes] = useState('');
  const [saving, setSaving] = useState(false);

  useEffect(() => {
    let cancelled = false;

    Promise.all([getCows(), getMilkingRecords()])
      .then(([cowsData, recordsData]) => {
        if (!cancelled) {
          setCows(cowsData);
          setRecords(recordsData);
          setCowId((current) => current || cowsData[0]?.id || '');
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

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setError(null);
    setMessage(null);

    if (!cowId) {
      setError('Selecciona una vaca para registrar el ordeño.');
      return;
    }

    setSaving(true);

    try {
      const record = await registerMilking({
        cowId,
        shift,
        systemType,
        liters: Number(liters),
        notes: notes.trim() ? notes.trim() : null,
      });

      setRecords((current) => [record, ...current]);
      setLiters('');
      setNotes('');
      setMessage(`Ordeño de ${record.earTag} registrado: ${record.liters} L.`);
    } catch (saveError) {
      setError(getApiErrorMessage(saveError));
    } finally {
      setSaving(false);
    }
  }

  const totalLiters = records.reduce((total, record) => total + record.liters, 0);
  const selectedCow = cows.find((cow) => cow.id === cowId);

  return (
    <>
      <PageHeader
        title="Ordeño"
        subtitle="Registro de producción por vaca y validación del retiro sanitario."
      />

      {error ? (
        <div className="mb-4">
          <Alert tone="error" title="No se pudo registrar el ordeño">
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
          <h2 className="text-sm font-semibold uppercase tracking-wide text-slate-400">
            Nuevo registro
          </h2>

          {cows.length === 0 && !loading ? (
            <p className="mt-4 text-sm text-slate-500">
              Primero debes <Link to="/vacas" className="font-medium text-brand-600">registrar una vaca</Link>.
            </p>
          ) : (
            <form className="mt-4 space-y-4" onSubmit={handleSubmit}>
              <div>
                <label htmlFor="cow" className={labelClass}>
                  Vaca
                </label>
                <select
                  id="cow"
                  className={fieldClass}
                  value={cowId}
                  onChange={(event) => setCowId(event.target.value)}
                  required
                >
                  {cows.map((cow) => (
                    <option key={cow.id} value={cow.id}>
                      {cow.earTag} — {cow.name}
                      {cow.isMilkWithheld ? ' (retiro antibiótico)' : ''}
                    </option>
                  ))}
                </select>
                {selectedCow?.isMilkWithheld ? (
                  <p className="mt-2 text-xs font-medium text-red-600">
                    Esta vaca está en retiro: la API rechazará el registro para proteger el tanque.
                  </p>
                ) : null}
              </div>

              <div className="grid grid-cols-2 gap-3">
                <div>
                  <label htmlFor="shift" className={labelClass}>
                    Turno
                  </label>
                  <select
                    id="shift"
                    className={fieldClass}
                    value={shift}
                    onChange={(event) => setShift(event.target.value as MilkingShift)}
                  >
                    <option value="Morning">Mañana</option>
                    <option value="Afternoon">Tarde</option>
                    <option value="Evening">Noche</option>
                  </select>
                </div>

                <div>
                  <label htmlFor="systemType" className={labelClass}>
                    Sistema
                  </label>
                  <select
                    id="systemType"
                    className={fieldClass}
                    value={systemType}
                    onChange={(event) => setSystemType(event.target.value as MilkingSystemType)}
                  >
                    <option value="Manual">Manual</option>
                    <option value="Mechanical">Mecánico</option>
                    <option value="Automated">Automático</option>
                  </select>
                </div>
              </div>

              <div>
                <label htmlFor="liters" className={labelClass}>
                  Litros
                </label>
                <input
                  id="liters"
                  type="number"
                  min="0.01"
                  max="200"
                  step="0.01"
                  className={fieldClass}
                  value={liters}
                  onChange={(event) => setLiters(event.target.value)}
                  placeholder="12.5"
                  required
                />
              </div>

              <div>
                <label htmlFor="notes" className={labelClass}>
                  Notas <span className="font-normal text-slate-400">(opcional)</span>
                </label>
                <textarea
                  id="notes"
                  className={fieldClass}
                  rows={2}
                  maxLength={500}
                  value={notes}
                  onChange={(event) => setNotes(event.target.value)}
                  placeholder="Observaciones del ordeño"
                />
              </div>

              <button
                type="submit"
                disabled={saving}
                className="w-full rounded-lg bg-brand-600 px-4 py-2 text-sm font-semibold text-white transition hover:bg-brand-700 disabled:cursor-not-allowed disabled:opacity-60"
              >
                {saving ? 'Registrando…' : 'Registrar ordeño'}
              </button>
            </form>
          )}
        </section>

        <section className="rounded-2xl border border-slate-200 bg-white shadow-sm lg:col-span-2">
          <div className="flex items-center justify-between gap-3 border-b border-slate-100 px-6 py-4">
            <h2 className="text-sm font-semibold uppercase tracking-wide text-slate-400">
              Registros ({records.length})
            </h2>
            <p className="text-sm font-semibold text-slate-700">{totalLiters.toFixed(2)} L acumulados</p>
          </div>

          {loading ? (
            <p className="px-6 py-8 text-sm text-slate-500">Cargando registros…</p>
          ) : records.length === 0 ? (
            <p className="px-6 py-8 text-sm text-slate-500">Aún no hay ordeños registrados.</p>
          ) : (
            <div className="overflow-x-auto">
              <table className="min-w-full text-sm">
                <thead>
                  <tr className="border-b border-slate-100 text-left text-xs uppercase tracking-wide text-slate-400">
                    <th className="px-6 py-3 font-semibold">Arete</th>
                    <th className="px-4 py-3 font-semibold">Turno</th>
                    <th className="px-4 py-3 font-semibold">Sistema</th>
                    <th className="px-4 py-3 font-semibold">Litros</th>
                    <th className="px-6 py-3 font-semibold">Fecha</th>
                  </tr>
                </thead>
                <tbody>
                  {records.map((record) => (
                    <tr key={record.id} className="border-b border-slate-50 last:border-0">
                      <td className="px-6 py-3 font-medium text-slate-800">{record.earTag}</td>
                      <td className="px-4 py-3 text-slate-600">{shiftLabels[record.shift]}</td>
                      <td className="px-4 py-3 text-slate-600">{systemTypeLabels[record.systemType]}</td>
                      <td className="px-4 py-3 font-medium text-slate-800">{record.liters.toFixed(2)} L</td>
                      <td className="px-6 py-3 text-slate-500">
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
    </>
  );
}
