import type { ReactNode } from 'react';

interface AlertProps {
  tone?: 'error' | 'success' | 'warning' | 'info';
  title?: string;
  children: ReactNode;
}

const tones = {
  error: 'border-red-200 bg-red-50 text-red-800',
  success: 'border-emerald-200 bg-emerald-50 text-emerald-800',
  warning: 'border-amber-200 bg-amber-50 text-amber-800',
  info: 'border-sky-200 bg-sky-50 text-sky-800',
} as const;

export function Alert({ tone = 'info', title, children }: AlertProps) {
  return (
    <div className={`rounded-xl border px-4 py-3 text-sm ${tones[tone]}`} role="alert">
      {title ? <p className="font-semibold">{title}</p> : null}
      <div className={title ? 'mt-1' : undefined}>{children}</div>
    </div>
  );
}
