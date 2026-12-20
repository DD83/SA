import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { map } from 'rxjs';
import { MenuService } from '../menu/menu.service';
import { AuthService } from './auth.service';

export const authGuard: CanActivateFn = (_route, state) => {
  const auth = inject(AuthService);
  return auth.token
    ? true
    : inject(Router).createUrlTree(['/login'], { queryParams: { returnUrl: state.url } });
};

/** Come PaginaBase del vecchio sito: la pagina si apre solo se il ruolo dell'utente ha "Visualizza". */
export const paginaGuard =
  (percorso: string): CanActivateFn =>
  () => {
    const router = inject(Router);
    return inject(MenuService)
      .puo(percorso)
      .pipe(map((ok) => (ok ? true : router.createUrlTree(['/']))));
  };

/** Anagrafiche: si aprono se il menu del vecchio sito dà "Visualizza" sulla funzione dell'elenco. */
export const anagraficaGuard: CanActivateFn = (route) => {
  const router = inject(Router);
  return inject(MenuService)
    .puo('/anagrafiche/' + route.paramMap.get('codice'))
    .pipe(map((ok) => (ok ? true : router.createUrlTree(['/anagrafiche']))));
};

/** Fornitori (CLO, Enti, Periti, ...): stessa regola, sulla voce /fornitori/<tipo> del menu. */
export const fornitoreGuard: CanActivateFn = (route) => {
  const router = inject(Router);
  return inject(MenuService)
    .puo('/fornitori/' + route.paramMap.get('tipo'))
    .pipe(map((ok) => (ok ? true : router.createUrlTree(['/anagrafiche']))));
};

/** Strade e Autostrade: voce /strade/<tipo> del menu. */
export const stradeGuard: CanActivateFn = (route) => {
  const router = inject(Router);
  return inject(MenuService)
    .puo('/strade/' + route.paramMap.get('tipo'))
    .pipe(map((ok) => (ok ? true : router.createUrlTree(['/anagrafiche']))));
};

/** Compagnie e Gruppi assicurativi: voce /assicurazioni/<tipo> del menu. */
export const assicurazioniGuard: CanActivateFn = (route) => {
  const router = inject(Router);
  return inject(MenuService)
    .puo('/assicurazioni/' + route.paramMap.get('tipo'))
    .pipe(map((ok) => (ok ? true : router.createUrlTree(['/anagrafiche']))));
};
