import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { MenuService } from '../menu/menu.service';
import { LoginResponse, Session } from './auth.models';

const STORAGE_KEY = 'sa.session';
const COMMITTENTE_KEY = 'sa.idUtenteCommittente';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly menu = inject(MenuService);
  private readonly session = signal<Session | null>(readSession());

  readonly user = computed(() => this.session()?.user ?? null);
  readonly isAuthenticated = computed(() => this.session() !== null);
  /** true quando l'API risponde che è in sola lettura (prove sul database di Produzione). */
  readonly solaLettura = signal(false);

  get token(): string | null {
    const s = this.session();
    if (s && isExpired(s)) {
      this.logout();
      return null;
    }
    return s?.token ?? null;
  }

  login(userName: string, password: string): Observable<LoginResponse> {
    const stored = localStorage.getItem(COMMITTENTE_KEY);
    const idUtenteCommittente = stored ? Number(stored) : null;
    return this.http
      .post<LoginResponse>('/api/auth/login', { userName, password, idUtenteCommittente })
      .pipe(
        tap((res) => {
          const session: Session = { token: res.token, expiresAt: res.expiresAt, user: res.user };
          sessionStorage.setItem(STORAGE_KEY, JSON.stringify(session));
          // Come il vecchio cookie: ricorda l'ultimo committente scelto.
          localStorage.setItem(COMMITTENTE_KEY, String(res.user.idUtenteCommittente));
          this.menu.azzera();
          this.session.set(session);
        }),
      );
  }

  logout(): void {
    sessionStorage.removeItem(STORAGE_KEY);
    this.menu.azzera();
    this.session.set(null);
  }
}

function readSession(): Session | null {
  try {
    const raw = sessionStorage.getItem(STORAGE_KEY);
    if (!raw) return null;
    const s = JSON.parse(raw) as Session;
    return isExpired(s) ? null : s;
  } catch {
    return null;
  }
}

function isExpired(s: Session): boolean {
  return new Date(s.expiresAt).getTime() <= Date.now();
}
