using SA.Application.Common;
using SA.Application.Funzioni;
using SA.Application.Tariffari;

namespace SA.Tests;

[Collection("FunzioniFake")]
public class TariffariServiceTests
{
    private sealed class Orologio : IOrologio { public DateTime OraLocale() => new(2026, 12, 20, 22, 0, 0); }

    private sealed class FakeRepo : ITariffariRepository
    {
        public DatiTariffa? Aggiornati;
        public DateTime? Oggi;

        public Task<IReadOnlyList<RigaTariffa>> InVigoreAsync(IReadOnlyList<string> codiciTipo, int? idTipo, DateTime oggi, CancellationToken ct)
        { Oggi = oggi; return Task.FromResult<IReadOnlyList<RigaTariffa>>([new RigaTariffa { Id = 1, CodiceTipo = "DC" }]); }
        public Task<IReadOnlyList<TipoTariffa>> TipiAsync(IReadOnlyList<string> codiciTipo, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<TipoTariffa>>([new(1, "DC", "Diritto di chiamata")]);
        public Task<RigaTariffa?> LeggiAsync(int id, CancellationToken ct) => Task.FromResult(id switch
        {
            1 => new RigaTariffa { Id = 1, CodiceTipo = "DC" },
            2 => new RigaTariffa { Id = 2, CodiceTipo = "XYZ" },
            _ => (RigaTariffa?)null,
        });
        public Task<bool> AggiornaAsync(int id, DatiTariffa dati, int idUtente, DateTime ora, CancellationToken ct)
        { Aggiornati = dati; return Task.FromResult(true); }
    }

    private static FunzioneUtente F(int id, int? padre, string cod, bool vis = true, bool mod = false) =>
        new() { Id = id, IdPadre = padre, Codice = cod, Nome = cod, Visualizza = vis, Modifica = mod, Visibile = true };

    private static (TariffariService, FakeRepo) Crea(params FunzioneUtente[] funzioni)
    {
        FakeFunzioniRepository.Funzioni = [.. funzioni];
        var repo = new FakeRepo();
        return (new TariffariService(repo, new FunzioniService(new FakeFunzioniRepository()), new Orologio()), repo);
    }

    [Fact]
    public async Task Elenco_con_permessi_e_data_di_oggi()
    {
        var (s, repo) = Crea(F(1, null, "Tariffario"), F(2, 1, "ModTarif", mod: true));
        var e = await s.ElencoAsync(null, 7, 1);
        Assert.True(e.Ok);
        Assert.True(e.Valore!.Modifica);
        Assert.Equal(new DateTime(2026, 12, 20, 22, 0, 0), repo.Oggi);
        Assert.Equal(TipoErrore.NonTrovato, (await s.LeggiAsync(2, 7, 1)).Errore);

        var (s2, _) = Crea(F(1, null, "Altro"));
        Assert.Equal(TipoErrore.NonAutorizzato, (await s2.ElencoAsync(null, 7, 1)).Errore);
    }

    [Fact]
    public async Task Modifica_valida_date_e_valori()
    {
        var (s, repo) = Crea(F(1, null, "Tariffario", mod: true));
        var ok = new DatiTariffa { Valore = 120.5m, GiorniPagamento = 60, DataInizio = new(2026, 1, 1) };
        Assert.True((await s.AggiornaAsync(1, ok, 7, 1)).Ok);
        Assert.Equal(120.5m, repo.Aggiornati!.Valore);

        Assert.Equal(TipoErrore.NonValido, (await s.AggiornaAsync(1, ok with { DataFine = new(2025, 1, 1) }, 7, 1)).Errore);
        Assert.Equal(TipoErrore.NonValido, (await s.AggiornaAsync(1, ok with { Valore = -1 }, 7, 1)).Errore);
        Assert.Equal(TipoErrore.NonValido, (await s.AggiornaAsync(1, ok with { DataInizio = default }, 7, 1)).Errore);

        var (s2, _) = Crea(F(1, null, "Tariffario"));
        Assert.Equal(TipoErrore.NonAutorizzato, (await s2.AggiornaAsync(1, ok, 7, 1)).Errore);
    }
}
