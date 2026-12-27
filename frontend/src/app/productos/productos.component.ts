import { CurrencyPipe } from '@angular/common';
import { Component, OnInit, TemplateRef, computed, inject, signal, viewChild } from '@angular/core';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { MatAutocompleteModule } from '@angular/material/autocomplete';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatDialog, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { Observable, catchError, debounceTime, finalize, forkJoin, map, of, switchMap, tap } from 'rxjs';
import { AuthService } from '../acceso/auth.service';
import { ConfirmacionService } from '../compartido/confirmacion.service';
import { aDolares, escribirMonto, formatearDinero, leerCentavos } from '../compartido/dinero';
import { mensajeDeError } from '../compartido/errores';
import { abrirFormulario } from '../compartido/formulario-dialogo';
import { leerEntero, normalizar } from '../compartido/texto';
import { CatalogoApiService } from './catalogo-api.service';
import { CategoriaDTO, ProductoDTO, ProductoDetalleDTO, ProductoRequest } from './producto.dto';

const ESPERA_BUSQUEDA_MS = 200;
/** Lo que devuelve como máximo la búsqueda de la caja (RF-07). */
const MAXIMO_BUSQUEDA = 20;

/** Dato que falta o está mal: qué decir y qué campo enfocar. */
interface Problema {
  campo: string;
  mensaje: string;
}

/** Catálogo: el administrador lo mantiene (RF-06, RF-08) y el cajero consulta precio y stock (RF-07). */
@Component({
  selector: 'app-productos',
  imports: [
    CurrencyPipe,
    MatAutocompleteModule,
    MatButtonModule,
    MatCheckboxModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    ReactiveFormsModule,
  ],
  templateUrl: './productos.component.html',
  styleUrl: './productos.component.scss',
})
export class ProductosComponent implements OnInit {
  private readonly catalogoApi = inject(CatalogoApiService);
  private readonly confirmacion = inject(ConfirmacionService);
  private readonly dialogos = inject(MatDialog);
  private readonly plantillaProducto = viewChild.required<TemplateRef<unknown>>('plantillaProducto');
  private readonly plantillaPrecio = viewChild.required<TemplateRef<unknown>>('plantillaPrecio');
  private cuadro?: MatDialogRef<unknown>;

  protected readonly esAdministrador = inject(AuthService).esAdministrador();
  protected readonly maximoBusqueda = MAXIMO_BUSQUEDA;
  protected readonly busqueda = new FormControl('', { nonNullable: true });
  protected readonly verDesactivados = new FormControl(false, { nonNullable: true });
  protected readonly formulario = new FormGroup({
    codigoBarras: new FormControl('', { nonNullable: true }),
    nombreProducto: new FormControl('', { nonNullable: true }),
    idCategoria: new FormControl<number | null>(null),
    costo: new FormControl('', { nonNullable: true }),
    precioVenta: new FormControl('', { nonNullable: true }),
    stockMinimo: new FormControl('', { nonNullable: true }),
    esSuelto: new FormControl(false, { nonNullable: true }),
    /** Texto mientras se busca; el producto cuando se elige de la lista. */
    paquete: new FormControl<ProductoDetalleDTO | string>('', { nonNullable: true }),
    unidadesPorPaquete: new FormControl('', { nonNullable: true }),
  });
  protected readonly formularioPrecio = new FormGroup({ precioVenta: new FormControl('', { nonNullable: true }) });

  /** undefined mientras se cargan por primera vez. */
  protected readonly productos = signal<ProductoDetalleDTO[] | undefined>(undefined);
  protected readonly categorias = signal<CategoriaDTO[]>([]);
  /** Resultados del cajero; null si no ha buscado. */
  protected readonly encontrados = signal<ProductoDTO[] | null>(null);
  /** Producto que se edita; null si es nuevo. */
  protected readonly editado = signal<ProductoDetalleDTO | null>(null);
  protected readonly mensaje = signal('');
  protected readonly mensajeError = signal('');
  protected readonly errorFormulario = signal('');
  protected readonly guardando = signal(false);

