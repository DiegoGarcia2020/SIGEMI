import { HttpErrorResponse } from '@angular/common/http';

/** Mensaje para la pantalla: el del servidor (ErrorDTO) o uno general si no llegó ninguno. */
export function mensajeDeError(error: unknown): string {
  if (error instanceof HttpErrorResponse) {
    const mensaje = (error.error as { mensaje?: unknown } | null)?.mensaje;
    if (typeof mensaje === 'string') {
      return mensaje;
    }
    if (sinRespuesta(error)) {
      return 'No hay conexión con el sistema. Revisa que esté encendido e inténtalo de nuevo';
    }
  }
  return 'Ocurrió un error. Inténtalo de nuevo';
}

/** Verdadero si no se sabe si el servidor llegó a procesar la petición. */
export function sinRespuesta(error: unknown): boolean {
  return error instanceof HttpErrorResponse && [0, 502, 504].includes(error.status);
}
