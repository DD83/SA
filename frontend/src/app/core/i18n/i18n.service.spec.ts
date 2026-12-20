import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { I18nService } from './i18n.service';

describe('I18nService', () => {
  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
  });

  it('cambia lingua, ricorda la scelta e sostituisce i parametri', () => {
    const i18n = TestBed.inject(I18nService);
    const http = TestBed.inject(HttpTestingController);

    i18n.usa('pt').subscribe();
    http.expectOne('i18n/pt.json').flush({ ltl_Salva: 'Gravar', 'app.trovati': 'Encontrados: {0}' });

    expect(i18n.lingua()).toBe('pt');
    expect(i18n.locale()).toBe('pt-PT');
    expect(i18n.t('ltl_Salva')).toBe('Gravar');
    expect(i18n.t('app.trovati', 3)).toBe('Encontrados: 3');
    expect(i18n.t('chiave.mancante')).toBe('chiave.mancante');
    expect(localStorage.getItem('sa.lingua')).toBe('pt');

    // La seconda volta usa i testi già scaricati.
    i18n.usa('pt').subscribe();
    http.verify();
  });
});
