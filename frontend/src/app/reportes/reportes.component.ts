import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, OnDestroy, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { Subscription, finalize } from 'rxjs';
import { guardarArchivo } from '../compartido/archivos';
import { mensajeDeError } from '../compartido/errores';
import { hoy, primerDiaDelMes, revisarPeriodo } from '../compartido/fechas';
import { ReporteApiService } from './reporte-api.service';
import { ReporteInventarioDTO, TipoReporte } from './reporte.dto';

interface PdfAbierto {
  archivo: Blob;
  nombre: string;
  /** Dirección temporal del archivo dentro del navegador. */
  direccion: string;
  /** La misma dirección, aceptada por Angular para el recuadro. */
  segura: SafeResourceUrl;
}

/** Reportes en pantalla y PDF (RF-25 a RF-27) y bajas (RF-12). */
@Component({
  selector: 'app-reportes',
  imports: [
    CurrencyPipe,
    DatePipe,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    ReactiveFormsModule,
  ],
  templateUrl: './reportes.component.html',
  styleUrl: './reportes.component.scss',
})
export class ReportesComponent implements OnDestroy {
  private readonly reporteApi = inject(ReporteApiService);
  private readonly sanitizer = inject(DomSanitizer);
  private consulta?: Subscription;

  protected readonly tipos: { valor: TipoReporte; nombre: string }[] = [
    { valor: 'ventas', nombre: 'Ventas y ganancia' },
    { valor: 'mas-vendidos', nombre: 'Productos más vendidos' },
    { valor: 'inventario', nombre: 'Inventario de hoy' },
    { valor: 'bajas', nombre: 'Bajas de productos' },
  ];
  protected readonly hoy = hoy();
  protected readonly formulario = new FormGroup({
    tipo: new FormControl<TipoReporte>('ventas', { nonNullable: true }),
    desde: new FormControl(primerDiaDelMes(), { nonNullable: true }),
    hasta: new FormControl(this.hoy, { nonNullable: true }),
  });
  protected readonly tipo = toSignal(this.formulario.controls.tipo.valueChanges, { initialValue: 'ventas' });
  protected readonly inventario = signal<ReporteInventarioDTO | null>(null);
  protected readonly pdf = signal<PdfAbierto | null>(null);
  protected readonly cargando = signal(false);
  protected readonly mensajeError = signal('');

  constructor() {
    // Lo que se ve siempre corresponde a lo que está elegido.
    this.formulario.valueChanges.pipe(takeUntilDestroyed()).subscribe(() => {
      this.limpiar();
      if (this.formulario.controls.tipo.value === 'inventario') {
        this.cargarInventario();
      }
    });
  }

  ngOnDestroy(): void {
    this.limpiar();
  }

  cargarInventario(): void {
    this.cargando.set(true);
    this.consulta = this.reporteApi
      .obtenerInventario()
      .pipe(finalize(() => this.cargando.set(false)))
      .subscribe({
        next: (inventario) => this.inventario.set(inventario),
        error: (error: unknown) => this.mensajeError.set(mensajeDeError(error)),
      });
  }

  /** Pide el PDF y lo muestra en la pantalla (A11, 11.6). */
  descargar(): void {
    const { tipo, desde, hasta } = this.formulario.getRawValue();
    const problema = tipo === 'inventario' ? '' : revisarPeriodo(desde, hasta);
    this.limpiar();
    this.mensajeError.set(problema);
    if (problema) {
      return;
    }
    const nombre = tipo === 'inventario' ? `inventario-${hoy()}.pdf` : `${tipo}-${desde}-a-${hasta}.pdf`;
    this.cargando.set(true);
    this.consulta = this.reporteApi
      .descargarReporte(tipo, desde, hasta)
      .pipe(finalize(() => this.cargando.set(false)))
      .subscribe({
        next: (archivo) => this.mostrar(archivo, nombre),
        error: (error: unknown) => this.mensajeError.set(mensajeDeError(error)),
      });
  }

  guardar(pdf: PdfAbierto): void {
    guardarArchivo(pdf.archivo, pdf.nombre);
  }

  private mostrar(archivo: Blob, nombre: string): void {
    const direccion = URL.createObjectURL(archivo);
    // Angular bloquea las direcciones de un iframe; esta es segura porque la creó esta pantalla.
    // Lo que va después de # le pide al visor ocultar las miniaturas y usar todo el ancho.
    const segura = this.sanitizer.bypassSecurityTrustResourceUrl(`${direccion}#navpanes=0&view=FitH`);
    this.pdf.set({ archivo, nombre, direccion, segura });
  }

  private limpiar(): void {
    this.consulta?.unsubscribe();
    const pdf = this.pdf();
    if (pdf) {
      URL.revokeObjectURL(pdf.direccion);
    }
    this.pdf.set(null);
    this.inventario.set(null);
    this.mensajeError.set('');
  }
}
