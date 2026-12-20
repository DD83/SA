using SA.Application.Common;
using SA.Application.Funzioni;
using SA.Application.Strade;

namespace SA.Tests;

[Collection("FunzioniFake")]
public class StradeServiceTests
{
    private sealed class FakeRepo : IStradeRepository
    {
        public bool? Autostrade;
        public DatiStrada? Aggiornati;

        public Task<ElencoStrade> CercaAsync(bool autostrade, string? testo, int pagina, int dimensione, CancellationToken ct)
        { Autostrade = autostrade; return Task.FromResult(new ElencoStrade([], 0, pagina, dimensione)); }

        public Task<SchedaStrada?> LeggiAsync(int id, CancellationToken ct) => Task.FromResult(id switch
        {
            1 => new SchedaStrada { Id = 1, NomeStrada = "Autoestrada do Norte", CodiceTipoStrada = "A" },
            2 => new SchedaStrada { Id = 2, NomeStrada = "Marginal", CodiceTipoStrada = "N" },
            _ => (SchedaStrada?)null,
        });

        public Task<bool> AggiornaAsync(int id, DatiStrada dati, CancellationToken ct) { Aggiornati = dati; return Task.FromResult(true); }
    }

    private static FunzioneUtente F(int id, int? padre, string cod, bool vis = true, bool mod = false) =>
        new() { Id = id, IdPadre = padre, Codice = cod, Nome = cod, Visualizza = vis, Modifica = mod, Visibile = true };

    private static (StradeService, FakeRepo) Crea(params FunzioneUtente[] funzioni)
    {
        FakeFunzioniRepository.Funzioni = [.. funzioni];
        var repo = new FakeRepo();
        return (new StradeService(repo, new FunzioniService(new FakeFunzioniRepository())), repo);
    }

    [Fact]
    public async Task Autostrade_e_strade_hanno_permessi_ed_elenchi_separati()
    {
        var (s, repo) = Crea(F(1, null, "AutoStrada"));
        Assert.Equal(["autostrade"], (await s.TipiAsync(7, 1)).Select(t => t.Codice));
        Assert.True((await s.CercaAsync("autostrade", null, 1, 50, 7, 1)).Ok);
        Assert.True(repo.Autostrade);
        Assert.Equal(TipoErrore.NonAutorizzato, (await s.CercaAsync("strade", null, 1, 50, 7, 1)).Errore);
        Assert.True((await s.LeggiAsync("autostrade", 1, 7, 1)).Ok);
        Assert.Equal(TipoErrore.NonTrovato, (await s.LeggiAsync("autostrade", 2, 7, 1)).Errore);
    }

    [Fact]
    public async Task Modifica_con_permesso_della_funzione_figlia_e_nome_obbligatorio()
    {
        var (s, repo) = Crea(F(1, null, "Strada"), F(2, 1, "ModStrada", mod: true));
        Assert.Equal(TipoErrore.NonValido, (await s.AggiornaAsync("strade", 2, new DatiStrada("  ", "N6"), 7, 1)).Errore);
        Assert.True((await s.AggiornaAsync("strade", 2, new DatiStrada(" Marginal ", " "), 7, 1)).Ok);
        Assert.Equal(new DatiStrada("Marginal", null), repo.Aggiornati);
        Assert.Equal(TipoErrore.NonTrovato, (await s.AggiornaAsync("strade", 1, new DatiStrada("X", null), 7, 1)).Errore);

        var (s2, _) = Crea(F(1, null, "Strada"));
        Assert.Equal(TipoErrore.NonAutorizzato, (await s2.AggiornaAsync("strade", 2, new DatiStrada("X", null), 7, 1)).Errore);
    }

    [Fact]
    public void Il_menu_porta_strade_e_autostrade_alla_nuova_pagina()
    {
        Assert.Equal("/strade/autostrade", FunzioniService.Percorso(F(1, null, "AutoStrada") with { LinkUrl = "Ricerche/ListeDinamiche.aspx" }));
        Assert.Equal("/strade/strade", FunzioniService.Percorso(F(1, null, "Strada") with { LinkUrl = "Ricerche/ListeDinamiche.aspx" }));
    }
}
