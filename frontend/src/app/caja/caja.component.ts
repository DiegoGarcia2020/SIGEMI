import { CurrencyPipe, DatePipe, NgTemplateOutlet } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { AuthService } from '../acceso/auth.service';
import { guardarArchivo } from '../compartido/archivos';
import { ConfirmacionService } from '../compartido/confirmacion.service';
import { aCentavos, aDolares, formatearDinero, leerCentavos } from '../compartido/dinero';
import { mensajeDeError } from '../compartido/errores';
import { RespaldoApiService } from '../reportes/respaldo-api.service';
import { CajaApiService } from './caja-api.service';
import { avisoCajaPendiente } from './caja-pendiente';
import { CajaDTO, CierreCajaDTO } from './caja.dto';

/** Abrir la caja (administrador y cajero) y cerrarla (solo administrador). RF-22 y RF-23. */
@Component({
  selector: 'app-caja',
  imports: [
    CurrencyPipe,
    DatePipe,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    NgTemplateOutlet,
    ReactiveFormsModule,
    RouterLink,
  ],
  templateUrl: './caja.component.html',
  styleUrl: './caja.component.scss',
})
export class CajaComponent implements OnInit {
  private readonly authService = inject(AuthService);
  private readonly cajaApi = inject(CajaApiService);
  private readonly respaldoApi = inject(RespaldoApiService);
  private readonly confirmacion = inject(ConfirmacionService);

  protected readonly apertura = new FormGroup({ montoInicial: new FormControl('', { nonNullable: true }) });
  protected readonly conteo = new FormGroup({ efectivoContado: new FormControl('', { nonNullable: true }) });

  /** undefined mientras se consulta; null si no hay una caja abierta. */
  protected readonly caja = signal<CajaDTO | null | undefined>(undefined);
  protected readonly cierre = signal<CierreCajaDTO | null>(null);
  protected readonly mensajeError = signal('');
  protected readonly avisoRespaldo = signal('');
  protected readonly guardando = signal(false);
  protected readonly esAdministrador = this.authService.esAdministrador();

  private readonly contado = toSignal(this.conteo.controls.efectivoContado.valueChanges, { initialValue: '' });

  protected readonly cajaPendiente = computed(() => avisoCajaPendiente(this.caja()));
  protected readonly ventasEfectivo = computed(() => {
    const caja = this.caja();
    return caja ? aDolares(aCentavos(caja.efectivoAcumulado) - aCentavos(caja.montoInicial)) : 0;
  });
  /** Contado menos esperado, en dólares; null si todavía no se escribe un monto. */
  protected readonly diferencia = computed(() => {
    const caja = this.caja();
    const contado = leerCentavos(this.contado());
    return caja && contado !== null ? aDolares(contado - aCentavos(caja.efectivoAcumulado)) : null;
  });

  ngOnInit(): void {
    this.cargar();
  }

  cargar(): void {
    this.mensajeError.set('');
    this.cajaApi.consultarAbierta().subscribe({
      next: (caja) => this.caja.set(caja),
      error: (error: unknown) => this.mensajeError.set(mensajeDeError(error)),
    });
  }

  abrirCaja(): void {
    const monto = leerCentavos(this.apertura.controls.montoInicial.value);
    if (monto === null) {
      this.mensajeError.set('Escribe el monto inicial, por ejemplo 20,00');
      return;
    }
    if (this.guardando()) {
      return;
    }
    this.empezar();
    this.cajaApi
      .abrir(aDolares(monto))
      .pipe(finalize(() => this.guardando.set(false)))
      .subscribe({
        next: (caja) => {
          this.cierre.set(null);
          this.caja.set(caja);
          this.apertura.controls.montoInicial.reset();
        },
        error: (error: unknown) => this.mensajeError.set(mensajeDeError(error)),
      });
  }

  /** Vuelve a leer la caja antes de confirmar, para mostrar la diferencia con las últimas ventas (RF-23). */
  cerrarCaja(): void {
    const contado = leerCentavos(this.conteo.controls.efectivoContado.value);
    if (contado === null) {
      this.mensajeError.set('Escribe el efectivo contado, por ejemplo 154,50');
      return;
    }
    if (this.guardando()) {
      return;
    }
    this.empezar();
    this.cajaApi
      .consultarAbierta()
      .pipe(finalize(() => this.guardando.set(false)))
      .subscribe({
        next: (caja) => {
          this.caja.set(caja);
          if (caja) {
            this.confirmarCierre(contado, contado - aCentavos(caja.efectivoAcumulado));
          }
        },
        error: (error: unknown) => this.mensajeError.set(mensajeDeError(error)),
      });
  }

  descargarComprobante(): void {
    const cierre = this.cierre();
    if (!cierre) {
      return;
    }
    this.mensajeError.set('');
    this.cajaApi.descargarComprobante(cierre.idCaja).subscribe({
      next: (pdf) => guardarArchivo(pdf, `cierre-caja-${cierre.idCaja}.pdf`),
      error: (error: unknown) => this.mensajeError.set(mensajeDeError(error)),
    });
  }

  private confirmarCierre(contado: number, diferencia: number): void {
    const resultado =
      diferencia === 0
        ? 'La caja cuadra.'
        : `${diferencia < 0 ? 'Falta' : 'Sobra'} ${formatearDinero(Math.abs(diferencia))}.`;
    this.confirmacion
      .preguntar({
        titulo: '¿Cerrar la caja?',
        texto: `${resultado} Después de cerrarla no se pueden anular sus ventas.`,
        accion: 'Cerrar caja',
      })
      .subscribe((respuesta) => {
        if (respuesta === 'accion') {
          this.enviarCierre(contado);
        }
      });
  }

  private enviarCierre(contado: number): void {
    this.empezar();
    this.cajaApi
      .cerrar(aDolares(contado))
      .pipe(finalize(() => this.guardando.set(false)))
      .subscribe({
        next: (cierre) => {
          this.cierre.set(cierre);
          this.caja.set(null);
          this.conteo.controls.efectivoContado.reset();
          this.comprobarRespaldo(cierre);
        },
        error: (error: unknown) => this.mensajeError.set(mensajeDeError(error)),
      });
  }

  /** El respaldo corre al cerrar; si no hay uno posterior al cierre, falló (RF-28; A11, C6). */
  private comprobarRespaldo(cierre: CierreCajaDTO): void {
    const aviso = 'El respaldo automático falló. Genera uno antes de apagar la computadora';
    // Los archivos guardan la fecha sin milésimas.
    const momentoCierre = Math.floor(new Date(cierre.fechaCierre).getTime() / 1000) * 1000;
    this.respaldoApi.listar().subscribe({
      next: (respaldos) => {
        const hay = respaldos.some((respaldo) => new Date(respaldo.fecha).getTime() >= momentoCierre);
        this.avisoRespaldo.set(hay ? '' : aviso);
      },
      error: () => this.avisoRespaldo.set('No se pudo comprobar el respaldo automático'),
    });
  }

  private empezar(): void {
    this.guardando.set(true);
    this.mensajeError.set('');
    this.avisoRespaldo.set('');
  }
}
