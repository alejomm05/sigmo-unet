import { Link } from 'react-router-dom';

export function NotFoundPage() {
  return (
    <div className="mx-auto max-w-md py-20 text-center">
      <p className="text-sm font-semibold uppercase tracking-wide text-brand-accent">404</p>
      <h1 className="mt-2 font-display text-2xl font-bold text-brand-primary dark:text-brand-accent">
        Página no encontrada
      </h1>
      <p className="mt-2 text-sm text-brand-dark/70 dark:text-brand-cream/70">
        La ruta que buscas no existe o fue movida.
      </p>
      <Link
        to="/"
        className="mt-6 inline-flex rounded-lg bg-brand-primary px-4 py-2 text-sm font-semibold text-white transition hover:bg-brand-dark"
      >
        Volver al panel
      </Link>
    </div>
  );
}
