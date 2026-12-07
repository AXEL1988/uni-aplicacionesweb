import { Injectable, signal } from '@angular/core';

// Mensaje de éxito que sobrevive a una navegación (p. ej. "Médico registrado").
@Injectable({ providedIn: 'root' })
export class NotificacionService {
  private readonly _mensaje = signal<string | null>(null);
  readonly mensaje = this._mensaje.asReadonly();

  mostrar(texto: string): void {
    this._mensaje.set(texto);
  }

  cerrar(): void {
    this._mensaje.set(null);
  }
}
