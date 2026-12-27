import { registerLocaleData } from '@angular/common';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import localeEsEc from '@angular/common/locales/es-EC';
import { LOCALE_ID } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { AuthService } from '../acceso/auth.service';
import { SolicitudesComponent } from './solicitudes.component';

const LECHE = {
  idSolicitud: 1,
  descripcionProducto: 'Leche sin lactosa',
  numeroSolicitudes: 3,
  fechaUltimaSolicitud: '2026-12-26T10:00:00',
};

describe('SolicitudesComponent (RF-15)', () => {
  let fixture: ComponentFixture<SolicitudesComponent>;
  let http: HttpTestingController;
  let pantalla: HTMLElement;
  const anotar = async (texto: string) => {
    const campo = pantalla.querySelector('input')!;
    campo.value = texto;
    campo.dispatchEvent(new Event('input'));
    pantalla.querySelector('form')!.dispatchEvent(new Event('submit', { cancelable: true }));
    await fixture.whenStable();
  };
  const iniciar = (administrador: boolean) => {
    TestBed.overrideProvider(AuthService, { useValue: { esAdministrador: () => administrador } });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(SolicitudesComponent);
    pantalla = fixture.nativeElement as HTMLElement;
    fixture.detectChanges();
  };

  beforeEach(() => {
    registerLocaleData(localeEsEc);
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), { provide: LOCALE_ID, useValue: 'es-EC' }],
    });
  });

  it('el cajero anota sin pedir la lista, que es solo del administrador', async () => {
    iniciar(false);
    http.expectNone('/api/solicitudes');
    await anotar(' Leche sin lactosa ');
    const peticion = http.expectOne({ method: 'POST', url: '/api/solicitudes' });
    expect(peticion.request.body).toEqual({ descripcionProducto: 'Leche sin lactosa', idProducto: null });
    peticion.flush(LECHE);
    await fixture.whenStable();
    expect(pantalla.textContent).toContain('Anotado: Leche sin lactosa. Lo han pedido 3 veces');
    http.expectNone({ method: 'GET', url: '/api/solicitudes' });
  });

  it('el administrador quita de la lista lo que ya se atendió', async () => {
    iniciar(true);
    http.expectOne('/api/solicitudes').flush([LECHE]);
    await fixture.whenStable();
    pantalla.querySelector<HTMLButtonElement>('tbody button')!.click();
    http.expectOne({ method: 'PUT', url: '/api/solicitudes/1/atendida' }).flush(null);
    http.expectOne('/api/solicitudes').flush([]);
    await fixture.whenStable();
    expect(pantalla.textContent).toContain('No hay pedidos pendientes');
  });

  it('no anota un texto vacío', async () => {
    iniciar(false);
    await anotar('  ');
    expect(pantalla.textContent).toContain('Escribe el producto que pidió el cliente');
    http.expectNone('/api/solicitudes');
  });
});
