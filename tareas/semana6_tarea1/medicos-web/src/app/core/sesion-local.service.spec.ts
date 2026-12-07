import { TestBed } from '@angular/core/testing';
import { CLAVE_NOMBRE_USUARIO, SesionLocalService } from './sesion-local.service';

describe('SesionLocalService', () => {
  beforeEach(() => localStorage.clear());

  it('guarda solo el nombre del usuario en localStorage', () => {
    const servicio = TestBed.inject(SesionLocalService);

    servicio.guardar('Administrador General');

    expect(localStorage.getItem(CLAVE_NOMBRE_USUARIO)).toBe('Administrador General');
    expect(servicio.nombre()).toBe('Administrador General');
    expect(localStorage.length).toBe(1);
  });

  it('lee el nombre guardado al crear el servicio (recarga de página)', () => {
    localStorage.setItem(CLAVE_NOMBRE_USUARIO, 'Usuario de Consulta');

    const servicio = TestBed.inject(SesionLocalService);

    expect(servicio.nombre()).toBe('Usuario de Consulta');
  });

  it('limpiar() borra el nombre del localStorage', () => {
    const servicio = TestBed.inject(SesionLocalService);
    servicio.guardar('Administrador General');

    servicio.limpiar();

    expect(localStorage.getItem(CLAVE_NOMBRE_USUARIO)).toBeNull();
    expect(servicio.nombre()).toBeNull();
  });
});
