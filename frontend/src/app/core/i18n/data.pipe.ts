import { formatDate } from '@angular/common';
import { Pipe, PipeTransform, inject } from '@angular/core';
import { I18nService } from './i18n.service';

/** Come il pipe date di Angular, ma nella lingua scelta dall'utente. */
@Pipe({ name: 'data', pure: false })
export class DataPipe implements PipeTransform {
  private readonly i18n = inject(I18nService);

  transform(valore: string | number | Date | null | undefined, formato = 'dd/MM/yyyy HH:mm'): string {
    return valore == null || valore === '' ? '' : formatDate(valore, formato, this.i18n.locale());
  }
}
