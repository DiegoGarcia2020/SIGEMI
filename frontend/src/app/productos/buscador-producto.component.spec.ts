import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { BuscadorProductoComponent } from './buscador-producto.component';
import { ProductoDTO } from './producto.dto';

const PAQUETE = { idProducto: 1, codigoBarras: '21', nombreProducto: 'Caramelos', idProductoPaquete: null };
const SUELTO = { idProducto: 2, codigoBarras: '25', nombreProducto: 'Caramelo (unidad)', idProductoPaquete: 1 };

describe('BuscadorProductoComponent', () => {
  let fixture: ComponentFixture<BuscadorProductoComponent>;
  let http: HttpTestingController;
  let campo: HTMLInputElement;
  let elegidos: ProductoDTO[];
  const escribir = (texto: string) => {
    campo.value = texto;
    campo.dispatchEvent(new Event('input'));
  };
  const enter = () => {
    const evento = new KeyboardEvent('keydown', { key: 'Enter', cancelable: true });
    campo.dispatchEvent(evento);
    expect(evento.defaultPrevented).toBe(true); // No envía el formulario donde está el buscador.
  };
  const iniciar = (soloSueltos: boolean) => {
    fixture = TestBed.createComponent(BuscadorProductoComponent);
    fixture.componentRef.setInput('idCampo', 'buscar');
    fixture.componentRef.setInput('soloSueltos', soloSueltos);
    elegidos = [];
    fixture.componentInstance.elegido.subscribe((producto) => elegidos.push(producto));
    fixture.detectChanges();
    campo = (fixture.nativeElement as HTMLElement).querySelector('input')!;
  };

  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
    http = TestBed.inject(HttpTestingController);
  });

  it('el lector envía Enter antes de la lista: busca ese código', async () => {
    iniciar(false);
    escribir('21');
    enter();
    http.expectOne('/api/productos/codigo/21').flush(PAQUETE);
    expect(elegidos).toEqual([PAQUETE]);
    await fixture.whenStable();
    expect(campo.value).toBe('');
  });

  it('al buscar un suelto no ofrece ni acepta paquetes (RF-13)', async () => {
    iniciar(true);
    escribir('caramelo');
    await vi.waitFor(() => http.expectOne('/api/productos?texto=caramelo').flush([PAQUETE, SUELTO]));
    enter();
    expect(elegidos).toEqual([SUELTO]);

    escribir('21');
    enter();
    http.expectOne('/api/productos/codigo/21').flush(PAQUETE);
    await fixture.whenStable();
    expect(elegidos.length).toBe(1);
    expect((fixture.nativeElement as HTMLElement).textContent).toContain('Caramelos no se vende suelto');
  });
});
