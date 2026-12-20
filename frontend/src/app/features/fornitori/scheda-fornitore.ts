import { Component, computed, effect, inject, input, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { DataPipe } from '../../core/i18n/data.pipe';
import { TPipe } from '../../core/i18n/t.pipe';
import { messaggio } from '../anagrafiche/elenco-anagrafica';
import { DatiModificabili, FornitoriService, SchedaFornitore as Scheda, TipoFornitore } from './fornitori.service';

/**
 * Scheda di un fornitore. Anagrafica, indirizzo, contatti e veicoli sono in sola consultazione
 * (nel vecchio sito passavano da Utenti/Indirizzi/Contatti); si modificano stato, date, IBAN e note.
 */
@Component({
  selector: 'app-scheda-fornitore',
  imports: [FormsModule, RouterLink, TPipe, DataPipe],
  templateUrl: './scheda-fornitore.html',
  styleUrls: ['../anagrafiche/anagrafiche.scss', './fornitori.scss'],
})
export class SchedaFornitore {
  readonly tipo = input.required<string>();
  readonly id = input.required<string>();

  private readonly service = inject(FornitoriService);

  protected readonly info = signal<TipoFornitore | null>(null);
  protected readonly scheda = signal<Scheda | null>(null);
  protected readonly errore = signal<string | null>(null);
  protected readonly salvato = signal(false);
  protected readonly salvataggio = signal(false);
  protected dati: DatiModificabili | null = null;

  protected readonly modificabile = computed(() => !!this.info()?.modifica);

  constructor() {
    effect(() => {
      const tipo = this.tipo();
      const id = Number(this.id());
      this.errore.set(null);
      this.salvato.set(false);
      forkJoin({ tipi: this.service.tipi(), scheda: this.service.leggi(tipo, id) }).subscribe({
        next: ({ tipi, scheda }) => {
          this.info.set(tipi.find((t) => t.codice === tipo) ?? null);
          this.dati = {
            ...scheda.dati,
            dataInizioAttivita: soloData(scheda.dati.dataInizioAttivita),
            dataFineAttivita: soloData(scheda.dati.dataFineAttivita),
          };
          this.scheda.set(scheda);
        },
        error: (e: unknown) => this.errore.set(messaggio(e)),
      });
    });
  }

  protected salva(): void {
    if (!this.modificabile() || !this.dati || this.salvataggio()) return;
    this.salvataggio.set(true);
    this.errore.set(null);
    this.salvato.set(false);
    const d = { ...this.dati, dataInizioAttivita: this.dati.dataInizioAttivita || null, dataFineAttivita: this.dati.dataFineAttivita || null };
    this.service.aggiorna(this.tipo(), Number(this.id()), d).subscribe({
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

/** "2026-05-01T00:00:00" → "2026-05-01" per <input type="date">. */
function soloData(v: string | null): string | null {
  return v ? v.substring(0, 10) : null;
}
