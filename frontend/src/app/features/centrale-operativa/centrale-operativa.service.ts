import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

export type StatoRicerca = 'Aperte' | 'Chiuse' | 'Tutte';

export interface FiltriCentrale {
  stato: StatoRicerca;
  numero?: string;
  comune?: string;
  provincia?: string;
  regione?: string;
  clo?: string;
}

export interface PraticaCentrale {
  idPratica: number;
  numero: string;
  dataCreazione: string | null;
  dataChiusura: string | null;
  gestore: string | null;
  comune: string | null;
  circoscrizione: string | null;
  stato: string | null;
  qtaVeicoli: number;
  clo: string | null;
  dataChiamata: string | null;
  dataArrivo: string | null;
  inRitardo: boolean;
}

@Injectable({ providedIn: 'root' })
export class CentraleOperativaService {
  private readonly http = inject(HttpClient);

  cerca(filtri: FiltriCentrale): Observable<PraticaCentrale[]> {
    let params = new HttpParams();
    for (const [k, v] of Object.entries(filtri)) {
      if (typeof v === 'string' && v.trim()) params = params.set(k, v.trim());
    }
    return this.http.get<PraticaCentrale[]>('/api/centrale-operativa/pratiche', { params });
  }
}
