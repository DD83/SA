import { ChangeDetectorRef, Component, DestroyRef, effect, inject, input, output, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { Subject, debounceTime, distinctUntilChanged, filter, switchMap } from 'rxjs';
import { TPipe } from '../../core/i18n/t.pipe';
import { CercaComune } from '../../shared/soggetto/cerca-comune';
import { Comune } from '../../shared/soggetto/soggetto.service';
import { DatiTratta, Gestore, StradeService, TrattaStrada, VoceGeo } from './strade.service';

/** Tratta in modifica: dati, comune/circoscrizione e gestori in ordine (vecchio popup tratte di Strade.aspx). */
@Component({
  selector: 'app-form-tratta',
  imports: [FormsModule, TPipe, CercaComune],
  template: `
    <div class="form-tratta">
      <div class="griglia">
        @if (conDenominazione()) {
          <label class="intera">
            <span>{{ 'ltl_Tratta' | t }}<b class="obbl" aria-hidden="true"> *</b></span>
            <input id="t-denominazione" name="t-denominazione" maxlength="900" [(ngModel)]="d.denominazione" />
          </label>
        }
        <label>
          <span>{{ 'ltl_Direzione' | t }}</span>
          <input id="t-direzione" name="t-direzione" maxlength="40" [(ngModel)]="d.direzione" />
        </label>
        <div class="coppia">
          <label>
            <span>{{ 'strade.dalKm' | t }}</span>
            <input id="t-dal" name="t-dal" type="number" min="0" step="0.001" [(ngModel)]="d.dalKm" />
          </label>
          <label>
            <span>{{ 'strade.alKm' | t }}</span>
            <input id="t-al" name="t-al" type="number" min="0" step="0.001" [(ngModel)]="d.alKm" />
          </label>
        </div>
        <label>
          <span>{{ 'strade.inizio' | t }}</span>
          <input id="t-inizio" name="t-inizio" maxlength="250" [(ngModel)]="d.inizio" />
        </label>
        <label>
          <span>{{ 'strade.fine' | t }}</span>
          <input id="t-fine" name="t-fine" maxlength="250" [(ngModel)]="d.fine" />
        </label>
        <label>
          <span>{{ 'ltl_Comune' | t }}</span>
          <app-cerca-comune idCampo="t-comune" [(testo)]="comuneTesto" (scelto)="sceltoComune($event)" />
        </label>
        <div class="coppia">
          <label>
            <span>{{ 'soggetto.cap' | t }}</span>
            <input id="t-cap" name="t-cap" maxlength="5" [(ngModel)]="d.cap" />
          </label>
          <label>
            <span>{{ 'strade.circoscrizione' | t }}</span>
            <select id="t-circoscrizione" name="t-circoscrizione" [(ngModel)]="d.idCircoscrizione" [disabled]="!circoscrizioni().length">
              <option [ngValue]="null">—</option>
              @for (c of circoscrizioni(); track c.id) {
                <option [ngValue]="c.id">{{ c.nome }}</option>
              }
            </select>
          </label>
        </div>
        <div class="intera gestori">
          <span class="etichetta-campo">{{ 'strade.gestori' | t }}</span>
          @for (g of gestori(); track g.idFornitore; let i = $index) {
            <div class="gestore">
              <span class="ordine">{{ i + 1 }}</span>
              <span>{{ g.nominativo }} <small>({{ g.tipoFornitore }})</small></span>
              <button type="button" class="link" [disabled]="i === 0" (click)="su(i)" [attr.aria-label]="'strade.su' | t">↑</button>
              <button type="button" class="link rosso" (click)="togli(g.idFornitore)" [attr.aria-label]="'soggetto.togli' | t">×</button>
            </div>
          }
          <div class="cerca">
            <input id="t-gestore" [placeholder]="'strade.cercaGestore' | t" autocomplete="off" [value]="testoGestore()"
                   (input)="cercaGestore($any($event.target).value)" (blur)="chiudiRisultati()" />
            @if (risultati().length) {
              <ul role="listbox">
                @for (g of risultati(); track g.idFornitore) {
                  <li role="option" tabindex="-1" (mousedown)="aggiungi(g)">{{ g.nominativo }} <small>({{ g.tipoFornitore }})</small></li>
                }
              </ul>
            }
          </div>
        </div>
      </div>
      @if (conPulsanti()) {
        <div class="azioni">
          <button type="button" class="secondario" (click)="annulla.emit()">{{ 'ltl_Indietro' | t }}</button>
          <button type="button" id="t-salva" class="primario" [disabled]="occupato()" (click)="emetti()">{{ 'ltl_Salva' | t }}</button>
        </div>
      }
    </div>
  `,
  styleUrls: ['../anagrafiche/anagrafiche.scss', '../fornitori/fornitori.scss'],
  styles: `
    .coppia { display: grid; grid-template-columns: 1fr 1fr; gap: 0.6rem; }
    .etichetta-campo { font-size: 0.82rem; font-weight: 600; }
    .gestori { display: flex; flex-direction: column; gap: 0.35rem; }
    .gestore { display: flex; align-items: center; gap: 0.5rem; font-size: 0.9rem; }
    .ordine { width: 1.4rem; height: 1.4rem; border-radius: 50%; background: var(--sa-primario-chiaro); color: var(--sa-primario);
              display: inline-flex; align-items: center; justify-content: center; font-size: 0.75rem; font-weight: 700; }
    .gestore small, li small { color: var(--sa-testo-tenue); }
    .cerca { position: relative; }
    .cerca input { width: 100%; box-sizing: border-box; font-size: 0.88rem; }
    ul { position: absolute; z-index: 20; left: 0; right: 0; margin: 2px 0 0; padding: 0.25rem 0; list-style: none; background: #fff;
         border: 1px solid var(--sa-bordo); border-radius: 8px; box-shadow: var(--sa-ombra); max-height: 240px; overflow: auto; }
    li { padding: 0.4rem 0.7rem; cursor: pointer; }
    li:hover { background: var(--sa-primario-chiaro); }
  `,
})
export class FormTratta {
  /** Tratta di partenza (null = nuova). */
  readonly tratta = input<TrattaStrada | null>(null);
  /** Per le strade la tratta prende il nome della strada: il campo si nasconde. */
  readonly conDenominazione = input(true);
  readonly conPulsanti = input(true);
  readonly occupato = input(false);
  readonly salva = output<DatiTratta>();
  readonly annulla = output<void>();

  private readonly service = inject(StradeService);
  private readonly cdr = inject(ChangeDetectorRef);
  private readonly digitato = new Subject<string>();

  protected d: DatiTratta = vuota();
  protected comuneTesto = '';
  protected readonly gestori = signal<Gestore[]>([]);
  protected readonly circoscrizioni = signal<VoceGeo[]>([]);
  protected readonly risultati = signal<Gestore[]>([]);
  protected readonly testoGestore = signal('');

  constructor() {
    effect(() => {
      const t = this.tratta();
      this.d = t
        ? {
            denominazione: t.denominazione,
            direzione: t.direzione,
            dalKm: t.dalMetri == null ? null : t.dalMetri / 1000,
            alKm: t.alMetri == null ? null : t.alMetri / 1000,
            idComune: t.idComune,
            idCircoscrizione: t.idCircoscrizione,
            inizio: t.inizio,
            fine: t.fine,
            cap: t.cap,
            gestori: t.gestori.map((g) => g.idFornitore),
          }
        : vuota();
      this.comuneTesto = t?.comune ?? '';
      this.gestori.set(t ? [...t.gestori] : []);
      this.caricaCircoscrizioni(t?.idComune ?? null);
      this.cdr.markForCheck();
    });
    this.digitato
      .pipe(
        debounceTime(250),
        distinctUntilChanged(),
        filter((t) => t.trim().length >= 2),
        switchMap((t) => this.service.gestori(t.trim())),
        takeUntilDestroyed(inject(DestroyRef)),
      )
      .subscribe((r) => this.risultati.set(r.filter((g) => !this.gestori().some((x) => x.idFornitore === g.idFornitore))));
  }

  /** Dati correnti (usato dalla pagina nuova autostrada, che ha un solo pulsante Salva). */
  valore(): DatiTratta {
    return { ...this.d, gestori: this.gestori().map((g) => g.idFornitore) };
  }

  protected emetti(): void {
    this.salva.emit(this.valore());
  }

  protected sceltoComune(c: Comune | null): void {
    this.d.idComune = c?.id ?? null;
    this.d.idCircoscrizione = null;
    if (c?.cap && !this.d.cap) this.d.cap = c.cap;
    this.caricaCircoscrizioni(c?.id ?? null);
  }

  private caricaCircoscrizioni(idComune: number | null): void {
    this.circoscrizioni.set([]);
    if (idComune) this.service.circoscrizioni(idComune).subscribe((c) => this.circoscrizioni.set(c));
  }

  protected cercaGestore(testo: string): void {
    this.testoGestore.set(testo);
    if (testo.trim().length < 2) this.risultati.set([]);
    this.digitato.next(testo);
  }

  protected chiudiRisultati(): void {
    setTimeout(() => this.risultati.set([]), 150);
  }

  protected aggiungi(g: Gestore): void {
    this.gestori.update((x) => [...x, g]);
    this.risultati.set([]);
    this.testoGestore.set('');
  }

  protected togli(id: number): void {
    this.gestori.update((x) => x.filter((g) => g.idFornitore !== id));
  }

  protected su(i: number): void {
    this.gestori.update((x) => {
      const y = [...x];
      [y[i - 1], y[i]] = [y[i], y[i - 1]];
      return y;
    });
  }
}

function vuota(): DatiTratta {
  return { denominazione: '', direzione: null, dalKm: null, alKm: null, idComune: null, idCircoscrizione: null, inizio: null, fine: null, cap: null, gestori: [] };
}
