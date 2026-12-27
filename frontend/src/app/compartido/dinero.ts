import { formatCurrency } from '@angular/common';

// Las cuentas se hacen en centavos enteros para que sean exactas (RNF-06).

export function aCentavos(dolares: number): number {
  return Math.round(dolares * 100);
}

export function aDolares(centavos: number): number {
  return centavos / 100;
}

export function formatearDinero(centavos: number): string {
  return formatCurrency(aDolares(centavos), 'es-EC', '$', 'USD', '1.2-2');
}

/** Escribe un monto como se teclea en un campo: 1,25. */
export function escribirMonto(dolares: number): string {
  return dolares.toFixed(2).replace('.', ',');
}

/** Convierte lo que se escribió ("5", "5,00", "5.00" o "1.250,50") en centavos, o null si no es un monto. */
export function leerCentavos(texto: string): number | null {
  const limpio = texto.trim();
  if (/^\d{1,8}([.,]\d{1,2})?$/.test(limpio)) {
    return aCentavos(Number(limpio.replace(',', '.')));
  }
  if (/^\d{1,3}(\.\d{3}){1,2}(,\d{1,2})?$/.test(limpio)) {
    return aCentavos(Number(limpio.replaceAll('.', '').replace(',', '.')));
  }
  return null;
}
