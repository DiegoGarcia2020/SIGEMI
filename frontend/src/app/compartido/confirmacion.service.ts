import { Injectable, inject } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { Observable } from 'rxjs';
import { ConfirmacionComponent, DatosConfirmacion, RespuestaConfirmacion } from './confirmacion.component';
import { MotivoComponent } from './motivo.component';

@Injectable({ providedIn: 'root' })
export class ConfirmacionService {
  private readonly dialogos = inject(MatDialog);

  /** Emite el botón elegido, o undefined si se canceló. */
  preguntar(datos: DatosConfirmacion): Observable<RespuestaConfirmacion> {
    return this.dialogos
      .open<ConfirmacionComponent, DatosConfirmacion, RespuestaConfirmacion>(ConfirmacionComponent, {
        data: datos,
        width: '660px',
        maxWidth: '92vw',
      })
      .afterClosed();
  }

  /** Confirma una anulación. Emite el motivo escrito, o undefined si se canceló. */
  pedirMotivo(datos: DatosConfirmacion): Observable<string | undefined> {
    return this.dialogos
      .open<MotivoComponent, DatosConfirmacion, string>(MotivoComponent, {
        data: datos,
        width: '660px',
        maxWidth: '92vw',
      })
      .afterClosed();
  }
}
