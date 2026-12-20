import { DecimalPipe } from '@angular/common';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { DataPipe } from '../../core/i18n/data.pipe';
import { I18nService } from '../../core/i18n/i18n.service';
import { TPipe } from '../../core/i18n/t.pipe';
import { messaggio } from '../anagrafiche/elenco-anagrafica';

export interface RigaTariffa {
  id: number;
  idTipoTariffario: number;
  codiceTipo: string | null;
  tipoTariffario: string | null;
  valore: number;
  valoreMinimo: number;
  giorniPagamento: number;
  dataInizio: string;
  dataFine: string | null;
  principale: boolean;
  senzaVeicoli: boolean;
  conFornitoreEsterno: boolean;
  percentuale: boolean;
}

interface ElencoTariffe {
  righe: RigaTariffa[];
  tipi: { id: number; codice: string; nome: string }[];
  modifica: boolean;
}

interface Modifica {
  id: number;
  tipo: string | null;
  valore: number;
  giorniPagamento: number;
  dataInizio: string;
  dataFine: string | null;
  principale: boolean;
  senzaVeicoli: boolean;
  conFornitoreEsterno: boolean;
}

/** Tariffario in vigore (vecchi ListeDinamiche?CodFun=Tariffario e OggettiAnagrafica/Tariffari.aspx). */
@Component({
  selector: 'app-tariffari',
  imports: [FormsModule, RouterLink, TPipe, DataPipe, DecimalPipe],
  templateUrl: './tariffari.html',
  styleUrls: ['../anagrafiche/anagrafiche.scss', '../fornitori/fornitori.scss'],
  styles: `
    .layout { display: grid; grid-template-columns: minmax(0, 1fr) auto; gap: 1rem; align-items: start; }
    .modifica { width: 340px; }
    tr.scelta td { background: var(--sa-primario-chiaro); }
    @media (max-width: 1000px) { .layout { grid-template-columns: 1fr; } .modifica { width: auto; } }
  `,
})
export class Tariffari {
  private readonly http = inject(HttpClient);
  protected readonly i18n = inject(I18nService);

  protected readonly elenco = signal<ElencoTariffe | null>(null);
  protected readonly errore = signal<string | null>(null);
  protected readonly salvato = signal(false);
  protected readonly salvataggio = signal(false);
  protected readonly scelta = signal<Modifica | null>(null);
  protected tipo: number | null = null;

  constructor() {
    this.carica();
  }

  protected carica(): void {
    let params = new HttpParams();
    if (this.tipo) params = params.set('tipo', this.tipo);
    this.http.get<ElencoTariffe>('/api/tariffari', { params }).subscribe({
      next: (e) => {
        this.elenco.set(e);
        this.errore.set(null);
      },
      error: (e: unknown) => this.errore.set(messaggio(e)),
    });
  }

  protected apri(r: RigaTariffa): void {
    this.salvato.set(false);
    this.scelta.set({
      id: r.id,
      tipo: r.tipoTariffario,
      valore: r.valore,
      giorniPagamento: r.giorniPagamento,
      dataInizio: r.dataInizio.substring(0, 10),
      dataFine: r.dataFine?.substring(0, 10) ?? null,
      principale: r.principale,
      senzaVeicoli: r.senzaVeicoli,
      conFornitoreEsterno: r.conFornitoreEsterno,
    });
  }

  protected salva(m: Modifica): void {
    if (!this.elenco()?.modifica || this.salvataggio()) return;
    this.salvataggio.set(true);
    this.errore.set(null);
    const { id, tipo: _tipo, ...dati } = m;
    this.http.put<number>(`/api/tariffari/${id}`, { ...dati, dataFine: dati.dataFine || null }).subscribe({
      next: () => {
        this.salvataggio.set(false);
        this.salvato.set(true);
        this.scelta.set(null);
        this.carica();
      },
      error: (e: unknown) => {
        this.salvataggio.set(false);
        this.errore.set(messaggio(e));
      },
    });
  }
}
