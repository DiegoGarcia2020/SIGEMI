import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import {
  AperturaPaqueteRequest,
  IngresoDTO,
  IngresoRequest,
  MovimientoDTO,
  MovimientoRequest,
  ProveedorDTO,
  SolicitudDTO,
  SolicitudRequest,
  StockBajoDTO,
} from './inventario.dto';

@Injectable({ providedIn: 'root' })
export class InventarioApiService {
  private readonly http = inject(HttpClient);

  /** Solo los proveedores activos. */
  listarProveedores(): Observable<ProveedorDTO[]> {
    return this.http.get<ProveedorDTO[]>('/api/proveedores');
  }

  /** Crea el proveedor si el id es nulo; si no, lo actualiza (RF-09). */
  guardarProveedor(id: number | null, datos: ProveedorDTO): Observable<ProveedorDTO> {
    return id === null
      ? this.http.post<ProveedorDTO>('/api/proveedores', datos)
      : this.http.put<ProveedorDTO>(`/api/proveedores/${id}`, datos);
  }

  desactivarProveedor(id: number): Observable<void> {
    return this.http.delete<void>(`/api/proveedores/${id}`);
  }

  /** Ingresos de un período con los dos días incluidos. Las fechas van como AAAA-MM-DD. */
  listarIngresos(desde: string, hasta: string): Observable<IngresoDTO[]> {
    return this.http.get<IngresoDTO[]>('/api/ingresos', { params: { desde, hasta } });
  }

  /** Suma el stock y reemplaza el costo de cada producto (RF-10). */
  registrarIngreso(datos: IngresoRequest): Observable<IngresoDTO> {
    return this.http.post<IngresoDTO>('/api/ingresos', datos);
  }

  /** Resta el stock que sumó y corrige el costo (RF-11). */
  anularIngreso(id: number, motivo: string): Observable<IngresoDTO> {
    return this.http.post<IngresoDTO>(`/api/ingresos/${id}/anulacion`, { motivo });
  }

  registrarMovimiento(datos: MovimientoRequest): Observable<MovimientoDTO> {
    return this.http.post<MovimientoDTO>('/api/movimientos', datos);
  }

  /** Resta paquetes y suma sus unidades al producto suelto (RF-13). */
  abrirPaquete(datos: AperturaPaqueteRequest): Observable<MovimientoDTO[]> {
    return this.http.post<MovimientoDTO[]>('/api/movimientos/apertura-paquete', datos);
  }

  /** Anota un producto que pidió un cliente; si ya está pendiente, suma un pedido (RF-15). */
  anotarSolicitud(datos: SolicitudRequest): Observable<SolicitudDTO> {
    return this.http.post<SolicitudDTO>('/api/solicitudes', datos);
  }

  /** La quita de la lista de pendientes. */
  atenderSolicitud(id: number): Observable<void> {
    return this.http.put<void>(`/api/solicitudes/${id}/atendida`, null);
  }

  listarSolicitudes(): Observable<SolicitudDTO[]> {
    return this.http.get<SolicitudDTO[]>('/api/solicitudes');
  }

  listarStockBajo(): Observable<StockBajoDTO[]> {
    return this.http.get<StockBajoDTO[]>('/api/movimientos/stock-bajo');
  }
}
