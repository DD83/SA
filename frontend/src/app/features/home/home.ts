import { Component, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { switchMap, of } from 'rxjs';
import { AuthService } from '../../core/auth/auth.service';
import { DataPipe } from '../../core/i18n/data.pipe';
import { TPipe } from '../../core/i18n/t.pipe';
import { MenuService } from '../../core/menu/menu.service';
import { CentraleOperativaService, PraticaCentrale } from '../centrale-operativa/centrale-operativa.service';

/** Cruscotto iniziale: numeri della Centrale Operativa (se l'utente la può vedere) e stato dei moduli. */
@Component({
  selector: 'app-home',
  imports: [RouterLink, TPipe, DataPipe],
  templateUrl: './home.html',
  styleUrl: './home.scss',
})
export class Home {
  protected readonly auth = inject(AuthService);
  protected readonly menu = inject(MenuService);
  private readonly centrale = inject(CentraleOperativaService);

  protected readonly vedeCentrale = signal(false);
  protected readonly pratiche = signal<PraticaCentrale[] | null>(null);
  protected readonly errore = signal(false);

  protected readonly oggi = new Date();
  protected readonly saluto = this.oggi.getHours() < 13 ? 'home.buongiorno' : this.oggi.getHours() < 18 ? 'home.buonpomeriggio' : 'home.buonasera';

  protected readonly numeri = computed(() => {
    const p = this.pratiche();
    if (!p) return null;
    const inizioGiorno = new Date();
    inizioGiorno.setHours(0, 0, 0, 0);
    return {
      aperte: p.length,
      ritardo: p.filter((x) => x.inRitardo).length,
      senzaClo: p.filter((x) => !x.clo).length,
      oggi: p.filter((x) => x.dataCreazione && new Date(x.dataCreazione) >= inizioGiorno).length,
    };
  });

  /** Prima i CLO in ritardo, poi le pratiche più recenti. */
  protected readonly daSeguire = computed(() =>
    [...(this.pratiche() ?? [])]
      .sort(
        (a, b) =>
          Number(b.inRitardo) - Number(a.inRitardo) ||
          (b.dataCreazione ?? '').localeCompare(a.dataCreazione ?? ''),
      )
      .slice(0, 8),
  );

  protected readonly moduli = computed(() => {
    const voci = (this.menu.menu()?.voci ?? []).flatMap((v) => (v.voci.length ? v.voci : [v]));
    const pagine = voci.filter((v) => v.percorso !== '/');
    return { totale: pagine.length, pronti: pagine.filter((v) => v.percorso).length };
  });

  constructor() {
    this.menu
      .puo('/centrale-operativa')
      .pipe(
        switchMap((ok) => {
          this.vedeCentrale.set(ok);
          return ok ? this.centrale.cerca({ stato: 'Aperte' }) : of(null);
        }),
      )
      .subscribe({
        next: (p) => this.pratiche.set(p),
        error: () => this.errore.set(true),
      });
  }
}
