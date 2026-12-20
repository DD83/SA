import { HttpClient } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { Observable, catchError, map, of, shareReplay, tap } from 'rxjs';

/** Voce di menu letta dalle tabelle Funzioni/RuoliFunzioni del vecchio sistema. */
export interface VoceMenu {
  codice: string;
  nome: string;
  descrizione: string | null;
  paginaLegacy: string | null;
  /** Percorso nella nuova applicazione; null se la pagina non è ancora stata riscritta. */
  percorso: string | null;
  voci: VoceMenu[];
}

export interface MenuUtente {
  voci: VoceMenu[];
  percorsi: string[];
}

@Injectable({ providedIn: 'root' })
export class MenuService {
  private readonly http = inject(HttpClient);
  private richiesta?: Observable<MenuUtente>;

  readonly menu = signal<MenuUtente | null>(null);
  readonly errore = signal(false);

  carica(): Observable<MenuUtente> {
    this.richiesta ??= this.http.get<MenuUtente>('/api/menu').pipe(
      tap((m) => {
        this.menu.set(m);
        this.errore.set(false);
      }),
      catchError(() => {
        this.errore.set(true);
        this.richiesta = undefined;
        return of<MenuUtente>({ voci: [], percorsi: [] });
      }),
      shareReplay(1),
    );
    return this.richiesta;
  }

  /** true se l'utente può aprire la pagina (stesso controllo che fa l'API). */
  puo(percorso: string): Observable<boolean> {
    return this.carica().pipe(map((m) => m.percorsi.includes(percorso)));
  }

  /** Da chiamare al logout o al cambio utente. */
  azzera(): void {
    this.richiesta = undefined;
    this.menu.set(null);
  }
}
