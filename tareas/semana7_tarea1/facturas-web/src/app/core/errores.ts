import { HttpErrorResponse } from '@angular/common/http';

// Convierte un error HTTP en un mensaje para el usuario.
// Con responseType 'blob' el cuerpo del 400 (ProblemDetails) llega como Blob, por eso se lee como texto.
export async function mensajeDeError(error: HttpErrorResponse): Promise<string> {
  if (error.status === 0) return 'No se pudo conectar con la API. ¿Está ejecutándose?';

  let cuerpo: unknown = error.error;
  if (cuerpo instanceof Blob) {
    try {
      cuerpo = JSON.parse(await cuerpo.text());
    } catch {
      cuerpo = null;
    }
  }

  const errores = (cuerpo as { errors?: Record<string, string[]> } | null)?.errors;
  if (errores) return Object.values(errores).flat().join(' ');
  if (error.status >= 500) return 'Error inesperado en el servidor.';
  return `Error ${error.status}.`;
}
