import { Pipe, PipeTransform, inject } from '@angular/core';
import { I18nService } from './i18n.service';

/** {{ 'ltl_Salva' | t }}  ·  {{ 'home.moduli' | t: pronti : totale }} */
@Pipe({ name: 't', pure: false })
export class TPipe implements PipeTransform {
  private readonly i18n = inject(I18nService);

  transform(chiave: string, ...parametri: unknown[]): string {
    return this.i18n.t(chiave, ...parametri);
  }
}