  private readonly texto = toSignal(this.busqueda.valueChanges, { initialValue: '' });
  private readonly incluirDesactivados = toSignal(this.verDesactivados.valueChanges, { initialValue: false });
  private readonly textoPaquete = toSignal(this.formulario.controls.paquete.valueChanges, { initialValue: '' });
  protected readonly esSuelto = toSignal(this.formulario.controls.esSuelto.valueChanges, { initialValue: false });

  protected readonly visibles = computed(() => {
    const buscado = normalizar(this.texto());
    return (this.productos() ?? []).filter(
      (producto) =>
        (producto.activo || this.incluirDesactivados()) &&
        (normalizar(producto.nombreProducto).includes(buscado) || producto.codigoBarras.startsWith(buscado)),
    );
  });
  /** Productos que pueden ser el paquete: activos, que no son sueltos ni el mismo que se edita (RN-04). */
  protected readonly paquetes = computed(() => {
    const escrito = this.textoPaquete();
    const buscado = normalizar(typeof escrito === 'string' ? escrito : escrito.nombreProducto);
    return (this.productos() ?? [])
      .filter(
        (producto) =>
          producto.activo &&
          producto.idProductoPaquete === null &&
          producto.idProducto !== this.editado()?.idProducto &&
          (normalizar(producto.nombreProducto).includes(buscado) || producto.codigoBarras.startsWith(buscado)),
      )
      .slice(0, MAXIMO_BUSQUEDA);
  });
  /** Las activas y, si está desactivada, la que ya tenía el producto, para poder conservarla. */
  protected readonly categoriasElegibles = computed(() => {
    const categorias = this.categorias();
    const editado = this.editado();
    if (!editado || categorias.some((categoria) => categoria.idCategoria === editado.idCategoria)) {
      return categorias;
    }
    return [
      ...categorias,
      { idCategoria: editado.idCategoria, nombreCategoria: `${editado.categoria} (desactivada)`, activo: false },
    ];
  });

  constructor() {
    if (!this.esAdministrador) {
      this.busqueda.valueChanges
        .pipe(
          debounceTime(ESPERA_BUSQUEDA_MS),
          switchMap((texto) => this.consultar(texto)),
          takeUntilDestroyed(),
        )
        .subscribe((productos) => this.encontrados.set(productos));
    }
  }

  ngOnInit(): void {
    if (this.esAdministrador) {
      this.cargar();
    }
  }

  cargar(): void {
    this.mensajeError.set('');
    forkJoin({
      productos: this.catalogoApi.listarProductos(),
      categorias: this.catalogoApi.listarCategorias(),
    }).subscribe({
      next: ({ productos, categorias }) => {
        this.productos.set(productos);
        this.categorias.set(categorias);
      },
      error: (error: unknown) => this.mensajeError.set(mensajeDeError(error)),
    });
  }

  crear(): void {
    this.abrirProducto(null);
  }

  /** Pide el producto otra vez para no editar datos viejos (RTF-10, H02). */
  editar(producto: ProductoDetalleDTO): void {
    this.mensaje.set('');
    this.catalogoApi.obtenerProducto(producto.idProducto).subscribe({
      next: (actual) => this.abrirProducto(actual),
      error: (error: unknown) => this.mensajeError.set(mensajeDeError(error)),
    });
  }

  guardar(): void {
    if (this.guardando()) {
      return;
    }
    const problema = this.revisar();
    this.errorFormulario.set(problema?.mensaje ?? '');
    if (problema) {
      document.getElementById(`producto-${problema.campo}`)?.focus();
      return;
    }
    const datos = this.armarPeticion();
    const editado = this.editado();
    const cambianMontos = datos.costo !== editado?.costo || datos.precioVenta !== editado?.precioVenta;
    this.siAceptaElPrecio(datos.costo, datos.precioVenta, cambianMontos, () =>
      this.enviar(
        this.catalogoApi.guardarProducto(editado?.idProducto ?? null, datos),
        (guardado) => `Se guardó ${guardado.nombreProducto}`,
      ),
    );
  }

