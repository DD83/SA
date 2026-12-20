import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from './auth.service';

export const authGuard: CanActivateFn = (_route, state) => {
  const auth = inject(AuthService);
  return auth.token
    ? true
    : inject(Router).createUrlTree(['/login'], { queryParams: { returnUrl: state.url } });
};

/** Solo utenti interni (back-office). */
export const interniGuard: CanActivateFn = () =>
  inject(AuthService).user()?.interno ? true : inject(Router).createUrlTree(['/']);
