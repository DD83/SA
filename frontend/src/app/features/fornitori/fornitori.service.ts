import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

export interface TipoFornitore {
  codice: string;
  titolo: string;
  modifica: boolean;
}

export interface FiltriFornitori {
  denominazione: string;
  regione: string;
  provincia: string;
  comune: string;
  /** 'si' = solo abilitati (come il vecchio elenco), 'no' = disabilitati, '' = tutti. */
  abilitato: 'si' | 'no' | '';
}

export interface RigaFornitore {
  id: number;
  nominativo: string | null;
  tipoFornitore: string | null;
  comune: string | null;
  siglaProvincia: string | null;
  regione: string | null;
  abilitato: boolean;
  nonOperativo: boolean;
  trasparenza: boolean;
  partitaIva: string | null;
  codiceFiscale: string | null;
}

export interface ElencoFornitori {
  righe: RigaFornitore[];
  totale: number;
  pagina: number;
  dimensione: number;
}

export interface DatiModificabili {
  abilitato: boolean;
  nonOperativo: boolean;
  trasparenza: boolean;
  dataInizioAttivita: string | null;
  dataFineAttivita: string | null;
  iban: string | null;
  note: string | null;
  noteSalaOperativa: string | null;
}

export interface SchedaFornitore {
  id: number;
  codiceTipoFornitore: string | null;
  tipoFornitore: string | null;
  nominativo: string | null;
  cognome: string | null;
  nome: string | null;
  codiceFiscale: string | null;
  partitaIva: string | null;
  indirizzo: string | null;
  civico: string | null;
  cap: string | null;
  comune: string | null;
  siglaProvincia: string | null;
  regione: string | null;
  numeroIscrizioneRea: string | null;
  numeroIscrizioneAlbo: string | null;
  dataConvenzione: string | null;
  dataScadenzaConvenzione: string | null;
  dati: DatiModificabili;
  contatti: { tipo: string | null; valore: string | null; referente: string | null; predefinito: boolean }[];
  veicoli: Veicolo[];
}

export interface Veicolo {
  id: number;
  idModello: number | null;
  targa: string | null;
  telaio: string | null;
  marca: string | null;
  modello: string | null;
  gpsAttivo: boolean;
  numeroSerialeGps: string | null;
  matricolaDotazione: string | null;
}

/** Dati inviati per inserire o modificare un veicolo. */
export interface DatiVeicolo {
  targa: string | null;
  telaio: string | null;
  idModello: number | null;
  gpsAttivo: boolean;
  numeroSerialeGps: string | null;
  matricolaDotazione: string | null;
}

export interface ModelloVeicolo {
  id: number;
  nome: string;
}

@Injectable({ providedIn: 'root' })
export class FornitoriService {
  private readonly http = inject(HttpClient);
  private readonly base = '/api/fornitori';

  tipi(): Observable<TipoFornitore[]> {
    return this.http.get<TipoFornitore[]>(`${this.base}/tipi`);
  }

  elenco(tipo: string, f: FiltriFornitori, pagina: number, dimensione = 50): Observable<ElencoFornitori> {
    let params = new HttpParams().set('pagina', pagina).set('dimensione', dimensione);
    for (const k of ['denominazione', 'regione', 'provincia', 'comune'] as const) {
      if (f[k].trim()) params = params.set(k, f[k].trim());
    }
    // Il default lato server è "solo abilitati": per "tutti" si manda un valore vuoto.
    params = params.set('abilitato', f.abilitato === 'si' ? 'true' : f.abilitato === 'no' ? 'false' : '');
    return this.http.get<ElencoFornitori>(`${this.base}/${tipo}`, { params });
  }

  leggi(tipo: string, id: number): Observable<SchedaFornitore> {
    return this.http.get<SchedaFornitore>(`${this.base}/${tipo}/${id}`);
  }

  aggiorna(tipo: string, id: number, dati: DatiModificabili): Observable<number> {
    return this.http.put<number>(`${this.base}/${tipo}/${id}`, dati);
  }

  modelli(): Observable<ModelloVeicolo[]> {
    return this.http.get<ModelloVeicolo[]>(`${this.base}/modelli-veicoli`);
  }

  salvaVeicolo(tipo: string, id: number, idVeicolo: number | null, dati: DatiVeicolo): Observable<number> {
    return idVeicolo
      ? this.http.put<number>(`${this.base}/${tipo}/${id}/veicoli/${idVeicolo}`, dati)
      : this.http.post<number>(`${this.base}/${tipo}/${id}/veicoli`, dati);
  }

  eliminaVeicolo(tipo: string, id: number, idVeicolo: number): Observable<number> {
    return this.http.delete<number>(`${this.base}/${tipo}/${id}/veicoli/${idVeicolo}`);
  }
}
