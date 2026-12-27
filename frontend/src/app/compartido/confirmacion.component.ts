import { Component, inject } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';

export interface DatosConfirmacion {
  titulo: string;
  texto: string;
  /** Lo que hace el botón principal, por ejemplo «Cerrar caja». */
  accion: string;
}

export type RespuestaConfirmacion = 'accion' | undefined;

/** Cuadro único para confirmar en toda la aplicación (RNF-06). */
@Component({
  selector: 'app-confirmacion',
  imports: [MatButtonModule, MatDialogModule],
  template: `
    <h2 mat-dialog-title>{{ datos.titulo }}</h2>
    <mat-dialog-content>{{ datos.texto }}</mat-dialog-content>
    <mat-dialog-actions align="end">
      <button matButton type="button" [mat-dialog-close]="undefined">Cancelar <kbd>Esc</kbd></button>
      <button matButton="filled" type="button" mat-dialog-close="accion" cdkFocusInitial>{{ datos.accion }}</button>
    </mat-dialog-actions>
  `,
})
export class ConfirmacionComponent {
  protected readonly datos = inject<DatosConfirmacion>(MAT_DIALOG_DATA);
}
