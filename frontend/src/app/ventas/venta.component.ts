import { CurrencyPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import {
  ApplicationRef,
  Component,
  DestroyRef,
  ElementRef,
  OnInit,
  computed,
  inject,
  signal,
  viewChild,
} from '@angular/core';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckbox, MatCheckboxModule } from '@angular/material/checkbox';
import { MatDialog } from '@angular/material/dialog';
import { Router, RouterLink } from '@angular/router';
import { Observable, catchError, debounceTime, finalize, map, of, switchMap, tap } from 'rxjs';
import { AuthService } from '../acceso/auth.service';
import { CajaApiService } from '../caja/caja-api.service';
import { CajaDTO } from '../caja/caja.dto';
import { avisoCajaPendiente } from '../caja/caja-pendiente';
import { DatosConfirmacion } from '../compartido/confirmacion.component';
import { ConfirmacionService } from '../compartido/confirmacion.service';
import { aCentavos, aDolares, formatearDinero, leerCentavos } from '../compartido/dinero';
import { mensajeDeError, sinRespuesta } from '../compartido/errores';
import { InventarioApiService } from '../inventario/inventario-api.service';
import { CatalogoApiService } from '../productos/catalogo-api.service';
import { ProductoDTO } from '../productos/producto.dto';
import { VentaApiService } from './venta-api.service';
import { FormaPago, VentaRequest } from './venta.dto';

interface LineaVenta {
  producto: ProductoDTO;
  cantidad: number;
}

interface Resultados {
  texto: string;
  productos: ProductoDTO[];
}

interface Aviso {
  texto: string;
  tipo: 'normal' | 'aviso' | 'error';
}

const ESPERA_BUSQUEDA_MS = 200;

/** Armar, cobrar y confirmar una venta con el teclado (RF-07, RF-13, RF-15 a RF-19, RNF-05). */
@Component({
  selector: 'app-venta',
  imports: [CurrencyPipe, MatButtonModule, MatCheckboxModule, ReactiveFormsModule, RouterLink],
  templateUrl: './venta.component.html',
  styleUrl: './venta.component.scss',
  host: {
    '(document:keydown)': 'atenderAtajo($event)',
    '(window:beforeunload)': 'avisarAlRecargar($event)',
  },
})
export class VentaComponent implements OnInit {
  private readonly authService = inject(AuthService);
  private readonly cajaApi = inject(CajaApiService);
  private readonly catalogoApi = inject(CatalogoApiService);
  private readonly inventarioApi = inject(InventarioApiService);
  private readonly ventaApi = inject(VentaApiService);
  private readonly confirmacion = inject(ConfirmacionService);
  private readonly dialogos = inject(MatDialog);
  private readonly router = inject(Router);
  private readonly aplicacion = inject(ApplicationRef);
  private readonly destroyRef = inject(DestroyRef);

  private readonly campoBusqueda = viewChild<ElementRef<HTMLInputElement>>('campoBusqueda');
  private readonly campoRecibido = viewChild<ElementRef<HTMLInputElement>>('campoRecibido');
  private readonly casillaBanco = viewChild<MatCheckbox>('casillaBanco');

  protected readonly busqueda = new FormControl('', { nonNullable: true });
  protected readonly pago = new FormGroup({
    recibido: new FormControl('', { nonNullable: true }),
    bancoConfirmado: new FormControl(false, { nonNullable: true }),
    referencia: new FormControl('', { nonNullable: true, validators: Validators.maxLength(30) }),
  });

  /** undefined mientras se consulta; null si no hay una caja abierta. */
  protected readonly caja = signal<CajaDTO | null | undefined>(undefined);
  protected readonly errorCaja = signal('');
  protected readonly resultados = signal<Resultados | null>(null);
  protected readonly opcion = signal(0);
  protected readonly lineas = signal<LineaVenta[]>([]);
  protected readonly lineaElegida = signal(-1);
  protected readonly formaPago = signal<FormaPago>('EFECTIVO');
  protected readonly aviso = signal<Aviso | null>(null);
  protected readonly errorPago = signal('');
  protected readonly guardando = signal(false);

