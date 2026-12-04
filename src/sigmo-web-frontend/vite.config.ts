import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

// La API corre en http://localhost:5080 durante el desarrollo.
// El proxy evita problemas de CORS y permite usar rutas relativas ("/api/...").
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      '/api': {
        target: 'http://localhost:5080',
        changeOrigin: true,
      },
      '/health': {
        target: 'http://localhost:5080',
        changeOrigin: true,
      },
      '/swagger': {
        target: 'http://localhost:5080',
        changeOrigin: true,
      },
    },
  },
});
