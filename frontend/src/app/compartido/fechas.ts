import { formatDate } from '@angular/common';

// Los campos de fecha y la API usan el formato AAAA-MM-DD.

export function hoy(): string {
  return formatDate(new Date(), 'yyyy-MM-dd', 'es-EC');
}

export function primerDiaDelMes(): string {
  return formatDate(new Date(), 'yyyy-MM-01', 'es-EC');
}

/** Qué falta corregir en un período, o vacío si está bien (A11, 11.6). */
export function revisarPeriodo(desde: string, hasta: string): string {
  if (!desde || !hasta) {
    return 'Escribe las dos fechas';
  }
  return desde > hasta ? 'La fecha inicial no puede ser posterior a la final' : '';
}
