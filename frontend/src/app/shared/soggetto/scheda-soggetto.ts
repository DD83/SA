import { ChangeDetectorRef, Component, effect, inject, input, output, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { forkJoin } from 'rxjs';
import { TPipe } from '../../core/i18n/t.pipe';
import { messaggio } from '../../features/anagrafiche/elenco-anagrafica';
import { CercaComune } from './cerca-comune';
import { Comune, Contatto, Soggetto, SoggettoService, TipoContatto } from './soggetto.service';

/**
 * Anagrafica, indirizzo di residenza e contatti di un soggetto (il vecchio controllo GePersona).
 * contesto/tipo/id dicono da quale elenco ci si arriva: i permessi sono quelli di quell'elenco.
 */
@Component({
  selector: 'app-scheda-soggetto',
  imports: [FormsModule, TPipe, CercaComune],
  templateUrl: './scheda-soggetto.html',
  styleUrls: ['../../features/anagrafiche/anagrafiche.scss', '../../features/fornitori/fornitori.scss'],
  styles: `
    .contatti { display: flex; flex-direction: column; gap: 0.5rem; }
    .riga-contatto { display: grid; grid-template-columns: 110px minmax(0, 1.6fr) minmax(0, 1fr) auto auto; gap: 0.4rem; align-items: center; font-size: 0.88rem; }
    .riga-contatto input:not([type=checkbox]), .riga-contatto select { min-width: 0; width: 100%; box-sizing: border-box; font-size: 0.88rem; }
    .riga-contatto label.casella { font-size: 0.78rem; white-space: nowrap; }
    .togli { background: none; border: 0; color: var(--sa-errore); font-size: 1.1rem; cursor: pointer; padding: 0 0.3rem; }
    .aggiungi { align-self: flex-start; background: none; border: 1px dashed var(--sa-bordo); border-radius: 8px; padding: 0.35rem 0.8rem;
                color: var(--sa-primario); font: inherit; font-weight: 600; font-size: 0.85rem; cursor: pointer; }
    .tipo-persona { display: flex; gap: 1rem; }
    h3 { margin: 1rem 0 0.5rem; font-size: 0.9rem; color: var(--sa-primario); }
    @media (max-width: 700px) { .riga-contatto { grid-template-columns: 1fr 1fr; } }
  `,
})
export class SchedaSoggetto {
  readonly contesto = input.required<string>();
  readonly tipo = input.required<string>();
  readonly id = input.required<number>();
  /** Il nome è cambiato: la pagina che ospita la scheda aggiorna il titolo. */
  readonly salvato = output<Soggetto>();

  private readonly service = inject(SoggettoService);
  private readonly cdr = inject(ChangeDetectorRef);

  protected readonly tipiContatto = signal<TipoContatto[]>([]);
  protected readonly modifica = signal(false);
  protected readonly errore = signal<string | null>(null);
  protected readonly ok = signal(false);
  protected readonly salvataggio = signal(false);
  protected readonly comuneTesto = signal('');
  protected s: Soggetto | null = null;

  constructor() {
    effect(() => {
      const [contesto, tipo, id] = [this.contesto(), this.tipo(), this.id()];
      this.errore.set(null);
      this.ok.set(false);
      forkJoin({ d: this.service.leggi(contesto, tipo, id), tipi: this.service.tipiContatto() }).subscribe({
        next: ({ d, tipi }) => {
          this.tipiContatto.set(tipi);
          this.modifica.set(d.modifica);
          this.s = {
            ...d.soggetto,
            indirizzo: d.soggetto.indirizzo ?? { indirizzo: null, civico: null, cap: null, idComune: null, comune: null, siglaProvincia: null },
            contatti: d.soggetto.contatti.map((c) => ({ ...c })),
          };
          this.comuneTesto.set(d.soggetto.indirizzo?.comune ?? '');
          this.cdr.markForCheck();
        },
        error: (e: unknown) => this.errore.set(messaggio(e)),
      });
    });
  }

  protected sceltoComune(c: Comune | null): void {
    if (!this.s?.indirizzo) return;
    this.s.indirizzo.idComune = c?.id ?? null;
    this.s.indirizzo.comune = c?.nome ?? null;
    this.s.indirizzo.siglaProvincia = c?.siglaProvincia ?? null;
    if (c?.cap && !this.s.indirizzo.cap) this.s.indirizzo.cap = c.cap;
  }

  protected aggiungiContatto(): void {
    const tipo = this.tipiContatto()[0];
    if (!this.s || !tipo) return;
    this.s.contatti = [...this.s.contatti, { id: null, idTipoContatto: tipo.id, tipo: tipo.nome, valore: '', referente: null, predefinito: false }];
  }

  protected togliContatto(c: Contatto): void {
    if (this.s) this.s.contatti = this.s.contatti.filter((x) => x !== c);
  }

  protected salva(): void {
    if (!this.s || !this.modifica() || this.salvataggio()) return;
    this.salvataggio.set(true);
    this.errore.set(null);
    this.ok.set(false);
    const ind = this.s.indirizzo;
    const vuoto = !ind?.indirizzo?.trim() && !ind?.idComune;
    const dati: Soggetto = { ...this.s, indirizzo: vuoto ? null : ind };
    this.service.salva(this.contesto(), this.tipo(), this.id(), dati).subscribe({
      next: () => {
        this.salvataggio.set(false);
        this.ok.set(true);
        this.salvato.emit(dati);
        // Ricarico per avere gli id dei contatti nuovi.
        this.service.leggi(this.contesto(), this.tipo(), this.id()).subscribe((d) => {
          if (this.s) this.s.contatti = d.soggetto.contatti.map((c) => ({ ...c }));
          this.cdr.markForCheck();
        });
      },
      error: (e: unknown) => {
        this.salvataggio.set(false);
        this.errore.set(messaggio(e));
      },
    });
  }
}
