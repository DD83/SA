using SA.Application.Assicurazioni;
using SA.Application.Common;
using SA.Application.Fornitori;
using SA.Application.Funzioni;
using SA.Application.Soggetti;
using SA.Application.Utenti;

namespace SA.Tests;

[Collection("FunzioniFake")]
public class SoggettiServiceTests
{
    private sealed class Orologio : IOrologio { public DateTime OraLocale() => new(2026, 12, 20, 22, 0, 0); }

    private sealed class Repo : ISoggettiRepository
    {
        public Soggetto? Salvato;
        public Task<Soggetto?> LeggiAsync(int idUtente, CancellationToken ct) => Task.FromResult<Soggetto?>(idUtente == 10
            ? new Soggetto { IdUtente = 10, Cognome = "Rossi", Contatti = [new() { Id = 5, IdTipoContatto = 1, Valore = "a@b.pt" }] }
            : null);
        public Task SalvaAsync(Soggetto soggetto, CancellationToken ct) { Salvato = soggetto; return Task.CompletedTask; }
        public Task<IReadOnlyList<TipoContatto>> TipiContattoAsync(CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<TipoContatto>>([new(1, "Email", "Email"), new(2, "Tel", "Telefone")]);
        public Task<IReadOnlyList<ComuneDto>> CercaComuniAsync(string testo, CancellationToken ct) => Task.FromResult<IReadOnlyList<ComuneDto>>([]);
        public Task<ComuneDto?> ComuneAsync(int id, CancellationToken ct) => Task.FromResult(id == 100 ? new ComuneDto(100, "Lisboa", "LX", null) : null);
    }

    private sealed class Fornitori : IFornitoriRepository
    {
        public Task<ElencoFornitori> CercaAsync(IReadOnlyList<string> c, FiltriFornitori f, CancellationToken ct) => throw new NotImplementedException();
        public Task<SchedaFornitore?> LeggiAsync(int id, CancellationToken ct) =>
            Task.FromResult<SchedaFornitore?>(id == 1 ? new SchedaFornitore { Id = 1, IdUtente = 10, CodiceTipoFornitore = "CLO" } : null);
        public Task<bool> AggiornaAsync(int id, DatiModificabiliFornitore d, int u, DateTime o, CancellationToken ct) => Task.FromResult(true);
    }

    private static (SoggettiService, Repo) Crea(bool modifica)
    {
        FakeFunzioniRepository.Funzioni = [new() { Id = 1, Codice = "CLO", Nome = "CLO", Visualizza = true, Modifica = modifica, Visibile = true }];
        var funzioni = new FunzioniService(new FakeFunzioniRepository());
        var repo = new Repo();
        var accesso = new AccessoSoggetti(
            new FornitoriService(new Fornitori(), funzioni, new Orologio()),
            new AssicurazioniService(null!, funzioni, new Orologio()),
            new UtentiService(null!, funzioni, new Orologio()));
        return (new SoggettiService(repo, accesso), repo);
    }

    [Fact]
    public async Task Si_arriva_al_soggetto_dal_fornitore_e_serve_modifica()
    {
        var (s, repo) = Crea(modifica: false);
        var letto = await s.LeggiAsync("fornitori", "clo", 1, 7, 1);
        Assert.Equal(10, letto.Valore!.Soggetto.IdUtente);
        Assert.False(letto.Valore.Modifica);
        Assert.False((await s.LeggiAsync("fornitori", "perito", 1, 7, 1)).Ok);
        Assert.Equal(TipoErrore.NonAutorizzato, (await s.SalvaAsync("fornitori", "clo", 1, new Soggetto { Cognome = "X" }, 7, 1)).Errore);
        Assert.Null(repo.Salvato);
    }

    [Fact]
    public async Task Validazione_e_contatti_altrui_ignorati()
    {
        var (s, repo) = Crea(modifica: true);
        var errato = await s.SalvaAsync("fornitori", "clo", 1, new Soggetto
        {
            Cognome = " ", Nome = new string('x', 30), TipoPersona = 1,
            Indirizzo = new() { Indirizzo = "Rua", IdComune = 999 },
            Contatti = [new() { IdTipoContatto = 1, Valore = "non-mail" }, new() { IdTipoContatto = 2, Valore = "" }],
        }, 7, 1);
        Assert.Equal(TipoErrore.NonValido, errato.Errore);
        Assert.Contains("ltl_Cognome", errato.Messaggio);
        Assert.Contains("ltl_Comune", errato.Messaggio);
        Assert.Contains("email non valida", errato.Messaggio);

        var ok = await s.SalvaAsync("fornitori", "clo", 1, new Soggetto
        {
            IdUtente = 999, Cognome = " Reboques Lda ", Nome = "ignorato", CodiceFiscale = "abc", PartitaIva = "501 234 567",
            Indirizzo = new() { Indirizzo = " Rua Augusta ", IdComune = 100 },
            Contatti = [new() { Id = 5, IdTipoContatto = 1, Valore = "x@y.pt" }, new() { Id = 77, IdTipoContatto = 2, Valore = "21" }],
        }, 7, 1);
        Assert.True(ok.Ok);
        Assert.Equal(10, repo.Salvato!.IdUtente);
        Assert.Null(repo.Salvato.Nome); // persona giuridica
        Assert.Equal("ABC", repo.Salvato.CodiceFiscale);
        Assert.Equal("501234567", repo.Salvato.PartitaIva);
        Assert.Equal("Rua Augusta", repo.Salvato.Indirizzo!.Indirizzo);
        Assert.Equal([5, null], repo.Salvato.Contatti.Select(c => c.Id));
    }
}
