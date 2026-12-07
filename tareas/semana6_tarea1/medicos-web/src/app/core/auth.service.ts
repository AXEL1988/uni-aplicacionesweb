import { HttpClient } from '@angular/common/http';
import { computed, inject, Injectable, signal } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, firstValueFrom, map, Observable, of, tap } from 'rxjs';
import { Credenciales, Usuario } from './modelos';
import { CLAVE_NOMBRE_USUARIO, SesionLocalService } from './sesion-local.service';

// Estado de la sesión centralizado en un solo lugar (signals).
//
// Dos piezas distintas:
//  - La SESIÓN vive en el servidor y viaja en la cookie HttpOnly MedicosApp.Sesion.
//    Angular no puede leerla; para saber si sigue vigente pregunta a /api/auth/sesion.
//  - El NOMBRE del usuario se guarda en localStorage (SesionLocalService) solo para mostrarlo.
//    Se sincroniza con lo que responde el servidor: si el backend dice 401, se borra.
@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly sesionLocal = inject(SesionLocalService);

  private readonly _usuario = signal<Usuario | null>(null);

  readonly usuario = this._usuario.asReadonly();
  readonly autenticado = computed(() => this._usuario() !== null);
  readonly esAdmin = computed(() => this._usuario()?.rol === 'Admin');

  // Nombre guardado en localStorage (puede existir aunque la sesión ya no sea válida).
  readonly nombreGuardado = this.sesionLocal.nombre;

  constructor() {
    // Si otra pestaña cierra sesión (borra el nombre del localStorage), esta pestaña
    // vuelve a validar con el backend en lugar de seguir mostrando datos.
    window.addEventListener('storage', (evento) => {
      if ((evento.key === CLAVE_NOMBRE_USUARIO || evento.key === null) && evento.newValue === null) {
        this.verificarSesion();
      }
    });
  }

  // Se ejecuta al arrancar la app: pide el token XSRF y valida la sesión CONTRA EL BACKEND.
  // Tener un nombre en localStorage no basta para entrar: decide la respuesta del servidor.
  async inicializar(): Promise<void> {
    await firstValueFrom(this.pedirTokenXsrf());
    await firstValueFrom(this.cargarSesion());
  }

  login(credenciales: Credenciales): Observable<Usuario> {
    return this.http.post<Usuario>('/api/auth/login', credenciales).pipe(
      tap((usuario) => {
        this._usuario.set(usuario);
        this.sesionLocal.guardar(usuario.nombre);
      }),
    );
  }

  // Cierra la sesión en el servidor. Pase lo que pase, la sesión local y el localStorage se limpian.
  logout(): void {
    this.http.post<void>('/api/auth/logout', null).subscribe({
      complete: () => this.irAlLogin(),
      error: () => this.irAlLogin(),
    });
  }

  // La llama el interceptor cuando la API responde 401 (sesión expirada o inválida).
  sesionExpirada(urlActual: string): void {
    if (!this.autenticado()) {
      return;
    }
    this.limpiarEstado();
    this.pedirTokenXsrf().subscribe();
    this.router.navigate(['/login'], {
      queryParams: { motivo: 'expirada', volver: urlActual },
    });
  }

  // Pregunta al backend si la sesión sigue viva; si no, limpia y manda al login.
  private verificarSesion(): void {
    if (!this.autenticado()) {
      return;
    }
    this.cargarSesion().subscribe((usuario) => {
      if (usuario === null) {
        this.pedirTokenXsrf().subscribe();
        this.router.navigate(['/login'], { queryParams: { motivo: 'salio' } });
      }
    });
  }

  // 200 → hay sesión: se guarda el usuario y se actualiza el nombre en localStorage.
  // 401 → no hay sesión (o expiró): se borra el usuario y el localStorage.
  private cargarSesion(): Observable<Usuario | null> {
    return this.http.get<Usuario>('/api/auth/sesion').pipe(
      catchError(() => of(null)),
      tap((usuario) => {
        if (usuario) {
          this._usuario.set(usuario);
          this.sesionLocal.guardar(usuario.nombre);
        } else {
          this.limpiarEstado();
        }
      }),
    );
  }

  private pedirTokenXsrf(): Observable<void> {
    return this.http.get<void>('/api/auth/xsrf').pipe(
      map(() => undefined),
      catchError(() => of(undefined)),
    );
  }

  private limpiarEstado(): void {
    this._usuario.set(null);
    this.sesionLocal.limpiar();
  }

  private irAlLogin(): void {
    this.limpiarEstado();
    this.router.navigate(['/login'], { queryParams: { motivo: 'salio' } });
  }
}
