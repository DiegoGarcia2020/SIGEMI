import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { MatDialog } from '@angular/material/dialog';
import { of } from 'rxjs';
import { ConfirmacionService } from '../compartido/confirmacion.service';
import { CategoriasComponent } from './categorias.component';

const TODAS = '/api/categorias?incluirDesactivadas=true';

describe('CategoriasComponent (RF-05)', () => {
  const preguntar = vi.fn();
  let fixture: ComponentFixture<CategoriasComponent>;
  let http: HttpTestingController;
  let pantalla: HTMLElement;
  const cuadro = () => document.querySelector<HTMLElement>('mat-dialog-container')!;
  const pulsar = async (texto: string) => {
    [...pantalla.querySelectorAll('button')].find((b) => b.textContent.trim() === texto)!.click();
    await fixture.whenStable();
  };
  const guardar = async (nombre: string) => {
    const campo = cuadro().querySelector('input')!;
    campo.value = nombre;
    campo.dispatchEvent(new Event('input'));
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
    fixture = TestBed.createComponent(CategoriasComponent);
    pantalla = fixture.nativeElement as HTMLElement;
    fixture.detectChanges();
    http.expectOne(TODAS).flush([
      { idCategoria: 1, nombreCategoria: 'Bebidas', activo: true },
      { idCategoria: 2, nombreCategoria: 'Juguetes', activo: false },
    ]);
    await fixture.whenStable();
  });

  afterEach(() => TestBed.inject(MatDialog).closeAll());

  it('crea una categoría y vuelve a cargar la lista', async () => {
    await pulsar('Nueva categoría');
    await guardar('  Lácteos ');
    const peticion = http.expectOne({ method: 'POST', url: '/api/categorias' });
    expect(peticion.request.body).toEqual({ idCategoria: null, nombreCategoria: 'Lácteos', activo: null });
    peticion.flush({ idCategoria: 2, nombreCategoria: 'Lácteos', activo: true });
    http.expectOne(TODAS).flush([]);
  });

  it('no envía un nombre vacío', async () => {
    await pulsar('Nueva categoría');
    await guardar('   ');
    http.expectNone({ method: 'POST', url: '/api/categorias' });
    expect(cuadro().textContent).toContain('Escribe el nombre de la categoría');
  });

  it('al editar muestra el error del servidor', async () => {
    await pulsar('Editar');
    expect(cuadro().querySelector('input')!.value).toBe('Bebidas');
    await guardar('Snacks');
    http
      .expectOne({ method: 'PUT', url: '/api/categorias/1' })
      .flush({ mensaje: 'Ya existe una categoría con ese nombre' }, { status: 409, statusText: 'Conflict' });
    await fixture.whenStable();
    expect(cuadro().textContent).toContain('Ya existe una categoría con ese nombre');
  });

  it('muestra las desactivadas si se pide y las vuelve a activar', async () => {
    expect(pantalla.textContent).not.toContain('Juguetes');
    pantalla.querySelector<HTMLInputElement>('input[type=checkbox]')!.click();
    await fixture.whenStable();
    expect(pantalla.textContent).toContain('Juguetes');
    await pulsar('Volver a activar');
    const peticion = http.expectOne({ method: 'PUT', url: '/api/categorias/2' });
    expect(peticion.request.body).toEqual({ idCategoria: 2, nombreCategoria: 'Juguetes', activo: true });
  });

  it('desactiva solo si se confirma', async () => {
    preguntar.mockReturnValue(of(undefined));
    await pulsar('Desactivar');
    http.expectNone({ method: 'DELETE', url: '/api/categorias/1' });
    preguntar.mockReturnValue(of('accion'));
    await pulsar('Desactivar');
    http.expectOne({ method: 'DELETE', url: '/api/categorias/1' });
  });
});
