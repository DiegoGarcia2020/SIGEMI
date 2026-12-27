export type NombreRol = 'ADMINISTRADOR' | 'CAJERO';

export interface LoginRequest {
  nombreUsuario: string;
  contrasena: string;
}

export interface SesionDTO {
  idUsuario: number;
  nombreCompleto: string;
  rol: NombreRol;
}
