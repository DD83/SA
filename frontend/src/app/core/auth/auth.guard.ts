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
