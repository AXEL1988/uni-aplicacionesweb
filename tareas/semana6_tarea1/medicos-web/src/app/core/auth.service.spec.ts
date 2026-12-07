import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AuthService } from './auth.service';
import { Usuario } from './modelos';
import { CLAVE_NOMBRE_USUARIO } from './sesion-local.service';

@Component({ template: '' })
class PaginaVacia {}

const ADMIN: Usuario = { usuario: 'admin', nombre: 'Administrador General', rol: 'Admin' };

describe('AuthService', () => {
  let auth: AuthService;
  let http: HttpTestingController;

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([{ path: 'login', component: PaginaVacia }])],
    });
    auth = TestBed.inject(AuthService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  // Responde a las dos peticiones que hace inicializar(): token XSRF y consulta de sesión.
  async function inicializarCon(respuestaSesion: Usuario | 401): Promise<void> {
    const promesa = auth.inicializar();
    http.expectOne('/api/auth/xsrf').flush(null, { status: 204, statusText: 'No Content' });
    await Promise.resolve();
    const sesion = http.expectOne('/api/auth/sesion');
    if (respuestaSesion === 401) {
      sesion.flush(null, { status: 401, statusText: 'Unauthorized' });
    } else {
      sesion.flush(respuestaSesion);
    }
    await promesa;
  }

  it('login correcto guarda el nombre en localStorage', () => {
    auth.login({ usuario: 'admin', password: 'Admin123!' }).subscribe();
    http.expectOne('/api/auth/login').flush(ADMIN);

    expect(auth.autenticado()).toBe(true);
    expect(localStorage.getItem(CLAVE_NOMBRE_USUARIO)).toBe('Administrador General');
  });

  it('login fallido no guarda nada en localStorage', () => {
    auth.login({ usuario: 'admin', password: 'mala' }).subscribe({ error: () => {} });
    http.expectOne('/api/auth/login').flush(
      { mensaje: 'Usuario o contraseña incorrectos.' },
      { status: 401, statusText: 'Unauthorized' },
    );

    expect(auth.autenticado()).toBe(false);
    expect(localStorage.getItem(CLAVE_NOMBRE_USUARIO)).toBeNull();
  });

  it('un nombre en localStorage NO da acceso si el backend responde 401, y se borra', async () => {
    localStorage.setItem(CLAVE_NOMBRE_USUARIO, 'Nombre puesto a mano');

    await inicializarCon(401);

    expect(auth.autenticado()).toBe(false);
    expect(localStorage.getItem(CLAVE_NOMBRE_USUARIO)).toBeNull();
  });

  it('si el backend confirma la sesión, sincroniza el nombre del localStorage', async () => {
    localStorage.setItem(CLAVE_NOMBRE_USUARIO, 'Nombre viejo');

    await inicializarCon(ADMIN);

    expect(auth.autenticado()).toBe(true);
    expect(localStorage.getItem(CLAVE_NOMBRE_USUARIO)).toBe('Administrador General');
  });

  it('logout borra el nombre del localStorage', () => {
    auth.login({ usuario: 'admin', password: 'Admin123!' }).subscribe();
    http.expectOne('/api/auth/login').flush(ADMIN);

    auth.logout();
    http.expectOne('/api/auth/logout').flush(null, { status: 204, statusText: 'No Content' });

    expect(auth.autenticado()).toBe(false);
    expect(localStorage.getItem(CLAVE_NOMBRE_USUARIO)).toBeNull();
  });

  it('sesión expirada (401 de la API) borra el nombre del localStorage', () => {
    auth.login({ usuario: 'admin', password: 'Admin123!' }).subscribe();
    http.expectOne('/api/auth/login').flush(ADMIN);

    auth.sesionExpirada('/medicos');
    http.expectOne('/api/auth/xsrf').flush(null, { status: 204, statusText: 'No Content' });

    expect(auth.autenticado()).toBe(false);
    expect(localStorage.getItem(CLAVE_NOMBRE_USUARIO)).toBeNull();
  });
});
