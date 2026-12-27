import { formatDate } from '@angular/common';
import { CajaDTO } from './caja.dto';

/** Mensaje de RF-22 si la caja abierta es de un día anterior; vacío si es de hoy o no hay caja. */
export function avisoCajaPendiente(caja: CajaDTO | null | undefined, ahora = new Date()): string {
  if (!caja) {
    return '';
  }
  const apertura = new Date(caja.fechaApertura);
  const esDeHoy = apertura.toDateString() === ahora.toDateString();
  return esDeHoy
    ? ''
    : `Falta cerrar la caja del ${formatDate(apertura, 'dd/MM/yyyy', 'es-EC')}; avise al Administrador`;
}
