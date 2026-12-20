import { HttpClient } from '@angular/common/http';
import { Component, DestroyRef, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Subscription, interval } from 'rxjs';
import { DataPipe } from '../../core/i18n/data.pipe';
import { TPipe } from '../../core/i18n/t.pipe';

export interface CloIntervento {
  idPratica: number;
  nominativo: string | null;
  dataChiamata: string | null;
  dataArrivo: string | null;
  inRitardo: boolean;
}

export interface InterventoAperto {
  id: number;
  numero: string | null;
  dataCreazione: string | null;
  gestore: string | null;
  comune: string | null;
  circoscrizione: string | null;
  stato: string | null;
  qtaVeicoli: number;
  qtaFoto: number;
  tipoIntervento: string | null;
  clo: CloIntervento[];
}

/** Sostituisce Ricerche/COInterventiAperti.aspx: interventi aperti degli ultimi 5 giorni con i CLO chiamati. */
@Component({
  selector: 'app-interventi-aperti',
  imports: [FormsModule, TPipe, DataPipe],
  templateUrl: './interventi-aperti.html',
  styleUrl: './interventi-aperti.scss',
})
export class InterventiAperti {
  static readonly AGGIORNAMENTO_MS = 60_000;

  private readonly http = inject(HttpClient);
  private richiesta?: Subscription;

  protected readonly interventi = signal<InterventoAperto[] | null>(null);
  protected readonly errore = signal(false);
  protected readonly ultimoAggiornamento = signal<Date | null>(null);
  protected autoAggiornamento = true;

  /** Raggruppati per tipo intervento, come l'ordinamento della stored procedure. */
  protected readonly gruppi = computed(() => {
    const mappa = new Map<string, InterventoAperto[]>();
    for (const i of this.interventi() ?? []) {
      const k = i.tipoIntervento ?? '';
      mappa.set(k, [...(mappa.get(k) ?? []), i]);
    }
    return [...mappa.entries()].map(([tipo, righe]) => ({ tipo, righe }));
  });

  constructor() {
    this.carica();
    const timer = interval(InterventiAperti.AGGIORNAMENTO_MS).subscribe(() => {
      if (this.autoAggiornamento) this.carica();
    });
    inject(DestroyRef).onDestroy(() => {
      timer.unsubscribe();
      this.richiesta?.unsubscribe();
    });
  }

  protected carica(): void {
    this.richiesta?.unsubscribe();
    this.richiesta = this.http.get<InterventoAperto[]>('/api/interventi-aperti').subscribe({
      next: (r) => {
        this.interventi.set(r);
        this.errore.set(false);
        this.ultimoAggiornamento.set(new Date());
      },
      error: () => this.errore.set(true),
    });
  }
}
