import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { provideI18nTest } from '../../../testing/i18n';
import { Anagrafica } from './anagrafiche.service';
import { ElencoAnagrafica } from './elenco-anagrafica';
import { SchedaAnagrafica } from './scheda-anagrafica';

const MODELLI: Anagrafica = {
  codice: 'modelli-veicoli',
  titolo: 'ltl_ModelloVeicolo',
  campi: [
    { nome: 'marca', tipo: 'Riferimento', etichetta: 'ltl_MarcaVeicolo', obbligatorio: true, lunghezza: null, inElenco: true, ricercabile: false, riferimento: 'marche-veicoli' },
    { nome: 'modello', tipo: 'Testo', etichetta: 'ltl_ModelloVeicolo', obbligatorio: true, lunghezza: 50, inElenco: true, ricercabile: true, riferimento: null },
  ],
  permessi: { visualizza: true, inserisci: false, modifica: true },
};

describe('Anagrafiche', () => {
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideI18nTest(), provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
    });
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it("l'elenco mostra le colonne tradotte, il nome dei riferimenti e cerca", async () => {
    const fixture = TestBed.createComponent(ElencoAnagrafica);
    fixture.componentRef.setInput('codice', 'modelli-veicoli');
    fixture.detectChanges();
    http.expectOne('/api/anagrafiche/modelli-veicoli').flush(MODELLI);
    const req = http.expectOne((r) => r.url === '/api/anagrafiche/modelli-veicoli/elementi');
    expect(req.request.params.get('pagina')).toBe('1');
    req.flush({ righe: [{ id: 3, marca: 5, marcaNome: 'Fiat', modello: 'Panda' }], totale: 1, pagina: 1, dimensione: 50 });
    await fixture.whenStable();
    fixture.detectChanges();

    const el = fixture.nativeElement as HTMLElement;
    expect(Array.from(el.querySelectorAll('th')).map((t) => t.textContent?.trim())).toEqual(['Marca veicolo', 'Modello veicolo']);
    expect(el.querySelector('tbody td')?.textContent).toContain('Fiat');
    expect(el.querySelector('.pulsante')).toBeNull(); // senza permesso Inserisci

    const input = el.querySelector('.ricerca input') as HTMLInputElement;
    input.value = 'pan';
    input.dispatchEvent(new Event('input'));
    (el.querySelector('.ricerca') as HTMLFormElement).dispatchEvent(new Event('submit'));
    expect(http.expectOne((r) => r.url.endsWith('/elementi')).request.params.get('testo')).toBe('pan');
  });

  it('la scheda carica elemento e opzioni e salva con PUT', async () => {
    const router = TestBed.inject(Router);
    const nav = vi.spyOn(router, 'navigate').mockResolvedValue(true);
    const fixture = TestBed.createComponent(SchedaAnagrafica);
    fixture.componentRef.setInput('codice', 'modelli-veicoli');
    fixture.componentRef.setInput('id', '3');
    fixture.detectChanges();
    http.expectOne('/api/anagrafiche/modelli-veicoli').flush(MODELLI);
    http.expectOne('/api/anagrafiche/modelli-veicoli/elementi/3').flush({ id: 3, marca: 5, marcaNome: 'Fiat', modello: 'Panda' });
    http.expectOne('/api/anagrafiche/marche-veicoli/opzioni').flush([{ id: 5, nome: 'Fiat' }, { id: 6, nome: 'Seat' }]);
    await fixture.whenStable();
    fixture.detectChanges();
    await fixture.whenStable();

    const el = fixture.nativeElement as HTMLElement;
    const input = el.querySelector('#campo-modello') as HTMLInputElement;
    expect(input.value).toBe('Panda');
    input.value = 'Panda 4x4';
    input.dispatchEvent(new Event('input'));
    (el.querySelector('form') as HTMLFormElement).dispatchEvent(new Event('submit'));

    const put = http.expectOne('/api/anagrafiche/modelli-veicoli/elementi/3');
    expect(put.request.method).toBe('PUT');
    expect(put.request.body).toEqual({ marca: 5, modello: 'Panda 4x4' });
    put.flush(3);
    expect(nav).toHaveBeenCalledWith(['/anagrafiche', 'modelli-veicoli'], { state: { salvato: true } });
  });

  it('in sola lettura mostra il messaggio della modalità', async () => {
    const fixture = TestBed.createComponent(SchedaAnagrafica);
    fixture.componentRef.setInput('codice', 'modelli-veicoli');
    fixture.componentRef.setInput('id', 'nuovo');
    fixture.detectChanges();
    http.expectOne('/api/anagrafiche/modelli-veicoli').flush({ ...MODELLI, permessi: { visualizza: true, inserisci: true, modifica: true } });
    http.expectOne('/api/anagrafiche/marche-veicoli/opzioni').flush([]);
    await fixture.whenStable();
    fixture.detectChanges();
    (fixture.nativeElement.querySelector('form') as HTMLFormElement).dispatchEvent(new Event('submit'));
    http.expectOne('/api/anagrafiche/modelli-veicoli/elementi').flush({ title: 'Modalità sola lettura' }, { status: 403, statusText: 'Forbidden' });
    await fixture.whenStable();
    fixture.detectChanges();
    expect(fixture.nativeElement.querySelector('.alert')?.textContent).toContain('disattivate');
  });
});
