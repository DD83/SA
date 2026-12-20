import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideI18nTest } from '../../../testing/i18n';
import { ElencoFornitori } from './elenco-fornitori';
import { SchedaFornitore as Scheda } from './fornitori.service';
import { SchedaFornitore } from './scheda-fornitore';

const TIPI = [{ codice: 'clo', titolo: 'ltl_CLOFornitori', modifica: true }];

const SCHEDA: Scheda = {
  id: 1, codiceTipoFornitore: 'CLO', tipoFornitore: 'CLO', nominativo: 'Rossi Mario', cognome: 'Rossi', nome: 'Mario',
  codiceFiscale: null, partitaIva: '123', indirizzo: 'Rua Augusta', civico: '10', cap: '1100', comune: 'Lisboa',
  siglaProvincia: 'LX', regione: 'Lisboa', numeroIscrizioneRea: null, numeroIscrizioneAlbo: null, dataConvenzione: null,
  dataScadenzaConvenzione: null,
  dati: { abilitato: true, nonOperativo: false, trasparenza: false, dataInizioAttivita: '2026-01-15T00:00:00', dataFineAttivita: null, iban: null, note: null, noteSalaOperativa: null },
  contatti: [{ tipo: 'Telefono', valore: '210000000', referente: null, predefinito: true }],
  veicoli: [{ id: 5, idModello: 3, targa: 'AA-00-BB', telaio: null, marca: 'Iveco', modello: 'Daily', gpsAttivo: true, numeroSerialeGps: 'G1', matricolaDotazione: null }],
};

const SOGGETTO = {
  idUtente: 10, tipoPersona: 1, cognome: 'Rossi', nome: 'Mario', codiceFiscale: null, partitaIva: '123',
  indirizzo: { indirizzo: 'Rua Augusta', civico: '10', cap: '1100', idComune: 7, comune: 'Lisboa', siglaProvincia: 'LX' },
  contatti: [{ id: 4, idTipoContatto: 1, tipo: 'Telefono', valore: '210000000', referente: null, predefinito: true }],
};

