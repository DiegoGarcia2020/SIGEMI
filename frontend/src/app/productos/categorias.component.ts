import { Component, OnInit, TemplateRef, computed, inject, signal, viewChild } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatDialog, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { finalize } from 'rxjs';
import { ConfirmacionService } from '../compartido/confirmacion.service';
import { mensajeDeError } from '../compartido/errores';
import { abrirFormulario } from '../compartido/formulario-dialogo';
import { CatalogoApiService } from './catalogo-api.service';
import { CategoriaDTO } from './producto.dto';

/** Crear, editar y desactivar categorías (RF-05). */
@Component({
  selector: 'app-categorias',
  imports: [
    MatButtonModule,
    MatCheckboxModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    ReactiveFormsModule,
  ],
  templateUrl: './categorias.component.html',
})
export class CategoriasComponent implements OnInit {
  private readonly catalogoApi = inject(CatalogoApiService);
  private readonly confirmacion = inject(ConfirmacionService);
  private readonly dialogos = inject(MatDialog);
  private readonly plantilla = viewChild.required<TemplateRef<unknown>>('plantillaFormulario');
  private cuadro?: MatDialogRef<unknown>;

  protected readonly formulario = new FormGroup({ nombreCategoria: new FormControl('', { nonNullable: true }) });
  /** undefined mientras se cargan por primera vez. */
  protected readonly categorias = signal<CategoriaDTO[] | undefined>(undefined);
  protected readonly verDesactivadas = new FormControl(false, { nonNullable: true });
  private readonly incluirDesactivadas = toSignal(this.verDesactivadas.valueChanges, { initialValue: false });
  protected readonly visibles = computed(() =>
    this.categorias()?.filter((categoria) => categoria.activo || this.incluirDesactivadas()),
  );
  /** Categoría que se edita; null si es nueva. */
  protected readonly editada = signal<CategoriaDTO | null>(null);
  protected readonly mensaje = signal('');
  protected readonly mensajeError = signal('');
  protected readonly errorFormulario = signal('');
  protected readonly guardando = signal(false);

  ngOnInit(): void {
    this.cargar();
  }

  cargar(): void {
    this.mensajeError.set('');
    this.catalogoApi.listarTodasLasCategorias().subscribe({
      next: (categorias) => this.categorias.set(categorias),
      error: (error: unknown) => this.mensajeError.set(mensajeDeError(error)),
    });
  }

  abrir(categoria: CategoriaDTO | null): void {
    this.editada.set(categoria);
    this.errorFormulario.set('');
    this.mensaje.set('');
    this.formulario.reset({ nombreCategoria: categoria?.nombreCategoria ?? '' });
    this.cuadro = abrirFormulario(this.dialogos, this.plantilla(), '480px');
  }

  guardar(): void {
    const nombreCategoria = this.formulario.controls.nombreCategoria.value.trim();
    if (!nombreCategoria) {
      this.errorFormulario.set('Escribe el nombre de la categoría');
      return;
    }
    if (this.guardando()) {
      return;
    }
    const editada = this.editada();
    const idCategoria = editada?.idCategoria ?? null;
    this.guardando.set(true);
    this.errorFormulario.set('');
    this.catalogoApi
      .guardarCategoria(idCategoria, { idCategoria, nombreCategoria, activo: editada?.activo ?? null })
      .pipe(finalize(() => this.guardando.set(false)))
      .subscribe({
        next: () => {
          this.cuadro?.close();
          this.mensaje.set(`Se guardó ${nombreCategoria}`);
          this.cargar();
        },
        error: (error: unknown) => this.errorFormulario.set(mensajeDeError(error)),
      });
  }

  desactivar(categoria: CategoriaDTO): void {
    const { idCategoria, nombreCategoria } = categoria;
    if (idCategoria === null) {
      return;
    }
    this.mensaje.set('');
    this.confirmacion
      .preguntar({
        titulo: `¿Desactivar ${nombreCategoria}?`,
        texto: 'Sus productos se conservan y se siguen vendiendo. Para recuperarla, marca «Ver desactivadas».',
        accion: 'Desactivar categoría',
      })
      .subscribe((respuesta) => {
        if (respuesta === 'accion') {
          this.enviarDesactivacion(idCategoria, nombreCategoria);
        }
      });
  }

  reactivar(categoria: CategoriaDTO): void {
    this.mensaje.set('');
    this.catalogoApi.guardarCategoria(categoria.idCategoria, { ...categoria, activo: true }).subscribe({
      next: () => {
        this.mensaje.set(`${categoria.nombreCategoria} está activa otra vez`);
        this.cargar();
      },
      error: (error: unknown) => this.mensajeError.set(mensajeDeError(error)),
    });
  }

  private enviarDesactivacion(id: number, nombre: string): void {
    this.catalogoApi.desactivarCategoria(id).subscribe({
      next: () => {
        this.mensaje.set(`Se desactivó ${nombre}`);
        this.cargar();
      },
      error: (error: unknown) => this.mensajeError.set(mensajeDeError(error)),
    });
  }
}