  abrirPrecio(producto: ProductoDetalleDTO): void {
    this.editado.set(producto);
    this.formularioPrecio.setValue({ precioVenta: escribirMonto(producto.precioVenta) });
    this.abrirCuadro(this.plantillaPrecio(), '480px');
  }

  /** Las ventas anteriores conservan su precio (RF-08). */
  cambiarPrecio(producto: ProductoDetalleDTO): void {
    const precio = leerCentavos(this.formularioPrecio.controls.precioVenta.value);
    if (this.guardando()) {
      return;
    }
    if (!precio) {
      this.errorFormulario.set('Escribe un precio mayor que cero, por ejemplo 1,25');
      return;
    }
    this.errorFormulario.set('');
    this.siAceptaElPrecio(producto.costo, aDolares(precio), true, () =>
      this.enviar(
        this.catalogoApi.cambiarPrecio(producto.idProducto, aDolares(precio)),
        (guardado) => `${guardado.nombreProducto} ahora cuesta ${formatearDinero(precio)}`,
      ),
    );
  }

  desactivar(producto: ProductoDetalleDTO): void {
    this.mensaje.set('');
    this.confirmacion
      .preguntar({
        titulo: `¿Desactivar ${producto.nombreProducto}?`,
        texto: 'Deja de venderse y su historial se conserva. Para recuperarlo, marca «Ver desactivados».',
        accion: 'Desactivar producto',
      })
      .subscribe((respuesta) => {
        if (respuesta === 'accion') {
          this.enviarDesactivacion(producto);
        }
      });
  }

  reactivar(producto: ProductoDetalleDTO): void {
    this.mensaje.set('');
    this.catalogoApi.reactivarProducto(producto.idProducto).subscribe({
      next: () => {
        this.mensaje.set(`${producto.nombreProducto} está activo otra vez`);
        this.cargar();
      },
      error: (error: unknown) => this.mensajeError.set(mensajeDeError(error)),
    });
  }

  protected mostrarPaquete(paquete: ProductoDetalleDTO | string | null): string {
    return typeof paquete === 'string' ? paquete : (paquete?.nombreProducto ?? '');
  }

  private consultar(texto: string): Observable<ProductoDTO[] | null> {
    this.mensajeError.set('');
    if (!texto.trim()) {
      return of(null);
    }
    return this.catalogoApi.buscarPorNombre(texto.trim()).pipe(
      catchError((error: unknown) => {
        this.mensajeError.set(mensajeDeError(error));
        return of(null);
      }),
    );
  }

  private abrirProducto(producto: ProductoDetalleDTO | null): void {
    this.editado.set(producto);
    const paquete = this.productos()?.find((otro) => otro.idProducto === producto?.idProductoPaquete);
    this.formulario.reset({
      codigoBarras: producto?.codigoBarras ?? '',
      nombreProducto: producto?.nombreProducto ?? '',
      idCategoria: producto?.idCategoria ?? null,
      costo: producto ? escribirMonto(producto.costo) : '',
      precioVenta: producto ? escribirMonto(producto.precioVenta) : '',
      stockMinimo: producto ? String(producto.stockMinimo) : '',
      esSuelto: !!producto?.idProductoPaquete,
      paquete: paquete ?? '',
      unidadesPorPaquete: producto?.unidadesPorPaquete ? String(producto.unidadesPorPaquete) : '',
    });
    this.abrirCuadro(this.plantillaProducto(), '760px');
  }

  private abrirCuadro(plantilla: TemplateRef<unknown>, ancho: string): void {
    this.mensaje.set('');
    this.errorFormulario.set('');
    this.cuadro = abrirFormulario(this.dialogos, plantilla, ancho);
  }

