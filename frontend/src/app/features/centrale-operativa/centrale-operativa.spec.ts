import { provideI18nTest } from '../../../testing/i18n';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { CentraleOperativa } from './centrale-operativa';

describe('CentraleOperativa', () => {
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [CentraleOperativa],
      providers: [provideI18nTest(), provideHttpClient(), provideHttpClientTesting()],
    });
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('carica le pratiche aperte e evidenzia i CLO in ritardo', async () => {
    const fixture = TestBed.createComponent(CentraleOperativa);
    const req = http.expectOne((r) => r.url === '/api/centrale-operativa/pratiche');
    expect(req.request.params.get('stato')).toBe('Aperte');
    expect(req.request.params.has('numero')).toBe(false);
    req.flush([
      { idPratica: 1, numero: 'PT-1', comune: 'Lisboa', clo: 'Rossi Mario', qtaVeicoli: 2, inRitardo: true, dataChiamata: '2026-12-20T09:00:00' },
      { idPratica: 2, numero: 'PT-2', comune: 'Porto', clo: null, qtaVeicoli: 0, inRitardo: false },
    ]);
    await fixture.whenStable();
    fixture.detectChanges();

    const el = fixture.nativeElement as HTMLElement;
    const righe = el.querySelectorAll('tbody tr');
    expect(righe.length).toBe(2);
    expect(righe[0].classList.contains('ritardo')).toBe(true);
    expect(righe[1].classList.contains('ritardo')).toBe(false);
    expect(el.querySelector('.conteggio')?.textContent).toContain('Trovati: 2');
  });

  it("invia i filtri compilati e mostra l'errore di permessi", async () => {
    const fixture = TestBed.createComponent(CentraleOperativa);
    http.expectOne(() => true).flush([]);
    await fixture.whenStable();
    fixture.detectChanges();
    const el = fixture.nativeElement as HTMLElement;
    const clo = el.querySelector('input[formcontrolname="clo"]') as HTMLInputElement;
    clo.value = ' Rossi ';
    clo.dispatchEvent(new Event('input'));
    (el.querySelector('form') as HTMLFormElement).dispatchEvent(new Event('submit'));

    const req = http.expectOne(() => true);
    expect(req.request.params.get('clo')).toBe('Rossi');
    req.flush({}, { status: 403, statusText: 'Forbidden' });
    await fixture.whenStable();
    fixture.detectChanges();
    expect(el.querySelector('.alert')?.textContent).toContain('permessi');
  });
});
