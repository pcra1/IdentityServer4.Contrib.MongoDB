import path from 'node:path';
import tailwindcss from '@tailwindcss/vite';
import react from '@vitejs/plugin-react';
import { defineConfig } from 'vitest/config';

export default defineConfig({
  plugins: [react(), tailwindcss()],
  resolve: {
    alias: {
      '@': path.resolve(import.meta.dirname, './src'),
    },
  },
  build: {
    rolldownOptions: {
      input: ['index.html', 'legacy-implicit.html'],
    },
  },
  server: {
    // The identity server only accepts this origin, so fail instead of picking another port.
    port: 5173,
    strictPort: true,
  },
  test: {
    environment: 'jsdom',
  },
});
