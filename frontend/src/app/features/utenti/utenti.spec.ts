import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideI18nTest } from '../../../testing/i18n';
import { SchedaUtente } from './scheda-utente';

describe('Utenti', () => {
  it('cambia i ruoli assegnabili e lascia quelli riservati', async () => {
    TestBed.configureTestingModule({
      providers: [provideI18nTest(), provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
    });
    const http = TestBed.inject(HttpTestingController);
    const fixture = TestBed.createComponent(SchedaUtente);
    fixture.componentRef.setInput('id', '20');
    fixture.detectChanges();
    http.expectOne('/api/utenti/20').flush({
      utente: { id: 20, cognome: 'Silva', nome: 'Ana', codiceFiscale: null, partitaIva: null, userName: 'asilva', interno: true, dataInizio: null, dataFine: null, ruoli: [5, 6] },
      ruoliAssegnabili: [{ id: 5, codice: 'Op', nome: 'Operatore' }, { id: 8, codice: 'CO', nome: 'Centrale' }],
      ruoliRiservati: [{ id: 6, codice: 'Root', nome: 'Root' }],
      modifica: true,
    });
    await fixture.whenStable();
    fixture.detectChanges();
    await fixture.whenStable();

    const el = fixture.nativeElement as HTMLElement;
    expect(el.textContent).toContain('Root');
    expect(el.textContent).not.toContain('password"');
    (el.querySelector('#ruolo-8') as HTMLInputElement).click();
    (el.querySelector('#ruolo-5') as HTMLInputElement).click();
    (el.querySelector('form') as HTMLFormElement).dispatchEvent(new Event('submit'));
    const put = http.expectOne('/api/utenti/20');
    expect(put.request.body).toEqual({ ruoli: [6, 8], dataFine: null });
    put.flush(20);
    http.verify();
  });
});
