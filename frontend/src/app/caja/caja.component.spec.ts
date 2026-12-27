import { registerLocaleData } from '@angular/common';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import localeEsEc from '@angular/common/locales/es-EC';
import { DEFAULT_CURRENCY_CODE, LOCALE_ID } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { AuthService } from '../acceso/auth.service';
import { ConfirmacionService } from '../compartido/confirmacion.service';
import { CajaComponent } from './caja.component';

describe('CajaComponent', () => {
  const preguntar = vi.fn();
  const caja = {
    idCaja: 4,
    fechaApertura: new Date().toISOString(),
    montoInicial: 20,
    estadoCaja: 'ABIERTA',
    efectivoAcumulado: 155.5,
  };
  const cierre = {
    idCaja: 4,
    fechaApertura: caja.fechaApertura,
    fechaCierre: '2026-12-26T20:05:10.500',
    montoInicial: 20,
    ventasEfectivo: 135.5,
    ventasTransferencia: 0,
    efectivoEsperado: 155.5,
    efectivoContado: 154.5,
    diferencia: -1,
  };
  let fixture: ComponentFixture<CajaComponent>;
  let http: HttpTestingController;
  let pantalla: HTMLElement;

  const iniciar = async (abierta: object | null, administrador = true) => {
    TestBed.overrideProvider(AuthService, { useValue: { esAdministrador: () => administrador } });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(CajaComponent);
    pantalla = fixture.nativeElement as HTMLElement;
    fixture.detectChanges();
    http.expectOne('/api/caja/abierta').flush(abierta);
    await fixture.whenStable();
  };
  /** Envía el formulario y comprueba que el navegador no recargue la página. */
  const enviar = async (monto: string) => {
    const campo = pantalla.querySelector('input')!;
    campo.value = monto;
    campo.dispatchEvent(new Event('input'));
    const evento = new Event('submit', { cancelable: true });
    pantalla.querySelector('form')!.dispatchEvent(evento);
    expect(evento.defaultPrevented).toBe(true);
    await fixture.whenStable();
  };
  const cerrar = async (fechaRespaldo: string) => {
    await iniciar(caja);
    preguntar.mockReturnValue(of('accion'));
    await enviar('154,50');
    http.expectOne('/api/caja/abierta').flush(caja);
    const peticion = http.expectOne('/api/caja/cierre');
    expect(peticion.request.body).toEqual({ efectivoContado: 154.5 });
    peticion.flush(cierre);
    http.expectOne('/api/respaldos').flush([{ fecha: fechaRespaldo }]);
    await fixture.whenStable();
  };

  beforeEach(() => {
    registerLocaleData(localeEsEc);
    preguntar.mockReset();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideRouter([]),
        { provide: ConfirmacionService, useValue: { preguntar } },
        { provide: LOCALE_ID, useValue: 'es-EC' },
        { provide: DEFAULT_CURRENCY_CODE, useValue: 'USD' },
      ],
    });
  });

  it('abre la caja con el monto inicial (RF-22)', async () => {
    await iniciar(null);
    await enviar('20');
    const peticion = http.expectOne('/api/caja/apertura');
    expect(peticion.request.body).toEqual({ montoInicial: 20 });
  });

  it('inicial $20, efectivo $135,50 y contado $154,50 muestra que falta $1,00 (RF-23)', async () => {
    await cerrar('2026-12-26T20:05:10');
    expect(preguntar.mock.calls[0][0].texto).toContain('Falta $1,00');
    expect(pantalla.querySelector('.cuadre')!.textContent).toMatch(/Falta\s*\$1,00/);
    expect(pantalla.textContent).not.toContain('El respaldo automático falló');
  });

  it('avisa si no hay un respaldo posterior al cierre (RF-28)', async () => {
    await cerrar('2026-12-25T20:05:10');
    expect(pantalla.textContent).toContain('El respaldo automático falló');
  });

  it('si se cancela la confirmación, no cierra', async () => {
    await iniciar(caja);
    preguntar.mockReturnValue(of(undefined));
    await enviar('154,50');
    http.expectOne('/api/caja/abierta').flush(caja);
    http.expectNone('/api/caja/cierre');
  });

  it('el cajero no puede cerrar la caja', async () => {
    await iniciar(caja, false);
    expect(pantalla.querySelector('form')).toBeNull();
  });
});
