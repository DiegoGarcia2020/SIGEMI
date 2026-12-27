import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { ActivatedRouteSnapshot, UrlTree, provideRouter } from '@angular/router';
import { AuthGuard } from './auth.guard';
import { AuthService } from './auth.service';
import { NombreRol, SesionDTO } from './sesion.dto';

describe('AuthGuard (RF-03)', () => {
  const sesion = signal<SesionDTO | null>(null);
  const ruta = (roles?: NombreRol[]) => ({ data: { roles } }) as unknown as ActivatedRouteSnapshot;
  const entrarComo = (rol: NombreRol) => sesion.set({ idUsuario: 1, nombreCompleto: 'Prueba', rol });
  let guarda: AuthGuard;

  beforeEach(() => {
    sesion.set(null);
    const rutaInicial = () => (sesion()?.rol === 'ADMINISTRADOR' ? '/panel' : '/venta');
    TestBed.configureTestingModule({
      providers: [provideRouter([]), { provide: AuthService, useValue: { sesion, rutaInicial } }],
    });
    guarda = TestBed.inject(AuthGuard);
  });

  it('sin sesión envía al inicio de sesión', () => {
    expect((guarda.canActivate(ruta()) as UrlTree).toString()).toBe('/login');
  });

  it('el cajero no abre una pantalla del administrador', () => {
    entrarComo('CAJERO');
    expect((guarda.canActivate(ruta(['ADMINISTRADOR'])) as UrlTree).toString()).toBe('/venta');
    expect(guarda.canActivate(ruta())).toBe(true);
  });

  it('el administrador abre sus pantallas', () => {
    entrarComo('ADMINISTRADOR');
    expect(guarda.canActivate(ruta(['ADMINISTRADOR']))).toBe(true);
  });
});
