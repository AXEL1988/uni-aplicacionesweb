import { HttpErrorResponse } from '@angular/common/http';

// Convierte cualquier error HTTP en un mensaje claro para el usuario.
export function mensajeDeError(error: HttpErrorResponse): string {
  switch (error.status) {
    case 0:
      return 'No se pudo conectar con el servidor. Verifique que la API esté encendida.';
    case 400:
      return error.error?.title === 'Token XSRF inválido o ausente.'
        ? 'La solicitud no pasó la verificación de seguridad. Recargue la página e intente de nuevo.'
        : 'Revise los datos del formulario.';
    case 401:
      return error.error?.mensaje ?? 'Su sesión expiró. Inicie sesión nuevamente.';
    case 403:
      return 'No tiene permisos para realizar esta acción.';
    case 429:
      return error.error?.mensaje ?? 'Demasiados intentos. Espere unos minutos.';
    default:
      return 'Ocurrió un error inesperado en el servidor. Intente más tarde.';
  }
}

// Errores de validación del servidor (ProblemDetails de .NET): { "Cedula": ["..."] }
export function erroresDeValidacion(error: HttpErrorResponse): Record<string, string> {
  const errores: Record<string, string[]> = error.status === 400 ? (error.error?.errors ?? {}) : {};
  const resultado: Record<string, string> = {};
  for (const [campo, mensajes] of Object.entries(errores)) {
    // .NET usa "Cedula", Angular "cedula"
    resultado[campo.charAt(0).toLowerCase() + campo.slice(1)] = mensajes[0];
  }
  return resultado;
}