  private readonly recibido = toSignal(this.pago.controls.recibido.valueChanges, { initialValue: '' });
  private readonly totalCentavos = computed(() =>
    this.lineas().reduce((suma, linea) => suma + linea.cantidad * aCentavos(linea.producto.precioVenta), 0),
  );
  private readonly cambioCentavos = computed(() => {
    const recibido = leerCentavos(this.recibido());
    return recibido === null ? null : recibido - this.totalCentavos();
  });

  protected readonly total = computed(() => aDolares(this.totalCentavos()));
  private readonly unidades = computed(() => this.lineas().reduce((suma, linea) => suma + linea.cantidad, 0));
  protected readonly tituloTotal = computed(() => {
    const unidades = this.unidades();
    return unidades === 0 ? 'Total' : `Total, ${unidades} ${unidades === 1 ? 'unidad' : 'unidades'}`;
  });
  protected readonly falta = computed(() => (this.cambioCentavos() ?? 0) < 0);
  protected readonly cambio = computed(() => aDolares(Math.abs(this.cambioCentavos() ?? 0)));
  protected readonly cajaPendiente = computed(() => avisoCajaPendiente(this.caja()));

  constructor() {
    this.busqueda.valueChanges
      .pipe(
        // Los resultados anteriores se quitan al instante: si no, Enter podría agregar otro producto.
        tap(() => this.resultados.set(null)),
        debounceTime(ESPERA_BUSQUEDA_MS),
        switchMap((texto) => this.buscarProducto(texto)),
        takeUntilDestroyed(),
      )
      .subscribe();
  }

  ngOnInit(): void {
    this.consultarCaja();
  }

  consultarCaja(): void {
    this.errorCaja.set('');
    this.cajaApi.consultarAbierta().subscribe({
      next: (caja) => {
        this.caja.set(caja);
        this.enfocarBusqueda();
      },
      error: (error: unknown) => this.errorCaja.set(mensajeDeError(error)),
    });
  }

  /** Busca por nombre o código y deja los productos en la lista (RF-07). */
  buscarProducto(texto: string): Observable<ProductoDTO[]> {
    const buscado = texto.trim();
    if (!buscado) {
      return of([]);
    }
    return this.catalogoApi.buscarPorNombre(buscado).pipe(
      tap((productos) => {
        if (this.busqueda.value.trim() === buscado) {
          this.resultados.set({ texto: buscado, productos });
          this.opcion.set(0);
        }
      }),
      catchError((error: unknown) => {
        this.mostrarAviso(mensajeDeError(error), 'error');
        return of([]);
      }),
    );
  }

  /** Suma una unidad del producto sin pasar del stock (RF-17). */
  agregarLinea(producto: ProductoDTO): void {
    if (this.guardando()) {
      return;
    }
    const indice = this.lineas().findIndex((linea) => linea.producto.idProducto === producto.idProducto);
    const cantidad = (this.lineas()[indice]?.cantidad ?? 0) + 1;
    if (cantidad > producto.stock) {
      this.avisarStockInsuficiente(producto);
      return;
    }
    if (indice < 0) {
      this.lineas.update((lineas) => [...lineas, { producto, cantidad }]);
      this.lineaElegida.set(this.lineas().length - 1);
    } else {
      this.ponerLinea(indice, { producto, cantidad });
    }
    this.limpiarMensajes();
  }

  quitarLinea(indice: number): void {
    if (this.guardando() || !this.lineas()[indice]) {
      return;
    }
    this.lineas.update((lineas) => lineas.filter((_, i) => i !== indice));
    this.lineaElegida.update((elegida) => Math.min(elegida, this.lineas().length - 1));
    this.limpiarMensajes();
  }

  cambiarCantidad(indice: number, diferencia: 1 | -1): void {
    const linea = this.lineas()[indice];
    if (!linea || this.guardando()) {
      return;
    }
    this.lineaElegida.set(indice);
    if (diferencia === 1) {
      this.agregarLinea(linea.producto);
    } else if (linea.cantidad === 1) {
      this.quitarLinea(indice);
    } else {
      this.ponerLinea(indice, { ...linea, cantidad: linea.cantidad - 1 });
      this.limpiarMensajes();
    }
  }

