import {
  ApplicationConfig,
  inject,
  provideAppInitializer,
  provideBrowserGlobalErrorListeners,
} from '@angular/core';
import { provideHttpClient, withInterceptors, withXsrfConfiguration } from '@angular/common/http';
import { provideRouter, withComponentInputBinding } from '@angular/router';
import { routes } from './app.routes';
import { apiInterceptor } from './core/api.interceptor';
import { AuthService } from './core/auth.service';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes, withComponentInputBinding()),
    provideHttpClient(
      withInterceptors([apiInterceptor]),
      // Angular lee la cookie XSRF-TOKEN y la envía en la cabecera X-XSRF-TOKEN
      // en cada POST/PUT/DELETE a la misma API (los nombres deben coincidir con .NET).
      withXsrfConfiguration({ cookieName: 'XSRF-TOKEN', headerName: 'X-XSRF-TOKEN' }),
    ),
    // Antes de mostrar cualquier pantalla se averigua si ya hay una sesión abierta.
    provideAppInitializer(() => inject(AuthService).inicializar()),
  ],
};
