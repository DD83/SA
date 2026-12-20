import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

export interface Ruolo {
  id: number;
  codice: string;
  nome: string;
}

export interface RigaUtente {
  id: number;
  denominazione: string | null;
  userName: string | null;
  ruoli: string | null;
  comune: string | null;
  siglaProvincia: string | null;
  interno: boolean;
  attivo: boolean;
}

export interface ElencoUtenti {
  elenco: { righe: RigaUtente[]; totale: number; pagina: number; dimensione: number };
  ruoli: Ruolo[];
  modifica: boolean;
  inserisci: boolean;
  assegnabili: Ruolo[] | null;
}

export interface NuovoUtente {
  cognome: string;
  nome: string;
  codiceFiscale: string;
  userName: string;
  interno: boolean;
  ruoli: number[];
}

/** Password appena generata: si mostra una volta sola all'operatore. */
export interface PasswordGenerata {
  idUtente: number;
  userName: string;
  password: string;
}

export interface SchedaUtente {
  utente: {
    id: number;
    cognome: string | null;
    nome: string | null;
    codiceFiscale: string | null;
    partitaIva: string | null;
    userName: string | null;
    interno: boolean;
    dataInizio: string | null;
    dataFine: string | null;
    ruoli: number[];
  };
  ruoliAssegnabili: Ruolo[];
  ruoliRiservati: Ruolo[];
  modifica: boolean;
}

export interface FiltriUtenti {
  denominazione: string;
  ruolo: number | null;
  interno: '' | 'true' | 'false';
}

@Injectable({ providedIn: 'root' })
export class UtentiService {
  private readonly http = inject(HttpClient);

  elenco(f: FiltriUtenti, pagina: number, dimensione = 50): Observable<ElencoUtenti> {
    let params = new HttpParams().set('pagina', pagina).set('dimensione', dimensione);
    if (f.denominazione.trim()) params = params.set('denominazione', f.denominazione.trim());
    if (f.ruolo) params = params.set('ruolo', f.ruolo);
    if (f.interno) params = params.set('interno', f.interno);
    return this.http.get<ElencoUtenti>('/api/utenti', { params });
  }

  leggi(id: number): Observable<SchedaUtente> {
    return this.http.get<SchedaUtente>(`/api/utenti/${id}`);
  }

  aggiorna(id: number, ruoli: number[], dataFine: string | null): Observable<number> {
    return this.http.put<number>(`/api/utenti/${id}`, { ruoli, dataFine });
  }

  nuovo(dati: NuovoUtente): Observable<PasswordGenerata> {
    return this.http.post<PasswordGenerata>('/api/utenti', dati);
  }

  reimpostaPassword(id: number): Observable<PasswordGenerata> {
    return this.http.post<PasswordGenerata>(`/api/utenti/${id}/password`, {});
  }
}
