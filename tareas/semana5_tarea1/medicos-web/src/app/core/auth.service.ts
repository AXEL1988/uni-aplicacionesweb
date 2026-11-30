import { HttpClient } from '@angular/common/http';
import { computed, inject, Injectable, signal } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, firstValueFrom, map, Observable, of, tap } from 'rxjs';
import { Credenciales, Usuario } from './modelos';

// Estado de la sesión centralizado en un solo lugar (signals).
// La cookie de sesión es HttpOnly: Angular NO puede leerla, por eso pregunta al servidor
// quién es el usuario (/api/auth/sesion) y guarda solo esos datos públicos.
@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);

  private readonly _usuario = signal<Usuario | null>(null);

  readonly usuario = this._usuario.asReadonly();
  readonly autenticado = computed(() => this._usuario() !== null);
  readonly esAdmin = computed(() => this._usuario()?.rol === 'Admin');

  // Se ejecuta al arrancar la app: pide el token XSRF y recupera la sesión si existe.
  async inicializar(): Promise<void> {
    await firstValueFrom(this.pedirTokenXsrf());
    await firstValueFrom(this.cargarSesion());
  }

  login(credenciales: Credenciales): Observable<Usuario> {
    return this.http
      .post<Usuario>('/api/auth/login', credenciales)
      .pipe(tap((usuario) => this._usuario.set(usuario)));
  }

  // Cierra la sesión en el servidor. Pase lo que pase, la sesión local se limpia.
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
    this._usuario.set(null);
    this.pedirTokenXsrf().subscribe();
    this.router.navigate(['/login'], {
      queryParams: { motivo: 'expirada', volver: urlActual },
    });
  }

  private cargarSesion(): Observable<Usuario | null> {
    return this.http.get<Usuario>('/api/auth/sesion').pipe(
      catchError(() => of(null)),
      tap((usuario) => this._usuario.set(usuario)),
    );
  }

  private pedirTokenXsrf(): Observable<void> {
    return this.http.get<void>('/api/auth/xsrf').pipe(
      map(() => undefined),
      catchError(() => of(undefined)),
    );
  }

  private irAlLogin(): void {
    this._usuario.set(null);
    this.router.navigate(['/login'], { queryParams: { motivo: 'salio' } });
  }
}
