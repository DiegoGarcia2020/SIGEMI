import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { CajaDTO, CierreCajaDTO } from './caja.dto';

@Injectable({ providedIn: 'root' })
export class CajaApiService {
  private readonly http = inject(HttpClient);

  abrir(montoInicial: number): Observable<CajaDTO> {
    return this.http.post<CajaDTO>('/api/caja/apertura', { montoInicial });
  }

  /** Emite null si no hay una caja abierta (204). */
  consultarAbierta(): Observable<CajaDTO | null> {
    return this.http.get<CajaDTO | null>('/api/caja/abierta');
  }

  cerrar(efectivoContado: number): Observable<CierreCajaDTO> {
    return this.http.post<CierreCajaDTO>('/api/caja/cierre', { efectivoContado });
  }

  descargarComprobante(idCaja: number): Observable<Blob> {
    return this.http.get(`/api/caja/${idCaja}/comprobante`, { responseType: 'blob' });
  }
}
