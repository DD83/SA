import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { Subscription } from 'rxjs';
import { TPipe } from '../../core/i18n/t.pipe';
import { messaggio } from '../anagrafiche/elenco-anagrafica';
import { ElencoUtenti as Elenco, FiltriUtenti, RigaUtente, UtentiService } from './utenti.service';

/** Utenti del committente (vecchio ListeDinamiche?CodFun=Utenti). */
@Component({
  selector: 'app-elenco-utenti',
  imports: [FormsModule, RouterLink, TPipe],
  template: `
    <section class="pagina">
      <header class="testata">
        <div>
          <p class="briciole"><a routerLink="/anagrafiche">{{ 'anag.titolo' | t }}</a></p>
          <h1>{{ 'utenti.titolo' | t }}</h1>
        </div>
        @if (dati()?.inserisci) {
          <a class="pulsante" routerLink="/utenti/nuovo">+ {{ 'utenti.nuovo' | t }}</a>
        }
      </header>

      <form class="filtri" (ngSubmit)="cerca(1)">
        <label>
          <span>{{ 'ltl_Denominazione' | t }} / {{ 'utenti.userName' | t }}</span>
          <input id="u-testo" name="denominazione" [(ngModel)]="filtri.denominazione" />
        </label>
        <label>
          <span>{{ 'utenti.ruolo' | t }}</span>
          <select id="u-ruolo" name="ruolo" [(ngModel)]="filtri.ruolo">
            <option [ngValue]="null">{{ 'fornitori.tutti' | t }}</option>
            @for (r of dati()?.ruoli ?? []; track r.id) {
              <option [ngValue]="r.id">{{ r.nome }}</option>
            }
          </select>
        </label>
        <label>
          <span>{{ 'utenti.interno' | t }}</span>
          <select id="u-interno" name="interno" [(ngModel)]="filtri.interno">
            <option value="">{{ 'fornitori.tutti' | t }}</option>
            <option value="true">{{ 'utenti.interni' | t }}</option>
            <option value="false">{{ 'utenti.esterni' | t }}</option>
          </select>
        </label>
        <div class="bottoni">
          <button type="submit">{{ 'ltl_Cerca' | t }}</button>
        </div>
      </form>

      @if (errore(); as e) {
        <div class="alert" role="alert">{{ e | t }}</div>
      }

      <div class="riquadro">
        <table>
          <thead>
            <tr>
              <th>{{ 'ltl_Denominazione' | t }}</th>
              <th>{{ 'utenti.userName' | t }}</th>
              <th>{{ 'utenti.ruoli' | t }}</th>
              <th>{{ 'ltl_Comune' | t }}</th>
              <th>{{ 'utenti.interno' | t }}</th>
              <th>{{ 'utenti.attivo' | t }}</th>
            </tr>
          </thead>
          <tbody>
            @for (r of dati()?.elenco?.righe ?? []; track r.id) {
              <tr tabindex="0" (click)="apri(r)" (keydown.enter)="apri(r)" [class.spento]="!r.attivo">
                <td>{{ r.denominazione }}</td>
                <td>{{ r.userName }}</td>
                <td>{{ r.ruoli }}</td>
                <td>{{ r.comune }} {{ r.siglaProvincia ? '(' + r.siglaProvincia + ')' : '' }}</td>
                <td>{{ r.interno ? '✓' : '' }}</td>
                <td>{{ r.attivo ? '✓' : '' }}</td>
              </tr>
            } @empty {
              <tr>
                <td colspan="6" class="vuoto">{{ (caricamento() || !dati() ? 'app.caricamento' : 'app.nessunRisultato') | t }}</td>
              </tr>
            }
          </tbody>
        </table>
      </div>

      @if (dati()?.elenco; as p) {
        <footer class="piede">
          <span>{{ 'app.trovati' | t: p.totale }}</span>
          @if (pagine() > 1) {
            <span class="paginazione">
              <button type="button" [disabled]="p.pagina <= 1" (click)="cerca(p.pagina - 1)">‹</button>
              {{ p.pagina }} / {{ pagine() }}
              <button type="button" [disabled]="p.pagina >= pagine()" (click)="cerca(p.pagina + 1)">›</button>
            </span>
          }
        </footer>
      }
    </section>
  `,
  styleUrls: ['../anagrafiche/anagrafiche.scss', '../fornitori/fornitori.scss'],
  styles: `tr.spento td { color: var(--sa-testo-tenue); }`,
})
export class ElencoUtenti {
  private readonly service = inject(UtentiService);
  private readonly router = inject(Router);
  private richiesta?: Subscription;

  protected readonly dati = signal<Elenco | null>(null);
  protected readonly errore = signal<string | null>(null);
  protected readonly caricamento = signal(false);
  protected filtri: FiltriUtenti = { denominazione: '', ruolo: null, interno: '' };

  protected readonly pagine = computed(() => {
    const p = this.dati()?.elenco;
    return p ? Math.max(1, Math.ceil(p.totale / p.dimensione)) : 1;
  });

  constructor() {
    this.cerca(1);
  }

  protected cerca(pagina = 1): void {
    this.richiesta?.unsubscribe();
    this.caricamento.set(true);
    this.richiesta = this.service.elenco(this.filtri, pagina).subscribe({
      next: (d) => {
        this.dati.set(d);
        this.errore.set(null);
        this.caricamento.set(false);
      },
      error: (e: unknown) => {
        this.caricamento.set(false);
        this.errore.set(messaggio(e));
      },
    });
  }

  protected apri(r: RigaUtente): void {
    this.router.navigate(['/utenti', r.id]);
  }
}
