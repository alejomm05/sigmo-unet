import type { ReactNode } from 'react';
import { NavLink, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { useTheme } from '../context/ThemeContext';

interface LayoutProps {
  children: ReactNode;
}

// Vacío = ruta relativa servida por el proxy de Vite/Nginx.
const apiDocsUrl = `${(import.meta.env.VITE_API_URL?.trim() || '').replace(/\/$/, '')}/swagger`;

const navigation = [
  { to: '/', label: 'Panel', end: true },
  { to: '/vacas', label: 'Vacas', end: false },
  { to: '/orden', label: 'Ordeño', end: false },
  { to: '/insumos', label: 'Insumos', end: false },
];

export function Layout({ children }: LayoutProps) {
  const { user, logout } = useAuth();
  const { theme, toggleTheme } = useTheme();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate('/login', { replace: true });
  };

  return (
    <div className="flex min-h-screen flex-col bg-brand-cream text-brand-dark dark:bg-brand-dark dark:text-brand-cream">
      <header className="border-b border-brand-dark/20 bg-brand-primary text-brand-milk shadow-sm dark:border-brand-primary dark:bg-brand-dark dark:text-brand-cream">
        <div className="mx-auto flex h-16 w-full max-w-6xl items-center justify-between gap-4 px-4 sm:px-6">
          <NavLink to="/" className="flex items-center gap-3">
            <img
              src={theme === 'light' ? '/unet-logo.png' : '/unet-logo-dark.png'}
              alt="UNET"
              className="h-9"
            />
            <span>
              <span className="block text-lg font-display font-semibold leading-tight">SIGMO</span>
              <span className="block text-xs text-brand-cream/70">Gestión del Ordeño · UNET</span>
            </span>
          </NavLink>

          <nav className="flex items-center gap-1 overflow-x-auto text-sm font-medium sm:gap-2">
            {navigation.map((item) => (
              <NavLink
                key={item.to}
                to={item.to}
                end={item.end}
                className={({ isActive }) =>
                  `whitespace-nowrap rounded-lg px-3 py-2 transition ${
                    isActive
                      ? 'text-brand-accent'
                      : 'text-brand-cream/80 hover:text-brand-accent'
                  }`
                }
              >
                {item.label}
              </NavLink>
            ))}
            <a
              href={apiDocsUrl}
              target="_blank"
              rel="noreferrer"
              className="whitespace-nowrap px-3 py-2 text-brand-cream/70 transition hover:text-brand-accent"
            >
              API ↗
            </a>
          </nav>

          <div className="flex items-center gap-2 text-sm">
            <NavLink
              to="/dashboard"
              className={({ isActive }) =>
                `whitespace-nowrap rounded-lg px-3 py-2 font-medium transition ${
                  isActive ? 'text-brand-accent' : 'text-brand-cream/80 hover:text-brand-accent'
                }`
              }
            >
              Seguridad
            </NavLink>
            <span className="hidden text-xs text-brand-cream/70 sm:inline">
              {user?.email} ({user?.role})
            </span>
            <button
              onClick={toggleTheme}
              title="Cambiar tema"
              className="rounded-lg px-2 py-1 text-brand-cream/80 transition hover:bg-white/10 hover:text-brand-accent"
            >
              {theme === 'light' ? '🌙' : '☀️'}
            </button>
            <button
              onClick={handleLogout}
              className="whitespace-nowrap rounded-lg bg-red-500 px-3 py-2 font-medium text-white transition hover:bg-red-600 dark:bg-red-600 dark:hover:bg-red-700"
            >
              Salir
            </button>
          </div>
        </div>
      </header>

      <main className="mx-auto w-full max-w-6xl flex-1 px-4 py-8 sm:px-6">{children}</main>

      <footer className="border-t border-brand-sand py-4 text-center text-xs text-brand-dark/60 dark:border-brand-primary dark:text-brand-cream/50">
        SIGMO · Arquitectura Onion · .NET 10 + React · {new Date().getFullYear()}
      </footer>
    </div>
  );
}
