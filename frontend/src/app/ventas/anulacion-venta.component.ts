import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { RouterLink } from '@angular/router';
import { finalize, of, switchMap, tap } from 'rxjs';
import { CajaApiService } from '../caja/caja-api.service';
import { CajaDTO } from '../caja/caja.dto';
import { ConfirmacionService } from '../compartido/confirmacion.service';
import { aCentavos, formatearDinero } from '../compartido/dinero';
import { mensajeDeError } from '../compartido/errores';
import { VentaApiService } from './venta-api.service';
import { TicketDTO, VentaDTO } from './venta.dto';

/** Ventas de la caja abierta, para anular una con motivo (RF-21). */
@Component({
  selector: 'app-anulacion-venta',
  imports: [CurrencyPipe, DatePipe, MatButtonModule, RouterLink],
  templateUrl: './anulacion-venta.component.html',
})
export class AnulacionVentaComponent implements OnInit {
  private readonly cajaApi = inject(CajaApiService);
  private readonly ventaApi = inject(VentaApiService);
  private readonly confirmacion = inject(ConfirmacionService);

  /** undefined mientras se consulta; null si no hay una caja abierta. */
  protected readonly caja = signal<CajaDTO | null | undefined>(undefined);
  protected readonly ventas = signal<VentaDTO[]>([]);
  protected readonly mensaje = signal('');
  /** No se pudo cargar la lista. */
  protected readonly errorCarga = signal('');
  /** No se pudo anular; la lista sigue en pantalla. */
  protected readonly errorAnulacion = signal('');
  protected readonly guardando = signal(false);

  ngOnInit(): void {
    this.cargarVentasDeCaja();
  }

  cargarVentasDeCaja(): void {
    this.errorCarga.set('');
    this.cajaApi
      .consultarAbierta()
      .pipe(
        switchMap((caja) =>
          (caja ? this.ventaApi.listarDeCaja(caja.idCaja) : of([])).pipe(
            tap((ventas) => {
              this.ventas.set(ventas);
              this.caja.set(caja);
            }),
          ),
        ),
      )
      .subscribe({ error: (error: unknown) => this.errorCarga.set(mensajeDeError(error)) });
  }

  /** Muestra los productos de la venta, para no anular otra, y pide el motivo. */
  anular(venta: VentaDTO): void {
    this.limpiarMensajes();
    this.ventaApi
      .obtenerTicket(venta.idVenta)
      .pipe(
        switchMap((ticket) =>
          this.confirmacion.pedirMotivo({
            titulo: `¿Anular la venta ${venta.idVenta}?`,
            texto: this.describir(venta, ticket),
            accion: 'Anular venta',
          }),
        ),
      )
      .subscribe({
        next: (motivo) => {
          if (motivo) {
            this.enviarAnulacion(venta, motivo);
          }
        },
        error: (error: unknown) => this.errorAnulacion.set(mensajeDeError(error)),
      });
  }

  private describir(venta: VentaDTO, ticket: TicketDTO): string {
    const productos = ticket.lineas.map((linea) => `${linea.cantidad} × ${linea.nombreProducto}`).join(', ');
    const dinero = formatearDinero(aCentavos(venta.totalVenta));
    const devolucion =
      venta.formaPago === 'EFECTIVO' ? `Devuelve ${dinero} al cliente.` : `Se pagó por transferencia: ${dinero}.`;
    return `${productos}. ${devolucion} Los productos vuelven al stock.`;
  }

  private enviarAnulacion(venta: VentaDTO, motivo: string): void {
    this.guardando.set(true);
    this.ventaApi
      .anular(venta.idVenta, motivo)
      .pipe(finalize(() => this.guardando.set(false)))
      .subscribe({
        next: () => {
          this.mensaje.set(`Se anuló la venta ${venta.idVenta}`);
          this.cargarVentasDeCaja();
        },
        error: (error: unknown) => this.errorAnulacion.set(mensajeDeError(error)),
      });
  }

  private limpiarMensajes(): void {
    this.mensaje.set('');
    this.errorAnulacion.set('');
  }
}