  /** Anota lo que pidió un cliente y no hay (RF-15). */
  anotarSolicitud(descripcion: string, idProducto: number | null = null): void {
    this.inventarioApi.anotarSolicitud({ descripcionProducto: descripcion, idProducto }).subscribe({
      next: () => this.mostrarAviso(`Anotado como solicitado: ${descripcion}`),
      error: (error: unknown) => this.mostrarAviso(mensajeDeError(error), 'error'),
    });
  }

  elegirFormaPago(formaPago: FormaPago): void {
    if (this.guardando()) {
      return;
    }
    this.formaPago.set(formaPago);
    this.errorPago.set('');
    this.enfocarPago();
  }

  confirmarVenta(): void {
    if (this.guardando()) {
      return;
    }
    const error = this.revisarVenta();
    this.errorPago.set(error);
    if (error) {
      return;
    }
    this.guardando.set(true);
    this.ventaApi
      .confirmar(this.armarPeticion())
      .pipe(finalize(() => this.guardando.set(false)))
      .subscribe({
        next: (venta) => {
          this.lineas.set([]);
          void this.router.navigate(['/venta', venta.idVenta, 'ticket']);
        },
        // La venta sigue en pantalla con lo que ya se escribió.
        error: (fallo: unknown) =>
          this.errorPago.set(
            sinRespuesta(fallo)
              ? 'Se perdió la conexión. Antes de repetir la venta, pide al Administrador que revise si se guardó'
              : mensajeDeError(fallo),
          ),
      });
  }

  /** Pregunta antes de descartar una venta sin confirmar. Si la sesión venció, se descarta (A13, E61). */
  puedeSalir(): boolean | Observable<boolean> {
    if (this.lineas().length === 0 || !this.authService.sesion()) {
      return true;
    }
    return this.confirmacion
      .preguntar({
        titulo: 'Hay una venta sin confirmar',
        texto: 'Si sales de esta pantalla, se pierden los productos que agregaste.',
        accion: 'Descartar la venta',
      })
      .pipe(map((respuesta) => respuesta === 'accion'));
  }

  protected avisarAlRecargar(evento: BeforeUnloadEvent): void {
    if (this.lineas().length > 0) {
      evento.preventDefault();
    }
  }

  protected atenderAtajo(evento: KeyboardEvent): void {
    if (!this.caja() || this.dialogos.openDialogs.length > 0) {
      return;
    }
    const acciones: Record<string, () => void> = {
      F2: () => this.enfocarBusqueda(),
      F4: () => this.elegirFormaPago('EFECTIVO'),
      F8: () => this.elegirFormaPago(this.formaPago() === 'EFECTIVO' ? 'TRANSFERENCIA' : 'EFECTIVO'),
      F9: () => this.confirmarVenta(),
    };
    const accion = acciones[evento.key];
    if (accion) {
      evento.preventDefault();
      if (!evento.repeat) {
        accion();
      }
    }
  }

  protected atenderTeclaBusqueda(evento: KeyboardEvent): void {
    const vacia = !this.busqueda.value.trim();
    const acciones: Record<string, () => void> = {
      Enter: () => this.elegir(),
      Escape: () => this.limpiarBusqueda(),
      ArrowDown: () => this.mover(1),
      ArrowUp: () => this.mover(-1),
    };
    if (vacia) {
      acciones['+'] = () => this.cambiarCantidad(this.lineaElegida(), 1);
      acciones['-'] = () => this.cambiarCantidad(this.lineaElegida(), -1);
      acciones['Delete'] = () => this.quitarLinea(this.lineaElegida());
    }
    const accion = acciones[evento.key];
    if (accion) {
      evento.preventDefault();
      accion();
    }
  }

  /** Clic en un resultado. */
  protected elegirOpcion(indice: number): void {
    this.opcion.set(indice);
    this.elegir();
  }

