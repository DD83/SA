import { Component, inject, signal } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../core/auth/auth.service';
import { I18nService, LINGUE, Lingua } from '../core/i18n/i18n.service';
import { TPipe } from '../core/i18n/t.pipe';
import { MenuService, VoceMenu } from '../core/menu/menu.service';

/**
 * Struttura delle pagine dopo il login. Il menu laterale è quello del vecchio sito
 * (barra in alto + box a sinistra), letto dai permessi dell'utente.
 * Le voci non ancora riscritte restano visibili ma disattivate.
 */
@Component({
  selector: 'app-shell',
  imports: [RouterOutlet, RouterLink, RouterLinkActive, TPipe],
  templateUrl: './shell.html',
  styleUrl: './shell.scss',
})
export class Shell {
  protected readonly auth = inject(AuthService);
  protected readonly menu = inject(MenuService);
  protected readonly i18n = inject(I18nService);
  protected readonly lingue = LINGUE;
  private readonly router = inject(Router);

  /** Gruppi aperti nel menu (per codice funzione). */
  protected readonly aperti = signal<ReadonlySet<string>>(new Set());
  protected readonly menuMobile = signal(false);

  constructor() {
    this.menu.carica().subscribe((m) => {
      // All'inizio apre i gruppi che contengono pagine già disponibili.
      this.aperti.set(new Set(m.voci.filter((v) => v.voci.some((c) => c.percorso)).map((v) => v.codice)));
    });
  }

  protected iniziali(): string {
    const u = this.auth.user();
    return u ? `${u.nome?.[0] ?? ''}${u.cognome?.[0] ?? ''}`.toUpperCase() : '';
  }

  protected aperto(v: VoceMenu): boolean {
    return this.aperti().has(v.codice);
  }

  protected alterna(v: VoceMenu): void {
    const s = new Set(this.aperti());
    if (s.has(v.codice)) s.delete(v.codice);
    else s.add(v.codice);
    this.aperti.set(s);
  }

  protected disponibili(v: VoceMenu): number {
    return v.voci.filter((c) => c.percorso).length;
  }

  protected cambiaLingua(e: Event): void {
    this.i18n.usa((e.target as HTMLSelectElement).value as Lingua).subscribe();
  }

  protected logout(): void {
    this.auth.logout();
    this.router.navigate(['/login']);
  }
}
