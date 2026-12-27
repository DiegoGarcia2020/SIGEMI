import { TemplateRef } from '@angular/core';
import { MatDialog, MatDialogRef } from '@angular/material/dialog';

/**
 * Abre un formulario sobre la lista. Un clic fuera no lo cierra, para no perder lo escrito; Esc sí.
 * Con alCancelar, Esc llama a esa función en lugar de cerrar.
 */
export function abrirFormulario(
  dialogos: MatDialog,
  plantilla: TemplateRef<unknown>,
  width: string,
  alCancelar?: () => void,
): MatDialogRef<unknown> {
  const cuadro = dialogos.open(plantilla, { width, maxWidth: '92vw', disableClose: true });
  cuadro.keydownEvents().subscribe((evento) => {
    if (evento.key === 'Escape') {
      evento.preventDefault();
      if (alCancelar) {
        alCancelar();
      } else {
        cuadro.close();
      }
    }
  });
  return cuadro;
}
