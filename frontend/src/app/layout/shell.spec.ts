import { provideI18nTest } from '../../testing/i18n';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { MenuUtente } from '../core/menu/menu.service';
import { Home } from '../features/home/home';
import { Shell } from './shell';

const MENU: MenuUtente = {
  voci: [
    { codice: 'Home', nome: 'Home', descrizione: null, paginaLegacy: 'blank.aspx', percorso: '/', voci: [] },
    {
      codice: 'Ric',
      nome: 'Ricerche',
      descrizione: null,
      paginaLegacy: null,
      percorso: null,
      voci: [
        { codice: 'CO', nome: 'Centrale Operativa', descrizione: null, paginaLegacy: 'CentraleOperativa.aspx', percorso: '/centrale-operativa', voci: [] },
        { codice: 'RP', nome: 'Ricerca pratiche', descrizione: null, paginaLegacy: 'RicercaPratiche.aspx', percorso: null, voci: [] },
      ],
    },
  ],
  percorsi: ['/', '/centrale-operativa'],
};

describe('Shell e cruscotto', () => {
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [Shell, Home],
      providers: [provideI18nTest(), provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
    });
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('mostra il menu del vecchio sito, con le pagine non migrate disattivate', async () => {
    const fixture = TestBed.createComponent(Shell);
    http.expectOne('/api/menu').flush(MENU);
    await fixture.whenStable();
    fixture.detectChanges();

    const el = fixture.nativeElement as HTMLElement;
    const link = Array.from(el.querySelectorAll('nav a.voce')).map((a) => a.textContent?.trim());
    expect(link).toEqual(['⌂ Cruscotto', 'Centrale Operativa']);
    expect(el.querySelector('.voce.disattiva')?.textContent).toContain('Ricerca pratiche');
    expect(el.querySelector('.gruppo .contatore')?.textContent).toBe('1/2');
  });

  it('il cruscotto mostra i numeri della Centrale se il ruolo la può vedere', async () => {
    const fixture = TestBed.createComponent(Home);
    http.expectOne('/api/menu').flush(MENU);
    http.expectOne((r) => r.url === '/api/centrale-operativa/pratiche').flush([
      { idPratica: 1, numero: 'PT-1', clo: 'Rossi', inRitardo: true, qtaVeicoli: 1 },
      { idPratica: 2, numero: 'PT-2', clo: null, inRitardo: false, qtaVeicoli: 0 },
    ]);
    await fixture.whenStable();
    fixture.detectChanges();

    const el = fixture.nativeElement as HTMLElement;
    const kpi = Array.from(el.querySelectorAll('.scheda strong')).map((s) => s.textContent?.trim());
    expect(kpi.slice(0, 3)).toEqual(['2', '1', '1']);
    expect(el.querySelector('tbody tr .badge')?.textContent).toContain('In ritardo');
    expect(el.querySelector('.migrazione')?.textContent).toContain('1');
  });

  it('senza permesso il cruscotto non chiama la Centrale', async () => {
    const fixture = TestBed.createComponent(Home);
    http.expectOne('/api/menu').flush({ voci: [], percorsi: ['/'] });
    await fixture.whenStable();
    fixture.detectChanges();
    expect((fixture.nativeElement as HTMLElement).querySelector('.kpi')).toBeNull();
  });
});
