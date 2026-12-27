import { Component, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { DatosConfirmacion } from './confirmacion.component';

/** El cuadro de confirmación con un campo más: el motivo para anular (RF-11, RF-21). */
@Component({
  selector: 'app-motivo',
  imports: [MatButtonModule, MatDialogModule, MatFormFieldModule, MatInputModule, ReactiveFormsModule],
  template: `
    <h2 mat-dialog-title>{{ datos.titulo }}</h2>
    <form [formGroup]="formulario" (ngSubmit)="confirmar()">
      <mat-dialog-content>
        <p>{{ datos.texto }}</p>
        <mat-form-field class="ancho" appearance="outline" subscriptSizing="dynamic">
          <mat-label>Motivo</mat-label>
          <input matInput formControlName="motivo" maxlength="200" autocomplete="off" cdkFocusInitial />
        </mat-form-field>
        <p class="error" role="alert">{{ mensajeError() }}</p>
      </mat-dialog-content>
      <mat-dialog-actions align="end">
        <button matButton type="button" mat-dialog-close>Cancelar <kbd>Esc</kbd></button>
        <button matButton="filled" type="submit">{{ datos.accion }}</button>
      </mat-dialog-actions>
    </form>
  `,
})
export class MotivoComponent {
  private readonly cuadro = inject<MatDialogRef<MotivoComponent, string>>(MatDialogRef);
  protected readonly datos = inject<DatosConfirmacion>(MAT_DIALOG_DATA);
  protected readonly formulario = new FormGroup({ motivo: new FormControl('', { nonNullable: true }) });
  protected readonly mensajeError = signal('');

  protected confirmar(): void {
    const motivo = this.formulario.controls.motivo.value.trim();
    if (motivo) {
      this.cuadro.close(motivo);
    } else {
      this.mensajeError.set('Escribe el motivo de la anulación');
    }
  }
}
