import { CurrencyPipe, DatePipe } from '@angular/common';
import { ApplicationRef, Component, OnInit, TemplateRef, computed, inject, signal, viewChild } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { Subscription, finalize } from 'rxjs';
import { ConfirmacionService } from '../compartido/confirmacion.service';
import { aCentavos, aDolares, formatearDinero, leerCentavos } from '../compartido/dinero';
import { mensajeDeError } from '../compartido/errores';
import { hoy, primerDiaDelMes, revisarPeriodo } from '../compartido/fechas';
import { abrirFormulario } from '../compartido/formulario-dialogo';
import { leerEntero } from '../compartido/texto';
import { BuscadorProductoComponent } from '../productos/buscador-producto.component';
import { ProductoDTO } from '../productos/producto.dto';
import { InventarioApiService } from './inventario-api.service';
import { IngresoDTO, IngresoRequest, ProveedorDTO } from './inventario.dto';

interface LineaIngreso {
  producto: ProductoDTO;
  cantidad: number;
  /** En centavos, para que las sumas sean exactas. */
  costo: number;
}

/** Registrar las facturas de los proveedores (RF-10) y anularlas con motivo (RF-11). */
@Component({
  selector: 'app-ingresos',
  imports: [
    BuscadorProductoComponent,
    CurrencyPipe,
    DatePipe,
    MatButtonModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    ReactiveFormsModule,
  ],
  templateUrl: './ingresos.component.html',
  styleUrl: './ingresos.component.scss',
})
export class IngresosComponent implements OnInit {
  private readonly inventarioApi = inject(InventarioApiService);
  private readonly confirmacion = inject(ConfirmacionService);
  private readonly dialogos = inject(MatDialog);
  private readonly aplicacion = inject(ApplicationRef);
  private readonly plantilla = viewChild.required<TemplateRef<unknown>>('plantillaIngreso');
  private cuadro?: MatDialogRef<unknown>;
  private carga?: Subscription;

  protected readonly hoy = hoy();
  protected readonly periodo = new FormGroup({
    desde: new FormControl(primerDiaDelMes(), { nonNullable: true }),
    hasta: new FormControl(this.hoy, { nonNullable: true }),
  });
  protected readonly formulario = new FormGroup({
    idProveedor: new FormControl<number | null>(null),
    numeroFactura: new FormControl('', { nonNullable: true }),
    fechaFactura: new FormControl('', { nonNullable: true }),
    totalIngreso: new FormControl('', { nonNullable: true }),
  });
  /** Producto que se está por agregar a la factura. */
  protected readonly formularioLinea = new FormGroup({
    cantidad: new FormControl('', { nonNullable: true }),
    costoUnitario: new FormControl('', { nonNullable: true }),
  });

  /** undefined mientras se cargan por primera vez. */
  protected readonly ingresos = signal<IngresoDTO[] | undefined>(undefined);
  protected readonly proveedores = signal<ProveedorDTO[]>([]);
  protected readonly producto = signal<ProductoDTO | null>(null);
  protected readonly lineas = signal<LineaIngreso[]>([]);
  protected readonly mensaje = signal('');
  protected readonly errorCarga = signal('');
  protected readonly errorAccion = signal('');
  protected readonly errorFormulario = signal('');
  protected readonly guardando = signal(false);

  private readonly totalEscrito = toSignal(this.formulario.controls.totalIngreso.valueChanges, { initialValue: '' });
  private readonly sumaCentavos = computed(() =>
    this.lineas().reduce((suma, linea) => suma + linea.cantidad * linea.costo, 0),
  );
  protected readonly suma = computed(() => aDolares(this.sumaCentavos()));
  /** La factura puede traer impuestos o descuentos: se avisa, pero se puede registrar. */
  protected readonly noCoincide = computed(() => {
    const total = leerCentavos(this.totalEscrito());
    return this.lineas().length > 0 && total !== null && total !== this.sumaCentavos();
  });

  ngOnInit(): void {
    this.cargarIngresos();
  }

  cargarIngresos(): void {
    const { desde, hasta } = this.periodo.getRawValue();
    const problema = revisarPeriodo(desde, hasta);
    this.errorCarga.set(problema);
    // Si se cambia el período antes de recibir la respuesta anterior, esa ya no interesa.
    this.carga?.unsubscribe();
    if (problema) {
      return;
    }
    this.carga = this.inventarioApi.listarIngresos(desde, hasta).subscribe({
      next: (ingresos) => this.ingresos.set(ingresos),
      error: (error: unknown) => this.errorCarga.set(mensajeDeError(error)),
    });
  }

  crear(): void {
    this.limpiarMensajes();
    this.inventarioApi.listarProveedores().subscribe({
      next: (proveedores) => {
        this.proveedores.set(proveedores);
        this.formulario.reset();
        this.quitarProducto();
        this.lineas.set([]);
        this.errorFormulario.set('');
        this.cuadro = abrirFormulario(this.dialogos, this.plantilla(), '960px', () => this.cancelar());
      },
      error: (error: unknown) => this.errorAccion.set(mensajeDeError(error)),
    });
  }

  /** Una factura larga cuesta escribirla otra vez: se pregunta antes de perderla. */
  cancelar(): void {
    if (this.lineas().length === 0) {
      this.cuadro?.close();
      return;
    }
    this.confirmacion
      .preguntar({
        titulo: 'Hay un ingreso sin registrar',
        texto: 'Si sales, se pierden los productos que agregaste.',
        accion: 'Descartar el ingreso',
      })
      .subscribe((respuesta) => {
        if (respuesta === 'accion') {
          this.cuadro?.close();
        }
      });
  }