  /** El servidor valida siempre; aquí se ayuda a corregir antes de enviar (A13, E43). */
  private revisar(): Problema | null {
    const datos = this.formulario.getRawValue();
    const problemas: [boolean, string, string][] = [
      [!datos.codigoBarras.trim(), 'codigo', 'Escribe o escanea el código del producto'],
      [!datos.nombreProducto.trim(), 'nombre', 'Escribe el nombre del producto'],
      [datos.idCategoria === null, 'categoria', 'Elige la categoría'],
      [leerCentavos(datos.costo) === null, 'costo', 'Escribe el costo, por ejemplo 0,80'],
      [!leerCentavos(datos.precioVenta), 'precio', 'Escribe un precio mayor que cero, por ejemplo 1,25'],
      [
        !!datos.stockMinimo.trim() && leerEntero(datos.stockMinimo) === null,
        'minimo',
        'El stock mínimo es un número entero, por ejemplo 5',
      ],
      [datos.esSuelto && typeof datos.paquete === 'string', 'paquete', 'Elige de la lista el paquete del que sale'],
      [
        datos.esSuelto && (leerEntero(datos.unidadesPorPaquete) ?? 0) < 2,
        'unidades',
        'Escribe cuántas unidades trae el paquete: 2 o más',
      ],
    ];
    const encontrado = problemas.find(([falla]) => falla);
    return encontrado ? { campo: encontrado[1], mensaje: encontrado[2] } : null;
  }

  private armarPeticion(): ProductoRequest {
    const datos = this.formulario.getRawValue();
    const paquete = datos.esSuelto && typeof datos.paquete !== 'string' ? datos.paquete : null;
    return {
      codigoBarras: datos.codigoBarras.trim(),
      nombreProducto: datos.nombreProducto.trim(),
      idCategoria: datos.idCategoria ?? 0,
      costo: aDolares(leerCentavos(datos.costo) ?? 0),
      precioVenta: aDolares(leerCentavos(datos.precioVenta) ?? 0),
      stockMinimo: leerEntero(datos.stockMinimo),
      idProductoPaquete: paquete?.idProducto ?? null,
      unidadesPorPaquete: paquete ? leerEntero(datos.unidadesPorPaquete) : null,
    };
  }

  /** Un precio menor o igual al costo se permite, pero hay que confirmarlo (RF-08, RN-02). */
  private siAceptaElPrecio(costo: number, precio: number, preguntar: boolean, continuar: () => void): void {
    if (!preguntar || precio > costo) {
      continuar();
      return;
    }
    this.confirmacion
      .preguntar({
        titulo: precio === costo ? 'El precio es igual al costo' : 'El precio es menor que el costo',
        texto: `Cuesta ${escribirDolares(costo)} y se vendería a ${escribirDolares(precio)}: no deja ganancia.`,
        accion: 'Guardar así',
      })
      .subscribe((respuesta) => {
        if (respuesta === 'accion') {
          continuar();
        }
      });
  }

  private enviar(peticion: Observable<ProductoDetalleDTO>, describir: (guardado: ProductoDetalleDTO) => string): void {
    this.guardando.set(true);
    peticion
      .pipe(
        map(describir),
        tap(() => this.cuadro?.close()),
        finalize(() => this.guardando.set(false)),
      )
      .subscribe({
        next: (mensaje) => {
          this.mensaje.set(mensaje);
          this.cargar();
        },
        error: (error: unknown) => this.errorFormulario.set(mensajeDeError(error)),
      });
  }

  private enviarDesactivacion(producto: ProductoDetalleDTO): void {
    this.catalogoApi.desactivarProducto(producto.idProducto).subscribe({
      next: () => {
        this.mensaje.set(`Se desactivó ${producto.nombreProducto}`);
        this.cargar();
      },
      error: (error: unknown) => this.mensajeError.set(mensajeDeError(error)),
    });
  }
}

function escribirDolares(dolares: number): string {
  return formatearDinero(Math.round(dolares * 100));
}
