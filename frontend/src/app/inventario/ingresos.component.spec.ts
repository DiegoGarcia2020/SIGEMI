import { registerLocaleData } from '@angular/common';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import localeEsEc from '@angular/common/locales/es-EC';
import { DEFAULT_CURRENCY_CODE, LOCALE_ID } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { MatDialog } from '@angular/material/dialog';
import { of } from 'rxjs';
import { ConfirmacionService } from '../compartido/confirmacion.service';
import { hoy, primerDiaDelMes } from '../compartido/fechas';
import { IngresosComponent } from './ingresos.component';

const lista = () => `/api/ingresos?desde=${primerDiaDelMes()}&hasta=${hoy()}`;
const INGRESO = {
  idIngreso: 7,
  proveedor: 'Bebidas Prueba',
  numeroFactura: '001-15',
  fechaRegistro: '2026-12-20T09:00:00',
  totalIngreso: 6,
  estadoIngreso: 'REGISTRADO',
};
const COLA = { idProducto: 3, codigoBarras: '2903', nombreProducto: 'Gaseosa cola', precioVenta: 0.6, stock: 5 };

describe('IngresosComponent', () => {
  const preguntar = vi.fn();
  const pedirMotivo = vi.fn();
  let fixture: ComponentFixture<IngresosComponent>;
  let http: HttpTestingController;
  let pantalla: HTMLElement;
  const cuadro = () => document.querySelector<HTMLElement>('mat-dialog-container')!;
  const pulsar = async (raiz: HTMLElement, texto: string) => {
    [...raiz.querySelectorAll('button')].find((b) => b.textContent.trim().startsWith(texto))!.click();
    await fixture.whenStable();
  };
  const escribir = (id: string, texto: string) => {
    const campo = document.getElementById(id) as HTMLInputElement;
    campo.value = texto;
    campo.dispatchEvent(new Event('input'));
  };
  const enter = (id: string) =>
    document.getElementById(id)!.dispatchEvent(new KeyboardEvent('keydown', { key: 'Enter', cancelable: true }));
  const registrar = async () => {
    cuadro()
      .querySelector('form')!
      .dispatchEvent(new Event('submit', { cancelable: true }));
    await fixture.whenStable();
  };
  /** Con el teclado, como con el lector: código, Enter, cantidad, costo, Enter. */
  const agregarCola = async (cantidad: string, costo: string) => {
    escribir('linea-producto', '2903');
    enter('linea-producto');
    http.expectOne('/api/productos/codigo/2903').flush(COLA);
    await fixture.whenStable();
    escribir('linea-cantidad', cantidad);
    escribir('linea-costo', costo);
    enter('linea-costo');
    await fixture.whenStable();
  };
  const escribirFactura = () => {
    escribir('ingreso-factura', ' 001-16 ');
    escribir('ingreso-fecha', '2026-12-20');
    escribir('ingreso-total', '6,72');
  };
  const elegirProveedor = async () => {
    document.getElementById('ingreso-proveedor')!.click();
    await fixture.whenStable();
    document.querySelector<HTMLElement>('mat-option')!.click();
    await fixture.whenStable();
  };

  beforeEach(async () => {
    registerLocaleData(localeEsEc);
    preguntar.mockReset();
    pedirMotivo.mockReset();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: ConfirmacionService, useValue: { preguntar, pedirMotivo } },
        { provide: LOCALE_ID, useValue: 'es-EC' },
        { provide: DEFAULT_CURRENCY_CODE, useValue: 'USD' },
      ],
    });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(IngresosComponent);
    pantalla = fixture.nativeElement as HTMLElement;
    fixture.detectChanges();
    http.expectOne(lista()).flush([INGRESO]);
    await fixture.whenStable();
  });

  afterEach(() => TestBed.inject(MatDialog).closeAll());

  const abrir = async () => {
    await pulsar(pantalla, 'Nuevo ingreso');
    http.expectOne('/api/proveedores').flush([{ idProveedor: 1, nombreProveedor: 'Bebidas Prueba' }]);
    await fixture.whenStable();
  };

  it('registra la factura con sus productos y vuelve a cargar la lista (RF-10)', async () => {
    await abrir();
    await elegirProveedor();
    escribirFactura();
    await agregarCola('12', '0,50');
    expect(cuadro().textContent).toContain('$6,00, distinto del total de la factura');
    await registrar();
    const peticion = http.expectOne({ method: 'POST', url: '/api/ingresos' });
    expect(peticion.request.body).toEqual({
      idProveedor: 1,
      numeroFactura: '001-16',
      fechaFactura: '2026-12-20',
      totalIngreso: 6.72,
      lineas: [{ idProducto: 3, cantidad: 12, costoUnitario: 0.5 }],
    });
    peticion.flush({ ...INGRESO, numeroFactura: '001-16' });
    http.expectOne(lista()).flush([]);
    await fixture.whenStable();
    expect(pantalla.textContent).toContain('Se registró la factura 001-16');
  });

  it('avisa si el costo deja el producto sin ganancia, sin impedirlo (RN-02)', async () => {
    await abrir();
    await agregarCola('12', '0,60');
    expect(cuadro().querySelector('tbody')!.textContent).toContain('no deja ganancia');
  });

  it('no repite un producto en la misma factura', async () => {
    await abrir();
    await agregarCola('12', '0,50');
    await agregarCola('1', '0,50');
    expect(cuadro().querySelectorAll('tbody tr').length).toBe(1);
    expect(cuadro().textContent).toContain('Gaseosa cola ya está en la lista');
  });

  it('no registra una factura sin productos', async () => {
    await abrir();
    await elegirProveedor();
    escribirFactura();
    await registrar();
    expect(cuadro().textContent).toContain('Agrega al menos un producto');
    http.expectNone({ method: 'POST', url: '/api/ingresos' });
  });

  it('pregunta antes de descartar los productos escritos', async () => {
    await abrir();
    await agregarCola('12', '0,50');
    preguntar.mockReturnValue(of(undefined));
    await pulsar(cuadro(), 'Cancelar');
    expect(preguntar).toHaveBeenCalledOnce();
    expect(cuadro()).not.toBeNull();
  });

  it('anula con motivo y muestra por qué se rechaza si no alcanza el stock (RF-11)', async () => {
    pedirMotivo.mockReturnValue(of('Factura equivocada'));
    await pulsar(pantalla, 'Anular');
    const peticion = http.expectOne('/api/ingresos/7/anulacion');
    expect(peticion.request.body).toEqual({ motivo: 'Factura equivocada' });
    const mensaje = 'No hay stock suficiente de Gaseosa cola: hay 5 y se necesitan 12';
    peticion.flush({ mensaje }, { status: 409, statusText: 'Conflict' });
    await fixture.whenStable();
    expect(pantalla.textContent).toContain(mensaje);
    expect(pantalla.querySelectorAll('tbody tr').length).toBe(1);
  });

  it('no consulta un período al revés', async () => {
    const desde = pantalla.querySelector<HTMLInputElement>('input[formcontrolname=desde]')!;
    desde.value = '2999-01-01';
    desde.dispatchEvent(new Event('input'));
    desde.dispatchEvent(new Event('change'));
    await fixture.whenStable();
    expect(pantalla.textContent).toContain('La fecha inicial no puede ser posterior a la final');
  });
});
