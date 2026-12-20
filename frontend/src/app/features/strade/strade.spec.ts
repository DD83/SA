import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideI18nTest } from '../../../testing/i18n';
import { SchedaStrada } from './scheda-strada';

describe('Strade', () => {
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideI18nTest(), provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
    });
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('la scheda mostra le tratte in km e salva nome e numero', async () => {
    const fixture = TestBed.createComponent(SchedaStrada);
    fixture.componentRef.setInput('tipo', 'autostrade');
    fixture.componentRef.setInput('id', '10');
    fixture.detectChanges();
    http.expectOne('/api/strade/tipi').flush([{ codice: 'autostrade', titolo: 'strade.autostrade', modifica: true }]);
    http.expectOne('/api/strade/autostrade/10').flush({
      id: 10, nomeStrada: 'Autoestrada do Norte', numeroStrada: 'A1', codiceTipoStrada: 'A', tipoStrada: 'Autoestrada',
      tratte: [{ id: 101, denominazione: 'Lisboa - Vila Franca', direzione: 'Norte', dalMetri: 0, alMetri: 30500, comune: 'Lisboa', provincia: null, regione: null, circoscrizione: null,
        idComune: 7, idCircoscrizione: null, inizio: null, fine: null, cap: null,
        gestori: [{ idFornitore: 1, nominativo: 'Rossi Mario', tipoFornitore: 'CLO' }] }],
    });
    await fixture.whenStable();
    fixture.detectChanges();
    await fixture.whenStable();

    const el = fixture.nativeElement as HTMLElement;
    expect(el.querySelector('tbody')?.textContent).toContain('30,5');
    expect(el.querySelector('tbody')?.textContent).toContain('Rossi Mario');

    const numero = el.querySelector('#s-numero') as HTMLInputElement;
    expect(numero.value).toBe('A1');
    numero.value = '';
    numero.dispatchEvent(new Event('input'));
    (el.querySelector('form') as HTMLFormElement).dispatchEvent(new Event('submit'));
    const put = http.expectOne('/api/strade/autostrade/10');
    expect(put.request.body).toEqual({ nomeStrada: 'Autoestrada do Norte', numeroStrada: null });
    put.flush(10);
  });

  it('modifica una tratta: km, gestori in ordine', async () => {
    vi.useFakeTimers({ shouldAdvanceTime: true });
    const fixture = TestBed.createComponent(SchedaStrada);
    fixture.componentRef.setInput('tipo', 'autostrade');
    fixture.componentRef.setInput('id', '10');
    fixture.detectChanges();
    http.expectOne('/api/strade/tipi').flush([{ codice: 'autostrade', titolo: 'strade.autostrade', modifica: true }]);
    const tratta = { id: 101, denominazione: 'Lisboa - Vila Franca', direzione: 'Norte', dalMetri: 0, alMetri: 30500, comune: 'Lisboa', provincia: null, regione: null,
      circoscrizione: null, idComune: 7, idCircoscrizione: null, inizio: null, fine: null, cap: null,
      gestori: [{ idFornitore: 1, nominativo: 'Rossi Mario', tipoFornitore: 'CLO' }] };
    const scheda = { id: 10, nomeStrada: 'A1', numeroStrada: 'A1', codiceTipoStrada: 'A', tipoStrada: 'Autoestrada', tratte: [tratta] };
    http.expectOne('/api/strade/autostrade/10').flush(scheda);
    await fixture.whenStable();
    fixture.detectChanges();
    const el = fixture.nativeElement as HTMLElement;

    (el.querySelector('td.azioni-riga button.link') as HTMLButtonElement).click();
    fixture.detectChanges();
    http.expectOne('/api/strade/circoscrizioni?comune=7').flush([{ id: 3, nome: 'Belém' }]);
    await fixture.whenStable();
    fixture.detectChanges();
    await fixture.whenStable();
    expect((el.querySelector('#t-al') as HTMLInputElement).value).toBe('30.5');

    const al = el.querySelector('#t-al') as HTMLInputElement;
    al.value = '31.25';
    al.dispatchEvent(new Event('input'));
    const g = el.querySelector('#t-gestore') as HTMLInputElement;
    g.value = 'soc';
    g.dispatchEvent(new Event('input'));
    await vi.advanceTimersByTimeAsync(300);
    http.expectOne('/api/strade/gestori?testo=soc').flush([{ idFornitore: 2, nominativo: 'Socorro Lda', tipoFornitore: 'SoccStrad' }]);
    fixture.detectChanges();
    (el.querySelector('.form-tratta li') as HTMLElement).dispatchEvent(new Event('mousedown'));
    fixture.detectChanges();
    // Il nuovo gestore diventa il primo.
    (el.querySelectorAll('.gestore button.link')[2] as HTMLButtonElement).click();
    fixture.detectChanges();
    (el.querySelector('#t-salva') as HTMLButtonElement).click();

    const put = http.expectOne('/api/strade/autostrade/10/tratte/101');
    expect(put.request.method).toBe('PUT');
    expect(put.request.body.alKm).toBe(31.25);
    expect(put.request.body.dalKm).toBe(0);
    expect(put.request.body.gestori).toEqual([2, 1]);
    put.flush(101);
    http.expectOne('/api/strade/autostrade/10').flush(scheda);
    vi.useRealTimers();
  });
});