  /** Clic en los botones de cantidad: el foco vuelve a la búsqueda para seguir con el teclado. */
  protected cambiarConRaton(indice: number, diferencia: 1 | -1): void {
    this.cambiarCantidad(indice, diferencia);
    this.enfocarBusqueda();
  }

  /**
   * Agrega el producto elegido. Un código exacto se agrega directo, porque el lector escribe y envía Enter
   * antes de que lleguen los resultados.
   */
  private elegir(): void {
    const texto = this.busqueda.value.trim();
    if (!texto || this.guardando()) {
      return;
    }
    const resultados = this.resultados();
    const exacto = resultados?.productos.find((producto) => producto.codigoBarras === texto);
    if (exacto) {
      this.limpiarBusqueda();
      this.agregarLinea(exacto);
      return;
    }
    if (resultados && !/^\d+$/.test(texto)) {
      this.elegirDe(resultados);
      return;
    }
    // El campo se limpia enseguida para que el siguiente código leído no se junte con este.
    this.limpiarBusqueda();
    this.catalogoApi
      .buscarPorCodigo(texto)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (producto) => this.agregarLinea(producto),
        error: (error: unknown) => this.codigoNoEncontrado(texto, resultados, error),
      });
  }

  private codigoNoEncontrado(texto: string, resultados: Resultados | null, error: unknown): void {
    if (!(error instanceof HttpErrorResponse && error.status === 404)) {
      this.mostrarAviso(mensajeDeError(error), 'error');
    } else if (resultados?.productos.length) {
      this.elegirDe(resultados);
    } else if (this.busqueda.value) {
      this.mostrarAviso(`No hay un producto con el código ${texto}`, 'error');
    } else {
      // Se muestra lo escrito, seleccionado: lo próximo que se lea o escriba lo reemplaza.
      this.busqueda.setValue(texto);
      this.campoBusqueda()?.nativeElement.select();
    }
  }

  private elegirDe(resultados: Resultados): void {
    const producto = resultados.productos[this.opcion()];
    this.limpiarBusqueda();
    if (producto) {
      this.agregarLinea(producto);
    } else {
      this.anotarSolicitud(resultados.texto);
    }
  }

  private mover(paso: 1 | -1): void {
    if (this.busqueda.value.trim()) {
      const total = this.resultados()?.productos.length ?? 0;
      if (total > 0) {
        this.opcion.update((opcion) => (opcion + paso + total) % total);
        this.mostrarElegido('[role=option][aria-selected=true]');
      }
    } else if (this.lineas().length > 0) {
      this.lineaElegida.update((linea) => Math.max(0, Math.min(this.lineas().length - 1, linea + paso)));
      this.mostrarElegido('tr.elegida');
    }
  }

  private mostrarElegido(selector: string): void {
    this.aplicacion.tick();
    document.querySelector(selector)?.scrollIntoView({ block: 'nearest' });
  }

  private ponerLinea(indice: number, nueva: LineaVenta): void {
    this.lineas.update((lineas) => lineas.map((linea, i) => (i === indice ? nueva : linea)));
    this.lineaElegida.set(indice);
  }

  /** Ofrece abrir un paquete si el producto es suelto y queda alguno; si no, avisa o lo anota (RF-13, RF-15, RF-17). */
  private avisarStockInsuficiente(producto: ProductoDTO): void {
    const agotado = producto.stock === 0;
    const hay = `Solo hay ${producto.stock} ${producto.stock === 1 ? 'unidad' : 'unidades'}`;
    const paquetes = producto.stockPaquete ?? 0;
    if (paquetes > 0) {
      const quedan = paquetes === 1 ? 'Queda 1 paquete' : `Quedan ${paquetes} paquetes`;
      this.preguntarPorStock(producto, {
        titulo: `${agotado ? 'Sin stock' : hay}: ${producto.nombreProducto}`,
        texto: `${quedan}. Al abrir uno se suman ${producto.unidadesPorPaquete} unidades sueltas.`,
        accion: 'Abrir un paquete',
      });
    } else if (agotado) {
      this.preguntarPorStock(producto, {
        titulo: `Sin stock: ${producto.nombreProducto}`,
        texto: 'Anótalo como solicitado para pedirlo al proveedor.',
        accion: 'Anotar como solicitado',
      });
    } else {
      this.mostrarAviso(`${hay} de ${producto.nombreProducto}`, 'error');
    }
  }

  private preguntarPorStock(producto: ProductoDTO, datos: DatosConfirmacion): void {
    this.confirmacion.preguntar(datos).subscribe((respuesta) => {
      if (respuesta === 'accion') {
        if (producto.stockPaquete) {
          this.abrirPaquete(producto);
        } else {
          this.anotarSolicitud(producto.nombreProducto, producto.idProducto);
        }
      }
      this.enfocarBusqueda();
    });
  }

  /** Abre un paquete y agrega una unidad suelta a la venta (RF-13). */
  private abrirPaquete(producto: ProductoDTO): void {
    this.inventarioApi.abrirPaquete({ idProductoSuelto: producto.idProducto, paquetes: 1 }).subscribe({
      next: (movimientos) => {
        const entrada = movimientos.find((movimiento) => movimiento.tipoMovimiento === 'APERTURA_ENTRADA');
        const salida = movimientos.find((movimiento) => movimiento.tipoMovimiento === 'APERTURA_SALIDA');
        const stock = entrada?.stockResultante ?? 0;
        this.agregarLinea({ ...producto, stock, stockPaquete: salida?.stockResultante ?? 0 });
        this.mostrarAviso(`Paquete abierto: ahora hay ${stock} unidades sueltas`);
      },
      error: (error: unknown) => this.mostrarAviso(mensajeDeError(error), 'error'),
    });
  }

  /** Devuelve qué falta para poder confirmar, o vacío si está completa. Deja el foco donde se corrige. */
  private revisarVenta(): string {
    if (this.lineas().length === 0) {
      this.enfocarBusqueda();
      return 'Agrega al menos un producto';
    }
    const { bancoConfirmado, referencia } = this.pago.controls;
    if (this.formaPago() === 'TRANSFERENCIA') {
      if (referencia.invalid) {
        return 'El número de comprobante tiene hasta 30 caracteres';
      }
      if (!bancoConfirmado.value) {
        this.enfocarPago();
        return 'Confirma que viste el aviso del banco';
      }
      return '';
    }
    const cambio = this.cambioCentavos();
    if (cambio === null || cambio < 0) {
      this.enfocarPago();
      return cambio === null
        ? 'Escribe cuánto dinero recibiste, por ejemplo 5,00'
        : `Falta ${formatearDinero(-cambio)} para completar el pago`;
    }
    return '';
  }

  private armarPeticion(): VentaRequest {
    const efectivo = this.formaPago() === 'EFECTIVO';
    const { recibido, referencia } = this.pago.getRawValue();
    return {
      formaPago: this.formaPago(),
      montoRecibido: efectivo ? aDolares(leerCentavos(recibido) ?? 0) : null,
      referenciaTransferencia: efectivo ? null : referencia.trim() || null,
      transferenciaConfirmada: efectivo ? null : true,
      lineas: this.lineas().map(({ producto, cantidad }) => ({ idProducto: producto.idProducto, cantidad })),
    };
  }

  private limpiarBusqueda(): void {
    this.busqueda.setValue('');
    this.aviso.set(null);
  }

  private limpiarMensajes(): void {
    this.aviso.set(null);
    this.errorPago.set('');
  }

  private mostrarAviso(texto: string, tipo: Aviso['tipo'] = 'normal'): void {
    this.aviso.set({ texto, tipo });
  }

  private enfocarBusqueda(): void {
    this.enfocar(() => this.campoBusqueda()?.nativeElement.focus());
  }

  private enfocarPago(): void {
    this.enfocar(() => {
      const recibido = this.campoRecibido()?.nativeElement;
      recibido?.focus();
      recibido?.select();
      this.casillaBanco()?.focus();
    });
  }

  /** Dibuja la pantalla y enfoca en el momento, para que lo siguiente que se teclee caiga en el campo correcto. */
  private enfocar(accion: () => void): void {
    this.aplicacion.tick();
    accion();
  }
}
