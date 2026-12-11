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
    <div className="min-h-screen bg-gray-100 dark:bg-gray-900">
      {/* Header */}
      <header className="bg-[#003366] dark:bg-gray-800 text-white shadow-lg">
        <div className="max-w-7xl mx-auto px-4 py-4 flex flex-wrap gap-3 justify-between items-center">
          <div className="flex items-center space-x-4">
            <span className="flex h-10 w-10 items-center justify-center rounded-xl bg-white/20 text-sm font-bold">
              SG
            </span>
            <h1 className="text-xl font-bold">SIGMO-UNET Dashboard</h1>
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
              className="px-3 py-1 bg-red-500 rounded-md hover:bg-red-600"
            >
              Cerrar Sesión
            </button>
          </div>
        </div>
      </header>

      {/* KPI Cards */}
      <main className="max-w-7xl mx-auto px-4 py-8">
        <div className="grid grid-cols-1 md:grid-cols-4 gap-6 mb-8">
          <div className="bg-white dark:bg-gray-800 p-6 rounded-lg shadow">
            <h3 className="text-gray-500 dark:text-gray-400 text-sm">Total Vacas</h3>
            <p className="text-3xl font-bold text-[#003366] dark:text-white">{kpi.totalCows}</p>
          </div>
          <div className="bg-white dark:bg-gray-800 p-6 rounded-lg shadow">
            <h3 className="text-gray-500 dark:text-gray-400 text-sm">En Retiro Sanitario</h3>
            <p className="text-3xl font-bold text-orange-500">{kpi.milkWithheld}</p>
          </div>
          <div className="bg-white dark:bg-gray-800 p-6 rounded-lg shadow">
            <h3 className="text-gray-500 dark:text-gray-400 text-sm">Stock Crítico</h3>
            <p className="text-3xl font-bold text-red-500">{kpi.criticalStock}</p>
          </div>
          <div className="bg-white dark:bg-gray-800 p-6 rounded-lg shadow">
            <h3 className="text-gray-500 dark:text-gray-400 text-sm">Litros Hoy</h3>
            <p className="text-3xl font-bold text-green-500">{kpi.totalLiters}L</p>
          </div>
        </div>

        {/* Cows Table */}
        <div className="bg-white dark:bg-gray-800 rounded-lg shadow overflow-hidden">
          <div className="px-6 py-4 border-b dark:border-gray-700">
            <h2 className="text-lg font-bold text-gray-800 dark:text-white">Listado de Vacas</h2>
          </div>
          {loading ? (
            <p className="px-6 py-6 text-sm text-gray-500 dark:text-gray-400">Cargando datos…</p>
          ) : (
            <div className="overflow-x-auto">
              <table className="w-full">
                <thead className="bg-gray-50 dark:bg-gray-700">
                  <tr>
                    <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 dark:text-gray-300 uppercase">Arete</th>
                    <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 dark:text-gray-300 uppercase">Nombre</th>
                    <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 dark:text-gray-300 uppercase">Estado</th>
                    {user?.role === 'Admin' && (
                      <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 dark:text-gray-300 uppercase">Acciones</th>
                    )}
                  </tr>
                </thead>
                <tbody className="divide-y divide-gray-200 dark:divide-gray-700">
                  {cows.map((cow) => (
                    <tr key={cow.id} className="hover:bg-gray-50 dark:hover:bg-gray-700">
                      <td className="px-6 py-4 text-sm text-gray-900 dark:text-white">{cow.earTag}</td>
                      <td className="px-6 py-4 text-sm text-gray-900 dark:text-white">{cow.name}</td>
                      <td className="px-6 py-4">
                        {cow.isMilkWithheld ? (
                          <span className="px-2 py-1 text-xs bg-orange-100 text-orange-800 rounded-full">Retiro Sanitario</span>
                        ) : (
                          <span className="px-2 py-1 text-xs bg-green-100 text-green-800 rounded-full">Activa</span>
                        )}
                      </td>
                      {user?.role === 'Admin' && (
                        <td className="px-6 py-4">
                          <button
                            disabled
                            title="Solo visible para Admin (RBAC)"
                            className="text-red-600 text-sm opacity-50 cursor-not-allowed"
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
