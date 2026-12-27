import { registerLocaleData } from '@angular/common';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import localeEsEc from '@angular/common/locales/es-EC';
import { DEFAULT_CURRENCY_CODE, LOCALE_ID } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { hoy, primerDiaDelMes } from '../compartido/fechas';
import { ReportesComponent } from './reportes.component';

describe('ReportesComponent', () => {
  let fixture: ComponentFixture<ReportesComponent>;
  let http: HttpTestingController;
  let pantalla: HTMLElement;
  const pedir = async () => {
    pantalla.querySelector('form')!.dispatchEvent(new Event('submit', { cancelable: true }));
    await fixture.whenStable();
  };
  const elegir = async (nombre: string) => {
    pantalla.querySelector<HTMLElement>('mat-select')!.click();
    await fixture.whenStable();
    [...document.querySelectorAll<HTMLElement>('mat-option')].find((o) => o.textContent.trim() === nombre)!.click();
    await fixture.whenStable();
  };

  beforeEach(async () => {
    registerLocaleData(localeEsEc);
    // jsdom no tiene estas funciones del navegador.
    URL.createObjectURL = vi.fn(() => 'blob:reporte');
    URL.revokeObjectURL = vi.fn();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: LOCALE_ID, useValue: 'es-EC' },
        { provide: DEFAULT_CURRENCY_CODE, useValue: 'USD' },
      ],
    });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(ReportesComponent);
    pantalla = fixture.nativeElement as HTMLElement;
    await fixture.whenStable();
  });

  it('muestra el PDF del período y lo quita al cambiar una fecha (RF-25)', async () => {
    await pedir();
    http.expectOne(`/api/reportes/ventas?desde=${primerDiaDelMes()}&hasta=${hoy()}`).flush(new Blob(['%PDF']));
    await fixture.whenStable();
    expect(pantalla.querySelector('iframe')!.src).toContain('blob:reporte');
    expect(pantalla.textContent).toContain('Guardar PDF');

    const desde = pantalla.querySelector<HTMLInputElement>('input[formcontrolname=desde]')!;
    desde.value = '2026-01-01';
    desde.dispatchEvent(new Event('input'));
    await fixture.whenStable();
    expect(pantalla.querySelector('iframe')).toBeNull();
    expect(URL.revokeObjectURL).toHaveBeenCalledWith('blob:reporte');
  });

  it('con la fecha inicial mayor que la final avisa y no consulta (A11, 11.6)', async () => {
    const desde = pantalla.querySelector<HTMLInputElement>('input[formcontrolname=desde]')!;
    desde.value = '2999-01-01';
    desde.dispatchEvent(new Event('input'));
    await pedir();
    expect(pantalla.textContent).toContain('La fecha inicial no puede ser posterior a la final');
    http.verify();
  });

  it('el inventario se ve en pantalla y también en PDF (RF-27)', async () => {
    await elegir('Inventario de hoy');
    http.expectOne('/api/reportes/inventario').flush({
      fechaCorte: '2026-12-26T10:00:00',
      valorTotal: 12.5,
      productosStockBajo: 1,
      bajasDelMes: 1,
      lineas: [
        {
          codigoBarras: '1',
          nombreProducto: 'Agua',
          categoria: 'Bebidas',
          stock: 50,
          stockMinimo: 5,
          costo: 0.25,
          valorInventario: 12.5,
          stockBajo: false,
        },
      ],
    });
    await fixture.whenStable();
    expect(pantalla.querySelector('.sigemi-etiqueta')!.textContent).toContain('$12,50');
    expect(pantalla.querySelector('input[type=date]')).toBeNull();
    await pedir();
    http.expectOne('/api/reportes/inventario/pdf');
  });
});
