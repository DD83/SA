import { DecimalPipe } from '@angular/common';
import { Component, computed, effect, inject, input, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { I18nService } from '../../core/i18n/i18n.service';
import { TPipe } from '../../core/i18n/t.pipe';
import { messaggio } from '../anagrafiche/elenco-anagrafica';
import { FormTratta } from './form-tratta';
import { DatiTratta, SchedaStrada as Scheda, StradeService, TipoStrade, TrattaStrada } from './strade.service';

/** Scheda di una strada o autostrada: nome e numero, tratte con comune e gestori (inserimento, modifica, eliminazione). */
@Component({
  selector: 'app-scheda-strada',
  imports: [FormsModule, RouterLink, TPipe, DecimalPipe, FormTratta],
  template: `
    <section class="pagina">
      <header class="testata">
        <div>
          <p class="briciole">
            <a routerLink="/anagrafiche">{{ 'anag.titolo' | t }}</a> ›
            <a [routerLink]="['/strade', tipo()]">{{ (info()?.titolo ?? '') | t }}</a>
          </p>
          <h1>{{ scheda()?.nomeStrada }}</h1>
        </div>
      </header>

      @if (errore(); as e) {
        <div class="alert" role="alert">{{ e | t }}</div>
      }
      @if (salvato()) {
        <div class="ok" role="status">{{ 'fornitori.salvato' | t }}</div>
      }

      @if (scheda(); as s) {
        <form class="riquadro scheda" (ngSubmit)="salva()">
          <fieldset [disabled]="!modificabile()">
            <label>
              <span>{{ 'ltl_Strada' | t }}<b class="obbl" aria-hidden="true"> *</b></span>
              <input id="s-nome" name="nome" maxlength="250" required [(ngModel)]="nome" />
            </label>
            <label>
              <span>{{ 'ltl_NumeroStrada' | t }}</span>
              <input id="s-numero" name="numero" maxlength="50" [(ngModel)]="numero" />
            </label>
            <label>
              <span>{{ 'ltl_TipoStrada' | t }}</span>
              <input name="tipo" [value]="s.tipoStrada ?? ''" disabled />
            </label>
          </fieldset>
          <div class="azioni">
            <a class="secondario" [routerLink]="['/strade', tipo()]">{{ 'ltl_Indietro' | t }}</a>
            @if (modificabile()) {
              <button type="submit" [disabled]="salvataggio()">{{ 'ltl_Salva' | t }}</button>
            }
          </div>
        </form>

        <div class="intestazione">
          <h2 class="sezione">{{ 'ltl_Tratte' | t }} ({{ s.tratte.length }})</h2>
          @if (modificabile() && trattaInModifica() === undefined) {
            <button type="button" id="t-nuova" class="aggiungi" (click)="trattaInModifica.set(null)">+ {{ 'strade.nuovaTratta' | t }}</button>
          }
        </div>
        @if (erroreTratta(); as e) {
          <div class="alert" role="alert">{{ e | t }}</div>
        }
        @if (trattaInModifica() !== undefined) {
          <div class="riquadro blocco">
            <h2>{{ (trattaInModifica() ? 'strade.modificaTratta' : 'strade.nuovaTratta') | t }}</h2>
            <app-form-tratta [tratta]="trattaInModifica() ?? null" [occupato]="salvataggioTratta()"
                             (salva)="salvaTratta($event)" (annulla)="trattaInModifica.set(undefined)" />
          </div>
        }
        <div class="riquadro">
          <table>
            <thead>
              <tr>
                <th>{{ 'ltl_Tratta' | t }}</th>
                <th>{{ 'ltl_Direzione' | t }}</th>
                <th class="num">{{ 'strade.dalKm' | t }}</th>
                <th class="num">{{ 'strade.alKm' | t }}</th>
                <th>{{ 'ltl_Comune' | t }}</th>
                <th>{{ 'strade.gestori' | t }}</th>
                @if (modificabile()) {
                  <th></th>
                }
              </tr>
            </thead>
            <tbody>
              @for (tr of s.tratte; track tr.id) {
                <tr class="fissa">
                  <td>{{ tr.denominazione }}</td>
                  <td>{{ tr.direzione }}</td>
                  <td class="num">{{ km(tr.dalMetri) | number: '1.0-3' : i18n.locale() }}</td>
                  <td class="num">{{ km(tr.alMetri) | number: '1.0-3' : i18n.locale() }}</td>
                  <td>{{ tr.comune }} {{ tr.circoscrizione ? '· ' + tr.circoscrizione : '' }}</td>
                  <td>
                    @for (g of tr.gestori; track g.idFornitore) {
                      <div>{{ g.nominativo }} <small>({{ g.tipoFornitore }})</small></div>
                    }
                  </td>
                  @if (modificabile()) {
                    <td class="azioni-riga">
                      <button type="button" class="link" (click)="modificaTratta(tr)">{{ 'fornitori.modifica' | t }}</button>
                      @if (s.tratte.length > 1) {
                        <button type="button" class="link rosso" (click)="eliminaTratta(tr)">{{ 'fornitori.elimina' | t }}</button>
                      }
                    </td>
                  }
                </tr>
              } @empty {
                <tr><td colspan="7" class="vuoto">{{ 'app.nessunRisultato' | t }}</td></tr>
              }
            </tbody>
          </table>
        </div>
      } @else if (!errore()) {
        <p>{{ 'app.caricamento' | t }}</p>
      }
    </section>
  `,
  styleUrls: ['../anagrafiche/anagrafiche.scss', '../fornitori/fornitori.scss'],
  styles: `
    .sezione { margin: 0.5rem 0 0; font-size: 1.05rem; color: var(--sa-primario); }
    .intestazione { display: flex; align-items: center; justify-content: space-between; gap: 1rem; }
    .intestazione .aggiungi { margin-top: 0.5rem; }
    tr.fissa { cursor: default; }
  `,
})
export class SchedaStrada {
  readonly tipo = input.required<string>();
  readonly id = input.required<string>();

  private readonly service = inject(StradeService);
  protected readonly i18n = inject(I18nService);

  protected readonly info = signal<TipoStrade | null>(null);
  protected readonly scheda = signal<Scheda | null>(null);
  protected readonly errore = signal<string | null>(null);
  protected readonly salvato = signal(false);
  protected readonly salvataggio = signal(false);
  /** undefined = nessun form aperto, null = nuova tratta. */
  protected readonly trattaInModifica = signal<TrattaStrada | null | undefined>(undefined);
  protected readonly erroreTratta = signal<string | null>(null);
  protected readonly salvataggioTratta = signal(false);
  protected nome = '';
  protected numero = '';

  protected readonly modificabile = computed(() => !!this.info()?.modifica);

  constructor() {
    effect(() => {
      const tipo = this.tipo();
      const id = Number(this.id());
      this.errore.set(null);
      this.salvato.set(false);
      this.trattaInModifica.set(undefined);
      forkJoin({ tipi: this.service.tipi(), scheda: this.service.leggi(tipo, id) }).subscribe({
        next: ({ tipi, scheda }) => {
          this.info.set(tipi.find((t) => t.codice === tipo) ?? null);
          this.nome = scheda.nomeStrada ?? '';
          this.numero = scheda.numeroStrada ?? '';
          this.scheda.set(scheda);
        },
        error: (e: unknown) => this.errore.set(messaggio(e)),
      });
    });
  }

  protected modificaTratta(t: TrattaStrada): void {
    this.erroreTratta.set(null);
    this.trattaInModifica.set(t);
  }

  protected salvaTratta(d: DatiTratta): void {
    const t = this.trattaInModifica();
    if (!this.modificabile() || t === undefined || this.salvataggioTratta()) return;
    this.salvataggioTratta.set(true);
    this.erroreTratta.set(null);
    this.service.salvaTratta(this.tipo(), Number(this.id()), t?.id ?? null, d).subscribe({
      next: () => {
        this.salvataggioTratta.set(false);
        this.trattaInModifica.set(undefined);
        this.ricarica();
      },
      error: (e: unknown) => {
        this.salvataggioTratta.set(false);
        this.erroreTratta.set(messaggio(e));
      },
    });
  }

  protected eliminaTratta(t: TrattaStrada): void {
    if (!this.modificabile() || !confirm(this.i18n.t('strade.confermaEliminaTratta', t.denominazione ?? ''))) return;
    this.erroreTratta.set(null);
    this.service.eliminaTratta(this.tipo(), Number(this.id()), t.id).subscribe({
      next: () => this.ricarica(),
      error: (e: unknown) => this.erroreTratta.set(messaggio(e)),
    });
  }

  private ricarica(): void {
    this.service.leggi(this.tipo(), Number(this.id())).subscribe((s) => this.scheda.set(s));
  }

  protected km(metri: number | null): number | null {
    return metri == null ? null : metri / 1000;
  }

  protected salva(): void {
    if (!this.modificabile() || this.salvataggio()) return;
    this.salvataggio.set(true);
    this.errore.set(null);
    this.salvato.set(false);
    this.service.aggiorna(this.tipo(), Number(this.id()), { nomeStrada: this.nome, numeroStrada: this.numero || null }).subscribe({
      next: () => {
        this.salvataggio.set(false);
        this.salvato.set(true);
        this.scheda.update((s) => (s ? { ...s, nomeStrada: this.nome.trim(), numeroStrada: this.numero.trim() || null } : s));
      },
      error: (e: unknown) => {
        this.salvataggio.set(false);
        this.errore.set(messaggio(e));
      },
    });
  }
}