  protected elegirProducto(producto: ProductoDTO): void {
    this.producto.set(producto);
    this.errorFormulario.set('');
    this.enfocar('linea-cantidad');
  }

  agregarLinea(): void {
    const producto = this.producto();
    const cantidad = leerEntero(this.formularioLinea.controls.cantidad.value);
    const costo = leerCentavos(this.formularioLinea.controls.costoUnitario.value);
    if (!producto) {
      this.avisar('Busca y elige el producto', 'linea-producto');
    } else if (this.lineas().some((linea) => linea.producto.idProducto === producto.idProducto)) {
      this.avisar(`${producto.nombreProducto} ya está en la lista. Quítalo para corregirlo`, 'linea-producto');
    } else if (!cantidad) {
      this.avisar('Escribe cuántas unidades llegaron, por ejemplo 12', 'linea-cantidad');
    } else if (costo === null) {
      this.avisar('Escribe cuánto costó cada unidad, por ejemplo 0,80', 'linea-costo');
    } else {
      this.lineas.update((lineas) => [...lineas, { producto, cantidad, costo }]);
      this.quitarProducto();
      this.avisar('', 'linea-producto');
    }
  }

  protected quitarLinea(linea: LineaIngreso): void {
    this.lineas.update((lineas) => lineas.filter((otra) => otra !== linea));
  }

  /** El costo quedaría igual o mayor que el precio de venta: se avisa, no se impide (RN-02). */
  protected sinGanancia(linea: LineaIngreso): boolean {
    return linea.costo >= aCentavos(linea.producto.precioVenta);
  }

  registrar(): void {
    if (this.guardando() || !this.revisar()) {
      return;
    }
    const datos = this.armarPeticion();
    this.guardando.set(true);
    this.inventarioApi
      .registrarIngreso(datos)
      .pipe(finalize(() => this.guardando.set(false)))
      .subscribe({
        next: (ingreso) => {
          this.cuadro?.close();
          this.mensaje.set(`Se registró la factura ${ingreso.numeroFactura} de ${ingreso.proveedor}`);
          this.cargarIngresos();
        },
        error: (error: unknown) => this.errorFormulario.set(mensajeDeError(error)),
      });
  }

  anular(ingreso: IngresoDTO): void {
    this.limpiarMensajes();
    this.confirmacion
      .pedirMotivo({
        titulo: `¿Anular la factura ${ingreso.numeroFactura}?`,
        texto:
          `Es de ${ingreso.proveedor}, por ${formatearDinero(aCentavos(ingreso.totalIngreso))}. ` +
          'Se restan del stock las unidades que sumó y se corrige el costo de sus productos.',
        accion: 'Anular ingreso',
      })
      .subscribe((motivo) => {
        if (motivo) {
          this.enviarAnulacion(ingreso, motivo);
        }
      });
  }

  /** El servidor valida siempre; aquí se ayuda a corregir antes de enviar (A13, E43). */
  private revisar(): boolean {
    const datos = this.formulario.getRawValue();
    const problemas: [boolean, string, string][] = [
      [datos.idProveedor === null, 'ingreso-proveedor', 'Elige el proveedor'],
      [!datos.numeroFactura.trim(), 'ingreso-factura', 'Escribe el número de la factura'],
      [!datos.fechaFactura, 'ingreso-fecha', 'Escribe la fecha de la factura'],
      [datos.fechaFactura > hoy(), 'ingreso-fecha', 'La fecha de la factura no puede ser futura'],
      [leerCentavos(datos.totalIngreso) === null, 'ingreso-total', 'Escribe el total de la factura, por ejemplo 25,40'],
      [this.producto() !== null, 'linea-cantidad', 'Pulsa «Agregar» para incluir el último producto, o quítalo'],
      [this.lineas().length === 0, 'linea-producto', 'Agrega al menos un producto'],
    ];
    const encontrado = problemas.find(([falla]) => falla);
    if (encontrado) {
      this.avisar(encontrado[2], encontrado[1]);
      return false;
    }
    this.errorFormulario.set('');
    return true;
  }

  private armarPeticion(): IngresoRequest {
    const datos = this.formulario.getRawValue();
    return {
      idProveedor: datos.idProveedor ?? 0,
      numeroFactura: datos.numeroFactura.trim(),
      fechaFactura: datos.fechaFactura,
      totalIngreso: aDolares(leerCentavos(datos.totalIngreso) ?? 0),
      lineas: this.lineas().map(({ producto, cantidad, costo }) => ({
        idProducto: producto.idProducto,
        cantidad,
        costoUnitario: aDolares(costo),
      })),
    };
  }

  private enviarAnulacion(ingreso: IngresoDTO, motivo: string): void {
    this.inventarioApi.anularIngreso(ingreso.idIngreso, motivo).subscribe({
      next: () => {
        this.mensaje.set(`Se anuló la factura ${ingreso.numeroFactura}`);
        this.cargarIngresos();
      },
      error: (error: unknown) => this.errorAccion.set(mensajeDeError(error)),
    });
  }

  protected quitarProducto(): void {
    this.producto.set(null);
    this.formularioLinea.reset();
  }

  private avisar(mensaje: string, campo: string): void {
    this.errorFormulario.set(mensaje);
    this.enfocar(campo);
  }

  /** Primero dibuja la pantalla: el buscador vuelve a aparecer al quitar el producto elegido. */
  private enfocar(campo: string): void {
    this.aplicacion.tick();
    document.getElementById(campo)?.focus();
  }

  private limpiarMensajes(): void {
    this.mensaje.set('');
    this.errorAccion.set('');
  }
}
