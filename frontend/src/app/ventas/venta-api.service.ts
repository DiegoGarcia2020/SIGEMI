import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { TicketDTO, VentaDTO, VentaRequest } from './venta.dto';

@Injectable({ providedIn: 'root' })
export class VentaApiService {
  private readonly http = inject(HttpClient);

  /** Registra la venta (RF-19). El servidor vuelve a validar el stock y el pago. */
  confirmar(datos: VentaRequest): Observable<VentaDTO> {
    return this.http.post<VentaDTO>('/api/ventas', datos);
  }

  obtenerTicket(id: number): Observable<TicketDTO> {
    return this.http.get<TicketDTO>(`/api/ventas/${id}/ticket`);
  }

  /** Anula la venta y repone el stock. Solo ventas de la caja abierta (RF-21). */
  anular(id: number, motivo: string): Observable<VentaDTO> {
    return this.http.post<VentaDTO>(`/api/ventas/${id}/anulacion`, { motivo });
  }

  /** De la más reciente a la más antigua, también las anuladas. */
  listarDeCaja(idCaja: number): Observable<VentaDTO[]> {
    return this.http.get<VentaDTO[]>('/api/ventas', { params: { caja: idCaja } });
  }
}
