import { Routes } from '@angular/router';
import { anagraficaGuard, authGuard, paginaGuard } from './core/auth/auth.guard';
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
        path: 'anagrafiche',
        loadComponent: () => import('./features/anagrafiche/indice-anagrafiche').then((m) => m.IndiceAnagrafiche),
        title: 'SA',
      },
      {
        path: 'anagrafiche/:codice',
        canActivate: [anagraficaGuard],
        loadComponent: () => import('./features/anagrafiche/elenco-anagrafica').then((m) => m.ElencoAnagrafica),
        title: 'SA',
      },
      {
        path: 'anagrafiche/:codice/:id',
        canActivate: [anagraficaGuard],
        loadComponent: () => import('./features/anagrafiche/scheda-anagrafica').then((m) => m.SchedaAnagrafica),
        title: 'SA',
      },
      {
        path: 'interventi-aperti',
        canActivate: [paginaGuard('/interventi-aperti')],
        loadComponent: () => import('./features/interventi-aperti/interventi-aperti').then((m) => m.InterventiAperti),
        title: 'SA',
      },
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
