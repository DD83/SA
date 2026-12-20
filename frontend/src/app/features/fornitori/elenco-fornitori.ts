import { Component, DestroyRef, computed, effect, inject, input, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { Subscription } from 'rxjs';
import { TPipe } from '../../core/i18n/t.pipe';
import { messaggio } from '../anagrafiche/elenco-anagrafica';
import { ElencoFornitori as Elenco, FiltriFornitori, FornitoriService, RigaFornitore, TipoFornitore } from './fornitori.service';

const VUOTI: FiltriFornitori = { denominazione: '', regione: '', provincia: '', comune: '', abilitato: 'si' };

/** Elenco di un tipo di fornitore (vecchio OggettiAnagrafica/Fornitori.aspx da ListeDinamiche). */
@Component({
  selector: 'app-elenco-fornitori',
  imports: [FormsModule, RouterLink, TPipe],
  templateUrl: './elenco-fornitori.html',
  styleUrls: ['../anagrafiche/anagrafiche.scss', './fornitori.scss'],
})
export class ElencoFornitori {
  readonly tipo = input.required<string>();

  private readonly service = inject(FornitoriService);
  private readonly router = inject(Router);
  private richiesta?: Subscription;

  protected readonly info = signal<TipoFornitore | null>(null);
  protected readonly elenco = signal<Elenco | null>(null);
  protected readonly errore = signal<string | null>(null);
  protected readonly caricamento = signal(false);
  protected filtri: FiltriFornitori = { ...VUOTI };

  protected readonly pagine = computed(() => {
    const p = this.elenco();
    return p ? Math.max(1, Math.ceil(p.totale / p.dimensione)) : 1;
  });

  constructor() {
    effect(() => {
      const tipo = this.tipo();
      this.info.set(null);
      this.elenco.set(null);
      this.filtri = { ...VUOTI };
      this.service.tipi().subscribe((t) => this.info.set(t.find((x) => x.codice === tipo) ?? null));
      this.cerca(1);
    });
    inject(DestroyRef).onDestroy(() => this.richiesta?.unsubscribe());
  }

  protected cerca(pagina = 1): void {
    this.richiesta?.unsubscribe();
    this.caricamento.set(true);
    this.richiesta = this.service.elenco(this.tipo(), this.filtri, pagina).subscribe({
      next: (p) => {
        this.elenco.set(p);
        this.errore.set(null);
        this.caricamento.set(false);
      },
      error: (e: unknown) => {
        this.caricamento.set(false);
        this.errore.set(messaggio(e));
      },
    });
  }

  protected azzera(): void {
    this.filtri = { ...VUOTI };
    this.cerca(1);
  }

  protected apri(r: RigaFornitore): void {
    this.router.navigate(['/fornitori', this.tipo(), r.id]);
  }
}
