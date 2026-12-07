import { Injectable, signal } from '@angular/core';

// Clave con la que se guarda el nombre del usuario en el localStorage del navegador.
export const CLAVE_NOMBRE_USUARIO = 'medicosApp.nombreUsuario';

// Guarda en localStorage SOLO el nombre del usuario, para mostrarlo en pantalla
// (barra superior, "Bienvenido de nuevo" en el login).
//
// Importante: este dato NO demuestra que haya sesión. Cualquiera puede escribir en el
// localStorage desde la consola del navegador. Quien decide si hay sesión es el backend,
// mediante la cookie HttpOnly MedicosApp.Sesion (ver AuthService.inicializar()).
// Por eso aquí nunca se guarda la contraseña, el rol ni ningún token.
@Injectable({ providedIn: 'root' })
export class SesionLocalService {
  private readonly _nombre = signal<string | null>(this.leer());

  readonly nombre = this._nombre.asReadonly();

  constructor() {
    // Si en otra pestaña se cierra sesión (o se inicia con otro usuario),
    // esta pestaña se entera por el evento 'storage' y actualiza el nombre mostrado.
    window.addEventListener('storage', (evento) => {
      if (evento.key === CLAVE_NOMBRE_USUARIO || evento.key === null) {
        this._nombre.set(this.leer());
      }
    });
  }

  guardar(nombre: string): void {
    try {
      localStorage.setItem(CLAVE_NOMBRE_USUARIO, nombre);
    } catch {
      // localStorage puede estar deshabilitado (modo privado, cuota llena): la app sigue funcionando.
    }
    this._nombre.set(nombre);
  }

  limpiar(): void {
    try {
      localStorage.removeItem(CLAVE_NOMBRE_USUARIO);
    } catch {
      // Ignorado: ver guardar().
    }
    this._nombre.set(null);
  }

  private leer(): string | null {
    try {
      const valor = localStorage.getItem(CLAVE_NOMBRE_USUARIO)?.trim();
      return valor ? valor.slice(0, 100) : null;
    } catch {
      return null;
    }
  }
}
