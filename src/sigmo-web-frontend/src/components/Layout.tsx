import type { ReactNode } from 'react';
import { NavLink } from 'react-router-dom';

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
  return (
    <div className="flex min-h-screen flex-col">
      <header className="border-b border-slate-200 bg-white">
        <div className="mx-auto flex h-16 w-full max-w-6xl items-center justify-between gap-4 px-4 sm:px-6">
          <NavLink to="/" className="flex items-center gap-3">
            <span className="flex h-10 w-10 items-center justify-center rounded-xl bg-brand-600 text-sm font-bold text-white">
              SG
            </span>
            <span>
              <span className="block text-lg font-semibold leading-tight">SIGMO</span>
              <span className="block text-xs text-slate-500">Gestión del Ordeño · UNET</span>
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
                      ? 'bg-brand-50 text-brand-700'
                      : 'text-slate-500 hover:bg-slate-50 hover:text-slate-900'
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
              className="whitespace-nowrap px-3 py-2 text-slate-400 transition hover:text-slate-700"
            >
              API ↗
            </a>
          </nav>
        </div>
      </header>

      <main className="mx-auto w-full max-w-6xl flex-1 px-4 py-8 sm:px-6">{children}</main>

      <footer className="border-t border-slate-200 py-4 text-center text-xs text-slate-400">
        SIGMO · Arquitectura Onion · .NET 10 + React · {new Date().getFullYear()}
      </footer>
    </div>
  );
}
