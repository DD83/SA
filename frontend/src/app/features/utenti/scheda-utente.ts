import { Component, effect, inject, input, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { DataPipe } from '../../core/i18n/data.pipe';
import { I18nService } from '../../core/i18n/i18n.service';
import { TPipe } from '../../core/i18n/t.pipe';
import { SchedaSoggetto } from '../../shared/soggetto/scheda-soggetto';
import { messaggio } from '../anagrafiche/elenco-anagrafica';
import { PasswordMostrata } from './password-mostrata';
import { PasswordGenerata, SchedaUtente as Scheda, UtentiService } from './utenti.service';

/**
 * Scheda utente: anagrafica e contatti, accesso (nome utente, nuova password generata), ruoli per il committente corrente
 * e disattivazione. La password salvata non viene mai letta: se ne genera una nuova che si mostra una volta.
 */
@Component({
  selector: 'app-scheda-utente',
  imports: [FormsModule, RouterLink, TPipe, DataPipe, SchedaSoggetto, PasswordMostrata],
  template: `
    <section class="pagina">
      <header class="testata">
        <div>
          <p class="briciole">
            <a routerLink="/anagrafiche">{{ 'anag.titolo' | t }}</a> › <a routerLink="/utenti">{{ 'utenti.titolo' | t }}</a>
          </p>
          <h1>{{ scheda()?.utente?.cognome }} {{ scheda()?.utente?.nome }}</h1>
        </div>
      </header>

      @if (errore(); as e) {
        <div class="alert" role="alert">{{ e | t }}</div>
      }
      @if (salvato()) {
        <div class="ok" role="status">{{ 'fornitori.salvato' | t }}</div>
      }

      @if (scheda(); as s) {
        <div class="colonne">
          <app-scheda-soggetto contesto="utenti" tipo="-" [id]="s.utente.id" (salvato)="rinomina($event.cognome, $event.nome)" />

          <div class="pila">
          <div class="riquadro blocco">
            <h2>{{ 'utenti.accesso' | t }}</h2>
            <dl>
              <dt>{{ 'utenti.userName' | t }}</dt>
              <dd>{{ s.utente.userName }}</dd>
              <dt>{{ 'utenti.interno' | t }}</dt>
              <dd>{{ s.utente.interno ? '✓' : '—' }}</dd>
              <dt>{{ 'utenti.attivoDal' | t }}</dt>
              <dd>{{ s.utente.dataInizio | data: 'dd/MM/yyyy' }}</dd>
            </dl>
            @if (password(); as p) {
              <app-password-mostrata [p]="p" (chiudi)="password.set(null)" />
            } @else if (s.modifica && s.utente.userName && !riservati().length) {
              <div class="azioni">
                <button type="button" id="u-password" class="secondario" [disabled]="generazione()" (click)="nuovaPassword()">{{ 'utenti.generaPassword' | t }}</button>
              </div>
            }
          </div>

          <form class="riquadro blocco" (ngSubmit)="salva()">
            <h2>{{ 'utenti.ruoli' | t }}</h2>
            <fieldset [disabled]="!s.modifica">
              @for (r of s.ruoliAssegnabili; track r.id) {
                <label class="casella">
                  <input type="checkbox" [id]="'ruolo-' + r.id" [name]="'ruolo-' + r.id" [checked]="ruoli().includes(r.id)" (change)="cambia(r.id)" />
                  {{ r.nome }}
                </label>
              }
              @if (riservati().length) {
                <p class="nota">{{ 'utenti.riservati' | t }}: {{ riservati().join(', ') }}</p>
              }
              <label>
                <span>{{ 'utenti.disattivaDal' | t }}</span>
                <input type="date" id="u-fine" name="fine" [(ngModel)]="dataFine" />
              </label>
            </fieldset>
            <div class="azioni">
              <a class="secondario" routerLink="/utenti">{{ 'ltl_Indietro' | t }}</a>
              @if (s.modifica) {
                <button type="submit" [disabled]="salvataggio()">{{ 'ltl_Salva' | t }}</button>
              }
            </div>
          </form>
          </div>
        </div>
      } @else if (!errore()) {
        <p>{{ 'app.caricamento' | t }}</p>
      }
    </section>
  `,
  styleUrls: ['../anagrafiche/anagrafiche.scss', '../fornitori/fornitori.scss'],
})
export class SchedaUtente {
  readonly id = input.required<string>();

  private readonly service = inject(UtentiService);

  protected readonly scheda = signal<Scheda | null>(null);
  protected readonly ruoli = signal<number[]>([]);
  /** Ruoli dell'utente che l'operatore non può cambiare (es. Root): si mostrano e restano. */
  protected readonly riservati = signal<string[]>([]);
  protected readonly errore = signal<string | null>(null);
  protected readonly salvato = signal(false);
  protected readonly salvataggio = signal(false);
  protected dataFine: string | null = null;
  protected readonly password = signal<PasswordGenerata | null>(null);
  protected readonly generazione = signal(false);
  private readonly i18n = inject(I18nService);

  constructor() {
    effect(() => {
      const id = Number(this.id());
      this.errore.set(null);
      this.salvato.set(false);
      this.password.set(null);
      this.service.leggi(id).subscribe({
        next: (s) => {
          this.ruoli.set(s.utente.ruoli);
          this.riservati.set(s.ruoliRiservati.map((r) => r.nome));
          this.dataFine = s.utente.dataFine?.substring(0, 10) ?? null;
          this.scheda.set(s);
        },
        error: (e: unknown) => this.errore.set(messaggio(e)),
      });
    });
  }

  protected rinomina(cognome: string | null, nome: string | null): void {
    const s = this.scheda();
    if (s) this.scheda.set({ ...s, utente: { ...s.utente, cognome, nome } });
  }

  protected nuovaPassword(): void {
    const s = this.scheda();
    if (!s?.modifica || this.generazione() || !confirm(this.i18n.t('utenti.confermaPassword', s.utente.userName ?? ''))) return;
    this.generazione.set(true);
    this.errore.set(null);
    this.service.reimpostaPassword(s.utente.id).subscribe({
      next: (p) => {
        this.generazione.set(false);
        this.password.set(p);
      },
      error: (e: unknown) => {
        this.generazione.set(false);
        this.errore.set(messaggio(e));
      },
    });
  }

  protected cambia(id: number): void {
    this.ruoli.update((r) => (r.includes(id) ? r.filter((x) => x !== id) : [...r, id]));
  }

  protected salva(): void {
    if (!this.scheda()?.modifica || this.salvataggio()) return;
    this.salvataggio.set(true);
    this.errore.set(null);
    this.salvato.set(false);
    this.service.aggiorna(Number(this.id()), this.ruoli(), this.dataFine || null).subscribe({
      next: () => {
        this.salvataggio.set(false);
        this.salvato.set(true);
      },
      error: (e: unknown) => {
        this.salvataggio.set(false);
        this.errore.set(messaggio(e));
      },
    });
  }
}
