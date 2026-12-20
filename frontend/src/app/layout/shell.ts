import { Component, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../core/auth/auth.service';

/** Struttura delle pagine dopo il login: barra in alto con menu e utente. */
@Component({
  selector: 'app-shell',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  template: `
    <header class="bar">
      <strong class="logo">SA</strong>
      <nav>
        <a routerLink="/" routerLinkActive="attivo" [routerLinkActiveOptions]="{ exact: true }">Home</a>
        @if (auth.user()?.interno) {
          <a routerLink="/centrale-operativa" routerLinkActive="attivo">Centrale Operativa</a>
        }
      </nav>
      @if (auth.user(); as u) {
        <span class="who">{{ u.nome }} {{ u.cognome }} · {{ u.ruolo }} · {{ u.siglaCommittente }}</span>
      }
      <button type="button" (click)="logout()">Esci</button>
    </header>
    @if (auth.solaLettura()) {
      <div class="sola-lettura" role="status">Sola lettura: le modifiche sono disattivate su questo database.</div>
    }
    <router-outlet />
  `,
  styles: `
    .bar { display: flex; align-items: center; gap: 1.25rem; padding: 0.6rem 1.25rem; background: #12355b; color: #fff; }
    .logo { font-size: 1.15rem; }
    nav { display: flex; gap: 0.25rem; }
    nav a { color: #d6e2f0; text-decoration: none; padding: 0.35rem 0.7rem; border-radius: 6px; }
    nav a.attivo, nav a:hover { background: rgb(255 255 255 / 14%); color: #fff; }
    .who { margin-left: auto; opacity: 0.9; font-size: 0.9rem; }
    .sola-lettura { background: #fff3cd; color: #664d03; padding: 0.45rem 1.25rem; font-size: 0.9rem; border-bottom: 1px solid #ffe69c; }
    button { background: transparent; color: #fff; border: 1px solid #fff8; border-radius: 6px; padding: 0.35rem 0.8rem; cursor: pointer; }
  `,
})
export class Shell {
  protected readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  protected logout(): void {
    this.auth.logout();
    this.router.navigate(['/login']);
  }
}
