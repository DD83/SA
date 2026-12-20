import { Component, input, output, signal } from '@angular/core';
import { TPipe } from '../../core/i18n/t.pipe';
import { PasswordGenerata } from './utenti.service';

/** Password appena generata: si vede solo qui, una volta. Non viene salvata in pagina né ripresa dal server. */
@Component({
  selector: 'app-password-mostrata',
  imports: [TPipe],
  template: `
    <div class="password" role="status">
      <p>{{ 'utenti.passwordGenerata' | t: p().userName }}</p>
      <div class="valore">
        <code id="password-generata">{{ p().password }}</code>
        <button type="button" class="link" (click)="copia()">{{ (copiata() ? 'utenti.copiata' : 'utenti.copia') | t }}</button>
      </div>
      <p class="nota">{{ 'utenti.passwordUnaVolta' | t }}</p>
      <button type="button" class="secondario" (click)="chiudi.emit()">{{ 'utenti.hoAnnotato' | t }}</button>
    </div>
  `,
  styles: `
    .password { border: 1px solid var(--sa-primario); background: var(--sa-primario-chiaro); border-radius: 10px; padding: 0.9rem 1rem; }
    .password p { margin: 0 0 0.5rem; }
    .valore { display: flex; align-items: center; gap: 0.6rem; margin-bottom: 0.5rem; }
    code { font-size: 1.15rem; letter-spacing: 0.06em; background: #fff; padding: 0.3rem 0.6rem; border-radius: 6px; user-select: all; }
    .nota { font-size: 0.82rem; color: var(--sa-testo-tenue); }
    button.link { background: none; border: 0; color: var(--sa-primario); font: inherit; font-weight: 600; cursor: pointer; }
    button.secondario { border: 0; cursor: pointer; font: inherit; font-weight: 600; font-size: 0.9rem; }
  `,
})
export class PasswordMostrata {
  readonly p = input.required<PasswordGenerata>();
  readonly chiudi = output<void>();
  protected readonly copiata = signal(false);

  protected copia(): void {
    navigator.clipboard?.writeText(this.p().password).then(() => this.copiata.set(true), () => undefined);
  }
}
