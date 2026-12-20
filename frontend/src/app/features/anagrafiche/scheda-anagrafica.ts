import { Component, computed, effect, inject, input, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { forkJoin, of } from 'rxjs';
import { I18nService } from '../../core/i18n/i18n.service';
import { TPipe } from '../../core/i18n/t.pipe';
import { Anagrafica, AnagraficheService, Campo, Opzione } from './anagrafiche.service';
import { messaggio } from './elenco-anagrafica';

/** Scheda di un elemento (vecchie pagine OggettiAnagrafica/*.aspx): lettura, inserimento e modifica. */
@Component({
  selector: 'app-scheda-anagrafica',
  imports: [FormsModule, RouterLink, TPipe],
  templateUrl: './scheda-anagrafica.html',
  styleUrl: './anagrafiche.scss',
})
export class SchedaAnagrafica {
  readonly codice = input.required<string>();
  /** "nuovo" oppure l'id dell'elemento. */
  readonly id = input.required<string>();

  private readonly service = inject(AnagraficheService);
  private readonly router = inject(Router);
  private readonly i18n = inject(I18nService);

  protected readonly definizione = signal<Anagrafica | null>(null);
  protected readonly opzioni = signal<Record<string, Opzione[]>>({});
  protected readonly errore = signal<string | null>(null);
  protected readonly salvataggio = signal(false);
  protected valori: Record<string, unknown> = {};

  protected readonly nuovo = computed(() => this.id() === 'nuovo');
  protected readonly modificabile = computed(() => {
    const p = this.definizione()?.permessi;
    return !!p && (this.nuovo() ? p.inserisci : p.modifica);
  });

  constructor() {
    effect(() => {
      const codice = this.codice();
      const id = this.id();
      this.errore.set(null);
      this.service.definizione(codice).subscribe({
        next: (d) => {
          const riferimenti = d.campi.filter((c) => c.riferimento);
          forkJoin({
            riga: id === 'nuovo' ? of(null) : this.service.leggi(codice, Number(id)),
            opzioni: riferimenti.length
              ? forkJoin(Object.fromEntries(riferimenti.map((c) => [c.nome, this.service.opzioni(c.riferimento!)])))
              : of({} as Record<string, Opzione[]>),
          }).subscribe({
            next: ({ riga, opzioni }) => {
              this.valori = Object.fromEntries(d.campi.map((c) => [c.nome, riga?.[c.nome] ?? (c.tipo === 'SiNo' ? false : null)]));
              this.opzioni.set(opzioni);
              this.definizione.set(d);
            },
            error: (e: unknown) => this.errore.set(messaggio(e)),
          });
        },
        error: (e: unknown) => this.errore.set(messaggio(e)),
      });
    });
  }

  protected tipoInput(c: Campo): string {
    return c.tipo === 'Intero' || c.tipo === 'Decimale' ? 'number' : c.tipo === 'Data' ? 'date' : 'text';
  }

  protected salva(): void {
    if (!this.modificabile() || this.salvataggio()) return;
    this.salvataggio.set(true);
    this.errore.set(null);
    const id = this.nuovo() ? null : Number(this.id());
    this.service.salva(this.codice(), id, this.valori).subscribe({
      next: () => this.router.navigate(['/anagrafiche', this.codice()], { state: { salvato: true } }),
      error: (e: unknown) => {
        this.salvataggio.set(false);
        this.errore.set(messaggio(e));
      },
    });
  }

  protected titolo(): string {
    const d = this.definizione();
    return d ? this.i18n.t(d.titolo) : '';
  }
}
