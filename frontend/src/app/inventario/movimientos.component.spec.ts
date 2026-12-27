import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { AuthService } from '../acceso/auth.service';
import { ConfirmacionService } from '../compartido/confirmacion.service';
import { MovimientosComponent } from './movimientos.component';

const SUELTO = {
  idProducto: 29,
  codigoBarras: '25',
  nombreProducto: 'Caramelo (unidad)',
  stock: 3,
  idProductoPaquete: 13,
  unidadesPorPaquete: 50,
  stockPaquete: 4,
};

describe('MovimientosComponent', () => {
  const preguntar = vi.fn();
  let fixture: ComponentFixture<MovimientosComponent>;
  let http: HttpTestingController;
  let pantalla: HTMLElement;
  const escribir = (id: string, texto: string) => {
    const campo = pantalla.querySelector<HTMLInputElement>(`#${id}`)!;
    campo.value = texto;
    campo.dispatchEvent(new Event('input'));
  };
  const elegir = async (id: string) => {
    escribir(id, '25');
    pantalla.querySelector(`#${id}`)!.dispatchEvent(new KeyboardEvent('keydown', { key: 'Enter', cancelable: true }));
    http.expectOne('/api/productos/codigo/25').flush(SUELTO);
    await fixture.whenStable();
  };
  const enviar = async (id: string) => {
    const evento = new Event('submit', { cancelable: true });
    pantalla.querySelector(`#${id}`)!.closest('form')!.dispatchEvent(evento);
    expect(evento.defaultPrevented).toBe(true);
    await fixture.whenStable();
  };
  const iniciar = (administrador: boolean) => {
    TestBed.overrideProvider(AuthService, { useValue: { esAdministrador: () => administrador } });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(MovimientosComponent);
    pantalla = fixture.nativeElement as HTMLElement;
    fixture.detectChanges();
  };

  beforeEach(() => {
    preguntar.mockReset();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: ConfirmacionService, useValue: { preguntar } },
      ],
    });
  });

  it('no deja dar de baja más unidades de las que hay (RF-12)', async () => {
    iniciar(true);
    await elegir('baja-producto');
    escribir('baja-cantidad', '4');
    escribir('baja-motivo', 'Vencido');
    await enviar('baja-cantidad');
    expect(pantalla.textContent).toContain('Solo hay 3 unidades');
    expect(preguntar).not.toHaveBeenCalled();
  });

  it('confirma la baja y la registra', async () => {
    iniciar(true);
    await elegir('baja-producto');
    escribir('baja-cantidad', '2');
    escribir('baja-motivo', ' Vencido ');
    preguntar.mockReturnValue(of('accion'));
    await enviar('baja-cantidad');
    expect(preguntar.mock.calls[0][0].texto).toContain('Quedarán 1 en stock');
    const peticion = http.expectOne('/api/movimientos');
    expect(peticion.request.body).toEqual({ idProducto: 29, tipoMovimiento: 'BAJA', cantidad: 2, motivo: 'Vencido' });
    peticion.flush({ producto: 'Caramelo (unidad)', stockResultante: 1 });
    await fixture.whenStable();
    expect(pantalla.textContent).toContain('Se dio de baja 2 unidades de Caramelo (unidad). Quedan 1');
  });

  it('el cajero solo abre paquetes (RF-13)', async () => {
    iniciar(false);
    expect(pantalla.querySelector('#baja-producto')).toBeNull();
    await elegir('paquete-producto');
    escribir('paquete-cantidad', '5');
    await enviar('paquete-cantidad');
    expect(pantalla.textContent).toContain('Solo hay 4 paquetes');

    escribir('paquete-cantidad', '1');
    await enviar('paquete-cantidad');
    const peticion = http.expectOne('/api/movimientos/apertura-paquete');
    expect(peticion.request.body).toEqual({ idProductoSuelto: 29, paquetes: 1 });
    peticion.flush([
      { producto: 'Caramelos, paquete de 50', stockResultante: 3 },
      { producto: 'Caramelo (unidad)', stockResultante: 53 },
    ]);
    await fixture.whenStable();
    expect(pantalla.textContent).toContain('Ahora hay 3 de Caramelos, paquete de 50. Ahora hay 53 de Caramelo');
  });
});
