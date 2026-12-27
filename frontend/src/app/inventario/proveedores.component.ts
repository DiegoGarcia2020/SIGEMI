import { Component, OnInit, TemplateRef, computed, inject, signal, viewChild } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { finalize } from 'rxjs';
import { ConfirmacionService } from '../compartido/confirmacion.service';
import { mensajeDeError } from '../compartido/errores';
import { abrirFormulario } from '../compartido/formulario-dialogo';
import { normalizar } from '../compartido/texto';
import { InventarioApiService } from './inventario-api.service';
import { ProveedorDTO } from './inventario.dto';

/** Crear, editar y desactivar proveedores (RF-09). Solo el nombre es indispensable. */
@Component({
  selector: 'app-proveedores',
  imports: [MatButtonModule, MatDialogModule, MatFormFieldModule, MatInputModule, ReactiveFormsModule],
  templateUrl: './proveedores.component.html',
})
export class ProveedoresComponent implements OnInit {
  private readonly inventarioApi = inject(InventarioApiService);
  private readonly confirmacion = inject(ConfirmacionService);
  private readonly dialogos = inject(MatDialog);
  private readonly plantilla = viewChild.required<TemplateRef<unknown>>('plantillaFormulario');
  private cuadro?: MatDialogRef<unknown>;

  protected readonly busqueda = new FormControl('', { nonNullable: true });
  protected readonly formulario = new FormGroup({
    nombreProveedor: new FormControl('', { nonNullable: true }),
    telefono: new FormControl('', { nonNullable: true }),
    ruc: new FormControl('', { nonNullable: true }),
  });

  /** undefined mientras se cargan por primera vez. */
  protected readonly proveedores = signal<ProveedorDTO[] | undefined>(undefined);
  private readonly texto = toSignal(this.busqueda.valueChanges, { initialValue: '' });
  protected readonly visibles = computed(() => {
    const buscado = normalizar(this.texto());
    return this.proveedores()?.filter(
      (proveedor) => normalizar(proveedor.nombreProveedor).includes(buscado) || proveedor.ruc?.startsWith(buscado),
    );
  });
  /** Proveedor que se edita; null si es nuevo. */
  protected readonly editado = signal<ProveedorDTO | null>(null);
  protected readonly mensaje = signal('');
  protected readonly mensajeError = signal('');
  protected readonly errorFormulario = signal('');
  protected readonly guardando = signal(false);

  ngOnInit(): void {
    this.cargar();
  }

  cargar(): void {
    this.mensajeError.set('');
    this.inventarioApi.listarProveedores().subscribe({
      next: (proveedores) => this.proveedores.set(proveedores),
      error: (error: unknown) => this.mensajeError.set(mensajeDeError(error)),
    });
  }

  abrir(proveedor: ProveedorDTO | null): void {
    this.editado.set(proveedor);
    this.errorFormulario.set('');
    this.mensaje.set('');
    this.formulario.reset({
      nombreProveedor: proveedor?.nombreProveedor ?? '',
      telefono: proveedor?.telefono ?? '',
      ruc: proveedor?.ruc ?? '',
    });
    this.cuadro = abrirFormulario(this.dialogos, this.plantilla(), '560px');
  }

  guardar(): void {
    if (this.guardando()) {
      return;
    }
    const problema = this.revisar();
    this.errorFormulario.set(problema);
    if (problema) {
      return;
    }
    const datos = this.formulario.getRawValue();
    const editado = this.editado();
    const idProveedor = editado?.idProveedor ?? null;
    const nombreProveedor = datos.nombreProveedor.trim();
    this.guardando.set(true);
    this.inventarioApi
      .guardarProveedor(idProveedor, {
        idProveedor,
        nombreProveedor,
        telefono: datos.telefono.trim() || null,
        ruc: datos.ruc.trim() || null,
        activo: editado?.activo ?? null,
      })
      .pipe(finalize(() => this.guardando.set(false)))
      .subscribe({
        next: () => {
          this.cuadro?.close();
          this.mensaje.set(`Se guardó ${nombreProveedor}`);
          this.cargar();
        },
        error: (error: unknown) => this.errorFormulario.set(mensajeDeError(error)),
      });
  }

  desactivar(proveedor: ProveedorDTO): void {
    const { idProveedor, nombreProveedor } = proveedor;
    if (idProveedor === null) {
      return;
    }
    this.mensaje.set('');
    this.confirmacion
      .preguntar({
        titulo: `¿Desactivar ${nombreProveedor}?`,
        texto: 'Ya no se podrán registrar ingresos suyos y saldrá de esta lista. Sus facturas anteriores se conservan.',
        accion: 'Desactivar proveedor',
      })
      .subscribe((respuesta) => {
        if (respuesta === 'accion') {
          this.enviarDesactivacion(idProveedor, nombreProveedor);
        }
      });
  }

  /** El servidor valida siempre; aquí se ayuda a corregir antes de enviar (A13, E43). */
  private revisar(): string {
    const { nombreProveedor, telefono, ruc } = this.formulario.getRawValue();
    if (!nombreProveedor.trim()) {
      return 'Escribe el nombre del proveedor';
    }
    if (!/^(\d{7,15})?$/.test(telefono.trim())) {
      return 'El teléfono lleva entre 7 y 15 números, sin espacios ni guiones';
    }
    return /^(\d{13})?$/.test(ruc.trim()) ? '' : 'El RUC lleva 13 números';
  }

  private enviarDesactivacion(id: number, nombre: string): void {
    this.inventarioApi.desactivarProveedor(id).subscribe({
      next: () => {
        this.mensaje.set(`Se desactivó ${nombre}`);
        this.cargar();
      },
      error: (error: unknown) => this.mensajeError.set(mensajeDeError(error)),
    });
  }
}
