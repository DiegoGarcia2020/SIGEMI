import { Component, computed, inject, signal, viewChild } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { Observable, firstValueFrom } from 'rxjs';
import { AuthService } from '../acceso/auth.service';
import { NombreRol } from '../acceso/sesion.dto';
import { mensajeDeError } from './errores';

interface OpcionMenu {
  ruta: string;
  nombre: string;
  roles: NombreRol[];
}

// En el orden definido para el menú.
const OPCIONES: OpcionMenu[] = [
  { ruta: '/panel', nombre: 'Panel del día', roles: ['ADMINISTRADOR'] },
  { ruta: '/venta', nombre: 'Vender', roles: ['ADMINISTRADOR', 'CAJERO'] },
  { ruta: '/ventas', nombre: 'Ventas', roles: ['ADMINISTRADOR'] },
  { ruta: '/caja', nombre: 'Caja', roles: ['ADMINISTRADOR', 'CAJERO'] },
  { ruta: '/productos', nombre: 'Productos', roles: ['ADMINISTRADOR', 'CAJERO'] },
  { ruta: '/ingresos', nombre: 'Ingresos', roles: ['ADMINISTRADOR'] },
  { ruta: '/movimientos', nombre: 'Bajas y paquetes', roles: ['ADMINISTRADOR'] },
  { ruta: '/movimientos', nombre: 'Abrir paquetes', roles: ['CAJERO'] },
  { ruta: '/solicitudes', nombre: 'Solicitados', roles: ['ADMINISTRADOR', 'CAJERO'] },
  { ruta: '/proveedores', nombre: 'Proveedores', roles: ['ADMINISTRADOR'] },
  { ruta: '/categorias', nombre: 'Categorías', roles: ['ADMINISTRADOR'] },
  { ruta: '/reportes', nombre: 'Reportes', roles: ['ADMINISTRADOR'] },
  { ruta: '/usuarios', nombre: 'Usuarios', roles: ['ADMINISTRADOR'] },
  { ruta: '/respaldos', nombre: 'Respaldos', roles: ['ADMINISTRADOR'] },
];

/** Marco de la aplicación: menú según el rol (RF-03) y la pantalla elegida. */
@Component({
  selector: 'app-menu',
  imports: [RouterLink, RouterLinkActive, RouterOutlet],
  templateUrl: './menu.component.html',
  styleUrl: './menu.component.scss',
})
export class MenuComponent {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly pantalla = viewChild.required(RouterOutlet);

  protected readonly sesion = this.authService.sesion;
  protected readonly mensajeError = signal('');
  protected readonly opciones = computed(() => {
    const rol = this.sesion()?.rol;
    return OPCIONES.filter((opcion) => rol && opcion.roles.includes(rol));
  });

  async cerrarSesion(): Promise<void> {
    // La venta pregunta antes de descartarse; se consulta aquí porque la sesión se cierra antes de navegar.
    const actual = this.pantalla().component as { puedeSalir?: () => boolean | Observable<boolean> };
    const respuesta = actual.puedeSalir?.() ?? true;
    if (!(typeof respuesta === 'boolean' ? respuesta : await firstValueFrom(respuesta))) {
      return;
    }
    try {
      await firstValueFrom(this.authService.cerrarSesion(), { defaultValue: undefined });
      await this.router.navigateByUrl('/login');
    } catch (error) {
      this.mensajeError.set(mensajeDeError(error));
    }
  }
}
