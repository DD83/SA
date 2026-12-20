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
});
