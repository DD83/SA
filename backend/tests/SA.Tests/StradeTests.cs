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
            1 => new SchedaStrada { Id = 1, NomeStrada = "Autoestrada do Norte", CodiceTipoStrada = "A", Tratte = [new() { Id = 10 }, new() { Id = 11 }] },
            2 => new SchedaStrada { Id = 2, NomeStrada = "Marginal", CodiceTipoStrada = "N" },
            _ => (SchedaStrada?)null,
        });

        public Task<bool> AggiornaAsync(int id, DatiStrada dati, CancellationToken ct) { Aggiornati = dati; return Task.FromResult(true); }

        public TrattaDb? Tratta;
        public (int Tipo, string Nome, TrattaDb? Tratta)? NuovaStrada;
        public bool Usata;
        public int? Eliminata;
        public Task<IReadOnlyList<TipoStradaDto>> TipiStradaAsync(CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<TipoStradaDto>>([new(1, "A", "Autoestrada"), new(2, "N", "Nacional")]);
        public Task<int> InserisciStradaAsync(int idTipoStrada, string nome, string? numero, TrattaDb? primaTratta, CancellationToken ct)
        { NuovaStrada = (idTipoStrada, nome, primaTratta); return Task.FromResult(50); }
        public Task<int> InserisciTrattaAsync(int idStrada, TrattaDb tratta, CancellationToken ct) { Tratta = tratta; return Task.FromResult(500); }
        public Task<bool> AggiornaTrattaAsync(int idStrada, int idTratta, TrattaDb tratta, CancellationToken ct) { Tratta = tratta; return Task.FromResult(true); }
        public Task<bool> TrattaUsataAsync(int idTratta, CancellationToken ct) => Task.FromResult(Usata);
        public Task EliminaTrattaAsync(int idStrada, int idTratta, CancellationToken ct) { Eliminata = idTratta; return Task.CompletedTask; }
        public Task<bool> ComuneEsisteAsync(int idComune, CancellationToken ct) => Task.FromResult(idComune == 100);
        public Task<IReadOnlyList<VoceGeo>> CircoscrizioniAsync(int idComune, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<VoceGeo>>(idComune == 100 ? [new(9, "Belém")] : []);
        public Task<IReadOnlyList<GestoreTratta>> CercaGestoriAsync(string? testo, IReadOnlyList<int>? ids, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<GestoreTratta>>(ids is null ? [new(3, "Rossi", "CLO")] : ids.Where(i => i == 3).Select(i => new GestoreTratta(i, "Rossi", "CLO")).ToList());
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

    [Fact]
    public async Task Tratte_validate_in_km_e_salvate_in_metri()
    {
        var (s, repo) = Crea(F(1, null, "AutoStrada", mod: true));
        var errato = await s.SalvaTrattaAsync("autostrade", 1, null, new DatiTratta { Denominazione = " ", DalKm = 10, AlKm = 5, IdComune = 7, IdCircoscrizione = 9, Gestori = [4] }, 7, 1);
        Assert.Equal(TipoErrore.NonValido, errato.Errore);
        Assert.Contains("ltl_Tratta", errato.Messaggio);
        Assert.Contains("km finale", errato.Messaggio);
        Assert.Contains("ltl_Comune", errato.Messaggio);
        Assert.Contains("Gestore", errato.Messaggio);

        var ok = await s.SalvaTrattaAsync("autostrade", 1, null, new DatiTratta { Denominazione = " Lisboa - Sacavém ", DalKm = 0.5m, AlKm = 12.345m, IdComune = 100, IdCircoscrizione = 9, Gestori = [3, 3] }, 7, 1);
        Assert.Equal(500, ok.Valore);
        Assert.Equal(("Lisboa - Sacavém", (int?)500, (int?)12345, (int?)100, (int?)9), (repo.Tratta!.Denominazione, repo.Tratta.Dal, repo.Tratta.Al, repo.Tratta.IdComune, repo.Tratta.IdCircoscrizione));
        Assert.Equal([3], repo.Tratta!.Gestori);
        Assert.Equal(TipoErrore.NonTrovato, (await s.SalvaTrattaAsync("autostrade", 1, 99, new DatiTratta { Denominazione = "x" }, 7, 1)).Errore);
    }

    [Fact]
    public async Task Tratta_usata_da_pratiche_non_si_elimina()
    {
        var (s, repo) = Crea(F(1, null, "AutoStrada", mod: true));
        repo.Usata = true;
        Assert.Equal(TipoErrore.NonValido, (await s.EliminaTrattaAsync("autostrade", 1, 10, 7, 1)).Errore);
        repo.Usata = false;
        Assert.True((await s.EliminaTrattaAsync("autostrade", 1, 10, 7, 1)).Ok);
        Assert.Equal(10, repo.Eliminata);
    }

    [Fact]
    public async Task Nuova_strada_con_la_sua_tratta()
    {
        var (s, repo) = Crea(F(1, null, "Strada", mod: true), F(2, null, "AutoStrada", mod: true));
        Assert.Equal(TipoErrore.NonValido, (await s.NuovaAsync("strade", new NuovaStrada("Marginal", null, 1, null), 7, 1)).Errore); // tipo A non ammesso
        Assert.Equal(50, (await s.NuovaAsync("strade", new NuovaStrada(" Marginal ", "N6", 2, new DatiTratta { IdComune = 100 }), 7, 1)).Valore);
        Assert.Equal(2, repo.NuovaStrada!.Value.Tipo);
        Assert.Equal("Marginal", repo.NuovaStrada.Value.Tratta!.Denominazione);
        Assert.Equal(TipoErrore.NonValido, (await s.NuovaAsync("autostrade", new NuovaStrada("A5", null, null, null), 7, 1)).Errore); // serve la prima tratta
        Assert.True((await s.NuovaAsync("autostrade", new NuovaStrada("Autoestrada da Costa", "A5", null, new DatiTratta { Denominazione = "Lisboa - Cascais" }), 7, 1)).Ok);
        Assert.Equal(1, repo.NuovaStrada!.Value.Tipo);
    }
}
