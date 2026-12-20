import { Component, computed, effect, inject, input, signal, viewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { TPipe } from '../../core/i18n/t.pipe';
import { CercaComune } from '../../shared/soggetto/cerca-comune';
import { Comune } from '../../shared/soggetto/soggetto.service';
import { messaggio } from '../anagrafiche/elenco-anagrafica';
import { FormTratta } from './form-tratta';
import { DatiTratta, StradeService, TipoStrade, TipoStradaDb } from './strade.service';

/**
 * Nuova strada o autostrada (vecchia Strade.aspx senza ID). Un'autostrada nasce con la prima tratta;
 * una strada ha sempre una tratta con il suo nome, qui basta il comune.
 */
@Component({
  selector: 'app-nuova-strada',
  imports: [FormsModule, RouterLink, TPipe, FormTratta, CercaComune],
  template: `
    <section class="pagina">
      <header class="testata">
        <div>
          <p class="briciole">
            <a routerLink="/anagrafiche">{{ 'anag.titolo' | t }}</a> ›
            <a [routerLink]="['/strade', tipo()]">{{ (info()?.titolo ?? '') | t }}</a>
          </p>
          <h1>{{ (autostrade() ? 'strade.nuovaAutostrada' : 'strade.nuovaStrada') | t }}</h1>
        </div>
      </header>

      @if (errore(); as e) {
        <div class="alert" role="alert">{{ e | t }}</div>
      }

      <form class="riquadro blocco" (ngSubmit)="salva()">
        <div class="griglia">
          <label class="intera">
            <span>{{ 'ltl_Strada' | t }}<b class="obbl" aria-hidden="true"> *</b></span>
            <input id="s-nome" name="nome" maxlength="250" required [(ngModel)]="nome" />
          </label>
          <label>
            <span>{{ 'ltl_NumeroStrada' | t }}</span>
            <input id="s-numero" name="numero" maxlength="50" [(ngModel)]="numero" />
          </label>
          @if (!autostrade()) {
            <label>
              <span>{{ 'ltl_TipoStrada' | t }}<b class="obbl" aria-hidden="true"> *</b></span>
              <select id="s-tipo" name="tipo" [(ngModel)]="idTipoStrada">
                <option [ngValue]="null">—</option>
                @for (t of tipiStrada(); track t.id) {
                  <option [ngValue]="t.id">{{ t.nome }}</option>
                }
              </select>
            </label>
            <label class="intera">
              <span>{{ 'ltl_Comune' | t }}</span>
              <app-cerca-comune idCampo="s-comune" (scelto)="comune = $event" />
            </label>
          }
        </div>

        @if (autostrade()) {
          <h2 class="spazio">{{ 'strade.primaTratta' | t }}</h2>
          <app-form-tratta [conPulsanti]="false" />
        }

        <div class="azioni">
          <a class="secondario" [routerLink]="['/strade', tipo()]">{{ 'ltl_Indietro' | t }}</a>
          <button type="submit" [disabled]="salvataggio()">{{ 'ltl_Salva' | t }}</button>
        </div>
      </form>
    </section>
  `,
  styleUrls: ['../anagrafiche/anagrafiche.scss', '../fornitori/fornitori.scss'],
  styles: `.spazio { margin-top: 1.2rem !important; }`,
})
export class NuovaStrada {
  readonly tipo = input.required<string>();

  private readonly service = inject(StradeService);
  private readonly router = inject(Router);
  private readonly tratta = viewChild(FormTratta);

  protected readonly info = signal<TipoStrade | null>(null);
  protected readonly tipiStrada = signal<TipoStradaDb[]>([]);
  protected readonly errore = signal<string | null>(null);
  protected readonly salvataggio = signal(false);
  protected readonly autostrade = computed(() => this.tipo() === 'autostrade');
  protected nome = '';
  protected numero = '';
  protected idTipoStrada: number | null = null;
  protected comune: Comune | null = null;

  constructor() {
    effect(() => {
      const tipo = this.tipo();
      this.service.tipi().subscribe((t) => this.info.set(t.find((x) => x.codice === tipo) ?? null));
      // Le autostrade hanno sempre il tipo "A": la scelta serve solo per le strade.
      if (tipo !== 'autostrade') this.service.tipiStrada().subscribe((t) => this.tipiStrada.set(t.filter((x) => x.codice.trim() !== 'A')));
    });
  }

  protected salva(): void {
    if (this.salvataggio()) return;
    const primaTratta: DatiTratta | null = this.autostrade()
      ? (this.tratta()?.valore() ?? null)
      : this.comune
        ? { denominazione: null, direzione: null, dalKm: null, alKm: null, idComune: this.comune.id, idCircoscrizione: null, inizio: null, fine: null, cap: this.comune.cap, gestori: [] }
        : null;
    this.salvataggio.set(true);
    this.errore.set(null);
    this.service.nuova(this.tipo(), { nomeStrada: this.nome, numeroStrada: this.numero || null, idTipoStrada: this.idTipoStrada, primaTratta }).subscribe({
      next: (id) => this.router.navigate(['/strade', this.tipo(), id]),
      error: (e: unknown) => {
        this.salvataggio.set(false);
        this.errore.set(messaggio(e));
      },
    });
  }
}
