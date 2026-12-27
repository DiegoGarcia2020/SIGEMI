import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ActualizacionUsuarioRequest, UsuarioDTO, UsuarioRequest } from './usuario.dto';

@Injectable({ providedIn: 'root' })
export class UsuarioApiService {
  private readonly http = inject(HttpClient);

  /** Todos los usuarios, también los desactivados. */
  listar(): Observable<UsuarioDTO[]> {
    return this.http.get<UsuarioDTO[]>('/api/usuarios');
  }

  crear(datos: UsuarioRequest): Observable<UsuarioDTO> {
    return this.http.post<UsuarioDTO>('/api/usuarios', datos);
  }

  /** Si cambia el rol, el servidor cierra las sesiones de ese usuario. */
  actualizar(id: number, datos: ActualizacionUsuarioRequest): Observable<UsuarioDTO> {
    return this.http.put<UsuarioDTO>(`/api/usuarios/${id}`, datos);
  }

  /** El servidor cierra las sesiones de ese usuario: debe entrar con la contraseña nueva. */
  cambiarContrasena(id: number, contrasenaNueva: string): Observable<void> {
    return this.http.put<void>(`/api/usuarios/${id}/contrasena`, { contrasenaNueva });
  }

  desactivar(id: number): Observable<void> {
    return this.http.delete<void>(`/api/usuarios/${id}`);
  }
}
