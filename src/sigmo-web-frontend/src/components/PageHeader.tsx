import type { ReactNode } from 'react';

interface PageHeaderProps {
  title: string;
  subtitle?: string;
  action?: ReactNode;
}

export function PageHeader({ title, subtitle, action }: PageHeaderProps) {
  return (
    <div className="mb-6 flex flex-wrap items-end justify-between gap-4">
      <div>
        <h1 className="font-display text-2xl font-bold text-brand-primary dark:text-brand-accent">{title}</h1>
        {subtitle ? <p className="mt-1 text-sm text-brand-dark/70 dark:text-brand-cream/70">{subtitle}</p> : null}
      </div>
      {action}
    </div>
  );
}
