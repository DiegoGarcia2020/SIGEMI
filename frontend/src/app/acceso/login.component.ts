import { Component, ElementRef, OnInit, afterNextRender, inject, input, signal, viewChild } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { Router } from '@angular/router';
import { finalize } from 'rxjs';
import { mensajeDeError } from '../compartido/errores';
import { AuthService } from './auth.service';

/** Inicio de sesión (RF-01, RF-02). */
@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule, MatButtonModule, MatFormFieldModule, MatInputModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss',
})
export class LoginComponent implements OnInit {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly campoUsuario = viewChild.required<ElementRef<HTMLInputElement>>('campoUsuario');
  private readonly campoContrasena = viewChild.required<ElementRef<HTMLInputElement>>('campoContrasena');

  /** Llega en la dirección cuando el servidor cerró la sesión por inactividad. */
  readonly vencida = input<string>();
  /** Llega en la dirección después de restaurar un respaldo. */
  readonly restaurado = input<string>();

  protected readonly mensajeError = signal('');
  protected readonly ingresando = signal(false);
  protected readonly formulario = new FormGroup({
    nombreUsuario: new FormControl('', { nonNullable: true, validators: Validators.required }),
    contrasena: new FormControl('', { nonNullable: true, validators: Validators.required }),
  });

  constructor() {
    afterNextRender(() => this.campoUsuario().nativeElement.focus());
  }

  ngOnInit(): void {
    // También obtiene el token CSRF antes de enviar la contraseña (A11, C9).
    this.authService.consultarSesion().subscribe({
      next: (sesion) => {
        if (sesion) {
          void this.router.navigateByUrl(this.authService.rutaInicial());
        }
      },
      error: (error: unknown) => this.mensajeError.set(mensajeDeError(error)),
    });
  }

  ingresar(): void {
    if (this.ingresando()) {
      return;
    }
    if (this.formulario.invalid) {
      this.mensajeError.set('Escribe tu usuario y tu contraseña');
      return;
    }
    this.mensajeError.set('');
    this.ingresando.set(true);
    this.authService
      .iniciarSesion(this.formulario.getRawValue())
      .pipe(finalize(() => this.ingresando.set(false)))
      .subscribe({
        next: () => void this.router.navigateByUrl(this.authService.rutaInicial()),
        error: (error: unknown) => {
          this.mensajeError.set(mensajeDeError(error));
          this.formulario.controls.contrasena.reset();
          this.campoContrasena().nativeElement.focus();
        },
      });
  }
}
