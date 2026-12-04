import axios from 'axios';

/**
 * Cliente HTTP centralizado.
 * - En desarrollo, VITE_API_URL suele estar vacío y Vite hace proxy de /api.
 * - En producción con Docker, Nginx hace proxy de /api hacia el contenedor de la API.
 */
export const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL?.trim() || '',
  headers: {
    'Content-Type': 'application/json',
  },
  timeout: 15_000,
});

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
