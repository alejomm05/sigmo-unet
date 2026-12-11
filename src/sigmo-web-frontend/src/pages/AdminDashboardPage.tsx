import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { useTheme } from '../context/ThemeContext';
import api from '../services/api';

interface KPIData {
  totalCows: number;
  totalLiters: number;
  criticalStock: number;
  milkWithheld: number;
}

interface CowRow {
  id: string;
  earTag: string;
  name: string;
  isMilkWithheld: boolean;
}

interface SupplyRow {
  currentStock: number;
  minimumStock: number;
}

export default function AdminDashboardPage() {
  const { user, logout } = useAuth();
  const { theme, toggleTheme } = useTheme();
  const [kpi, setKpi] = useState<KPIData>({ totalCows: 0, totalLiters: 0, criticalStock: 0, milkWithheld: 0 });
  const [cows, setCows] = useState<CowRow[]>([]);
  const [loading, setLoading] = useState(true);

  const fetchData = async () => {
    try {
      const [cowsRes, suppliesRes] = await Promise.all([
        api.get('/api/cows'),
        api.get('/api/supplies'),
      ]);
      const cowsData = cowsRes.data as CowRow[];
      const suppliesData = suppliesRes.data as SupplyRow[];
      setCows(cowsData);
      setKpi({
        totalCows: cowsData.length,
        totalLiters: 0,
        criticalStock: suppliesData.filter((s) => s.currentStock <= s.minimumStock).length,
        milkWithheld: cowsData.filter((c) => c.isMilkWithheld).length,
      });
    } catch (error) {
      console.error('Error fetching data:', error);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    void fetchData();
  }, []);

  return (
    <div className="min-h-screen bg-brand-cream text-brand-dark dark:bg-brand-dark dark:text-brand-cream">
      {/* Header */}
      <header className="bg-brand-primary text-brand-milk shadow-lg dark:bg-brand-dark dark:text-brand-cream">
        <div className="max-w-7xl mx-auto px-4 py-4 flex flex-wrap gap-3 justify-between items-center">
          <div className="flex items-center space-x-4">
            <img
              src={theme === 'light' ? '/unet-logo.png' : '/unet-logo-dark.png'}
              alt="UNET"
              className="h-9"
            />
            <h1 className="font-display text-xl font-bold">SIGMO-UNET Dashboard</h1>
          </div>
          <div className="flex flex-wrap items-center gap-4">
            <span className="text-sm">Hola, {user?.email} ({user?.role})</span>
            <button
              onClick={toggleTheme}
              className="px-3 py-1 bg-white/20 rounded-md hover:bg-white/30"
            >
              {theme === 'light' ? '🌙' : '☀️'}
            </button>
            <Link to="/" className="px-3 py-1 bg-white/20 rounded-md hover:bg-white/30">
              Panel operativo
            </Link>
            <button
              onClick={logout}
              className="px-3 py-1 bg-red-500 rounded-md hover:bg-red-600 dark:bg-red-600 dark:hover:bg-red-700"
            >
              Cerrar Sesión
            </button>
          </div>
        </div>
      </header>

      {/* KPI Cards */}
      <main className="max-w-7xl mx-auto px-4 py-8">
        <div className="grid grid-cols-1 md:grid-cols-4 gap-6 mb-8">
          <div className="bg-brand-milk dark:bg-[#2a1f1a] p-6 rounded-lg shadow border border-brand-sand dark:border-brand-primary">
            <h3 className="text-brand-dark/60 dark:text-brand-cream/60 text-sm">Total Vacas</h3>
            <p className="text-3xl font-bold text-brand-primary dark:text-brand-accent">{kpi.totalCows}</p>
          </div>
          <div className="bg-brand-milk dark:bg-[#2a1f1a] p-6 rounded-lg shadow border border-brand-sand dark:border-brand-primary">
            <h3 className="text-brand-dark/60 dark:text-brand-cream/60 text-sm">En Retiro Sanitario</h3>
            <p className="text-3xl font-bold text-[#A47148] dark:text-brand-accent">{kpi.milkWithheld}</p>
          </div>
          <div className="bg-brand-milk dark:bg-[#2a1f1a] p-6 rounded-lg shadow border border-brand-sand dark:border-brand-primary">
            <h3 className="text-brand-dark/60 dark:text-brand-cream/60 text-sm">Stock Crítico</h3>
            <p className="text-3xl font-bold text-red-600 dark:text-red-400">{kpi.criticalStock}</p>
          </div>
          <div className="bg-brand-milk dark:bg-[#2a1f1a] p-6 rounded-lg shadow border border-brand-sand dark:border-brand-primary">
            <h3 className="text-brand-dark/60 dark:text-brand-cream/60 text-sm">Litros Hoy</h3>
            <p className="text-3xl font-bold text-emerald-600 dark:text-emerald-400">{kpi.totalLiters}L</p>
          </div>
        </div>

        {/* Cows Table */}
        <div className="bg-brand-milk dark:bg-[#2a1f1a] rounded-lg shadow overflow-hidden border border-brand-sand dark:border-brand-primary">
          <div className="px-6 py-4 border-b border-brand-sand dark:border-brand-primary">
            <h2 className="text-lg font-display font-bold text-brand-primary dark:text-brand-accent">
              Listado de Vacas
            </h2>
          </div>
          {loading ? (
            <p className="px-6 py-6 text-sm text-brand-dark/70 dark:text-brand-cream/70">Cargando datos…</p>
          ) : (
            <div className="overflow-x-auto">
              <table className="w-full">
                <thead className="bg-brand-cream dark:bg-brand-dark">
                  <tr>
                    <th className="px-6 py-3 text-left text-xs font-medium text-brand-dark/60 dark:text-brand-cream/60 uppercase">Arete</th>
                    <th className="px-6 py-3 text-left text-xs font-medium text-brand-dark/60 dark:text-brand-cream/60 uppercase">Nombre</th>
                    <th className="px-6 py-3 text-left text-xs font-medium text-brand-dark/60 dark:text-brand-cream/60 uppercase">Estado</th>
                    {user?.role === 'Admin' && (
                      <th className="px-6 py-3 text-left text-xs font-medium text-brand-dark/60 dark:text-brand-cream/60 uppercase">Acciones</th>
                    )}
                  </tr>
                </thead>
                <tbody className="divide-y divide-brand-sand dark:divide-brand-primary">
                  {cows.map((cow) => (
                    <tr key={cow.id} className="hover:bg-brand-cream dark:hover:bg-[#3e2723]">
                      <td className="px-6 py-4 text-sm text-brand-dark dark:text-brand-cream">{cow.earTag}</td>
                      <td className="px-6 py-4 text-sm text-brand-dark dark:text-brand-cream">{cow.name}</td>
                      <td className="px-6 py-4">
                        {cow.isMilkWithheld ? (
                          <span className="px-2 py-1 text-xs bg-orange-100 text-orange-800 dark:bg-orange-950/40 dark:text-orange-300 rounded-full">Retiro Sanitario</span>
                        ) : (
                          <span className="px-2 py-1 text-xs bg-green-100 text-green-800 dark:bg-green-950/40 dark:text-green-300 rounded-full">Activa</span>
                        )}
                      </td>
                      {user?.role === 'Admin' && (
                        <td className="px-6 py-4">
                          <button
                            disabled
                            title="Solo visible para Admin (RBAC)"
                            className="text-red-600 dark:text-red-400 text-sm opacity-50 cursor-not-allowed"
                          >
                            Eliminar
                          </button>
                        </td>
                      )}
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </div>
      </main>
    </div>
  );
}
