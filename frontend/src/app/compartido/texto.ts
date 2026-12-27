/** Sin tildes ni mayúsculas, para que «limon» encuentre «Limón». */
export function normalizar(texto: string): string {
  return texto
    .trim()
    .toLowerCase()
    .normalize('NFD')
    .replace(/[\u0300-\u036f]/g, '');
}

/** Convierte lo que se escribió en un número entero, o null si no lo es. */
export function leerEntero(texto: string): number | null {
  return /^\d{1,6}$/.test(texto.trim()) ? Number(texto) : null;
}
