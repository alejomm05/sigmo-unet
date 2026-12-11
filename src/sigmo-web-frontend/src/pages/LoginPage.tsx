import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { useTheme } from '../context/ThemeContext';

export default function LoginPage() {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);
  const { login } = useAuth();
  const { theme } = useTheme();
  const navigate = useNavigate();

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setLoading(true);
    try {
      await login(email, password);
      navigate('/');
    } catch (err: any) {
      const msg = err.response?.data?.detail || err.response?.data?.message;
      setError(msg || 'Credenciales inválidas. Verifica email y contraseña.');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="min-h-screen flex items-center justify-center bg-brand-cream dark:bg-brand-dark px-4">
      <div className="bg-brand-milk dark:bg-[#2a1f1a] p-8 rounded-xl shadow-lg w-full max-w-md border border-brand-sand dark:border-brand-primary">
        <div className="text-center mb-6">
          <img
            src={theme === 'light' ? '/unet-logo.png' : '/unet-logo-dark.png'}
            alt="UNET SIGMO"
            className="h-20 mx-auto mb-4"
          />
          <h1 className="text-2xl font-display font-bold text-brand-primary dark:text-brand-accent">
            SIGMO-UNET
          </h1>
          <p className="text-brand-dark/70 dark:text-brand-cream/70 mt-1">
            Gestión y Mantenimiento del Ordeño
          </p>
        </div>

        <form onSubmit={handleSubmit} className="space-y-4">
          <div>
            <label className="block text-sm font-medium text-brand-dark dark:text-brand-cream">
              Email
            </label>
            <input
              type="email"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              required
              autoComplete="username"
              className="mt-1 block w-full px-3 py-2 bg-brand-milk dark:bg-[#3e2723] border border-brand-sand dark:border-brand-primary rounded-md text-brand-dark dark:text-brand-cream placeholder-gray-400 focus:outline-none focus:ring-2 focus:ring-brand-accent focus:border-brand-accent"
              placeholder="usuario@sigmo.unet.edu.ve"
            />
          </div>

          <div>
            <label className="block text-sm font-medium text-brand-dark dark:text-brand-cream">
              Contraseña
            </label>
            <input
              type="password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              required
              autoComplete="current-password"
              className="mt-1 block w-full px-3 py-2 bg-brand-milk dark:bg-[#3e2723] border border-brand-sand dark:border-brand-primary rounded-md text-brand-dark dark:text-brand-cream placeholder-gray-400 focus:outline-none focus:ring-2 focus:ring-brand-accent focus:border-brand-accent"
              placeholder="••••••••"
            />
          </div>

          {error && (
            <div className="bg-red-50 dark:bg-red-950/40 text-red-700 dark:text-red-300 border border-red-200 dark:border-red-800 p-3 rounded-md text-sm">
              {error}
            </div>
          )}

          <button
            type="submit"
            disabled={loading}
            className="w-full bg-brand-primary hover:bg-brand-dark text-white font-display font-semibold py-2.5 px-4 rounded-md transition-colors disabled:opacity-60"
          >
            {loading ? 'Verificando…' : 'Iniciar Sesión'}
          </button>
        </form>
      </div>
    </div>
  );
}
