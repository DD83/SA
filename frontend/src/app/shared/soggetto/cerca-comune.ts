import { Component, DestroyRef, inject, input, model, output, signal } from '@angular/core';
import { Subject, debounceTime, distinctUntilChanged, switchMap } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Comune, SoggettoService } from './soggetto.service';

/** Campo comune con suggerimenti dal database (tabella Comuni), come l'autocompleter del vecchio sito. */
@Component({
  selector: 'app-cerca-comune',
  template: `
    <div class="cerca">
      <input
        [id]="idCampo()"
        [value]="testo()"
        [disabled]="disabilitato()"
        autocomplete="off"
        role="combobox"
        [attr.aria-expanded]="risultati().length > 0"
        (input)="scrivi($any($event.target).value)"
        (keydown.escape)="risultati.set([])"
        (blur)="chiudi()"
      />
      @if (risultati().length) {
        <ul role="listbox">
          @for (c of risultati(); track c.id) {
            <li role="option" tabindex="-1" (mousedown)="scegli(c)">{{ c.nome }} @if (c.siglaProvincia) {<small>({{ c.siglaProvincia }})</small>}</li>
          }
        </ul>
      }
    </div>
  `,
  styles: `
    .cerca { position: relative; }
    input { width: 100%; box-sizing: border-box; padding: 0.5rem 0.65rem; border: 1px solid var(--sa-bordo); border-radius: 8px; font: inherit;
            background: #fff; }
    input:focus { outline: 2px solid var(--sa-primario); border-color: transparent; }
    input:disabled { background: var(--sa-grigio-chiaro); }
    ul { position: absolute; z-index: 20; left: 0; right: 0; margin: 2px 0 0; padding: 0.25rem 0; list-style: none; background: #fff;
         border: 1px solid var(--sa-bordo); border-radius: 8px; box-shadow: var(--sa-ombra); max-height: 240px; overflow: auto; }
    li { padding: 0.4rem 0.7rem; cursor: pointer; font-weight: 400; }
    li:hover { background: var(--sa-primario-chiaro); }
    small { color: var(--sa-testo-tenue); }
  `,
})
export class CercaComune {
  readonly idCampo = input('comune');
  readonly disabilitato = input(false);
  /** Testo mostrato (nome del comune scelto). */
  readonly testo = model('');
  readonly scelto = output<Comune | null>();

  private readonly service = inject(SoggettoService);
  private readonly digitato = new Subject<string>();
  protected readonly risultati = signal<Comune[]>([]);

  constructor() {
    this.digitato
      .pipe(debounceTime(250), distinctUntilChanged(), switchMap((t) => this.service.comuni(t)), takeUntilDestroyed(inject(DestroyRef)))
      .subscribe((r) => this.risultati.set(r));
  }

  protected scrivi(v: string): void {
    this.testo.set(v);
    this.scelto.emit(null);
    if (v.trim().length >= 2) this.digitato.next(v.trim());
    else this.risultati.set([]);
  }

  protected scegli(c: Comune): void {
    this.testo.set(c.nome);
    this.risultati.set([]);
    this.scelto.emit(c);
  }

  protected chiudi(): void {
    setTimeout(() => this.risultati.set([]), 150);
  }
}
