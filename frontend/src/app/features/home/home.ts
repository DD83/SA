import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../core/auth/auth.service';

@Component({
  selector: 'app-home',
  imports: [RouterLink],
  template: `
    <main class="content">
      <h1>Benvenuto{{ auth.user() ? ', ' + auth.user()!.nome : '' }}</h1>
      @if (auth.user()?.interno) {
        <p><a routerLink="/centrale-operativa">Vai alla Centrale Operativa</a></p>
      } @else {
        <p>Gli altri moduli arriveranno nelle prossime versioni.</p>
      }
    </main>
  `,
  styles: `.content { padding: 1.5rem; } h1 { color: #12355b; }`,
})
export class Home {
  protected readonly auth = inject(AuthService);
}
