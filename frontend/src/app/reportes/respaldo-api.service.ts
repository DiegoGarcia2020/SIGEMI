import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { RespaldoDTO } from './reporte.dto';

@Injectable({ providedIn: 'root' })
export class RespaldoApiService {
  private readonly http = inject(HttpClient);

  generar(): Observable<RespaldoDTO> {
    return this.http.post<RespaldoDTO>('/api/respaldos', null);
  }

  /** Reemplaza todos los datos y cierra todas las sesiones (RF-29). */
  restaurar(nombre: string): Observable<void> {
    return this.http.post<void>(`/api/respaldos/${encodeURIComponent(nombre)}/restauracion`, null);
  }

  listar(): Observable<RespaldoDTO[]> {
    return this.http.get<RespaldoDTO[]>('/api/respaldos');
  }
}
