/// <reference types="vite/client" />

interface ImportMetaEnv {
  /** URL base de la API. Vacío = usar el proxy de Vite/Nginx. */
  readonly VITE_API_URL?: string;
}

interface ImportMeta {
  readonly env: ImportMetaEnv;
}
