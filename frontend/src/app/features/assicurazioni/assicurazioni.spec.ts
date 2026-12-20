import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideI18nTest } from '../../../testing/i18n';
import { SchedaAssicurazione } from './scheda-assicurazione';

describe('Assicurazioni', () => {
  it('la scheda di una compagnia sceglie il gruppo e salva', async () => {
    TestBed.configureTestingModule({
      providers: [provideI18nTest(), provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
    });
    const http = TestBed.inject(HttpTestingController);
    const fixture = TestBed.createComponent(SchedaAssicurazione);
    fixture.componentRef.setInput('tipo', 'compagnie');
    fixture.componentRef.setInput('id', '1');
    fixture.detectChanges();
    http.expectOne('/api/assicurazioni/tipi').flush([{ codice: 'compagnie', titolo: 'assicurazioni.compagnie', modifica: true }]);
    http.expectOne('/api/assicurazioni/compagnie/1').flush({
      scheda: {
        id: 1, codiceTipo: 'Ass', denominazione: 'Fidelidade', codiceFiscale: null, partitaIva: '500', indirizzo: null, civico: null, cap: null,
        comune: 'Lisboa', siglaProvincia: null, regione: null, gruppo: null,
        dati: { note: null, idGruppo: null, codiceAnia: null, invioMailTrasparenza: false, emailTrasparenza: null, emailResocontiTrasparenza: null },
        contatti: [], compagnie: [],
      },
      gruppi: [{ id: 2, nome: 'Grupo Fosun' }],
      modifica: true,
    });
    await fixture.whenStable();
    fixture.detectChanges();
    await fixture.whenStable();

    const el = fixture.nativeElement as HTMLElement;
    expect(el.querySelector('h1')?.textContent).toContain('Fidelidade');
    const sel = el.querySelector('#a-gruppo') as HTMLSelectElement;
    sel.value = sel.options[1].value;
    sel.dispatchEvent(new Event('change'));
    (el.querySelector('form') as HTMLFormElement).dispatchEvent(new Event('submit'));
    const put = http.expectOne('/api/assicurazioni/compagnie/1');
    expect(put.request.body.idGruppo).toBe(2);
    put.flush(1);
    http.verify();
  });
});
