import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, computed, effect, inject, input, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { Subscription } from 'rxjs';
import { DataPipe } from '../../core/i18n/data.pipe';
import { TPipe } from '../../core/i18n/t.pipe';
import { Anagrafica, AnagraficheService, Campo, PaginaElenco, Riga } from './anagrafiche.service';

/** Elenco di un'anagrafica (vecchio Ricerche/ListeDinamiche.aspx): ricerca, pagine, apertura della scheda. */
@Component({
  selector: 'app-elenco-anagrafica',
  imports: [FormsModule, RouterLink, TPipe, DataPipe],
  templateUrl: './elenco-anagrafica.html',
  styleUrl: './anagrafiche.scss',
})
export class ElencoAnagrafica {
  readonly codice = input.required<string>();

  private readonly service = inject(AnagraficheService);
  private readonly router = inject(Router);
  private richiesta?: Subscription;

  protected readonly definizione = signal<Anagrafica | null>(null);
  protected readonly pagina = signal<PaginaElenco | null>(null);
  protected readonly errore = signal<string | null>(null);
  protected readonly caricamento = signal(false);
  protected testo = '';

  protected readonly colonne = computed(() => this.definizione()?.campi.filter((c) => c.inElenco) ?? []);
  protected readonly pagine = computed(() => {
    const p = this.pagina();
    return p ? Math.max(1, Math.ceil(p.totale / p.dimensione)) : 1;
  });

  constructor() {
    effect(() => {
      const codice = this.codice();
      this.definizione.set(null);
      this.pagina.set(null);
      this.testo = '';
      this.service.definizione(codice).subscribe({
        next: (d) => {
          this.definizione.set(d);
          this.cerca(1);
        },
        error: (e: unknown) => this.errore.set(messaggio(e)),
      });
    });
    inject(DestroyRef).onDestroy(() => this.richiesta?.unsubscribe());
  }

  protected cerca(pagina = 1): void {
    this.richiesta?.unsubscribe();
    this.caricamento.set(true);
    this.richiesta = this.service.elenco(this.codice(), this.testo, pagina).subscribe({
      next: (p) => {
        this.pagina.set(p);
        this.errore.set(null);
        this.caricamento.set(false);
      },
      error: (e: unknown) => {
        this.caricamento.set(false);
        this.errore.set(messaggio(e));
      },
    });
  }

  protected apri(r: Riga): void {
    this.router.navigate(['/anagrafiche', this.codice(), r.id]);
  }

  protected valore(r: Riga, c: Campo): unknown {
    return c.tipo === 'Riferimento' ? r[c.nome + 'Nome'] : r[c.nome];
  }
}

export function messaggio(e: unknown): string {
  if (e instanceof HttpErrorResponse) {
    if (e.status === 403) return e.error?.title?.includes('sola lettura') ? 'app.solaLetturaTesto' : 'app.nonAutorizzato';
    if (e.status === 404) return 'app.nessunRisultato';
    if (e.status === 422 && e.error?.title) return e.error.title as string;
  }
  return 'app.erroreCaricamento';
}
