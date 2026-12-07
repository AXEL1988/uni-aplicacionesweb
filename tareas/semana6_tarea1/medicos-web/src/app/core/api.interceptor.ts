import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, retry, throwError, timer } from 'rxjs';
import { AuthService } from './auth.service';

// Peticiones de autenticación donde un 401 es una respuesta esperada (no una sesión expirada).
const RUTAS_AUTH = ['/api/auth/login', '/api/auth/sesion', '/api/auth/xsrf'];

// Interceptor de todas las llamadas a la API:
//  1. withCredentials: el navegador envía la cookie de sesión HttpOnly.
//     (La cabecera X-XSRF-TOKEN la agrega Angular automáticamente, ver app.config.ts.)
//  2. Reintenta las lecturas (GET) si el servidor no responde o está caído momentáneamente.
//  3. Si la API responde 401, la sesión expiró: limpia el estado y lleva al login.
export const apiInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  const peticion = req.clone({ withCredentials: true });

  return next(peticion).pipe(
    retry({
      count: req.method === 'GET' ? 2 : 0,
      delay: (error: HttpErrorResponse, intento) => {
        const reintentable = error.status === 0 || error.status === 502 || error.status === 503;
        return reintentable ? timer(500 * intento) : throwError(() => error);
      },
    }),
    catchError((error: HttpErrorResponse) => {
      if (error.status === 401 && !RUTAS_AUTH.includes(req.url)) {
        auth.sesionExpirada(router.url);
      }
      return throwError(() => error);
    }),
  );
};
