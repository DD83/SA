import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

export interface TipoAssicurazioni {
  codice: string;
  titolo: string;
  modifica: boolean;
}

export interface RigaAssicurazione {
  id: number;
  denominazione: string | null;
  gruppo: string | null;
  comune: string | null;
  siglaProvincia: string | null;
  email: string | null;
  telefono: string | null;
}

export interface ElencoAssicurazioni {
  righe: RigaAssicurazione[];
  totale: number;
  pagina: number;
  dimensione: number;
}

export interface DatiAssicurazione {
  note: string | null;
  idGruppo: number | null;
  codiceAnia: number | null;
  invioMailTrasparenza: boolean;
  emailTrasparenza: string | null;
  emailResocontiTrasparenza: string | null;
}

export interface SchedaAssicurazione {
  scheda: {
    id: number;
    codiceTipo: string | null;
    denominazione: string | null;
    codiceFiscale: string | null;
    partitaIva: string | null;
    indirizzo: string | null;
    civico: string | null;
    cap: string | null;
    comune: string | null;
    siglaProvincia: string | null;
    regione: string | null;
    gruppo: string | null;
    dati: DatiAssicurazione;
    contatti: { tipo: string | null; valore: string | null; referente: string | null; predefinito: boolean }[];
    compagnie: { id: number; nome: string | null }[];
  };
  gruppi: { id: number; nome: string | null }[];
  modifica: boolean;
}

@Injectable({ providedIn: 'root' })
export class AssicurazioniService {
  private readonly http = inject(HttpClient);
  private readonly base = '/api/assicurazioni';

  tipi(): Observable<TipoAssicurazioni[]> {
    return this.http.get<TipoAssicurazioni[]>(`${this.base}/tipi`);
  }

  elenco(tipo: string, testo: string, pagina: number, dimensione = 50): Observable<ElencoAssicurazioni> {
    let params = new HttpParams().set('pagina', pagina).set('dimensione', dimensione);
    if (testo.trim()) params = params.set('testo', testo.trim());
    return this.http.get<ElencoAssicurazioni>(`${this.base}/${tipo}`, { params });
  }

  leggi(tipo: string, id: number): Observable<SchedaAssicurazione> {
    return this.http.get<SchedaAssicurazione>(`${this.base}/${tipo}/${id}`);
  }

  aggiorna(tipo: string, id: number, dati: DatiAssicurazione): Observable<number> {
    return this.http.put<number>(`${this.base}/${tipo}/${id}`, dati);
  }
}
