import { registerLocaleData } from '@angular/common';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import localeEsEc from '@angular/common/locales/es-EC';
import { DEFAULT_CURRENCY_CODE, LOCALE_ID } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { ConfirmacionService } from '../compartido/confirmacion.service';
import { AnulacionVentaComponent } from './anulacion-venta.component';
import { VentaDTO } from './venta.dto';

const VENTA: VentaDTO = {
  idVenta: 125,
  fechaVenta: '2026-12-26T10:15:00',
  totalVenta: 3.75,
  formaPago: 'EFECTIVO',
  referenciaTransferencia: null,
  cambio: 1.25,
  estadoVenta: 'CONFIRMADA',
};

describe('AnulacionVentaComponent (RF-21)', () => {
  const pedirMotivo = vi.fn();
  let fixture: ComponentFixture<AnulacionVentaComponent>;
  let http: HttpTestingController;
  let pantalla: HTMLElement;
  const boton = () => pantalla.querySelector<HTMLButtonElement>('button[aria-label="Anular la venta 125"]');
  const iniciar = async (caja: object | null, ventas: VentaDTO[] = []) => {
    fixture.detectChanges();
    http.expectOne('/api/caja/abierta').flush(caja);
    if (caja) {
      http.expectOne('/api/ventas?caja=4').flush(ventas);
    }
    await fixture.whenStable();
  };
  /** Pulsa «Anular» y responde el cuadro con ese motivo; undefined si se cancela. */
  const anular = async (motivo: string | undefined) => {
    pedirMotivo.mockReturnValue(of(motivo));
    boton()!.click();
    http.expectOne('/api/ventas/125/ticket').flush({ lineas: [{ cantidad: 2, nombreProducto: 'Gaseosa cola' }] });
    await fixture.whenStable();
  };

  beforeEach(() => {
    registerLocaleData(localeEsEc);
    pedirMotivo.mockReset();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideRouter([]),
        { provide: ConfirmacionService, useValue: { pedirMotivo } },
        { provide: LOCALE_ID, useValue: 'es-EC' },
        { provide: DEFAULT_CURRENCY_CODE, useValue: 'USD' },
      ],
    });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(AnulacionVentaComponent);
    pantalla = fixture.nativeElement as HTMLElement;
  });

  it('si se cancela, no anula', async () => {
    await iniciar({ idCaja: 4, fechaApertura: '2026-12-26T07:30:00' }, [VENTA]);
    await anular(undefined);
    http.expectNone('/api/ventas/125/anulacion');
  });

  it('muestra qué se anula, envía el motivo y vuelve a cargar la lista', async () => {
    await iniciar({ idCaja: 4, fechaApertura: '2026-12-26T07:30:00' }, [VENTA]);
    await anular('Se cobró dos veces');
    expect(pedirMotivo.mock.calls[0][0].texto).toContain('2 × Gaseosa cola. Devuelve $3,75 al cliente');
    const peticion = http.expectOne('/api/ventas/125/anulacion');
    expect(peticion.request.body).toEqual({ motivo: 'Se cobró dos veces' });
    peticion.flush({ ...VENTA, estadoVenta: 'ANULADA' });
    http.expectOne('/api/caja/abierta').flush({ idCaja: 4, fechaApertura: '2026-12-26T07:30:00' });
    http.expectOne('/api/ventas?caja=4').flush([{ ...VENTA, estadoVenta: 'ANULADA' }]);
    await fixture.whenStable();
    expect(pantalla.textContent).toContain('Se anuló la venta 125');
    expect(pantalla.textContent).toContain('Anulada');
    expect(boton()).toBeNull();
  });

  it('si el servidor la rechaza, muestra por qué', async () => {
    await iniciar({ idCaja: 4, fechaApertura: '2026-12-26T07:30:00' }, [VENTA]);
    await anular('Error');
    http
      .expectOne('/api/ventas/125/anulacion')
      .flush({ mensaje: 'La venta ya está anulada' }, { status: 409, statusText: 'Conflict' });
    await fixture.whenStable();
    expect(pantalla.textContent).toContain('La venta ya está anulada');
  });

  it('sin caja abierta no pide las ventas', async () => {
    await iniciar(null);
    expect(pantalla.textContent).toContain('No hay una caja abierta');
  });
});
