using SA.Application.Assicurazioni;
using SA.Application.Common;
using SA.Application.Funzioni;

namespace SA.Tests;

[Collection("FunzioniFake")]
public class AssicurazioniServiceTests
{
    private sealed class Orologio : IOrologio { public DateTime OraLocale() => new(2026, 12, 20, 22, 0, 0); }

    private sealed class FakeRepo : IAssicurazioniRepository
    {
        public DatiAssicurazione? Salvati;
        public string? CodiceCercato;

        public Task<ElencoAssicurazioni> CercaAsync(string codiceTipo, string? testo, int pagina, int dimensione, CancellationToken ct)
        { CodiceCercato = codiceTipo; return Task.FromResult(new ElencoAssicurazioni([], 0, pagina, dimensione)); }
        public Task<SchedaAssicurazione?> LeggiAsync(int id, CancellationToken ct) => Task.FromResult(id switch
        {
            1 => new SchedaAssicurazione { Id = 1, CodiceTipo = "Ass", Dati = new() { IdGruppo = 2 } },
            2 => new SchedaAssicurazione { Id = 2, CodiceTipo = "GrupAss" },
            _ => (SchedaAssicurazione?)null,
        });
        public Task<IReadOnlyList<VoceSemplice>> GruppiAsync(CancellationToken ct) => Task.FromResult<IReadOnlyList<VoceSemplice>>([new(2, "Grupo")]);
        public Task<bool> AggiornaAsync(int id, DatiAssicurazione dati, int idUtente, DateTime ora, CancellationToken ct)
        { Salvati = dati; return Task.FromResult(true); }
    }

    private static (AssicurazioniService, FakeRepo) Crea(params FunzioneUtente[] f)
    {
        FakeFunzioniRepository.Funzioni = [.. f];
        var repo = new FakeRepo();
        return (new AssicurazioniService(repo, new FunzioniService(new FakeFunzioniRepository()), new Orologio()), repo);
    }

    private static FunzioneUtente F(int id, int? padre, string cod, bool mod = false) =>
        new() { Id = id, IdPadre = padre, Codice = cod, Nome = cod, Visualizza = true, Modifica = mod, Visibile = true };

    [Fact]
    public async Task Compagnie_e_gruppi_separati()
    {
        var (s, repo) = Crea(F(1, null, "Assicura"), F(2, null, "GrupAss"));
        Assert.True((await s.CercaAsync("gruppi", null, 1, 50, 7, 1)).Ok);
        Assert.Equal("GrupAss", repo.CodiceCercato);
        Assert.Equal(TipoErrore.NonTrovato, (await s.LeggiAsync("gruppi", 1, 7, 1)).Errore);
        var c = await s.LeggiAsync("compagnie", 1, 7, 1);
        Assert.Single(c.Valore!.Gruppi);
        Assert.Empty((await s.LeggiAsync("gruppi", 2, 7, 1)).Valore!.Gruppi);
    }

    [Fact]
    public async Task Modifica_valida_email_e_gruppo()
    {
        var (s, repo) = Crea(F(1, null, "Assicura"), F(2, 1, "ModAss", mod: true), F(3, null, "GrupAss"));
        Assert.Equal(TipoErrore.NonValido, (await s.AggiornaAsync("compagnie", 1, new DatiAssicurazione { EmailTrasparenza = "non-una-mail" }, 7, 1)).Errore);
        Assert.Equal(TipoErrore.NonValido, (await s.AggiornaAsync("compagnie", 1, new DatiAssicurazione { InvioMailTrasparenza = true }, 7, 1)).Errore);
        Assert.Equal(TipoErrore.NonValido, (await s.AggiornaAsync("compagnie", 1, new DatiAssicurazione { IdGruppo = 99 }, 7, 1)).Errore);
        Assert.True((await s.AggiornaAsync("compagnie", 1, new DatiAssicurazione { EmailTrasparenza = " a@b.pt; c@d.pt ", InvioMailTrasparenza = true, IdGruppo = 2, Note = " " }, 7, 1)).Ok);
        Assert.Equal("a@b.pt; c@d.pt", repo.Salvati!.EmailTrasparenza);
        Assert.Null(repo.Salvati.Note);
        Assert.Equal(TipoErrore.NonAutorizzato, (await s.AggiornaAsync("gruppi", 2, new DatiAssicurazione(), 7, 1)).Errore);
    }
}
