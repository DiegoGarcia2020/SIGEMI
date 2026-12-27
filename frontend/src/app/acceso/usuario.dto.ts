import { NombreRol } from './sesion.dto';

export interface UsuarioDTO {
  idUsuario: number;
  nombreUsuario: string;
  nombreCompleto: string;
  rol: NombreRol;
  activo: boolean;
  /** Nulo si todavía no ha entrado. */
  ultimoAcceso: string | null;
}

/** No lleva la contraseña: se cambia aparte. */
export interface ActualizacionUsuarioRequest {
  nombreUsuario: string;
  nombreCompleto: string;
  rol: NombreRol;
}

export interface UsuarioRequest extends ActualizacionUsuarioRequest {
  contrasena: string;
}
