import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, ElementRef, inject, input, signal, viewChild } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../core/auth.service';
import { mensajeDeError } from '../../core/errores';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule],
  templateUrl: './login.html',
})
export class Login {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  // Parámetros de la URL: /login?motivo=expirada&volver=/medicos
  readonly motivo = input<string>();
  readonly volver = input<string>();

  private readonly campoPassword = viewChild<ElementRef<HTMLInputElement>>('campoPassword');

  readonly form = inject(NonNullableFormBuilder).group({
    usuario: ['', [Validators.required, Validators.maxLength(30)]],
    password: ['', [Validators.required, Validators.maxLength(100)]],
  });

  readonly enviando = signal(false);
  readonly error = signal<string | null>(null);
  readonly verPassword = signal(false);

  readonly aviso = computed(() => {
    switch (this.motivo()) {
      case 'expirada':
        return 'Su sesión expiró por inactividad. Inicie sesión nuevamente.';
      case 'salio':
        return 'Cerró sesión correctamente.';
      default:
        return null;
    }
  });

  // Muestra el error de un campo solo cuando el usuario ya lo tocó.
  invalido(campo: 'usuario' | 'password'): boolean {
    const control = this.form.controls[campo];
    return control.invalid && (control.touched || control.dirty);
  }

  ingresar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.enviando.set(true);
    this.error.set(null);

    this.auth.login(this.form.getRawValue()).subscribe({
      next: () => this.router.navigateByUrl(this.destinoSeguro()),
      error: (e: HttpErrorResponse) => {
        this.enviando.set(false);
        this.error.set(mensajeDeError(e));
        // Reintento: se borra solo la contraseña y se deja el cursor ahí.
        this.form.controls.password.reset();
        this.campoPassword()?.nativeElement.focus();
      },
    });
  }

  // Solo se permite volver a rutas internas de la app (evita redirecciones abiertas).
  private destinoSeguro(): string {
    const destino = this.volver();
    return destino?.startsWith('/') && !destino.startsWith('//') && !destino.startsWith('/login')
      ? destino
      : '/medicos';
  }
}
