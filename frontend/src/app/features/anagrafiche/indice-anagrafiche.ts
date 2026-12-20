import { Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TPipe } from '../../core/i18n/t.pipe';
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
        } @empty {
          <p>{{ (caricato() ? 'app.nessunRisultato' : 'app.caricamento') | t }}</p>
        }
      </div>
    </section>
  `,
  styleUrl: './anagrafiche.scss',
})
export class IndiceAnagrafiche {
  protected readonly anagrafiche = signal<Anagrafica[]>([]);
  protected readonly caricato = signal(false);

  constructor() {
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
