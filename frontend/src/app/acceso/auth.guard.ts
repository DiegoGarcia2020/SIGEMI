import { Injectable, inject } from '@angular/core';
import { ActivatedRouteSnapshot, Router, UrlTree } from '@angular/router';
import { AuthService } from './auth.service';
import { NombreRol } from './sesion.dto';

/** Protege las rutas según la sesión y el rol (RF-03). El permiso real lo verifica el servidor. */
@Injectable({ providedIn: 'root' })
export class AuthGuard {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  canActivate(ruta: ActivatedRouteSnapshot): boolean | UrlTree {
    const sesion = this.authService.sesion();
    if (!sesion) {
      return this.router.parseUrl('/login');
    }
    const roles = ruta.data['roles'] as NombreRol[] | undefined;
    return !roles || roles.includes(sesion.rol) || this.router.parseUrl(this.authService.rutaInicial());
  }
}
