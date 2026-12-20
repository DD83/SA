import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideI18nTest } from '../../../testing/i18n';
import { Tariffari } from './tariffari';

describe('Tariffari', () => {
  it('apre una riga e salva le modifiche', async () => {
    TestBed.configureTestingModule({
      providers: [provideI18nTest(), provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
    });
    const http = TestBed.inject(HttpTestingController);
    const fixture = TestBed.createComponent(Tariffari);
    fixture.detectChanges();
    const riga = {
      id: 5, idTipoTariffario: 1, codiceTipo: 'DC', tipoTariffario: 'Diritto di chiamata', valore: 100, valoreMinimo: 0, giorniPagamento: 30,
      dataInizio: '2026-01-01T00:00:00', dataFine: null, principale: true, senzaVeicoli: false, conFornitoreEsterno: false, percentuale: false,
    };
    http.expectOne('/api/tariffari').flush({ righe: [riga], tipi: [{ id: 1, codice: 'DC', nome: 'Diritto di chiamata' }], modifica: true });
    await fixture.whenStable();
    fixture.detectChanges();

    const el = fixture.nativeElement as HTMLElement;
    (el.querySelector('tbody tr') as HTMLElement).click();
    fixture.detectChanges();
    await fixture.whenStable();
    const valore = el.querySelector('#t-valore') as HTMLInputElement;
    valore.value = '120.5';
    valore.dispatchEvent(new Event('input'));
    (el.querySelector('form') as HTMLFormElement).dispatchEvent(new Event('submit'));

    const put = http.expectOne('/api/tariffari/5');
    expect(put.request.body).toEqual({
      valore: 120.5, giorniPagamento: 30, dataInizio: '2026-01-01', dataFine: null, principale: true, senzaVeicoli: false, conFornitoreEsterno: false,
    });
    put.flush(5);
    http.expectOne('/api/tariffari').flush({ righe: [], tipi: [], modifica: true });
    http.verify();
  });
});
