import { Routes } from '@angular/router';
import { anagraficaGuard, assicurazioniGuard, authGuard, fornitoreGuard, paginaGuard, stradeGuard } from './core/auth/auth.guard';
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
        path: 'fornitori/:tipo',
        canActivate: [fornitoreGuard],
        loadComponent: () => import('./features/fornitori/elenco-fornitori').then((m) => m.ElencoFornitori),
        title: 'SA',
      },
      {
        path: 'fornitori/:tipo/:id',
        canActivate: [fornitoreGuard],
        loadComponent: () => import('./features/fornitori/scheda-fornitore').then((m) => m.SchedaFornitore),
        title: 'SA',
      },
      {
        path: 'strade/:tipo',
        canActivate: [stradeGuard],
        loadComponent: () => import('./features/strade/elenco-strade').then((m) => m.ElencoStrade),
        title: 'SA',
      },
      {
        path: 'strade/:tipo/nuova',
        canActivate: [stradeGuard],
        loadComponent: () => import('./features/strade/nuova-strada').then((m) => m.NuovaStrada),
        title: 'SA',
      },
      {
        path: 'strade/:tipo/:id',
        canActivate: [stradeGuard],
        loadComponent: () => import('./features/strade/scheda-strada').then((m) => m.SchedaStrada),
        title: 'SA',
      },
      {
        path: 'tariffari',
        canActivate: [paginaGuard('/tariffari')],
        loadComponent: () => import('./features/tariffari/tariffari').then((m) => m.Tariffari),
        title: 'SA',
      },
      {
        path: 'utenti',
        canActivate: [paginaGuard('/utenti')],
        loadComponent: () => import('./features/utenti/elenco-utenti').then((m) => m.ElencoUtenti),
        title: 'SA',
      },
      {
        path: 'utenti/nuovo',
        canActivate: [paginaGuard('/utenti')],
        loadComponent: () => import('./features/utenti/nuovo-utente').then((m) => m.NuovoUtente),
        title: 'SA',
      },
      {
        path: 'utenti/:id',
        canActivate: [paginaGuard('/utenti')],
        loadComponent: () => import('./features/utenti/scheda-utente').then((m) => m.SchedaUtente),
        title: 'SA',
      },
      {
        path: 'assicurazioni/:tipo',
        canActivate: [assicurazioniGuard],
        loadComponent: () => import('./features/assicurazioni/elenco-assicurazioni').then((m) => m.ElencoAssicurazioni),
        title: 'SA',
      },
      {
        path: 'assicurazioni/:tipo/:id',
        canActivate: [assicurazioniGuard],
        loadComponent: () => import('./features/assicurazioni/scheda-assicurazione').then((m) => m.SchedaAssicurazione),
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
