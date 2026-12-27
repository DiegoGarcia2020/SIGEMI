import { HttpClient } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { LoginRequest, SesionDTO } from './sesion.dto';

/** Sesión del usuario (AR-1). La sesión real vive en el servidor; aquí solo se guarda quién es. */
@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly sesionActual = signal<SesionDTO | null>(null);

  readonly sesion = this.sesionActual.asReadonly();

  iniciarSesion(datos: LoginRequest): Observable<SesionDTO> {
    return this.http.post<SesionDTO>('/api/auth/login', datos).pipe(tap((sesion) => this.sesionActual.set(sesion)));
  }

  cerrarSesion(): Observable<void> {
    return this.http.post<void>('/api/auth/logout', null).pipe(tap(() => this.descartarSesion()));
  }

  /** Emite null si no hay sesión (204). La respuesta trae la cookie XSRF-TOKEN que pide el inicio de sesión. */
  consultarSesion(): Observable<SesionDTO | null> {
    return this.http.get<SesionDTO | null>('/api/auth/sesion').pipe(tap((sesion) => this.sesionActual.set(sesion)));
  }

  descartarSesion(): void {
    this.sesionActual.set(null);
  }

  esAdministrador(): boolean {
    return this.sesion()?.rol === 'ADMINISTRADOR';
  }

  /** El administrador entra al panel (RF-24) y el cajero, a la venta. */
  rutaInicial(): string {
    return this.esAdministrador() ? '/panel' : '/venta';
  }
}
