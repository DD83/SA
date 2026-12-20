import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { provideI18nTest } from '../../../testing/i18n';
import { NuovoUtente } from './nuovo-utente';
import { SchedaUtente } from './scheda-utente';

const SCHEDA = {
  utente: { id: 20, cognome: 'Silva', nome: 'Ana', codiceFiscale: null, partitaIva: null, userName: 'asilva', interno: true, dataInizio: null, dataFine: null, ruoli: [5, 6] },
  ruoliAssegnabili: [{ id: 5, codice: 'Op', nome: 'Operatore' }, { id: 8, codice: 'CO', nome: 'Centrale' }],
  ruoliRiservati: [{ id: 6, codice: 'Root', nome: 'Root' }],
  modifica: true,
};

describe('Utenti', () => {
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideI18nTest(), provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
    });
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  async function apri(scheda: typeof SCHEDA) {
    const fixture = TestBed.createComponent(SchedaUtente);
    fixture.componentRef.setInput('id', '20');
    fixture.detectChanges();
    http.expectOne('/api/utenti/20').flush(scheda);
    await fixture.whenStable();
    fixture.detectChanges();
    http.expectOne('/api/soggetti/utenti/-/20').flush({
      soggetto: { idUtente: 20, tipoPersona: 1, cognome: 'Silva', nome: 'Ana', codiceFiscale: null, partitaIva: null, indirizzo: null, contatti: [] },
      modifica: true,
    });
    http.expectOne('/api/soggetti/tipi-contatto').flush([]);
    await fixture.whenStable();
    fixture.detectChanges();
    await fixture.whenStable();
    return { fixture, el: fixture.nativeElement as HTMLElement };
  }

  it('cambia i ruoli assegnabili e lascia quelli riservati; niente nuova password se ha ruoli riservati', async () => {
    const { el } = await apri(SCHEDA);
    expect(el.textContent).toContain('Root');
    expect(el.querySelector('#u-password')).toBeNull();
    (el.querySelector('#ruolo-8') as HTMLInputElement).click();
    (el.querySelector('#ruolo-5') as HTMLInputElement).click();
    (el.querySelector('#u-fine')?.closest('form') as HTMLFormElement).dispatchEvent(new Event('submit'));
    const put = http.expectOne('/api/utenti/20');
    expect(put.request.body).toEqual({ ruoli: [6, 8], dataFine: null });
    put.flush(20);
  });

  it('genera una nuova password e la mostra una volta', async () => {
    vi.spyOn(window, 'confirm').mockReturnValue(true);
    const { fixture, el } = await apri({ ...SCHEDA, utente: { ...SCHEDA.utente, ruoli: [5] }, ruoliRiservati: [] });
    (el.querySelector('#u-password') as HTMLButtonElement).click();
    const post = http.expectOne('/api/utenti/20/password');
    expect(post.request.method).toBe('POST');
    post.flush({ idUtente: 20, userName: 'asilva', password: 'Abc123xyz789' });
    await fixture.whenStable();
    fixture.detectChanges();
    expect(el.querySelector('#password-generata')?.textContent).toBe('Abc123xyz789');
    (el.querySelector('app-password-mostrata button.secondario') as HTMLButtonElement).click();
    fixture.detectChanges();
    expect(el.querySelector('#password-generata')).toBeNull();
    expect(el.textContent).not.toContain('Abc123xyz789');
  });

  it('crea un nuovo utente con i ruoli assegnabili', async () => {
    const router = TestBed.inject(Router);
    const nav = vi.spyOn(router, 'navigate').mockResolvedValue(true);
    const fixture = TestBed.createComponent(NuovoUtente);
    fixture.detectChanges();
    http.expectOne((r) => r.url === '/api/utenti').flush({
      elenco: { righe: [], totale: 0, pagina: 1, dimensione: 1 },
      ruoli: [], modifica: true, inserisci: true,
      assegnabili: [{ id: 5, codice: 'Op', nome: 'Operatore' }],
    });
    await fixture.whenStable();
    fixture.detectChanges();
    await fixture.whenStable();
    const el = fixture.nativeElement as HTMLElement;
    for (const [id, v] of [['#n-cognome', 'Costa'], ['#n-username', 'jcosta']]) {
      const i = el.querySelector(id) as HTMLInputElement;
      i.value = v;
      i.dispatchEvent(new Event('input'));
    }
    (el.querySelector('#ruolo-5') as HTMLInputElement).click();
    (el.querySelector('form') as HTMLFormElement).dispatchEvent(new Event('submit'));
    const post = http.expectOne((r) => r.url === '/api/utenti' && r.method === 'POST');
    expect(post.request.body).toEqual({ cognome: 'Costa', nome: '', codiceFiscale: '', userName: 'jcosta', interno: false, ruoli: [5] });
    post.flush({ idUtente: 77, userName: 'jcosta', password: 'Pw9xPw9xPw9x' });
    await fixture.whenStable();
    fixture.detectChanges();
    expect(el.querySelector('#password-generata')?.textContent).toBe('Pw9xPw9xPw9x');
    (el.querySelector('app-password-mostrata button.secondario') as HTMLButtonElement).click();
    expect(nav).toHaveBeenCalledWith(['/utenti', 77]);
  });
});
