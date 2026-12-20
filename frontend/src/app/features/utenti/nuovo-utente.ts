import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { TPipe } from '../../core/i18n/t.pipe';
import { messaggio } from '../anagrafiche/elenco-anagrafica';
import { PasswordMostrata } from './password-mostrata';
import { NuovoUtente as Dati, PasswordGenerata, Ruolo, UtentiService } from './utenti.service';

/** Nuovo utente del committente (vecchia Utenti.aspx senza ID): persona fisica, nome utente, ruoli. La password la genera il server. */
@Component({
  selector: 'app-nuovo-utente',
  imports: [FormsModule, RouterLink, TPipe, PasswordMostrata],
  template: `
    <section class="pagina">
      <header class="testata">
        <div>
          <p class="briciole">
            <a routerLink="/anagrafiche">{{ 'anag.titolo' | t }}</a> › <a routerLink="/utenti">{{ 'utenti.titolo' | t }}</a>
          </p>
          <h1>{{ 'utenti.nuovo' | t }}</h1>
        </div>
      </header>

      @if (errore(); as e) {
        <div class="alert" role="alert">{{ e | t }}</div>
      }

      @if (creato(); as c) {
        <app-password-mostrata [p]="c" (chiudi)="apri(c.idUtente)" />
      } @else if (!permesso()) {
        <p>{{ 'app.caricamento' | t }}</p>
      } @else {
        <form class="riquadro blocco" (ngSubmit)="salva()">
          <div class="colonne">
            <div class="griglia">
              <label>
                <span>{{ 'ltl_Cognome' | t }}<b class="obbl" aria-hidden="true"> *</b></span>
                <input id="n-cognome" name="cognome" maxlength="100" required [(ngModel)]="dati.cognome" />
              </label>
              <label>
                <span>{{ 'ltl_Nome' | t }}</span>
                <input id="n-nome" name="nome" maxlength="20" [(ngModel)]="dati.nome" />
              </label>
              <label>
                <span>{{ 'ltl_CodiceFiscale' | t }}</span>
                <input id="n-cf" name="cf" maxlength="16" [(ngModel)]="dati.codiceFiscale" />
              </label>
              <label>
                <span>{{ 'utenti.userName' | t }}<b class="obbl" aria-hidden="true"> *</b></span>
                <input id="n-username" name="username" maxlength="50" required autocomplete="off" [(ngModel)]="dati.userName" />
              </label>
              <label class="casella intera"><input type="checkbox" id="n-interno" name="interno" [(ngModel)]="dati.interno" /> {{ 'utenti.interno' | t }}</label>
            </div>
            <fieldset>
              <legend>{{ 'utenti.ruoli' | t }}<b class="obbl" aria-hidden="true"> *</b></legend>
              @for (r of ruoli(); track r.id) {
                <label class="casella">
                  <input type="checkbox" [id]="'ruolo-' + r.id" [name]="'ruolo-' + r.id" [checked]="dati.ruoli.includes(r.id)" (change)="cambia(r.id)" />
                  {{ r.nome }}
                </label>
              }
            </fieldset>
          </div>
          <p class="nota">{{ 'utenti.passwordAutomatica' | t }}</p>
          <div class="azioni">
            <a class="secondario" routerLink="/utenti">{{ 'ltl_Indietro' | t }}</a>
            <button type="submit" [disabled]="salvataggio()">{{ 'ltl_Salva' | t }}</button>
          </div>
        </form>
      }
    </section>
  `,
  styleUrls: ['../anagrafiche/anagrafiche.scss', '../fornitori/fornitori.scss'],
  styles: `
    fieldset { border: 0; padding: 0; margin: 0; display: flex; flex-direction: column; gap: 0.35rem; }
    legend { font-size: 0.82rem; font-weight: 600; margin-bottom: 0.4rem; }
    label.casella { display: flex; gap: 0.5rem; align-items: center; font-size: 0.9rem; }
    .nota { margin-top: 1rem; }
  `,
})
export class NuovoUtente {
  private readonly service = inject(UtentiService);
  private readonly router = inject(Router);

  protected readonly ruoli = signal<Ruolo[]>([]);
  protected readonly permesso = signal(false);
  protected readonly errore = signal<string | null>(null);
  protected readonly salvataggio = signal(false);
  protected readonly creato = signal<PasswordGenerata | null>(null);
  protected dati: Dati = { cognome: '', nome: '', codiceFiscale: '', userName: '', interno: false, ruoli: [] };

  constructor() {
    // L'elenco (prima pagina, una riga) dice se posso inserire e quali ruoli posso dare.
    this.service.elenco({ denominazione: '', ruolo: null, interno: '' }, 1, 1).subscribe({
      next: (d) => {
        if (!d.inserisci) {
          this.errore.set('app.nonAutorizzato');
          return;
        }
        this.ruoli.set(d.assegnabili ?? []);
        this.permesso.set(true);
      },
      error: (e: unknown) => this.errore.set(messaggio(e)),
    });
  }

  protected cambia(id: number): void {
    this.dati.ruoli = this.dati.ruoli.includes(id) ? this.dati.ruoli.filter((x) => x !== id) : [...this.dati.ruoli, id];
  }

  protected salva(): void {
    if (this.salvataggio()) return;
    this.salvataggio.set(true);
    this.errore.set(null);
    this.service.nuovo(this.dati).subscribe({
      next: (p) => {
        this.salvataggio.set(false);
        this.creato.set(p);
      },
      error: (e: unknown) => {
        this.salvataggio.set(false);
        this.errore.set(messaggio(e));
      },
    });
  }

  protected apri(id: number): void {
    this.creato.set(null);
    this.router.navigate(['/utenti', id]);
  }
}
