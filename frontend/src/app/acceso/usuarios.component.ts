import { DatePipe } from '@angular/common';
import { Component, OnInit, TemplateRef, inject, signal, viewChild } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatDialog, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { Observable, finalize } from 'rxjs';
import { ConfirmacionService } from '../compartido/confirmacion.service';
import { mensajeDeError } from '../compartido/errores';
import { abrirFormulario } from '../compartido/formulario-dialogo';
import { NombreRol } from './sesion.dto';
import { UsuarioApiService } from './usuario-api.service';
import { UsuarioDTO } from './usuario.dto';

const MINIMO_CONTRASENA = 8;

/** Crear, editar y desactivar usuarios, y restablecer su contraseña (RF-04). */
@Component({
  selector: 'app-usuarios',
  imports: [
    DatePipe,
    MatButtonModule,
    MatCheckboxModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    ReactiveFormsModule,
  ],
  templateUrl: './usuarios.component.html',
  styles: `
    .pagina {
      max-width: 1180px;
    }
  `,
})
export class UsuariosComponent implements OnInit {
  private readonly usuarioApi = inject(UsuarioApiService);
  private readonly confirmacion = inject(ConfirmacionService);
  private readonly dialogos = inject(MatDialog);
  private readonly plantillaUsuario = viewChild.required<TemplateRef<unknown>>('plantillaUsuario');
  private readonly plantillaContrasena = viewChild.required<TemplateRef<unknown>>('plantillaContrasena');
  private cuadro?: MatDialogRef<unknown>;

  protected readonly formulario = new FormGroup({
    nombreCompleto: new FormControl('', { nonNullable: true }),
    nombreUsuario: new FormControl('', { nonNullable: true }),
    rol: new FormControl<NombreRol>('CAJERO', { nonNullable: true }),
    contrasena: new FormControl('', { nonNullable: true }),
    mostrar: new FormControl(false, { nonNullable: true }),
  });
  protected readonly formularioContrasena = new FormGroup({
    contrasena: new FormControl('', { nonNullable: true }),
    mostrar: new FormControl(false, { nonNullable: true }),
  });

  /** undefined mientras se cargan por primera vez. */
  protected readonly usuarios = signal<UsuarioDTO[] | undefined>(undefined);
  /** Usuario que se edita; null si es nuevo. */
  protected readonly editado = signal<UsuarioDTO | null>(null);
  protected readonly mensaje = signal('');
  protected readonly errorCarga = signal('');
  protected readonly errorAccion = signal('');
  protected readonly errorFormulario = signal('');
  protected readonly guardando = signal(false);

  ngOnInit(): void {
    this.cargar();
  }

  cargar(): void {
    this.errorCarga.set('');
    this.usuarioApi.listar().subscribe({
      next: (usuarios) => this.usuarios.set(usuarios),
      error: (error: unknown) => this.errorCarga.set(mensajeDeError(error)),
    });
  }

  abrir(usuario: UsuarioDTO | null): void {
    this.formulario.reset({
      nombreCompleto: usuario?.nombreCompleto ?? '',
      nombreUsuario: usuario?.nombreUsuario ?? '',
      rol: usuario?.rol ?? 'CAJERO',
    });
    this.abrirCuadro(this.plantillaUsuario(), usuario);
  }

  abrirContrasena(usuario: UsuarioDTO): void {
    this.formularioContrasena.reset();
    this.abrirCuadro(this.plantillaContrasena(), usuario);
  }

  guardar(): void {
    const { nombreCompleto, nombreUsuario, rol, contrasena } = this.formulario.getRawValue();
    const datos = { nombreCompleto: nombreCompleto.trim(), nombreUsuario: nombreUsuario.trim(), rol };
    const editado = this.editado();
    if (!datos.nombreCompleto) {
      this.errorFormulario.set('Escribe el nombre completo');
    } else if (!datos.nombreUsuario) {
      this.errorFormulario.set('Escribe el nombre de usuario con el que entrará');
    } else if (editado) {
      this.enviar(this.usuarioApi.actualizar(editado.idUsuario, datos), `Se guardó ${datos.nombreCompleto}`);
    } else if (this.contrasenaValida(contrasena)) {
      this.enviar(this.usuarioApi.crear({ ...datos, contrasena }), `Se creó el usuario ${datos.nombreUsuario}`);
    }
  }

  cambiarContrasena(usuario: UsuarioDTO): void {
    const { contrasena } = this.formularioContrasena.getRawValue();
    if (this.contrasenaValida(contrasena)) {
      this.enviar(
        this.usuarioApi.cambiarContrasena(usuario.idUsuario, contrasena),
        `Se cambió la contraseña de ${usuario.nombreCompleto}`,
      );
    }
  }

  desactivar(usuario: UsuarioDTO): void {
    this.limpiarMensajes();
    this.confirmacion
      .preguntar({
        titulo: `¿Desactivar a ${usuario.nombreCompleto}?`,
        texto: 'Se cierra su sesión y ya no podrá entrar. Por ahora no se puede volver a activar.',
        accion: 'Desactivar usuario',
      })
      .subscribe((respuesta) => {
        if (respuesta === 'accion') {
          this.enviarDesactivacion(usuario);
        }
      });
  }

  private abrirCuadro(plantilla: TemplateRef<unknown>, usuario: UsuarioDTO | null): void {
    this.editado.set(usuario);
    this.errorFormulario.set('');
    this.limpiarMensajes();
    this.cuadro = abrirFormulario(this.dialogos, plantilla, '560px');
  }

  private contrasenaValida(contrasena: string): boolean {
    const valida = contrasena.trim() !== '' && contrasena.length >= MINIMO_CONTRASENA;
    if (!valida) {
      this.errorFormulario.set(`La contraseña debe tener al menos ${MINIMO_CONTRASENA} caracteres`);
    }
    return valida;
  }

  private enviar(peticion: Observable<unknown>, mensaje: string): void {
    if (this.guardando()) {
      return;
    }
    this.guardando.set(true);
    this.errorFormulario.set('');
    peticion.pipe(finalize(() => this.guardando.set(false))).subscribe({
      next: () => {
        this.cuadro?.close();
        this.mensaje.set(mensaje);
        this.cargar();
      },
      error: (error: unknown) => this.errorFormulario.set(mensajeDeError(error)),
    });
  }

  private enviarDesactivacion(usuario: UsuarioDTO): void {
    this.usuarioApi.desactivar(usuario.idUsuario).subscribe({
      next: () => {
        this.mensaje.set(`Se desactivó a ${usuario.nombreCompleto}`);
        this.cargar();
      },
      error: (error: unknown) => this.errorAccion.set(mensajeDeError(error)),
    });
  }

  private limpiarMensajes(): void {
    this.mensaje.set('');
    this.errorAccion.set('');
  }
}
