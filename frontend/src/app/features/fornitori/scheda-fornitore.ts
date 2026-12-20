import { Component, computed, effect, inject, input, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { DataPipe } from '../../core/i18n/data.pipe';
import { I18nService } from '../../core/i18n/i18n.service';
import { TPipe } from '../../core/i18n/t.pipe';
import { SchedaSoggetto } from '../../shared/soggetto/scheda-soggetto';
import { messaggio } from '../anagrafiche/elenco-anagrafica';
import {
  DatiModificabili,
  DatiVeicolo,
  FornitoriService,
  ModelloVeicolo,
  SchedaFornitore as Scheda,
  TipoFornitore,
  Veicolo,
} from './fornitori.service';

/** Veicolo in modifica nel form (id null = nuovo). */
type VeicoloInModifica = DatiVeicolo & { id: number | null };

/**
 * Scheda di un fornitore: anagrafica/indirizzo/contatti (scheda soggetto condivisa),
 * dati operativi (stato, date, IBAN, note) e veicoli.
 */
@Component({
  selector: 'app-scheda-fornitore',
  imports: [FormsModule, RouterLink, TPipe, DataPipe, SchedaSoggetto],
  templateUrl: './scheda-fornitore.html',
  styleUrls: ['../anagrafiche/anagrafiche.scss', './fornitori.scss'],
})
export class SchedaFornitore {
  readonly tipo = input.required<string>();
  readonly id = input.required<string>();

  private readonly service = inject(FornitoriService);
  private readonly i18n = inject(I18nService);

  protected readonly info = signal<TipoFornitore | null>(null);
  protected readonly scheda = signal<Scheda | null>(null);
  protected readonly errore = signal<string | null>(null);
  protected readonly salvato = signal(false);
  protected readonly salvataggio = signal(false);
  protected dati: DatiModificabili | null = null;

  protected readonly modelli = signal<ModelloVeicolo[]>([]);
  protected readonly veicolo = signal<VeicoloInModifica | null>(null);
  protected readonly erroreVeicolo = signal<string | null>(null);
  protected readonly salvataggioVeicolo = signal(false);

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

  /** Dopo il salvataggio dell'anagrafica aggiorno il titolo della pagina. */
  protected rinomina(cognome: string | null, nome: string | null): void {
    const s = this.scheda();
    if (s) this.scheda.set({ ...s, cognome, nome, nominativo: [cognome, nome].filter((x) => !!x?.trim()).join(' ') });
  }

  protected nuovoVeicolo(): void {
    this.apriForm({ id: null, targa: '', telaio: null, idModello: null, gpsAttivo: false, numeroSerialeGps: null, matricolaDotazione: null });
  }

  protected modificaVeicolo(v: Veicolo): void {
    this.apriForm({
      id: v.id,
      targa: v.targa,
      telaio: v.telaio,
      idModello: v.idModello,
      gpsAttivo: v.gpsAttivo,
      numeroSerialeGps: v.numeroSerialeGps,
      matricolaDotazione: v.matricolaDotazione,
    });
  }

  private apriForm(v: VeicoloInModifica): void {
    this.erroreVeicolo.set(null);
    this.veicolo.set(v);
    if (!this.modelli().length) this.service.modelli().subscribe((m) => this.modelli.set(m));
  }

  protected salvaVeicolo(v: VeicoloInModifica): void {
    if (!this.modificabile() || this.salvataggioVeicolo()) return;
    if (!v.targa?.trim() || !v.idModello) {
      this.erroreVeicolo.set('fornitori.veicoloIncompleto');
      return;
    }
    const { id, ...dati } = v;
    this.salvataggioVeicolo.set(true);
    this.erroreVeicolo.set(null);
    this.service.salvaVeicolo(this.tipo(), Number(this.id()), id, dati).subscribe({
      next: () => {
        this.salvataggioVeicolo.set(false);
        this.veicolo.set(null);
        this.ricaricaVeicoli();
      },
      error: (e: unknown) => {
        this.salvataggioVeicolo.set(false);
        this.erroreVeicolo.set(messaggio(e));
      },
    });
  }

  protected eliminaVeicolo(idVeicolo: number, targa: string | null): void {
    if (!this.modificabile() || !confirm(this.i18n.t('fornitori.confermaEliminaVeicolo', targa ?? ''))) return;
    this.erroreVeicolo.set(null);
    this.service.eliminaVeicolo(this.tipo(), Number(this.id()), idVeicolo).subscribe({
      next: () => this.ricaricaVeicoli(),
      error: (e: unknown) => this.erroreVeicolo.set(messaggio(e)),
    });
  }

  private ricaricaVeicoli(): void {
    this.service.leggi(this.tipo(), Number(this.id())).subscribe((sch) => {
      const s = this.scheda();
      if (s) this.scheda.set({ ...s, veicoli: sch.veicoli });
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
