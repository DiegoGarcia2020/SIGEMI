import { registerLocaleData } from '@angular/common';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import localeEsEc from '@angular/common/locales/es-EC';
import { DEFAULT_CURRENCY_CODE, LOCALE_ID } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { MatDialog } from '@angular/material/dialog';
import { of } from 'rxjs';
import { AuthService } from '../acceso/auth.service';
import { ConfirmacionService } from '../compartido/confirmacion.service';
import { ProductoDetalleDTO } from './producto.dto';
import { ProductosComponent } from './productos.component';

const LIMON: ProductoDetalleDTO = {
  idProducto: 8,
  codigoBarras: '2900000000008',
  nombreProducto: 'Té helado de limón',
  idCategoria: 1,
  categoria: 'Bebidas',
  costo: 0.55,
  precioVenta: 0.85,
  stock: 20,
  stockMinimo: 6,
  idProductoPaquete: null,
  unidadesPorPaquete: null,
  activo: true,
};
const VIEJA: ProductoDetalleDTO = { ...LIMON, idProducto: 9, nombreProducto: 'Gaseosa descontinuada', activo: false };

describe('ProductosComponent', () => {
  const preguntar = vi.fn();
  let fixture: ComponentFixture<ProductosComponent>;
  let http: HttpTestingController;
  let pantalla: HTMLElement;

  const escribir = async (campo: HTMLInputElement, texto: string) => {
    campo.value = texto;
    campo.dispatchEvent(new Event('input'));
    await fixture.whenStable();
  };
  const cuadro = () => document.querySelector<HTMLElement>('mat-dialog-container')!;
  const pulsar = async (raiz: HTMLElement, texto: string) => {
    const boton = [...raiz.querySelectorAll('button')].find((b) => b.textContent.trim() === texto)!;
    boton.click();
    await fixture.whenStable();
  };
  const enviar = async () => {
    const evento = new Event('submit', { cancelable: true });
    cuadro().querySelector('form')!.dispatchEvent(evento);
    expect(evento.defaultPrevented).toBe(true);
    await fixture.whenStable();
  };
  const iniciar = async (administrador = true) => {
    TestBed.overrideProvider(AuthService, { useValue: { esAdministrador: () => administrador } });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(ProductosComponent);
    pantalla = fixture.nativeElement as HTMLElement;
    fixture.detectChanges();
    if (administrador) {
      http.expectOne('/api/productos').flush([VIEJA, LIMON]);
      http.expectOne('/api/categorias').flush([{ idCategoria: 1, nombreCategoria: 'Bebidas', activo: true }]);
    }
    await fixture.whenStable();
  };
  const abrirEdicion = async (producto = LIMON) => {
    await pulsar(pantalla, 'Editar');
    http.expectOne('/api/productos/8').flush(producto);
    await fixture.whenStable();
  };

  beforeEach(() => {
    registerLocaleData(localeEsEc);
    preguntar.mockReset();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: ConfirmacionService, useValue: { preguntar } },
        { provide: LOCALE_ID, useValue: 'es-EC' },
        { provide: DEFAULT_CURRENCY_CODE, useValue: 'USD' },
      ],
    });
  });

  afterEach(() => TestBed.inject(MatDialog).closeAll());

  it('oculta los desactivados y busca sin tildes', async () => {
    await iniciar();
    expect(pantalla.querySelectorAll('tbody tr').length).toBe(1);
    await escribir(pantalla.querySelector('input')!, 'LIMON');
    expect(pantalla.querySelector('tbody')!.textContent).toContain('Té helado de limón');
    await escribir(pantalla.querySelector('input')!, 'zzz');
    expect(pantalla.textContent).toContain('No hay productos con ese nombre o código');
  });

  it('vuelve a activar un producto desactivado', async () => {
    await iniciar();
    pantalla.querySelector<HTMLInputElement>('input[type=checkbox]')!.click();
    await fixture.whenStable();
    await pulsar(pantalla, 'Volver a activar');
    http.expectOne({ method: 'PUT', url: '/api/productos/9/activacion' }).flush({ ...VIEJA, activo: true });
    http.expectOne('/api/productos').flush([]);
    http.expectOne('/api/categorias').flush([]);
    await fixture.whenStable();
    expect(pantalla.textContent).toContain('Gaseosa descontinuada está activo otra vez');
  });

  it('sin stock mínimo envía null para que el servidor guarde 5 (RF-06)', async () => {
    await iniciar();
    await abrirEdicion();
    await escribir(cuadro().querySelector('#producto-minimo')!, '');
    await enviar();
    const peticion = http.expectOne({ method: 'PUT', url: '/api/productos/8' });
    expect(peticion.request.body).toEqual({
      codigoBarras: '2900000000008',
      nombreProducto: 'Té helado de limón',
      idCategoria: 1,
      costo: 0.55,
      precioVenta: 0.85,
      stockMinimo: null,
      idProductoPaquete: null,
      unidadesPorPaquete: null,
    });
    expect(preguntar).not.toHaveBeenCalled();
  });

  it('un código repetido se avisa en el cuadro y conserva lo escrito (RF-06)', async () => {
    await iniciar();
    await abrirEdicion();
    await escribir(cuadro().querySelector('#producto-codigo')!, '123');
    await enviar();
    http
      .expectOne({ method: 'PUT', url: '/api/productos/8' })
      .flush({ mensaje: 'Ya existe un producto con ese código' }, { status: 409, statusText: 'Conflict' });
    await fixture.whenStable();
    expect(cuadro().textContent).toContain('Ya existe un producto con ese código');
    expect(cuadro().querySelector<HTMLInputElement>('#producto-codigo')!.value).toBe('123');
  });

  it.each([
    ['0,55', 'El precio es igual al costo'],
    ['0,50', 'El precio es menor que el costo'],
  ])('un precio de %s pide confirmación y, si se cancela, no se guarda (RF-08)', async (precio, titulo) => {
    await iniciar();
    preguntar.mockReturnValue(of(undefined));
    await pulsar(pantalla, 'Precio');
    await escribir(cuadro().querySelector('input')!, precio);
    await enviar();
    expect(preguntar.mock.calls[0][0].titulo).toBe(titulo);
    http.expectNone('/api/productos/8/precio');

    preguntar.mockReturnValue(of('accion'));
    await enviar();
    expect(http.expectOne('/api/productos/8/precio').request.method).toBe('PUT');
  });

  it('un producto suelto exige elegir su paquete (RN-04)', async () => {
    await iniciar();
    await abrirEdicion();
    cuadro().querySelector<HTMLInputElement>('input[type=checkbox]')!.click();
    await fixture.whenStable();
    await escribir(cuadro().querySelector('#producto-paquete')!, 'algo');
    await enviar();
    http.expectNone({ method: 'PUT', url: '/api/productos/8' });
    expect(cuadro().textContent).toContain('Elige de la lista el paquete del que sale');
  });

  it('el cajero solo consulta: no pide la lista con costos ni ve acciones', async () => {
    await iniciar(false);
    http.expectNone('/api/productos');
    expect(pantalla.querySelectorAll('button').length).toBe(0);
    expect(pantalla.textContent).not.toContain('Costo');
  });
});
