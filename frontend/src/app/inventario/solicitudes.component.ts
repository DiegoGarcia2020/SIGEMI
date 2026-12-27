import { Component, ElementRef, OnInit, inject, signal, viewChild } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { finalize } from 'rxjs';
import { AuthService } from '../acceso/auth.service';
import { mensajeDeError } from '../compartido/errores';
import { InventarioApiService } from './inventario-api.service';
import { SolicitudDTO } from './inventario.dto';

/** Productos que piden los clientes y no hay (RF-15). El cajero solo anota; el administrador también los atiende. */
@Component({
  selector: 'app-solicitudes',
  imports: [DatePipe, MatButtonModule, MatFormFieldModule, MatInputModule, ReactiveFormsModule],
  templateUrl: './solicitudes.component.html',
  styleUrl: './solicitudes.component.scss',
})
export class SolicitudesComponent implements OnInit {
  private readonly inventarioApi = inject(InventarioApiService);
  private readonly campo = viewChild.required<ElementRef<HTMLInputElement>>('campoDescripcion');

  protected readonly esAdministrador = inject(AuthService).esAdministrador();
  protected readonly formulario = new FormGroup({ descripcion: new FormControl('', { nonNullable: true }) });
  /** undefined mientras se cargan por primera vez. */
  protected readonly solicitudes = signal<SolicitudDTO[] | undefined>(undefined);
  protected readonly mensaje = signal('');
  protected readonly errorCarga = signal('');
  protected readonly errorAccion = signal('');
  protected readonly guardando = signal(false);

  ngOnInit(): void {
    this.cargar();
  }

  /** La lista solo la puede ver el administrador. */
  cargar(): void {
    if (!this.esAdministrador) {
      return;
    }
    this.errorCarga.set('');
    this.inventarioApi.listarSolicitudes().subscribe({
      next: (solicitudes) => this.solicitudes.set(solicitudes),
      error: (error: unknown) => this.errorCarga.set(mensajeDeError(error)),
    });
  }

  anotar(): void {
    const descripcionProducto = this.formulario.controls.descripcion.value.trim();
    this.limpiarMensajes();
    if (!descripcionProducto) {
      this.errorAccion.set('Escribe el producto que pidió el cliente');
      return;
    }
    if (this.guardando()) {
      return;
    }
    this.guardando.set(true);
    this.inventarioApi
      .anotarSolicitud({ descripcionProducto, idProducto: null })
      .pipe(finalize(() => this.guardando.set(false)))
      .subscribe({
        next: ({ descripcionProducto: nombre, numeroSolicitudes: veces }) => {
          this.mensaje.set(`Anotado: ${nombre}. Lo han pedido ${veces} ${veces === 1 ? 'vez' : 'veces'}`);
          this.formulario.reset();
          this.campo().nativeElement.focus();
          this.cargar();
        },
        error: (error: unknown) => this.errorAccion.set(mensajeDeError(error)),
      });
  }

  /** Sale de la lista. Si lo vuelven a pedir, empieza otra cuenta. */
  atender(solicitud: SolicitudDTO): void {
    this.limpiarMensajes();
    this.inventarioApi.atenderSolicitud(solicitud.idSolicitud).subscribe({
      next: () => {
        this.mensaje.set(`Se quitó de la lista: ${solicitud.descripcionProducto}`);
        this.cargar();
      },
      error: (error: unknown) => this.errorAccion.set(mensajeDeError(error)),
    });
  }

  private limpiarMensajes(): void {
    this.mensaje.set('');
    this.errorAccion.set('');
  }
}
