using SA.Application.Common;
using SA.Application.Funzioni;
using SA.Application.Utenti;

namespace SA.Tests;

[Collection("FunzioniFake")]
public class UtentiServiceTests
{
    private sealed class Orologio : IOrologio { public DateTime OraLocale() => new(2026, 12, 20, 22, 0, 0); }

    private sealed class FakeRepo : IUtentiRepository
    {
        public List<string> MieiCodici = ["Op"];
        public (IReadOnlyList<int> Aggiungi, IReadOnlyList<int> Togli, DateTime? Fine)? Salvato;

        public Task<ElencoUtenti> CercaAsync(int idCommittente, FiltriUtenti filtri, DateTime ora, CancellationToken ct) =>
            Task.FromResult(new ElencoUtenti([], 0, filtri.Pagina, filtri.Dimensione));
        public Task<IReadOnlyList<Ruolo>> RuoliAsync(int idCommittente, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<Ruolo>>([new(5, "Op", "Operatore"), new(6, "Root", "Root"), new(8, "CO", "Centrale")]);
        public Task<IReadOnlyList<string>> CodiciRuoliUtenteAsync(int idUtente, int idCommittente, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<string>>(MieiCodici);
        public Task<SchedaUtente?> LeggiAsync(int idUtente, int idCommittente, CancellationToken ct) => Task.FromResult(idUtente switch
        {
            20 => new SchedaUtente { Id = 20, UserName = "asilva", DataInizio = new(2020, 1, 1), Ruoli = [5, 6] },
            7 => new SchedaUtente { Id = 7, UserName = "io", Ruoli = [5] },
            _ => (SchedaUtente?)null,
        });
        public Task AggiornaAsync(int idUtente, int idCommittente, IReadOnlyList<int> aggiungi, IReadOnlyList<int> togli, DateTime? dataFine, CancellationToken ct)
        { Salvato = (aggiungi, togli, dataFine); return Task.CompletedTask; }
    }

    private static (UtentiService, FakeRepo) Crea(bool modifica = true)
    {
        FakeFunzioniRepository.Funzioni = [new() { Id = 1, Codice = "Utenti", Nome = "Utenti", Visualizza = true, Modifica = modifica, Visibile = true }];
        var repo = new FakeRepo();
        return (new UtentiService(repo, new FunzioniService(new FakeFunzioniRepository()), new Orologio()), repo);
    }

    [Fact]
    public async Task Senza_root_i_ruoli_riservati_non_si_assegnano_ne_si_tolgono()
    {
        var (s, repo) = Crea();
        var scheda = await s.LeggiAsync(20, 7, 1);
        Assert.Equal([5, 8], scheda.Valore!.RuoliAssegnabili.Select(r => r.Id));
        Assert.Equal("Root", Assert.Single(scheda.Valore.RuoliRiservati).Nome);

        // Root (6) resta: l'operatore aggiunge solo Centrale.
        Assert.True((await s.AggiornaAsync(20, new DatiUtente([5, 6, 8], null), 7, 1)).Ok);
        Assert.Equal([8], repo.Salvato!.Value.Aggiungi);
        Assert.Empty(repo.Salvato.Value.Togli);

        Assert.Equal(TipoErrore.NonAutorizzato, (await s.AggiornaAsync(20, new DatiUtente([5], null), 7, 1)).Errore);

        repo.MieiCodici = ["Root"];
        Assert.True((await s.AggiornaAsync(20, new DatiUtente([5], null), 7, 1)).Ok);
        Assert.Equal([6], repo.Salvato!.Value.Togli);
    }

    [Fact]
    public async Task Validazioni_e_permessi()
    {
        var (s, _) = Crea();
        Assert.Equal(TipoErrore.NonValido, (await s.AggiornaAsync(20, new DatiUtente([], null), 7, 1)).Errore);
        Assert.Equal(TipoErrore.NonValido, (await s.AggiornaAsync(20, new DatiUtente([99], null), 7, 1)).Errore);
        Assert.Equal(TipoErrore.NonValido, (await s.AggiornaAsync(7, new DatiUtente([5], new DateTime(2026, 12, 1)), 7, 1)).Errore);
        Assert.Equal(TipoErrore.NonValido, (await s.AggiornaAsync(20, new DatiUtente([5, 6], new DateTime(2019, 1, 1)), 7, 1)).Errore);
        Assert.Equal(TipoErrore.NonTrovato, (await s.AggiornaAsync(99, new DatiUtente([5], null), 7, 1)).Errore);

        var (s2, _) = Crea(modifica: false);
        Assert.True((await s2.CercaAsync(new FiltriUtenti(), 7, 1)).Ok);
        Assert.Equal(TipoErrore.NonAutorizzato, (await s2.AggiornaAsync(20, new DatiUtente([5, 6], null), 7, 1)).Errore);
    }
}
