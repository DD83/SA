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
  idComune: number | null;
  idCircoscrizione: number | null;
  inizio: string | null;
  fine: string | null;
  cap: string | null;
  gestori: Gestore[];
}

export interface Gestore {
  idFornitore: number;
  nominativo: string | null;
  tipoFornitore: string | null;
}

/** Tratta da salvare: km come li scrive l'utente (il server li salva in metri). */
export interface DatiTratta {
  denominazione: string | null;
  direzione: string | null;
  dalKm: number | null;
  alKm: number | null;
  idComune: number | null;
  idCircoscrizione: number | null;
  inizio: string | null;
  fine: string | null;
  cap: string | null;
  gestori: number[];
}

export interface NuovaStrada {
  nomeStrada: string;
  numeroStrada: string | null;
  idTipoStrada: number | null;
  primaTratta: DatiTratta | null;
}

export interface VoceGeo {
  id: number;
  nome: string;
}

export interface TipoStradaDb {
  id: number;
  codice: string;
  nome: string;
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

  nuova(tipo: string, dati: NuovaStrada): Observable<number> {
    return this.http.post<number>(`${this.base}/${tipo}`, dati);
  }

  tipiStrada(): Observable<TipoStradaDb[]> {
    return this.http.get<TipoStradaDb[]>(`${this.base}/tipi-strada`);
  }

  circoscrizioni(idComune: number): Observable<VoceGeo[]> {
    return this.http.get<VoceGeo[]>(`${this.base}/circoscrizioni`, { params: new HttpParams().set('comune', idComune) });
  }

  gestori(testo: string): Observable<Gestore[]> {
    return this.http.get<Gestore[]>(`${this.base}/gestori`, { params: new HttpParams().set('testo', testo) });
  }

  salvaTratta(tipo: string, id: number, idTratta: number | null, dati: DatiTratta): Observable<number> {
    return idTratta
      ? this.http.put<number>(`${this.base}/${tipo}/${id}/tratte/${idTratta}`, dati)
      : this.http.post<number>(`${this.base}/${tipo}/${id}/tratte`, dati);
  }

  eliminaTratta(tipo: string, id: number, idTratta: number): Observable<number> {
    return this.http.delete<number>(`${this.base}/${tipo}/${id}/tratte/${idTratta}`);
  }
}
