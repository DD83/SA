import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../core/auth/auth.service';

@Component({
  selector: 'app-home',
  template: `
    <header class="bar">
      <strong>SA</strong>
      @if (auth.user(); as u) {
        <span class="who">{{ u.nome }} {{ u.cognome }} · {{ u.ruolo }} · {{ u.siglaCommittente }}</span>
      }
      <button type="button" (click)="logout()">Esci</button>
    </header>
    <main class="content">
      <h1>Benvenuto</h1>
      <p>Login completato. Qui arriveranno i moduli dell'applicazione.</p>
    </main>
  `,
  styles: `
    .bar { display: flex; align-items: center; gap: 1rem; padding: 0.75rem 1.25rem; background: #12355b; color: #fff; }
    .who { margin-left: auto; opacity: 0.9; }
    button { background: transparent; color: #fff; border: 1px solid #fff8; border-radius: 6px; padding: 0.35rem 0.8rem; cursor: pointer; }
    .content { padding: 1.5rem; }
  `,
})
export class Home {
  protected readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  protected logout(): void {
    this.auth.logout();
    this.router.navigate(['/login']);
  }
}
