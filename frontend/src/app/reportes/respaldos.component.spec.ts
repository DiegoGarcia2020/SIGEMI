import { registerLocaleData } from '@angular/common';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import localeEsEc from '@angular/common/locales/es-EC';
import { LOCALE_ID } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { ConfirmacionService } from '../compartido/confirmacion.service';
import { RespaldosComponent } from './respaldos.component';

const RESPALDO = {
  nombreArchivo: 'sigemi_20261225-200510-001.dump',
  fecha: '2026-12-25T20:05:10',
  tamanoBytes: 51200,
  copiaEnUsb: false,
};
const RESTAURACION = `/api/respaldos/${RESPALDO.nombreArchivo}/restauracion`;

describe('RespaldosComponent', () => {
  const preguntar = vi.fn();
  let fixture: ComponentFixture<RespaldosComponent>;
  let http: HttpTestingController;
  let pantalla: HTMLElement;
  const pulsar = async (texto: string) => {
    [...pantalla.querySelectorAll('button')].find((b) => b.textContent.trim() === texto)!.click();
    await fixture.whenStable();
  };

  beforeEach(async () => {
    registerLocaleData(localeEsEc);
    preguntar.mockReset();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideRouter([]),
        { provide: ConfirmacionService, useValue: { preguntar } },
        { provide: LOCALE_ID, useValue: 'es-EC' },
      ],
    });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(RespaldosComponent);
    pantalla = fixture.nativeElement as HTMLElement;
    fixture.detectChanges();
    http.expectOne('/api/respaldos').flush([RESPALDO]);
    await fixture.whenStable();
  });

  it('genera un respaldo y avisa si no quedó copia en la USB (RF-28)', async () => {
    await pulsar('Generar respaldo');
    http.expectOne({ method: 'POST', url: '/api/respaldos' }).flush(RESPALDO);
    http.expectOne({ method: 'GET', url: '/api/respaldos' }).flush([RESPALDO]);
    await fixture.whenStable();
    expect(pantalla.textContent).toContain('Se guardó el respaldo. No hay copia en la memoria USB');
  });

  it.each([1, 2])('si se cancela la confirmación %i, no restaura (E46)', async (cancelada) => {
    for (let numero = 1; numero <= 2; numero++) {
      preguntar.mockReturnValueOnce(of(numero === cancelada ? undefined : 'accion'));
    }
    await pulsar('Restaurar');
    expect(preguntar).toHaveBeenCalledTimes(cancelada);
    http.expectNone(RESTAURACION);
  });

  it('con las dos confirmaciones restaura y vuelve al inicio de sesión (RF-29)', async () => {
    const navegar = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
    preguntar.mockReturnValue(of('accion'));
    await pulsar('Restaurar');
    expect(preguntar.mock.calls[0][0].titulo).toContain('25/12/2026, 20:05');
    expect(preguntar.mock.calls[1][0].titulo).toBe('Se perderán los datos posteriores');
    expect(pantalla.textContent).toContain('Restaurando el respaldo');
    expect(fixture.componentInstance.puedeSalir()).toBe(false);

    http.expectOne(RESTAURACION).flush(null);
    http.expectOne('/api/auth/logout').flush(null, { status: 401, statusText: 'Unauthorized' });
    await fixture.whenStable();
    expect(fixture.componentInstance.puedeSalir()).toBe(true);
    expect(navegar).toHaveBeenCalledWith(['/login'], { queryParams: { restaurado: 1 } });
  });

  it('si el servidor no lo permite, muestra por qué', async () => {
    preguntar.mockReturnValue(of('accion'));
    await pulsar('Restaurar');
    http
      .expectOne(RESTAURACION)
      .flush({ mensaje: 'Cierre la caja antes de restaurar un respaldo' }, { status: 409, statusText: 'Conflict' });
    http.expectOne('/api/respaldos').flush([RESPALDO]);
    await fixture.whenStable();
    expect(pantalla.textContent).toContain('Cierre la caja antes de restaurar un respaldo');
  });
});
