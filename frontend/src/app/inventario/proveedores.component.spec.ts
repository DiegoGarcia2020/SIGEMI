import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { MatDialog } from '@angular/material/dialog';
import { of } from 'rxjs';
import { ConfirmacionService } from '../compartido/confirmacion.service';
import { ProveedoresComponent } from './proveedores.component';

describe('ProveedoresComponent (RF-09)', () => {
  const preguntar = vi.fn();
  let fixture: ComponentFixture<ProveedoresComponent>;
  let http: HttpTestingController;
  let pantalla: HTMLElement;
  const cuadro = () => document.querySelector<HTMLElement>('mat-dialog-container')!;
  const pulsar = async (texto: string) => {
    [...pantalla.querySelectorAll('button')].find((b) => b.textContent.trim() === texto)!.click();
    await fixture.whenStable();
  };
  const escribir = (campo: string, texto: string) => {
    const entrada = document.querySelector<HTMLInputElement>(campo)!;
    entrada.value = texto;
    entrada.dispatchEvent(new Event('input'));
  };
  const guardar = async () => {
    cuadro()
      .querySelector('form')!
      .dispatchEvent(new Event('submit', { cancelable: true }));
    await fixture.whenStable();
  };

  beforeEach(async () => {
    preguntar.mockReset();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: ConfirmacionService, useValue: { preguntar } },
      ],
    });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(ProveedoresComponent);
    pantalla = fixture.nativeElement as HTMLElement;
    fixture.detectChanges();
    http
      .expectOne('/api/proveedores')
      .flush([{ idProveedor: 1, nombreProveedor: 'Papelería Sur', telefono: '0990000001', ruc: null, activo: true }]);
    await fixture.whenStable();
  });

  afterEach(() => TestBed.inject(MatDialog).closeAll());

  it('basta con el nombre: lo demás se envía nulo', async () => {
    await pulsar('Nuevo proveedor');
    escribir('#proveedor-nombre', ' Confites del Río ');
    await guardar();
    const peticion = http.expectOne({ method: 'POST', url: '/api/proveedores' });
    expect(peticion.request.body).toEqual({
      idProveedor: null,
      nombreProveedor: 'Confites del Río',
      telefono: null,
      ruc: null,
      activo: null,
    });
  });

  it.each([
    ['#proveedor-nombre', ' ', 'Escribe el nombre del proveedor'],
    ['#proveedor-telefono', '099-123', 'El teléfono lleva entre 7 y 15 números'],
    ['#proveedor-ruc', '12345', 'El RUC lleva 13 números'],
  ])('avisa antes de enviar si %s no es válido', async (campo, texto, mensaje) => {
    await pulsar('Editar');
    escribir(campo, texto);
    await guardar();
    expect(cuadro().textContent).toContain(mensaje);
    http.expectNone({ method: 'PUT', url: '/api/proveedores/1' });
  });

  it('desactiva solo si se confirma', async () => {
    preguntar.mockReturnValue(of(undefined));
    await pulsar('Desactivar');
    http.expectNone({ method: 'DELETE', url: '/api/proveedores/1' });
    preguntar.mockReturnValue(of('accion'));
    await pulsar('Desactivar');
    http.expectOne({ method: 'DELETE', url: '/api/proveedores/1' });
  });

  it('busca sin tildes', async () => {
    const campo = pantalla.querySelector('input')!;
    campo.value = 'PAPELERIA';
    campo.dispatchEvent(new Event('input'));
    await fixture.whenStable();
    expect(pantalla.querySelectorAll('tbody tr').length).toBe(1);
  });
});
