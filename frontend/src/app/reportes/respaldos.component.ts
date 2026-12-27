import { DatePipe, DecimalPipe, formatDate } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { Router } from '@angular/router';
import { catchError, filter, finalize, of, switchMap } from 'rxjs';
import { AuthService } from '../acceso/auth.service';
import { ConfirmacionService } from '../compartido/confirmacion.service';
import { mensajeDeError, sinRespuesta } from '../compartido/errores';
import { RespaldoDTO } from './reporte.dto';
import { RespaldoApiService } from './respaldo-api.service';

/** Generar respaldos (RF-28) y restaurar uno, con dos confirmaciones (RF-29). */
@Component({
  selector: 'app-respaldos',
  imports: [DatePipe, DecimalPipe, MatButtonModule],
  templateUrl: './respaldos.component.html',
})
export class RespaldosComponent implements OnInit {
  private readonly respaldoApi = inject(RespaldoApiService);
  private readonly authService = inject(AuthService);
  private readonly confirmacion = inject(ConfirmacionService);
  private readonly router = inject(Router);

  /** undefined mientras se cargan por primera vez. */
  protected readonly respaldos = signal<RespaldoDTO[] | undefined>(undefined);
  protected readonly mensaje = signal('');
  protected readonly errorCarga = signal('');
  protected readonly errorAccion = signal('');
  protected readonly generando = signal(false);
  protected readonly restaurando = signal(false);

  ngOnInit(): void {
    this.cargar();
  }

  cargar(): void {
    this.errorCarga.set('');
    this.respaldoApi.listar().subscribe({
      next: (respaldos) => this.respaldos.set(respaldos),
      error: (error: unknown) => this.errorCarga.set(mensajeDeError(error)),
    });
  }

  generar(): void {
    this.limpiarMensajes();
    this.generando.set(true);
    this.respaldoApi
      .generar()
      .pipe(finalize(() => this.generando.set(false)))
      .subscribe({
        next: (respaldo) => {
          const usb = respaldo.copiaEnUsb ? ' También quedó en la memoria USB' : ' No hay copia en la memoria USB';
          this.mensaje.set(`Se guardó el respaldo.${usb}`);
          this.cargar();
        },
        error: (error: unknown) => this.errorAccion.set(mensajeDeError(error)),
      });
  }

  /** Dos confirmaciones seguidas; cancelar cualquiera detiene todo (A13, E46). */
  restaurar(respaldo: RespaldoDTO): void {
    const fecha = formatDate(respaldo.fecha, 'dd/MM/yyyy, HH:mm', 'es-EC');
    this.limpiarMensajes();
    this.confirmacion
      .preguntar({
        titulo: `¿Restaurar el respaldo del ${fecha}?`,
        texto: 'Todos los datos vuelven a como estaban en ese momento: ventas, stock, cajas, precios y usuarios.',
        accion: 'Continuar',
      })
      .pipe(
        filter((respuesta) => respuesta === 'accion'),
        switchMap(() =>
          this.confirmacion.preguntar({
            titulo: 'Se perderán los datos posteriores',
            texto: `Lo registrado después del ${fecha} ya no estará en el sistema. Antes se guarda un respaldo de ahora.`,
            accion: 'Restaurar respaldo',
          }),
        ),
        filter((respuesta) => respuesta === 'accion'),
      )
      .subscribe(() => this.enviarRestauracion(respaldo));
  }

  /** Mientras se restaura no se puede salir de la pantalla. */
  puedeSalir(): boolean {
    return !this.restaurando();
  }

  private enviarRestauracion(respaldo: RespaldoDTO): void {
    this.restaurando.set(true);
    this.respaldoApi.restaurar(respaldo.nombreArchivo).subscribe({
      next: () => this.volverAEntrar(),
      error: (error: unknown) => {
        this.restaurando.set(false);
        this.errorAccion.set(
          sinRespuesta(error)
            ? 'Se perdió la conexión y no se sabe si terminó. Vuelve a entrar y revisa los datos'
            : mensajeDeError(error),
        );
        this.cargar();
      },
    });
  }

  /** El servidor cerró todas las sesiones, porque los usuarios pueden ser otros. */
  private volverAEntrar(): void {
    this.authService
      .cerrarSesion()
      .pipe(catchError(() => of(null)))
      .subscribe(() => {
        this.restaurando.set(false);
        this.authService.descartarSesion();
        void this.router.navigate(['/login'], { queryParams: { restaurado: 1 } });
      });
  }

  private limpiarMensajes(): void {
    this.mensaje.set('');
    this.errorAccion.set('');
  }
}
