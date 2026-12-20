import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { Subscription, interval } from 'rxjs';
import { CentraleOperativaService, FiltriCentrale, PraticaCentrale, StatoRicerca } from './centrale-operativa.service';

/** Sostituisce Ricerche/CentraleOperativa.aspx: pratiche aperte con il CLO chiamato e il suo arrivo. */
@Component({
  selector: 'app-centrale-operativa',
  imports: [ReactiveFormsModule, DatePipe],
  templateUrl: './centrale-operativa.html',
  styleUrl: './centrale-operativa.scss',
})
export class CentraleOperativa {
  static readonly AGGIORNAMENTO_MS = 60_000;

  private readonly service = inject(CentraleOperativaService);
  private richiesta?: Subscription;

  protected readonly pratiche = signal<PraticaCentrale[]>([]);
  protected readonly caricamento = signal(false);
  protected readonly errore = signal<string | null>(null);
  protected readonly ultimoAggiornamento = signal<Date | null>(null);

  protected readonly form = inject(FormBuilder).nonNullable.group({
    stato: 'Aperte' as StatoRicerca,
    numero: '',
    comune: '',
    provincia: '',
    regione: '',
    clo: '',
  });

  constructor() {
    this.cerca();
    const timer = interval(CentraleOperativa.AGGIORNAMENTO_MS).subscribe(() => this.cerca());
    inject(DestroyRef).onDestroy(() => {
      timer.unsubscribe();
      this.richiesta?.unsubscribe();
    });
  }

  protected cerca(): void {
    this.richiesta?.unsubscribe();
    this.caricamento.set(true);
    const filtri: FiltriCentrale = this.form.getRawValue();
    this.richiesta = this.service.cerca(filtri).subscribe({
      next: (righe) => {
        this.pratiche.set(righe);
        this.errore.set(null);
        this.caricamento.set(false);
        this.ultimoAggiornamento.set(new Date());
      },
      error: (err: unknown) => {
        this.caricamento.set(false);
        this.errore.set(
          err instanceof HttpErrorResponse && err.status === 403
            ? 'Non hai i permessi per la Centrale Operativa.'
            : 'Impossibile caricare le pratiche. Riprova.',
        );
      },
    });
  }

  protected azzera(): void {
    this.form.reset();
    this.cerca();
  }
}
