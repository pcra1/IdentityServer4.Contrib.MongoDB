import type { ComponentProps, ReactElement } from 'react';
import { cn } from '@/lib/utils';

export function Card({ className, ...props }: ComponentProps<'section'>): ReactElement {
  return <section className={cn('rounded-lg border border-border bg-card p-5', className)} {...props} />;
}

export function CardTitle({ className, children, ...props }: ComponentProps<'h2'>): ReactElement {
  return (
    <h2 className={cn('mb-3 text-lg font-semibold', className)} {...props}>
      {children}
    </h2>
  );
}
