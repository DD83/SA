import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { registerLocaleData } from '@angular/common';
import localeFr from '@angular/common/locales/fr';
import localeIt from '@angular/common/locales/it';
import localePt from '@angular/common/locales/pt-PT';
import localeRo from '@angular/common/locales/ro';
import { ApplicationConfig, inject, provideAppInitializer, provideBrowserGlobalErrorListeners } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { I18nService } from './core/i18n/i18n.service';
import { provideRouter, withComponentInputBinding } from '@angular/router';
import { routes } from './app.routes';
import { authInterceptor } from './core/auth/auth.interceptor';

registerLocaleData(localeIt, 'it-IT');
registerLocaleData(localePt, 'pt-PT');
registerLocaleData(localeFr, 'fr-FR');
registerLocaleData(localeRo, 'ro-RO');

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes, withComponentInputBinding()),
    provideHttpClient(withInterceptors([authInterceptor])),
    // Prima di mostrare qualsiasi pagina carica i testi nella lingua dell'utente.
    provideAppInitializer(() => {
      const i18n = inject(I18nService);
      return firstValueFrom(i18n.usa(i18n.lingua()));
    }),
  ],
};
