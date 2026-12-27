/** Guarda en la computadora un archivo que envió el servidor. */
export function guardarArchivo(archivo: Blob, nombre: string): void {
  const direccion = URL.createObjectURL(archivo);
  const enlace = document.createElement('a');
  enlace.href = direccion;
  enlace.download = nombre;
  enlace.click();
  setTimeout(() => URL.revokeObjectURL(direccion));
}
