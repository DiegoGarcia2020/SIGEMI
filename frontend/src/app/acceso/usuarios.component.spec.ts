import { registerLocaleData } from '@angular/common';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import localeEsEc from '@angular/common/locales/es-EC';
import { LOCALE_ID } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { MatDialog } from '@angular/material/dialog';
import { of } from 'rxjs';
import { ConfirmacionService } from '../compartido/confirmacion.service';
import { UsuarioDTO } from './usuario.dto';
import { UsuariosComponent } from './usuarios.component';

const CAJERO: UsuarioDTO = {
  idUsuario: 2,
  nombreUsuario: 'cajero',
  nombreCompleto: 'Cajero Uno',
  rol: 'CAJERO',
  activo: true,
  ultimoAcceso: null,
};

describe('UsuariosComponent (RF-04)', () => {
  const preguntar = vi.fn();
  let fixture: ComponentFixture<UsuariosComponent>;
  let http: HttpTestingController;
  let pantalla: HTMLElement;
  const cuadro = () => document.querySelector<HTMLElement>('mat-dialog-container')!;
  const pulsar = async (texto: string) => {
    [...pantalla.querySelectorAll('button')].find((b) => b.textContent.trim() === texto)!.click();
    await fixture.whenStable();
  };
  const escribir = (id: string, texto: string) => {
    const campo = document.getElementById(id) as HTMLInputElement;
    campo.value = texto;
    campo.dispatchEvent(new Event('input'));
  };
  const guardar = async () => {
    cuadro()
      .querySelector('form')!
      .dispatchEvent(new Event('submit', { cancelable: true }));
    await fixture.whenStable();
  };

  beforeEach(async () => {
    registerLocaleData(localeEsEc);
    preguntar.mockReset();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: ConfirmacionService, useValue: { preguntar } },
        { provide: LOCALE_ID, useValue: 'es-EC' },
      ],
    });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(UsuariosComponent);
    pantalla = fixture.nativeElement as HTMLElement;
    fixture.detectChanges();
    http
      .expectOne('/api/usuarios')
      .flush([CAJERO, { ...CAJERO, idUsuario: 3, nombreCompleto: 'Cajero Antiguo', activo: false }]);
    await fixture.whenStable();
  });

  afterEach(() => TestBed.inject(MatDialog).closeAll());

  it('un usuario desactivado se ve, pero sin acciones', () => {
    const filas = pantalla.querySelectorAll('tbody tr');
    expect(filas[1].textContent).toContain('Desactivado');
    expect(filas[1].querySelectorAll('button').length).toBe(0);
  });

  it('crea un usuario y rechaza una contraseña de menos de 8 caracteres', async () => {
    await pulsar('Nuevo usuario');
    escribir('usuario-completo', ' Ana Pérez ');
    escribir('usuario-nombre', 'ana');
    escribir('usuario-contrasena', '1234567');
    await guardar();
    expect(cuadro().textContent).toContain('La contraseña debe tener al menos 8 caracteres');
    http.expectNone({ method: 'POST', url: '/api/usuarios' });

    escribir('usuario-contrasena', '12345678');
    await guardar();
    expect(http.expectOne({ method: 'POST', url: '/api/usuarios' }).request.body).toEqual({
      nombreCompleto: 'Ana Pérez',
      nombreUsuario: 'ana',
      rol: 'CAJERO',
      contrasena: '12345678',
    });
  });

  it('al editar no pide ni envía la contraseña y muestra un usuario repetido', async () => {
    await pulsar('Editar');
    expect(document.getElementById('usuario-contrasena')).toBeNull();
    escribir('usuario-nombre', 'admin');
    await guardar();
    const peticion = http.expectOne({ method: 'PUT', url: '/api/usuarios/2' });
    expect(peticion.request.body).toEqual({ nombreCompleto: 'Cajero Uno', nombreUsuario: 'admin', rol: 'CAJERO' });
    const mensaje = 'Ya existe un usuario con ese nombre de usuario';
    peticion.flush({ mensaje }, { status: 409, statusText: 'Conflict' });
    await fixture.whenStable();
    expect(cuadro().textContent).toContain(mensaje);
  });

  it('restablece la contraseña', async () => {
    await pulsar('Contraseña');
    escribir('contrasena-nueva', 'nueva-clave');
    await guardar();
    const peticion = http.expectOne({ method: 'PUT', url: '/api/usuarios/2/contrasena' });
    expect(peticion.request.body).toEqual({ contrasenaNueva: 'nueva-clave' });
  });

  it('desactiva solo si se confirma', async () => {
    preguntar.mockReturnValue(of(undefined));
    await pulsar('Desactivar');
    http.expectNone({ method: 'DELETE', url: '/api/usuarios/2' });
    preguntar.mockReturnValue(of('accion'));
    await pulsar('Desactivar');
    http.expectOne({ method: 'DELETE', url: '/api/usuarios/2' });
  });
});
