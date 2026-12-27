import { registerLocaleData } from '@angular/common';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import localeEsEc from '@angular/common/locales/es-EC';
import { DEFAULT_CURRENCY_CODE, LOCALE_ID } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { ConfirmacionService } from '../compartido/confirmacion.service';
import { ProductoDTO } from '../productos/producto.dto';
import { VentaComponent } from './venta.component';

const COLA: ProductoDTO = {
  idProducto: 7,
  codigoBarras: '2900000000004',
  nombreProducto: 'Gaseosa cola 1,35 litros',
  categoria: 'Bebidas',
  precioVenta: 1.25,
  stock: 3,
  stockBajo: true,
  idProductoPaquete: null,
  unidadesPorPaquete: null,
  stockPaquete: null,
};

const CHUPETE: ProductoDTO = {
  ...COLA,
  idProducto: 26,
  codigoBarras: '2900000000026',
  nombreProducto: 'Chupete (unidad)',
  precioVenta: 0.15,
  stock: 1,
  idProductoPaquete: 22,
  unidadesPorPaquete: 24,
  stockPaquete: 2,
};

describe('VentaComponent', () => {
  let fixture: ComponentFixture<VentaComponent>;
  let http: HttpTestingController;
  let pantalla: HTMLElement;

  const campo = (selector: string) => pantalla.querySelector<HTMLInputElement>(selector)!;
  const escribir = (selector: string, texto: string) => {
    campo(selector).value = texto;
    campo(selector).dispatchEvent(new Event('input'));
  };
  const tecla = async (key: string, destino: EventTarget = campo('#busqueda')) => {
    destino.dispatchEvent(new KeyboardEvent('keydown', { key, bubbles: true, cancelable: true }));
    await fixture.whenStable();
  };
  const escanear = async (producto: ProductoDTO) => {
    escribir('#busqueda', producto.codigoBarras);
    await tecla('Enter');
    http.expectOne(`/api/productos/codigo/${producto.codigoBarras}`).flush(producto);
    await fixture.whenStable();
  };

  const abrir = async (caja: object | null) => {
    http.expectOne('/api/caja/abierta').flush(caja);
    await fixture.whenStable();
  };
  const CAJA = {
    idCaja: 1,
    fechaApertura: new Date().toISOString(),
    montoInicial: 20,
    estadoCaja: 'ABIERTA',
    efectivoAcumulado: 20,
  };

  beforeEach(async () => {
    registerLocaleData(localeEsEc);
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideRouter([]),
        { provide: LOCALE_ID, useValue: 'es-EC' },
        { provide: DEFAULT_CURRENCY_CODE, useValue: 'USD' },
      ],
    });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(VentaComponent);
    pantalla = fixture.nativeElement as HTMLElement;
    fixture.detectChanges();
  });

  it('sin caja abierta no deja agregar productos (RF-16)', async () => {
    await abrir(null);
    expect(pantalla.textContent).toContain('Abra la caja para vender');
    expect(campo('#busqueda')).toBeNull();
  });

  it('avisa cuando se pide más que el stock (RF-17)', async () => {
    await abrir(CAJA);
    for (let i = 0; i < 4; i++) {
      await escanear(COLA);
    }
    expect(pantalla.querySelector('.cantidad strong')!.textContent).toBe('3');
    expect(pantalla.textContent).toContain('Solo hay 3 unidades');
  });

  it('con total de $3,75 y recibido $5,00 el cambio es $1,25 y se confirma con F9 (RF-18)', async () => {
    await abrir(CAJA);
    await escanear(COLA);
    await tecla('+');
    await tecla('+');
    expect(pantalla.querySelector('.sigemi-etiqueta strong')!.textContent).toBe('$3,75');
    escribir('#recibido', '5,00');
    await fixture.whenStable();
    expect(pantalla.querySelector('.cambio')!.textContent).toMatch(/Cambio\s*\$1,25/);

    const navegar = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
    await tecla('F9', document);
    await tecla('F9', document);
    // expectOne falla si se envió dos veces.
    const peticion = http.expectOne('/api/ventas');
    expect(peticion.request.body).toEqual({
      formaPago: 'EFECTIVO',
      montoRecibido: 5,
      referenciaTransferencia: null,
      transferenciaConfirmada: null,
      lineas: [{ idProducto: 7, cantidad: 3 }],
    });
    peticion.flush({ idVenta: 42 });
    expect(navegar).toHaveBeenCalledWith(['/venta', 42, 'ticket']);
  });

  it('F4 y F2 mueven el foco en el momento (RNF-05)', async () => {
    document.body.appendChild(pantalla);
    await abrir(CAJA);
    document.dispatchEvent(new KeyboardEvent('keydown', { key: 'F4' }));
    expect(document.activeElement?.id).toBe('recibido');
    document.dispatchEvent(new KeyboardEvent('keydown', { key: 'F2' }));
    expect(document.activeElement?.id).toBe('busqueda');
  });

  it('con efectivo insuficiente dice cuánto falta y no envía la venta', async () => {
    await abrir(CAJA);
    await escanear(COLA);
    escribir('#recibido', '1');
    await tecla('F9', document);
    http.expectNone('/api/ventas');
    expect(pantalla.querySelector('[role=alert]')!.textContent).toContain('Falta $0,25');
  });

  it('si falla al guardar, conserva la venta y muestra el mensaje del servidor', async () => {
    await abrir(CAJA);
    await escanear(COLA);
    escribir('#recibido', '2');
    await tecla('F9', document);
    http
      .expectOne('/api/ventas')
      .flush({ mensaje: 'Solo hay 1 unidad de Gaseosa' }, { status: 409, statusText: 'Conflict' });
    await fixture.whenStable();
    expect(pantalla.textContent).toContain('Solo hay 1 unidad de Gaseosa');
    expect(pantalla.querySelectorAll('tbody tr').length).toBe(1);
    expect(campo('#recibido').value).toBe('2');
  });

  it('la transferencia exige confirmar el aviso del banco', async () => {
    await abrir(CAJA);
    await escanear(COLA);
    await tecla('F8', document);
    await tecla('F9', document);
    http.expectNone('/api/ventas');
    expect(pantalla.textContent).toContain('Confirma que viste el aviso del banco');
  });

  it('si faltan sueltos y queda un paquete, ofrece abrirlo y sigue la venta (RF-13)', async () => {
    const preguntar = vi.spyOn(TestBed.inject(ConfirmacionService), 'preguntar').mockReturnValue(of('accion'));
    await abrir(CAJA);
    await escanear(CHUPETE);
    await escanear(CHUPETE);
    expect(preguntar.mock.calls[0][0]).toMatchObject({
      titulo: 'Solo hay 1 unidad: Chupete (unidad)',
      accion: 'Abrir un paquete',
    });
    const peticion = http.expectOne('/api/movimientos/apertura-paquete');
    expect(peticion.request.body).toEqual({ idProductoSuelto: 26, paquetes: 1 });
    peticion.flush([
      { tipoMovimiento: 'APERTURA_SALIDA', stockResultante: 1 },
      { tipoMovimiento: 'APERTURA_ENTRADA', stockResultante: 25 },
    ]);
    await fixture.whenStable();
    expect(pantalla.querySelector('.cantidad strong')!.textContent).toBe('2');
    expect(pantalla.querySelector('td .suelto')!.textContent).toBe('Suelto');
  });

  it.each([
    ['un producto que no es suelto', COLA],
    ['un suelto sin paquetes', { ...CHUPETE, stockPaquete: 0 }],
  ])('agotado y sin paquete que abrir: anota %s como solicitado (RF-15)', async (_, producto) => {
    const preguntar = vi.spyOn(TestBed.inject(ConfirmacionService), 'preguntar').mockReturnValue(of('accion'));
    await abrir(CAJA);
    await escanear({ ...producto, stock: 0 });
    expect(preguntar.mock.calls[0][0].accion).toBe('Anotar como solicitado');
    http.expectNone('/api/movimientos/apertura-paquete');
    expect(http.expectOne('/api/solicitudes').request.body).toEqual({
      descripcionProducto: producto.nombreProducto,
      idProducto: producto.idProducto,
    });
  });

  it('dos códigos seguidos no se juntan aunque el primero todavía se esté buscando', async () => {
    await abrir(CAJA);
    const agua = { ...COLA, idProducto: 1, codigoBarras: '2900000000001', nombreProducto: 'Agua' };
    escribir('#busqueda', COLA.codigoBarras);
    await tecla('Enter');
    escribir('#busqueda', agua.codigoBarras);
    await tecla('Enter');
    http.expectOne(`/api/productos/codigo/${agua.codigoBarras}`).flush(agua);
    http.expectOne(`/api/productos/codigo/${COLA.codigoBarras}`).flush(COLA);
    await fixture.whenStable();
    expect(pantalla.querySelectorAll('tbody tr').length).toBe(2);
  });
});
