import { Routes } from '@angular/router';
import { adminGuard, authGuard, invitadoGuard } from './core/auth.guards';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'medicos' },
  {
    path: 'login',
    title: 'Iniciar sesión',
    canActivate: [invitadoGuard],
    loadComponent: () => import('./paginas/login/login').then((m) => m.Login),
  },
  {
    path: 'medicos',
    title: 'Médicos',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./paginas/medicos-lista/medicos-lista').then((m) => m.MedicosLista),
  },
  {
    path: 'medicos/nuevo',
    title: 'Registrar médico',
    canActivate: [adminGuard],
    loadComponent: () => import('./paginas/medico-nuevo/medico-nuevo').then((m) => m.MedicoNuevo),
  },
  { path: '**', redirectTo: 'medicos' },
];
