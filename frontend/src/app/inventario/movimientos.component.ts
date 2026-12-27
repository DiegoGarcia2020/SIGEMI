import { ApplicationRef, Component, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { finalize } from 'rxjs';
import { AuthService } from '../acceso/auth.service';
import { ConfirmacionService } from '../compartido/confirmacion.service';
import { mensajeDeError } from '../compartido/errores';
import { leerEntero } from '../compartido/texto';
import { BuscadorProductoComponent } from '../productos/buscador-producto.component';
import { ProductoDTO } from '../productos/producto.dto';
import { InventarioApiService } from './inventario-api.service';
import { MovimientoDTO } from './inventario.dto';

/** Dar de baja productos dañados o vencidos (RF-12, administrador) y abrir paquetes (RF-13, también el cajero). */
@Component({
  selector: 'app-movimientos',
  imports: [BuscadorProductoComponent, MatButtonModule, MatFormFieldModule, MatInputModule, ReactiveFormsModule],
  templateUrl: './movimientos.component.html',
  styleUrl: './movimientos.component.scss',
})
export class MovimientosComponent {
  private readonly inventarioApi = inject(InventarioApiService);
  private readonly confirmacion = inject(ConfirmacionService);
  private readonly aplicacion = inject(ApplicationRef);

  protected readonly esAdministrador = inject(AuthService).esAdministrador();
  protected readonly formulario = new FormGroup({
    cantidad: new FormControl('', { nonNullable: true }),
    motivo: new FormControl('', { nonNullable: true }),
  });
  protected readonly formularioPaquete = new FormGroup({ paquetes: new FormControl('1', { nonNullable: true }) });

  protected readonly productoBaja = signal<ProductoDTO | null>(null);
  protected readonly productoSuelto = signal<ProductoDTO | null>(null);
  protected readonly mensaje = signal('');
  protected readonly errorBaja = signal('');
  protected readonly errorPaquete = signal('');
  protected readonly guardando = signal(false);

  protected elegirBaja(producto: ProductoDTO | null): void {
    this.productoBaja.set(producto);
    this.formulario.reset();
    this.limpiarMensajes();
    this.enfocar(producto ? 'baja-cantidad' : 'baja-producto');
  }

  protected elegirSuelto(producto: ProductoDTO | null): void {
    this.productoSuelto.set(producto);
    this.formularioPaquete.reset();
    this.limpiarMensajes();
    this.enfocar(producto ? 'paquete-cantidad' : 'paquete-producto');
  }

  /** Una baja no se puede deshacer, por eso se confirma. */
  registrarMovimiento(): void {
    const producto = this.productoBaja();
    const cantidad = leerEntero(this.formulario.controls.cantidad.value);
    const motivo = this.formulario.controls.motivo.value.trim();
    this.limpiarMensajes();
    if (this.guardando()) {
      return;
    }
    if (!producto) {
      this.errorBaja.set('Busca y elige el producto');
      this.enfocar('baja-producto');
    } else if (!cantidad) {
      this.errorBaja.set('Escribe cuántas unidades se dan de baja');
      this.enfocar('baja-cantidad');
    } else if (cantidad > producto.stock) {
      this.errorBaja.set(`Solo hay ${contar(producto.stock, 'unidad', 'unidades')}`);
      this.enfocar('baja-cantidad');
    } else if (!motivo) {
      this.errorBaja.set('Escribe el motivo, por ejemplo: vencido');
      this.enfocar('baja-motivo');
    } else {
      this.confirmacion
        .preguntar({
          titulo: `¿Dar de baja ${contar(cantidad, 'unidad', 'unidades')} de ${producto.nombreProducto}?`,
          texto: `Quedarán ${producto.stock - cantidad} en stock. Una baja no se puede deshacer.`,
          accion: 'Dar de baja',
        })
        .subscribe((respuesta) => {
          if (respuesta === 'accion') {
            this.enviarBaja(producto, cantidad, motivo);
          }
        });
    }
  }

  abrirPaquete(): void {
    const suelto = this.productoSuelto();
    const paquetes = leerEntero(this.formularioPaquete.controls.paquetes.value);
    const quedan = suelto?.stockPaquete ?? 0;
    this.limpiarMensajes();
    if (this.guardando()) {
      return;
    }
    if (!suelto) {
      this.errorPaquete.set('Busca y elige el producto suelto');
      this.enfocar('paquete-producto');
    } else if (!paquetes) {
      this.errorPaquete.set('Escribe cuántos paquetes abres');
      this.enfocar('paquete-cantidad');
    } else if (paquetes > quedan) {
      this.errorPaquete.set(quedan ? `Solo hay ${contar(quedan, 'paquete', 'paquetes')}` : 'No quedan paquetes');
      this.enfocar('paquete-cantidad');
    } else {
      this.enviarApertura(suelto, paquetes);
    }
  }

  private enviarBaja(producto: ProductoDTO, cantidad: number, motivo: string): void {
    this.guardando.set(true);
    this.inventarioApi
      .registrarMovimiento({ idProducto: producto.idProducto, tipoMovimiento: 'BAJA', cantidad, motivo })
      .pipe(finalize(() => this.guardando.set(false)))
      .subscribe({
        next: (movimiento) => {
          this.elegirBaja(null);
          this.mensaje.set(
            `Se dio de baja ${contar(cantidad, 'unidad', 'unidades')} de ${movimiento.producto}. ` +
              `Quedan ${movimiento.stockResultante}`,
          );
        },
        error: (error: unknown) => this.errorBaja.set(mensajeDeError(error)),
      });
  }

  private enviarApertura(suelto: ProductoDTO, paquetes: number): void {
    this.guardando.set(true);
    this.inventarioApi
      .abrirPaquete({ idProductoSuelto: suelto.idProducto, paquetes })
      .pipe(finalize(() => this.guardando.set(false)))
      .subscribe({
        next: (movimientos) => {
          this.elegirSuelto(null);
          this.mensaje.set(describirApertura(movimientos));
        },
        error: (error: unknown) => this.errorPaquete.set(mensajeDeError(error)),
      });
  }

  private limpiarMensajes(): void {
    this.mensaje.set('');
    this.errorBaja.set('');
    this.errorPaquete.set('');
  }

  /** Dibuja la pantalla y enfoca, para seguir con el teclado. */
  private enfocar(campo: string): void {
    this.aplicacion.tick();
    document.getElementById(campo)?.focus();
  }
}

function describirApertura(movimientos: MovimientoDTO[]): string {
  return movimientos
    .map((movimiento) => `Ahora hay ${movimiento.stockResultante} de ${movimiento.producto}`)
    .join('. ');
}

function contar(cantidad: number, uno: string, varios: string): string {
  return `${cantidad} ${cantidad === 1 ? uno : varios}`;
}
