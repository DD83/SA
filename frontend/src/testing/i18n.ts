import { registerLocaleData } from '@angular/common';
import localeIt from '@angular/common/locales/it';
import { inject, provideAppInitializer } from '@angular/core';
import { I18nService } from '../app/core/i18n/i18n.service';
import it from '../../public/i18n/it.json';

registerLocaleData(localeIt, 'it-IT');

/** Nei test: testi italiani già caricati, senza richieste HTTP. */
export const provideI18nTest = () =>
  provideAppInitializer(() => inject(I18nService).precarica('it', it as Record<string, string>));
