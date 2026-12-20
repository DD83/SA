import { Component, DestroyRef, computed, effect, inject, input, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { Subscription } from 'rxjs';
import { TPipe } from '../../core/i18n/t.pipe';
import { messaggio } from '../anagrafiche/elenco-anagrafica';
import { AssicurazioniService, ElencoAssicurazioni as Elenco, RigaAssicurazione, TipoAssicurazioni } from './assicurazioni.service';

/** Compagnie / Gruppi assicurativi (vecchio ListeDinamiche con AssicurazioneController.RicercaAssicurazioni). */
@Component({
  selector: 'app-elenco-assicurazioni',
  imports: [FormsModule, RouterLink, TPipe],
  template: `
    <section class="pagina">
      <header class="testata">
        <div>
          <p class="briciole"><a routerLink="/anagrafiche">{{ 'anag.titolo' | t }}</a></p>
          <h1>{{ (info()?.titolo ?? '') | t }}</h1>
        </div>
      </header>

      <form class="ricerca" (ngSubmit)="cerca(1)">
        <input name="testo" [(ngModel)]="testo" [placeholder]="'ltl_Denominazione' | t" [attr.aria-label]="'ltl_Cerca' | t" />
        <button type="submit">{{ 'ltl_Cerca' | t }}</button>
      </form>

      @if (errore(); as e) {
        <div class="alert" role="alert">{{ e | t }}</div>
      }

      <div class="riquadro">
        <table>
          <thead>
            <tr>
              <th>{{ 'ltl_Denominazione' | t }}</th>
              @if (tipo() === 'compagnie') {
                <th>{{ 'assicurazioni.gruppo' | t }}</th>
              }
              <th>{{ 'ltl_Comune' | t }}</th>
              <th>Email</th>
              <th>{{ 'assicurazioni.telefono' | t }}</th>
            </tr>
          </thead>
          <tbody>
            @for (r of elenco()?.righe ?? []; track r.id) {
              <tr tabindex="0" (click)="apri(r)" (keydown.enter)="apri(r)">
                <td>{{ r.denominazione }}</td>
                @if (tipo() === 'compagnie') {
                  <td>{{ r.gruppo }}</td>
                }
                <td>{{ r.comune }} {{ r.siglaProvincia ? '(' + r.siglaProvincia + ')' : '' }}</td>
                <td>{{ r.email }}</td>
                <td>{{ r.telefono }}</td>
              </tr>
            } @empty {
              <tr>
                <td colspan="5" class="vuoto">{{ (caricamento() || !elenco() ? 'app.caricamento' : 'app.nessunRisultato') | t }}</td>
              </tr>
            }
          </tbody>
        </table>
      </div>

      @if (elenco(); as p) {
        <footer class="piede">
          <span>{{ 'app.trovati' | t: p.totale }}</span>
          @if (pagine() > 1) {
            <span class="paginazione">
              <button type="button" [disabled]="p.pagina <= 1" (click)="cerca(p.pagina - 1)">‹</button>
              {{ p.pagina }} / {{ pagine() }}
              <button type="button" [disabled]="p.pagina >= pagine()" (click)="cerca(p.pagina + 1)">›</button>
            </span>
          }
        </footer>
      }
    </section>
  `,
  styleUrl: '../anagrafiche/anagrafiche.scss',
})
export class ElencoAssicurazioni {
  readonly tipo = input.required<string>();

  private readonly service = inject(AssicurazioniService);
  private readonly router = inject(Router);
  private richiesta?: Subscription;

  protected readonly info = signal<TipoAssicurazioni | null>(null);
  protected readonly elenco = signal<Elenco | null>(null);
  protected readonly errore = signal<string | null>(null);
  protected readonly caricamento = signal(false);
  protected testo = '';

  protected readonly pagine = computed(() => {
    const p = this.elenco();
    return p ? Math.max(1, Math.ceil(p.totale / p.dimensione)) : 1;
  });

  constructor() {
    effect(() => {
      const tipo = this.tipo();
      this.info.set(null);
      this.elenco.set(null);
      this.testo = '';
      this.service.tipi().subscribe((t) => this.info.set(t.find((x) => x.codice === tipo) ?? null));
      this.cerca(1);
    });
    inject(DestroyRef).onDestroy(() => this.richiesta?.unsubscribe());
  }

  protected cerca(pagina = 1): void {
    this.richiesta?.unsubscribe();
    this.caricamento.set(true);
    this.richiesta = this.service.elenco(this.tipo(), this.testo, pagina).subscribe({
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

  protected apri(r: RigaAssicurazione): void {
    this.router.navigate(['/assicurazioni', this.tipo(), r.id]);
  }
}
