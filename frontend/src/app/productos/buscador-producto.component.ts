import { Component, inject, input, output, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MatAutocompleteModule } from '@angular/material/autocomplete';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { Observable, catchError, debounceTime, map, of, switchMap, tap } from 'rxjs';
import { mensajeDeError } from '../compartido/errores';
import { CatalogoApiService } from './catalogo-api.service';
import { ProductoDTO } from './producto.dto';

const ESPERA_BUSQUEDA_MS = 200;

/** Campo para elegir un producto activo por nombre o código, también con el lector. Lo usan ingresos y movimientos. */
@Component({
  selector: 'app-buscador-producto',
  imports: [MatAutocompleteModule, MatFormFieldModule, MatInputModule, ReactiveFormsModule],
  template: `
    <mat-form-field appearance="outline" subscriptSizing="dynamic">
      <mat-label>{{ etiqueta() }}</mat-label>
      <input
        #disparador="matAutocompleteTrigger"
        matInput
        autocomplete="off"
        [id]="idCampo()"
        [formControl]="busqueda"
        [matAutocomplete]="lista"
        (keydown.enter)="elegirConEnter($event, disparador.activeOption !== null)"
      />
      <mat-autocomplete #lista (optionSelected)="elegir($event.option.value)">
        @for (producto of encontrados(); track producto.idProducto) {
          <mat-option [value]="producto">
            {{ producto.nombreProducto }}
            @if (producto.idProductoPaquete) {
              <span class="etiqueta-texto">Suelto</span>
            }
          </mat-option>
        }
      </mat-autocomplete>
    </mat-form-field>
    <p class="error" role="status">{{ mensaje() }}</p>
  `,
  styles: `
    mat-form-field {
      width: 100%;
    }
  `,
})
export class BuscadorProductoComponent {
  private readonly catalogoApi = inject(CatalogoApiService);

  readonly idCampo = input.required<string>();
  readonly etiqueta = input('Código o nombre del producto');
  /** Solo los que salen de un paquete (RF-13). */
  readonly soloSueltos = input(false);
  readonly elegido = output<ProductoDTO>();

  protected readonly busqueda = new FormControl('', { nonNullable: true });
  protected readonly encontrados = signal<ProductoDTO[]>([]);
  protected readonly mensaje = signal('');

  constructor() {
    this.busqueda.valueChanges
      .pipe(
        // Los resultados anteriores se quitan al instante: si no, Enter podría elegir otro producto.
        tap(() => this.encontrados.set([])),
        debounceTime(ESPERA_BUSQUEDA_MS),
        switchMap((texto) => this.buscar(texto.trim())),
        takeUntilDestroyed(),
      )
      .subscribe((productos) => this.encontrados.set(productos));
  }

  protected elegir(producto: ProductoDTO): void {
    this.busqueda.setValue('');
    this.mensaje.set('');
    this.elegido.emit(producto);
  }

  /** El lector escribe el código y envía Enter antes de que llegue la lista: ese código se busca directo. */
  protected elegirConEnter(evento: Event, hayOpcionMarcada: boolean): void {
    evento.preventDefault();
    const texto = this.busqueda.value.trim();
    if (hayOpcionMarcada || !texto) {
      return; // La opción marcada con las flechas la elige mat-autocomplete.
    }
    const encontrados = this.encontrados();
    const producto = encontrados.find((otro) => otro.codigoBarras === texto) ?? encontrados[0];
    if (producto) {
      this.elegir(producto);
    } else if (/^\d+$/.test(texto)) {
      this.buscarCodigo(texto);
    }
  }

  private buscarCodigo(codigo: string): void {
    this.busqueda.setValue('');
    this.catalogoApi.buscarPorCodigo(codigo).subscribe({
      next: (producto) => {
        if (this.sirve(producto)) {
          this.elegir(producto);
        } else {
          this.mensaje.set(`${producto.nombreProducto} no se vende suelto`);
        }
      },
      error: (error: unknown) => this.mensaje.set(mensajeDeError(error)),
    });
  }

  private buscar(texto: string): Observable<ProductoDTO[]> {
    if (!texto) {
      return of([]);
    }
    this.mensaje.set('');
    return this.catalogoApi.buscarPorNombre(texto).pipe(
      map((productos) => productos.filter((producto) => this.sirve(producto))),
      tap((productos) => {
        if (productos.length === 0) {
          this.mensaje.set(`No hay productos ${this.soloSueltos() ? 'sueltos' : 'activos'} con ese nombre o código`);
        }
      }),
      catchError((error: unknown) => {
        this.mensaje.set(mensajeDeError(error));
        return of([]);
      }),
    );
  }

  private sirve(producto: ProductoDTO): boolean {
    return !this.soloSueltos() || producto.idProductoPaquete !== null;
  }
}
