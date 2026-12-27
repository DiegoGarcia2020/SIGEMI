import { CurrencyPipe, DecimalPipe, formatDate } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { Subscription, finalize, forkJoin } from 'rxjs';
import { mensajeDeError } from '../compartido/errores';
import { InventarioApiService } from '../inventario/inventario-api.service';
import { SolicitudDTO, StockBajoDTO } from '../inventario/inventario.dto';
import { ReporteApiService } from './reporte-api.service';
import { PanelDTO } from './reporte.dto';

/** Resumen del día para el administrador (RF-14, RF-24). */
@Component({
  selector: 'app-panel',
  imports: [CurrencyPipe, DecimalPipe, MatButtonModule, MatFormFieldModule, MatInputModule, ReactiveFormsModule],
  templateUrl: './panel.component.html',
  styleUrl: './panel.component.scss',
})
export class PanelComponent implements OnInit {
  private readonly reporteApi = inject(ReporteApiService);
  private readonly inventarioApi = inject(InventarioApiService);
  private carga?: Subscription;

  protected readonly hoy = formatDate(new Date(), 'yyyy-MM-dd', 'es-EC');
  protected readonly fecha = new FormControl(this.hoy, { nonNullable: true });
  protected readonly panel = signal<PanelDTO | null>(null);
  protected readonly stockBajo = signal<StockBajoDTO[]>([]);
  protected readonly solicitudes = signal<SolicitudDTO[]>([]);
  protected readonly cargando = signal(false);
  protected readonly mensajeError = signal('');

  ngOnInit(): void {
    this.cargar();
  }

  cargar(): void {
    if (!this.fecha.value) {
      return;
    }
    // Si se cambia la fecha antes de recibir la respuesta anterior, esa ya no interesa.
    this.carga?.unsubscribe();
    this.mensajeError.set('');
    this.cargando.set(true);
    this.carga = forkJoin({
      panel: this.reporteApi.obtenerPanel(this.fecha.value),
      stockBajo: this.inventarioApi.listarStockBajo(),
      solicitudes: this.inventarioApi.listarSolicitudes(),
    })
      .pipe(finalize(() => this.cargando.set(false)))
      .subscribe({
        next: ({ panel, stockBajo, solicitudes }) => {
          this.panel.set(panel);
          this.stockBajo.set(stockBajo);
          this.solicitudes.set(solicitudes);
        },
        error: (error: unknown) => {
          this.panel.set(null);
          this.mensajeError.set(mensajeDeError(error));
        },
      });
  }
}
