import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { AuthService } from './auth.service';

describe('AuthService', () => {
  let service: AuthService;
  let http: HttpTestingController;

  beforeEach(() => {
    sessionStorage.clear();
    localStorage.clear();
    TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
    service = TestBed.inject(AuthService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('salva la sessione dopo il login e la cancella al logout', () => {
    service.login('mario', 'pwd').subscribe();
    const req = http.expectOne('/api/auth/login');
    expect(req.request.body).toEqual({ userName: 'mario', password: 'pwd', idUtenteCommittente: null });
    req.flush({
      token: 'tok',
      expiresAt: new Date(Date.now() + 60_000).toISOString(),
      benvenuto: false,
      user: { userName: 'mario', nome: 'Mario', cognome: 'Rossi', idUtenteCommittente: 11 },
    });

    expect(service.isAuthenticated()).toBe(true);
    expect(service.token).toBe('tok');
    expect(localStorage.getItem('sa.idUtenteCommittente')).toBe('11');

    service.logout();
    expect(service.isAuthenticated()).toBe(false);
    expect(service.token).toBeNull();
  });

  it('invia il committente ricordato al login successivo', () => {
    localStorage.setItem('sa.idUtenteCommittente', '42');
    let failed = false;
    service.login('mario', 'pwd').subscribe({ error: () => (failed = true) });
    const req = http.expectOne('/api/auth/login');
    expect(req.request.body.idUtenteCommittente).toBe(42);
    req.flush({}, { status: 401, statusText: 'Unauthorized' });
    expect(failed).toBe(true);
    expect(service.isAuthenticated()).toBe(false);
  });

  it('considera scaduto un token oltre la scadenza', () => {
    service.login('mario', 'pwd').subscribe();
    http.expectOne('/api/auth/login').flush({
      token: 'tok',
      expiresAt: new Date(Date.now() - 1000).toISOString(),
      benvenuto: false,
      user: { idUtenteCommittente: 1 },
    });
    expect(service.token).toBeNull();
  });
});
