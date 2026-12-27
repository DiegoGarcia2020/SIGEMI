import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { PanelDTO, ReporteInventarioDTO, TipoReporte } from './reporte.dto';

@Injectable({ providedIn: 'root' })
export class ReporteApiService {
  private readonly http = inject(HttpClient);

  /** Resumen de un día (RF-24). La fecha va como AAAA-MM-DD. */
  obtenerPanel(fecha: string): Observable<PanelDTO> {
    return this.http.get<PanelDTO>('/api/panel', { params: { fecha } });
  }

  /** Inventario de este momento, para verlo en pantalla (RF-27). */
  obtenerInventario(): Observable<ReporteInventarioDTO> {
    return this.http.get<ReporteInventarioDTO>('/api/reportes/inventario');
  }

  /** Reporte en PDF (RF-25 a RF-27, RF-12). El inventario es el actual: no usa las fechas. */
  descargarReporte(tipo: TipoReporte, desde: string, hasta: string): Observable<Blob> {
    return tipo === 'inventario'
      ? this.http.get('/api/reportes/inventario/pdf', { responseType: 'blob' })
      : this.http.get(`/api/reportes/${tipo}`, { params: { desde, hasta }, responseType: 'blob' });
  }
}
