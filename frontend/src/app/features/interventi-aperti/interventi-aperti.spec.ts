import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideI18nTest } from '../../../testing/i18n';
import { InterventiAperti } from './interventi-aperti';

describe('InterventiAperti', () => {
  it('raggruppa per tipo intervento e mette in rosso i CLO in ritardo', async () => {
    TestBed.configureTestingModule({
      imports: [InterventiAperti],
      providers: [provideI18nTest(), provideHttpClient(), provideHttpClientTesting()],
    });
    const http = TestBed.inject(HttpTestingController);
    const fixture = TestBed.createComponent(InterventiAperti);
    http.expectOne('/api/interventi-aperti').flush([
      { id: 1, numero: 'PT-1', tipoIntervento: 'Derrame', qtaVeicoli: 1, qtaFoto: 2,
        clo: [{ idPratica: 1, nominativo: 'Rossi', dataChiamata: '2026-12-20T09:00:00', dataArrivo: null, inRitardo: true }] },
      { id: 2, numero: 'PT-2', tipoIntervento: 'Derrame', qtaVeicoli: 0, qtaFoto: 0, clo: [] },
      { id: 3, numero: 'PT-3', tipoIntervento: 'Limpeza', qtaVeicoli: 0, qtaFoto: 0, clo: [] },
    ]);
    await fixture.whenStable();
    fixture.detectChanges();
    const el = fixture.nativeElement as HTMLElement;
    expect(Array.from(el.querySelectorAll('h2')).map((h) => h.textContent)).toEqual(['Derrame', 'Limpeza']);
    expect(el.querySelector('.ritardo')?.textContent).toContain('Rossi');
    http.verify();
  });
});
