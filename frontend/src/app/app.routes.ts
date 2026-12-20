import { Routes } from '@angular/router';
import { authGuard } from './core/auth/auth.guard';

export const routes: Routes = [
  { path: 'login', loadComponent: () => import('./features/login/login').then((m) => m.Login), title: 'SA · Accesso' },
  { path: '', canActivate: [authGuard], loadComponent: () => import('./features/home/home').then((m) => m.Home), title: 'SA' },
  { path: '**', redirectTo: '' },
];
