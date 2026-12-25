import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { type ImplicitResult, readImplicitResponse } from '@/legacy/implicit-flow';
import { LegacyImplicit } from '@/legacy/legacy-implicit';
import '@/index.css';

const container: HTMLElement | null = document.getElementById('root');
if (!container) {
  throw new Error('Root element #root is missing from legacy-implicit.html.');
}

const response: ImplicitResult | null = readImplicitResponse(window.location.hash);
if (response) {
  // Take the token out of the address bar and the history entry.
  window.history.replaceState({}, document.title, window.location.pathname);
}

const queryClient: QueryClient = new QueryClient({
  defaultOptions: { queries: { retry: false, refetchOnWindowFocus: false } },
});

createRoot(container).render(
  <StrictMode>
    <QueryClientProvider client={queryClient}>
      <LegacyImplicit result={response} />
    </QueryClientProvider>
  </StrictMode>,
);
