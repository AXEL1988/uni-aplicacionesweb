import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, OnInit, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { erroresDeValidacion, mensajeDeError } from '../../core/errores';
import { Especialidad } from '../../core/modelos';
import { MedicosService } from '../../core/medicos.service';
import { NotificacionService } from '../../core/notificacion.service';

type Campo = 'nombres' | 'apellidos' | 'cedula' | 'telefono' | 'email' | 'especialidadId';

@Component({
  selector: 'app-medico-nuevo',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './medico-nuevo.html',
})
export class MedicoNuevo implements OnInit {
  private readonly servicio = inject(MedicosService);
  private readonly router = inject(Router);
  private readonly notificacion = inject(NotificacionService);

  // Las mismas reglas que valida el servidor (CrearMedicoRequest en .NET).
  readonly form = inject(NonNullableFormBuilder).group({
    nombres: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(80)]],
    apellidos: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(80)]],
    cedula: ['', [Validators.required, Validators.pattern(/^\d{10}$/)]],
    telefono: ['', [Validators.required, Validators.pattern(/^09\d{8}$/)]],
    email: ['', [Validators.required, Validators.email, Validators.maxLength(120)]],
    especialidadId: [0, [Validators.min(1)]],
  });

  readonly especialidades = signal<Especialidad[]>([]);
  readonly cargandoEspecialidades = signal(true);
  readonly enviando = signal(false);
  readonly error = signal<string | null>(null);

  ngOnInit(): void {
    this.servicio.listarEspecialidades().subscribe({
      next: (lista) => {
        this.especialidades.set(lista);
        this.cargandoEspecialidades.set(false);
      },
      error: (e: HttpErrorResponse) => {
        this.error.set(mensajeDeError(e));
        this.cargandoEspecialidades.set(false);
      },
    });
  }

  invalido(campo: Campo): boolean {
    const control = this.form.controls[campo];
    return control.invalid && (control.touched || control.dirty);
  }

  // Primer mensaje de error que corresponde al campo.
  mensaje(campo: Campo): string {
    const errores = this.form.controls[campo].errors ?? {};
    if (errores['servidor']) return errores['servidor'];
    if (errores['required']) return 'Este campo es obligatorio.';
    if (errores['minlength']) return `Mínimo ${errores['minlength'].requiredLength} caracteres.`;
    if (errores['maxlength']) return `Máximo ${errores['maxlength'].requiredLength} caracteres.`;
    if (errores['email']) return 'Ingrese un email válido.';
    if (errores['min']) return 'Seleccione una especialidad.';
    if (errores['pattern']) {
      return campo === 'cedula'
        ? 'La cédula debe tener 10 dígitos.'
        : 'El teléfono debe tener 10 dígitos y empezar con 09.';
    }
    return '';
  }

  guardar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.enviando.set(true);
    this.error.set(null);

    const datos = this.form.getRawValue();
    this.servicio.crear({ ...datos, especialidadId: Number(datos.especialidadId) }).subscribe({
      next: (medico) => {
        this.notificacion.mostrar(`Se registró a ${medico.nombres} ${medico.apellidos} (${medico.especialidad}).`);
        this.router.navigate(['/medicos']);
      },
      error: (e: HttpErrorResponse) => {
        this.enviando.set(false);
        this.error.set(mensajeDeError(e));
        // Muestra los errores del servidor (p. ej. cédula repetida) debajo de cada campo.
        for (const [campo, texto] of Object.entries(erroresDeValidacion(e))) {
          const control = this.form.get(campo);
          control?.setErrors({ servidor: texto });
          control?.markAsTouched();
        }
      },
    });
  }
}
