import axios from 'axios';
import jwtApi from '../services/api';

/**
 * Cliente HTTP centralizado.
 * Reutiliza la instancia de `services/api` para que TODAS las peticiones
 * (páginas previas incluidas) lleven el token JWT y compartan el manejo de 401/403.
 */
export const api = jwtApi;

interface ApiProblem {
  title?: string;
  detail?: string;
}

export function getApiErrorMessage(error: unknown): string {
  if (axios.isAxiosError(error)) {
    const problem = error.response?.data as ApiProblem | undefined;

    if (problem?.detail) {
      return problem.detail;
    }

    if (problem?.title) {
      return problem.title;
    }

    if (error.code === 'ERR_NETWORK') {
      return 'No se pudo conectar con la API. Verifica que el servidor esté en ejecución.';
    }

    return error.message;
  }

  if (error instanceof Error) {
    return error.message;
  }

  return 'Ocurrió un error inesperado.';
}
