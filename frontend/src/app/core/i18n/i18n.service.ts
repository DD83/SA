import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Observable, catchError, map, of, tap } from 'rxjs';

export type Lingua = 'it' | 'pt' | 'fr' | 'ro';

export interface LinguaDisponibile {
  codice: Lingua;
  nome: string;
  locale: string;
}

/** Le lingue del vecchio sito (App_GlobalResources: italiano, pt-PT, fr-FR, ro-RO). */
export const LINGUE: readonly LinguaDisponibile[] = [
  { codice: 'it', nome: 'Italiano', locale: 'it-IT' },
  { codice: 'pt', nome: 'Português', locale: 'pt-PT' },
  { codice: 'fr', nome: 'Français', locale: 'fr-FR' },
  { codice: 'ro', nome: 'Română', locale: 'ro-RO' },
];

const CHIAVE = 'sa.lingua';

/**
 * Traduzioni a runtime: la lingua si cambia dal menu in alto senza ricaricare la pagina.
 * I testi sono quelli del vecchio sito (chiavi ltl_*) più quelli nuovi (frontend/src/i18n).
 */
@Injectable({ providedIn: 'root' })
export class I18nService {
  private readonly http = inject(HttpClient);
  private readonly cache = new Map<Lingua, Record<string, string>>();

  readonly lingua = signal<Lingua>(linguaIniziale());
  private readonly testi = signal<Record<string, string>>({});
  readonly locale = computed(() => LINGUE.find((l) => l.codice === this.lingua())!.locale);

  /** Carica la lingua scelta (all'avvio e dal selettore). */
  usa(lingua: Lingua): Observable<void> {
    const pronti = this.cache.get(lingua);
    const testi$ = pronti
      ? of(pronti)
      : this.http.get<Record<string, string>>(`i18n/${lingua}.json`).pipe(
          tap((t) => this.cache.set(lingua, t)),
          catchError(() => of({} as Record<string, string>)),
        );
    return testi$.pipe(
      map((t) => {
        this.testi.set(t);
        this.lingua.set(lingua);
        localStorage.setItem(CHIAVE, lingua);
        document.documentElement.lang = lingua;
      }),
    );
  }

  /** Imposta i testi senza scaricarli (usato nei test). */
  precarica(lingua: Lingua, testi: Record<string, string>): void {
    this.cache.set(lingua, testi);
    this.testi.set(testi);
    this.lingua.set(lingua);
  }

  /** Testo tradotto; {0}, {1}… vengono sostituiti dai parametri (come String.Format del vecchio sito). */
  t(chiave: string, ...parametri: unknown[]): string {
    const testo = this.testi()[chiave] ?? chiave;
    return parametri.length ? testo.replace(/\{(\d+)\}/g, (m, i) => String(parametri[+i] ?? m)) : testo;
  }
}

function linguaIniziale(): Lingua {
  const salvata = localStorage.getItem(CHIAVE);
  if (LINGUE.some((l) => l.codice === salvata)) return salvata as Lingua;
  const browser = (navigator.language ?? 'it').slice(0, 2);
  return (LINGUE.find((l) => l.codice === browser)?.codice ?? 'it') as Lingua;
}