describe('Fornitori', () => {
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideI18nTest(), provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
    });
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it("l'elenco parte dai soli abilitati e manda i filtri", async () => {
    const fixture = TestBed.createComponent(ElencoFornitori);
    fixture.componentRef.setInput('tipo', 'clo');
    fixture.detectChanges();
    http.expectOne('/api/fornitori/tipi').flush(TIPI);
    const req = http.expectOne((r) => r.url === '/api/fornitori/clo');
    expect(req.request.params.get('abilitato')).toBe('true');
    req.flush({ righe: [{ id: 1, nominativo: 'Rossi Mario', comune: 'Lisboa', siglaProvincia: 'LX', regione: 'Lisboa', abilitato: true, nonOperativo: true, trasparenza: false, partitaIva: null, codiceFiscale: null, tipoFornitore: 'CLO' }], totale: 1, pagina: 1, dimensione: 50 });
    await fixture.whenStable();
    fixture.detectChanges();

    const el = fixture.nativeElement as HTMLElement;
    expect(el.querySelector('h1')?.textContent).toContain('CLO/Fornitori');
    expect(el.querySelector('tbody')?.textContent).toContain('Rossi Mario');
    expect(el.querySelector('tbody')?.textContent).toContain('Non operativo');

    const comune = el.querySelector('#f-comune') as HTMLInputElement;
    comune.value = 'Lis';
    comune.dispatchEvent(new Event('input'));
    const sel = el.querySelector('#f-abilitato') as HTMLSelectElement;
    sel.value = sel.options[2].value;
    sel.dispatchEvent(new Event('change'));
    (el.querySelector('form') as HTMLFormElement).dispatchEvent(new Event('submit'));
    const r2 = http.expectOne((r) => r.url === '/api/fornitori/clo');
    expect(r2.request.params.get('comune')).toBe('Lis');
    expect(r2.request.params.get('abilitato')).toBe('');
    r2.flush({ righe: [], totale: 0, pagina: 1, dimensione: 50 });
  });

  async function apriScheda() {
    const fixture = TestBed.createComponent(SchedaFornitore);
    fixture.componentRef.setInput('tipo', 'clo');
    fixture.componentRef.setInput('id', '1');
    fixture.detectChanges();
    http.expectOne('/api/fornitori/tipi').flush(TIPI);
    http.expectOne('/api/fornitori/clo/1').flush(SCHEDA);
    await fixture.whenStable();
    fixture.detectChanges();
    http.expectOne('/api/soggetti/fornitori/clo/1').flush({ soggetto: SOGGETTO, modifica: true });
    http.expectOne('/api/soggetti/tipi-contatto').flush([{ id: 1, codice: 'Tel', nome: 'Telefono' }, { id: 2, codice: 'Email', nome: 'Email' }]);
    await fixture.whenStable();
    fixture.detectChanges();
    await fixture.whenStable();
    return { fixture, el: fixture.nativeElement as HTMLElement };
  }

  it('la scheda mostra anagrafica, contatti e veicoli e salva i dati operativi', async () => {
    const { fixture, el } = await apriScheda();
    expect(el.textContent).toContain('AA-00-BB');
    expect((el.querySelector('#sg-cognome') as HTMLInputElement).value).toBe('Rossi');
    expect((el.querySelector('#sg-valore-0') as HTMLInputElement).value).toBe('210000000');
    expect((el.querySelector('#d-inizio') as HTMLInputElement).value).toBe('2026-01-15');

    const iban = el.querySelector('#d-iban') as HTMLInputElement;
    iban.value = 'PT50 0002';
    iban.dispatchEvent(new Event('input'));
    (iban.closest('form') as HTMLFormElement).dispatchEvent(new Event('submit'));
    const put = http.expectOne('/api/fornitori/clo/1');
    expect(put.request.method).toBe('PUT');
    expect(put.request.body.iban).toBe('PT50 0002');
    expect(put.request.body.dataInizioAttivita).toBe('2026-01-15');
    put.flush(1);
    await fixture.whenStable();
    fixture.detectChanges();
    expect(el.querySelector('.ok')?.textContent).toContain('Dati salvati');
  });

  it("l'anagrafica si salva e aggiorna il titolo", async () => {
    const { fixture, el } = await apriScheda();
    const cognome = el.querySelector('#sg-cognome') as HTMLInputElement;
    cognome.value = 'Bianchi';
    cognome.dispatchEvent(new Event('input'));
    (cognome.closest('form') as HTMLFormElement).dispatchEvent(new Event('submit'));
    const put = http.expectOne('/api/soggetti/fornitori/clo/1');
    expect(put.request.method).toBe('PUT');
    expect(put.request.body.cognome).toBe('Bianchi');
    expect(put.request.body.contatti[0].valore).toBe('210000000');
    put.flush(1);
    http.expectOne('/api/soggetti/fornitori/clo/1').flush({ soggetto: { ...SOGGETTO, cognome: 'Bianchi' }, modifica: true });
    await fixture.whenStable();
    fixture.detectChanges();
    expect(el.querySelector('h1')?.textContent).toContain('Bianchi Mario');
  });

  it('un veicolo nuovo si inserisce e la lista si ricarica', async () => {
    const { fixture, el } = await apriScheda();
    (el.querySelector('.veicoli .aggiungi') as HTMLButtonElement).click();
    fixture.detectChanges();
    http.expectOne('/api/fornitori/modelli-veicoli').flush([{ id: 3, nome: 'Iveco Daily' }]);
    await fixture.whenStable();
    fixture.detectChanges();
    await fixture.whenStable();

    const targa = el.querySelector('#v-targa') as HTMLInputElement;
    targa.value = 'zz-11-yy';
    targa.dispatchEvent(new Event('input'));
    const modello = el.querySelector('#v-modello') as HTMLSelectElement;
    modello.value = modello.options[1].value;
    modello.dispatchEvent(new Event('change'));
    (el.querySelector('.form-veicolo') as HTMLFormElement).dispatchEvent(new Event('submit'));
    const post = http.expectOne('/api/fornitori/clo/1/veicoli');
    expect(post.request.method).toBe('POST');
    expect(post.request.body).toEqual({ targa: 'zz-11-yy', telaio: null, idModello: 3, gpsAttivo: false, numeroSerialeGps: null, matricolaDotazione: null });
    post.flush(9);
    const nuovo = { id: 9, idModello: 3, targa: 'ZZ-11-YY', telaio: null, marca: 'Iveco', modello: 'Daily', gpsAttivo: false, numeroSerialeGps: null, matricolaDotazione: null };
    http.expectOne('/api/fornitori/clo/1').flush({ ...SCHEDA, veicoli: [...SCHEDA.veicoli, nuovo] });
    await fixture.whenStable();
    fixture.detectChanges();
    expect(el.textContent).toContain('ZZ-11-YY');
    expect(el.querySelector('.form-veicolo')).toBeNull();
  });
});
