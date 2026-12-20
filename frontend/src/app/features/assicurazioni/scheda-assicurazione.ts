import { Component, effect, inject, input, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { TPipe } from '../../core/i18n/t.pipe';
import { messaggio } from '../anagrafiche/elenco-anagrafica';
import { AssicurazioniService, DatiAssicurazione, SchedaAssicurazione as Scheda, TipoAssicurazioni } from './assicurazioni.service';

/** Scheda di una compagnia o di un gruppo assicurativo. */
@Component({
  selector: 'app-scheda-assicurazione',
  imports: [FormsModule, RouterLink, TPipe],
  template: `
    <section class="pagina">
      <header class="testata">
        <div>
          <p class="briciole">
            <a routerLink="/anagrafiche">{{ 'anag.titolo' | t }}</a> ›
            <a [routerLink]="['/assicurazioni', tipo()]">{{ (info()?.titolo ?? '') | t }}</a>
          </p>
          <h1>{{ dto()?.scheda?.denominazione }}</h1>
        </div>
      </header>

      @if (errore(); as e) {
        <div class="alert" role="alert">{{ e | t }}</div>
      }
      @if (salvato()) {
        <div class="ok" role="status">{{ 'fornitori.salvato' | t }}</div>
      }

      @if (dto(); as d) {
        <div class="colonne">
          <div class="riquadro blocco">
            <h2>{{ 'fornitori.datiAnagrafici' | t }}</h2>
            <dl>
              <dt>{{ 'ltl_PartitaIva' | t }}</dt>
              <dd>{{ d.scheda.partitaIva ?? d.scheda.codiceFiscale }}</dd>
              <dt>{{ 'ltl_Indirizzo' | t }}</dt>
              <dd>
                {{ d.scheda.indirizzo }} {{ d.scheda.civico }}<br />
                {{ d.scheda.cap }} {{ d.scheda.comune }} {{ d.scheda.siglaProvincia ? '(' + d.scheda.siglaProvincia + ')' : '' }}
              </dd>
              @for (c of d.scheda.contatti; track $index) {
                <dt>{{ c.tipo }}</dt>
                <dd>{{ c.valore }}</dd>
              }
            </dl>
            @if (d.scheda.compagnie.length) {
              <h2 class="spazio">{{ 'assicurazioni.compagnie' | t }}</h2>
              <ul class="lista">
                @for (c of d.scheda.compagnie; track c.id) {
                  <li><a [routerLink]="['/assicurazioni', 'compagnie', c.id]">{{ c.nome }}</a></li>
                }
              </ul>
            }
            <p class="nota">{{ 'fornitori.modificaInLegacy' | t }}</p>
          </div>

          @if (dati) {
            <form class="riquadro blocco" (ngSubmit)="salva()">
              <h2>{{ 'fornitori.datiOperativi' | t }}</h2>
              <fieldset [disabled]="!d.modifica">
                <div class="griglia">
                  @if (tipo() === 'compagnie') {
                    <label class="intera">
                      <span>{{ 'assicurazioni.gruppo' | t }}</span>
                      <select id="a-gruppo" name="gruppo" [(ngModel)]="dati.idGruppo">
                        <option [ngValue]="null">—</option>
                        @for (g of d.gruppi; track g.id) {
                          <option [ngValue]="g.id">{{ g.nome }}</option>
                        }
                      </select>
                    </label>
                  }
                  <label>
                    <span>{{ 'assicurazioni.codiceAnia' | t }}</span>
                    <input id="a-ania" type="number" name="ania" [(ngModel)]="dati.codiceAnia" />
                  </label>
                  <label class="casella intera">
                    <input type="checkbox" id="a-invio" name="invio" [(ngModel)]="dati.invioMailTrasparenza" /> {{ 'assicurazioni.invioTrasparenza' | t }}
                  </label>
                  <label class="intera">
                    <span>{{ 'ltl_EmailInvioDocTrasparenza' | t }}</span>
                    <input id="a-email" name="email" maxlength="100" [(ngModel)]="dati.emailTrasparenza" />
                  </label>
                  <label class="intera">
                    <span>{{ 'ltl_EmailInvioResocontoTrasparenza' | t }}</span>
                    <input id="a-resoconti" name="resoconti" maxlength="100" [(ngModel)]="dati.emailResocontiTrasparenza" />
                  </label>
                  <label class="intera">
                    <span>{{ 'ltl_Note' | t }}</span>
                    <textarea id="a-note" name="note" maxlength="500" [(ngModel)]="dati.note"></textarea>
                  </label>
                </div>
              </fieldset>
              <div class="azioni">
                <a class="secondario" [routerLink]="['/assicurazioni', tipo()]">{{ 'ltl_Indietro' | t }}</a>
                @if (d.modifica) {
                  <button type="submit" [disabled]="salvataggio()">{{ 'ltl_Salva' | t }}</button>
                }
              </div>
            </form>
          }
        </div>
      } @else if (!errore()) {
        <p>{{ 'app.caricamento' | t }}</p>
      }
    </section>
  `,
  styleUrls: ['../anagrafiche/anagrafiche.scss', '../fornitori/fornitori.scss'],
  styles: `
    .spazio { margin-top: 1rem !important; }
    .lista { margin: 0; padding-left: 1.1rem; font-size: 0.9rem; }
    .lista a { color: var(--sa-primario); }
  `,
})
export class SchedaAssicurazione {
  readonly tipo = input.required<string>();
  readonly id = input.required<string>();

  private readonly service = inject(AssicurazioniService);

  protected readonly info = signal<TipoAssicurazioni | null>(null);
  protected readonly dto = signal<Scheda | null>(null);
  protected readonly errore = signal<string | null>(null);
  protected readonly salvato = signal(false);
  protected readonly salvataggio = signal(false);
  protected dati: DatiAssicurazione | null = null;

  constructor() {
    effect(() => {
      const tipo = this.tipo();
      const id = Number(this.id());
      this.errore.set(null);
      this.salvato.set(false);
      forkJoin({ tipi: this.service.tipi(), d: this.service.leggi(tipo, id) }).subscribe({
        next: ({ tipi, d }) => {
          this.info.set(tipi.find((t) => t.codice === tipo) ?? null);
          this.dati = { ...d.scheda.dati };
          this.dto.set(d);
        },
        error: (e: unknown) => this.errore.set(messaggio(e)),
      });
    });
  }

  protected salva(): void {
    if (!this.dto()?.modifica || !this.dati || this.salvataggio()) return;
    this.salvataggio.set(true);
    this.errore.set(null);
    this.salvato.set(false);
    this.service.aggiorna(this.tipo(), Number(this.id()), this.dati).subscribe({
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
