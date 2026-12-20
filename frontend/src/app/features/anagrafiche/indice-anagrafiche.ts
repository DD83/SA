import { Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TPipe } from '../../core/i18n/t.pipe';
import { FornitoriService, TipoFornitore } from '../fornitori/fornitori.service';
import { StradeService, TipoStrade } from '../strade/strade.service';
import { Anagrafica, AnagraficheService } from './anagrafiche.service';

/** Elenco delle anagrafiche che l'utente può aprire. */
@Component({
  selector: 'app-indice-anagrafiche',
  imports: [RouterLink, TPipe],
  template: `
    <section class="pagina">
      <header class="testata"><h1>{{ 'anag.titolo' | t }}</h1></header>
      <div class="schede">
        @for (a of anagrafiche(); track a.codice) {
          <a class="scheda-link" [routerLink]="['/anagrafiche', a.codice]">
            <strong>{{ a.titolo | t }}</strong>
            <small>{{ (a.permessi.modifica ? 'anag.consultaModifica' : 'anag.consulta') | t }}</small>
          </a>
        }
        @for (f of fornitori(); track f.codice) {
          <a class="scheda-link" [routerLink]="['/fornitori', f.codice]">
            <strong>{{ f.titolo | t }}</strong>
            <small>{{ (f.modifica ? 'anag.consultaModifica' : 'anag.consulta') | t }}</small>
          </a>
        }
        @for (st of strade(); track st.codice) {
          <a class="scheda-link" [routerLink]="['/strade', st.codice]">
            <strong>{{ st.titolo | t }}</strong>
            <small>{{ (st.modifica ? 'anag.consultaModifica' : 'anag.consulta') | t }}</small>
          </a>
        }
        @if (!anagrafiche().length && !fornitori().length && !strade().length) {
          <p>{{ (caricato() ? 'app.nessunRisultato' : 'app.caricamento') | t }}</p>
        }
      </div>
    </section>
  `,
  styleUrl: './anagrafiche.scss',
})
export class IndiceAnagrafiche {
  protected readonly anagrafiche = signal<Anagrafica[]>([]);
  protected readonly fornitori = signal<TipoFornitore[]>([]);
  protected readonly strade = signal<TipoStrade[]>([]);
  protected readonly caricato = signal(false);

  constructor() {
    inject(StradeService)
      .tipi()
      .subscribe({ next: (t) => this.strade.set(t), error: () => this.strade.set([]) });
    inject(FornitoriService)
      .tipi()
      .subscribe({ next: (t) => this.fornitori.set(t), error: () => this.fornitori.set([]) });
    inject(AnagraficheService)
      .disponibili()
      .subscribe({
        next: (a) => {
          this.anagrafiche.set(a);
          this.caricato.set(true);
        },
        error: () => this.caricato.set(true),
      });
  }
}
