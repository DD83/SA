import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

export type TipoCampo = 'Testo' | 'Intero' | 'Decimale' | 'SiNo' | 'Data' | 'Riferimento';

export interface Campo {
  nome: string;
  tipo: TipoCampo;
  etichetta: string;
  obbligatorio: boolean;
  lunghezza: number | null;
  inElenco: boolean;
  ricercabile: boolean;
  riferimento: string | null;
}

export interface Anagrafica {
  codice: string;
  titolo: string;
  campi: Campo[];
  permessi: { visualizza: boolean; inserisci: boolean; modifica: boolean };
}

export type Riga = Record<string, unknown> & { id: number };

export interface PaginaElenco {
  righe: Riga[];
  totale: number;
  pagina: number;
  dimensione: number;
}

export interface Opzione {
  id: number;
  nome: string;
}

@Injectable({ providedIn: 'root' })
export class AnagraficheService {
  private readonly http = inject(HttpClient);
  private readonly base = '/api/anagrafiche';

  disponibili(): Observable<Anagrafica[]> {
    return this.http.get<Anagrafica[]>(this.base);
  }

  definizione(codice: string): Observable<Anagrafica> {
    return this.http.get<Anagrafica>(`${this.base}/${codice}`);
  }

  elenco(codice: string, testo: string, pagina: number, dimensione = 50): Observable<PaginaElenco> {
    let params = new HttpParams().set('pagina', pagina).set('dimensione', dimensione);
    if (testo.trim()) params = params.set('testo', testo.trim());
    return this.http.get<PaginaElenco>(`${this.base}/${codice}/elementi`, { params });
  }

  leggi(codice: string, id: number): Observable<Riga> {
    return this.http.get<Riga>(`${this.base}/${codice}/elementi/${id}`);
  }

  opzioni(codice: string): Observable<Opzione[]> {
    return this.http.get<Opzione[]>(`${this.base}/${codice}/opzioni`);
  }

  salva(codice: string, id: number | null, valori: Record<string, unknown>): Observable<number> {
    return id
      ? this.http.put<number>(`${this.base}/${codice}/elementi/${id}`, valori)
      : this.http.post<number>(`${this.base}/${codice}/elementi`, valori);
  }
}
