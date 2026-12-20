import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

export interface TipoStrade {
  codice: string;
  titolo: string;
  modifica: boolean;
}

export interface RigaStrada {
  id: number;
  nomeStrada: string | null;
  numeroStrada: string | null;
  tipoStrada: string | null;
  tratte: number;
}

export interface ElencoStrade {
  righe: RigaStrada[];
  totale: number;
  pagina: number;
  dimensione: number;
}

export interface TrattaStrada {
  id: number;
  denominazione: string | null;
  direzione: string | null;
  dalMetri: number | null;
  alMetri: number | null;
  comune: string | null;
  provincia: string | null;
  regione: string | null;
  circoscrizione: string | null;
  gestori: { idFornitore: number; nominativo: string | null; tipoFornitore: string | null }[];
}

export interface SchedaStrada {
  id: number;
  nomeStrada: string | null;
  numeroStrada: string | null;
  codiceTipoStrada: string | null;
  tipoStrada: string | null;
  tratte: TrattaStrada[];
}

@Injectable({ providedIn: 'root' })
export class StradeService {
  private readonly http = inject(HttpClient);
  private readonly base = '/api/strade';

  tipi(): Observable<TipoStrade[]> {
    return this.http.get<TipoStrade[]>(`${this.base}/tipi`);
  }

  elenco(tipo: string, testo: string, pagina: number, dimensione = 50): Observable<ElencoStrade> {
    let params = new HttpParams().set('pagina', pagina).set('dimensione', dimensione);
    if (testo.trim()) params = params.set('testo', testo.trim());
    return this.http.get<ElencoStrade>(`${this.base}/${tipo}`, { params });
  }

  leggi(tipo: string, id: number): Observable<SchedaStrada> {
    return this.http.get<SchedaStrada>(`${this.base}/${tipo}/${id}`);
  }

  aggiorna(tipo: string, id: number, dati: { nomeStrada: string | null; numeroStrada: string | null }): Observable<number> {
    return this.http.put<number>(`${this.base}/${tipo}/${id}`, dati);
  }
}
