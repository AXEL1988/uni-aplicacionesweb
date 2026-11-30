import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, input, OnDestroy, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../core/auth.service';
import { mensajeDeError } from '../../core/errores';
import { Medico } from '../../core/modelos';
import { MedicosService } from '../../core/medicos.service';
import { NotificacionService } from '../../core/notificacion.service';

@Component({
  selector: 'app-medicos-lista',
  imports: [RouterLink],
  templateUrl: './medicos-lista.html',
})
export class MedicosLista implements OnInit, OnDestroy {
  private readonly servicio = inject(MedicosService);
  protected readonly auth = inject(AuthService);
  protected readonly notificacion = inject(NotificacionService);

  // /medicos?sinPermiso=1 cuando el guard bloqueó el acceso a "Registrar"
  readonly sinPermiso = input<string>();

  readonly medicos = signal<Medico[]>([]);
  readonly cargando = signal(true);
  readonly error = signal<string | null>(null);
  readonly filtro = signal('');

  readonly medicosFiltrados = computed(() => {
    const texto = this.filtro().trim().toLowerCase();
    if (!texto) return this.medicos();
    return this.medicos().filter((m) =>
      `${m.nombres} ${m.apellidos} ${m.cedula} ${m.especialidad}`.toLowerCase().includes(texto),
    );
  });

  ngOnInit(): void {
    this.cargar();
  }

  ngOnDestroy(): void {
    this.notificacion.cerrar();
  }

  cargar(): void {
    this.cargando.set(true);
    this.error.set(null);
    this.servicio.listar().subscribe({
      next: (medicos) => {
        this.medicos.set(medicos);
        this.cargando.set(false);
      },
      error: (e: HttpErrorResponse) => {
        this.error.set(mensajeDeError(e));
        this.cargando.set(false);
      },
    });
  }
}
