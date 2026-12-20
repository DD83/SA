import { Component, effect, inject, input, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { DataPipe } from '../../core/i18n/data.pipe';
import { TPipe } from '../../core/i18n/t.pipe';
import { messaggio } from '../anagrafiche/elenco-anagrafica';
import { SchedaUtente as Scheda, UtentiService } from './utenti.service';

/** Scheda utente: ruoli per il committente corrente e disattivazione dell'accesso. La password non passa mai di qui. */
@Component({
  selector: 'app-scheda-utente',
  imports: [FormsModule, RouterLink, TPipe, DataPipe],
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
          <div class="riquadro blocco">
            <h2>{{ 'fornitori.datiAnagrafici' | t }}</h2>
            <dl>
              <dt>{{ 'utenti.userName' | t }}</dt>
              <dd>{{ s.utente.userName }}</dd>
              <dt>{{ 'ltl_CodiceFiscale' | t }}</dt>
              <dd>{{ s.utente.codiceFiscale }}</dd>
              <dt>{{ 'ltl_PartitaIva' | t }}</dt>
              <dd>{{ s.utente.partitaIva }}</dd>
              <dt>{{ 'utenti.interno' | t }}</dt>
              <dd>{{ s.utente.interno ? '✓' : '—' }}</dd>
              <dt>{{ 'utenti.attivoDal' | t }}</dt>
              <dd>{{ s.utente.dataInizio | data: 'dd/MM/yyyy' }}</dd>
            </dl>
            <p class="nota">{{ 'utenti.passwordInLegacy' | t }}</p>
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

  constructor() {
    effect(() => {
      const id = Number(this.id());
      this.errore.set(null);
      this.salvato.set(false);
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
