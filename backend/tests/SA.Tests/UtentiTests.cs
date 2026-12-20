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
        public NuovoUtente? Nuovo;
        public string? Password;
        public Task<bool> UserNameUsatoAsync(string userName, CancellationToken ct) => Task.FromResult(userName == "asilva");
        public Task<int> InserisciAsync(NuovoUtente utente, string password, int idCommittente, DateTime ora, CancellationToken ct)
        { Nuovo = utente; Password = password; return Task.FromResult(55); }
        public Task ImpostaPasswordAsync(int idUtente, string password, CancellationToken ct) { Password = password; return Task.CompletedTask; }
    }

    private static (UtentiService, FakeRepo) Crea(bool modifica = true, bool inserisci = true)
    {
        FakeFunzioniRepository.Funzioni = [new() { Id = 1, Codice = "Utenti", Nome = "Utenti", Visualizza = true, Modifica = modifica, Inserisci = inserisci, Visibile = true }];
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

    [Fact]
    public async Task Nuovo_utente_con_password_generata()
    {
        var (s, repo) = Crea();
        var errato = await s.NuovoAsync(new NuovoUtente(" ", null, null, "asilva", false, [6]), 7, 1);
        Assert.Equal(TipoErrore.NonValido, errato.Errore);
        Assert.Contains("già usato", errato.Messaggio);
        Assert.Contains("non assegnabile", errato.Messaggio);

        var ok = await s.NuovoAsync(new NuovoUtente(" Costa ", "Rui", "abc", " rcosta ", true, [5, 8, 5]), 7, 1);
        Assert.Equal(55, ok.Valore!.IdUtente);
        Assert.Equal("rcosta", ok.Valore.UserName);
        Assert.Equal(12, ok.Valore.Password.Length);
        Assert.Equal(ok.Valore.Password, repo.Password);
        Assert.Equal([5, 8], repo.Nuovo!.Ruoli);
        Assert.Equal("ABC", repo.Nuovo.CodiceFiscale);

        // L'elenco dice quali ruoli si possono dare a un nuovo utente (senza Root).
        var elenco = (await s.CercaAsync(new FiltriUtenti(), 7, 1)).Valore!;
        Assert.True(elenco.Inserisci);
        Assert.Equal([5, 8], elenco.Assegnabili!.Select(r => r.Id));

        var (s2, _) = Crea(inserisci: false);
        Assert.Empty((await s2.CercaAsync(new FiltriUtenti(), 7, 1)).Valore!.Assegnabili!);
        Assert.Equal(TipoErrore.NonAutorizzato, (await s2.NuovoAsync(new NuovoUtente("X", null, null, "x", false, [5]), 7, 1)).Errore);
    }

    [Fact]
    public async Task Password_reimpostata_solo_se_i_ruoli_lo_permettono()
    {
        var (s, repo) = Crea();
        Assert.Equal(TipoErrore.NonAutorizzato, (await s.ReimpostaPasswordAsync(20, 7, 1)).Errore); // asilva ha Root
        var ok = await s.ReimpostaPasswordAsync(7, 7, 1);
        Assert.True(ok.Ok);
        Assert.NotEqual(ok.Valore!.Password, UtentiService.GeneraPassword());
        Assert.Equal(ok.Valore.Password, repo.Password);
        repo.MieiCodici = ["Root"];
        Assert.True((await s.ReimpostaPasswordAsync(20, 7, 1)).Ok);
    }
}
