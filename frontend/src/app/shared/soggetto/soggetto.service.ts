import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, shareReplay } from 'rxjs';

export interface Indirizzo {
  indirizzo: string | null;
  civico: string | null;
  cap: string | null;
  idComune: number | null;
  comune: string | null;
  siglaProvincia: string | null;
}

export interface Contatto {
  id: number | null;
  idTipoContatto: number;
  tipo: string | null;
  valore: string | null;
  referente: string | null;
  predefinito: boolean;
}

export interface Soggetto {
  idUtente: number;
  tipoPersona: number;
  cognome: string | null;
  nome: string | null;
  codiceFiscale: string | null;
  partitaIva: string | null;
  indirizzo: Indirizzo | null;
  contatti: Contatto[];
}

export interface TipoContatto {
  id: number;
  codice: string;
  nome: string;
}

export interface Comune {
  id: number;
  nome: string;
  siglaProvincia: string | null;
  cap: string | null;
}

/** Anagrafica, indirizzo e contatti del soggetto dietro un fornitore, una compagnia o un utente. */
@Injectable({ providedIn: 'root' })
export class SoggettoService {
  private readonly http = inject(HttpClient);
  private tipi$?: Observable<TipoContatto[]>;

  leggi(contesto: string, tipo: string, id: number): Observable<{ soggetto: Soggetto; modifica: boolean }> {
    return this.http.get<{ soggetto: Soggetto; modifica: boolean }>(`/api/soggetti/${contesto}/${tipo}/${id}`);
  }

  salva(contesto: string, tipo: string, id: number, s: Soggetto): Observable<number> {
    return this.http.put<number>(`/api/soggetti/${contesto}/${tipo}/${id}`, s);
  }

  tipiContatto(): Observable<TipoContatto[]> {
    this.tipi$ ??= this.http.get<TipoContatto[]>('/api/soggetti/tipi-contatto').pipe(shareReplay(1));
    return this.tipi$;
  }

  comuni(testo: string): Observable<Comune[]> {
    return this.http.get<Comune[]>('/api/soggetti/comuni', { params: new HttpParams().set('testo', testo) });
  }
}
