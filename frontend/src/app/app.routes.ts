import { Routes } from '@angular/router';
import { authGuard, paginaGuard } from './core/auth/auth.guard';
import { Shell } from './layout/shell';

export const routes: Routes = [
  { path: 'login', loadComponent: () => import('./features/login/login').then((m) => m.Login), title: 'SA · Accesso' },
  {
    path: '',
    component: Shell,
    canActivate: [authGuard],
    children: [
      { path: '', loadComponent: () => import('./features/home/home').then((m) => m.Home), title: 'SA' },
      {
        path: 'centrale-operativa',
        canActivate: [paginaGuard('/centrale-operativa')],
        loadComponent: () =>
          import('./features/centrale-operativa/centrale-operativa').then((m) => m.CentraleOperativa),
        title: 'SA · Centrale Operativa',
      },
    ],
  },
  { path: '**', redirectTo: '' },
];
