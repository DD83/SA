using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SA.Application.Common;
using SA.Application.Fornitori;
using SA.Application.Funzioni;

namespace SA.Tests;

[Collection("FunzioniFake")]
public class FornitoriServiceTests
{
    private sealed class Orologio : IOrologio { public DateTime OraLocale() => new(2026, 12, 20, 22, 0, 0); }

    private sealed class FakeRepo : IFornitoriRepository
    {
        public IReadOnlyList<string>? CodiciCercati;
        public FiltriFornitori? Filtri;
        public DatiModificabiliFornitore? Aggiornati;

        public Task<ElencoFornitori> CercaAsync(IReadOnlyList<string> codiciTipo, FiltriFornitori filtri, CancellationToken ct)
        { CodiciCercati = codiciTipo; Filtri = filtri; return Task.FromResult(new ElencoFornitori([], 0, filtri.Pagina, filtri.Dimensione)); }

        public Task<SchedaFornitore?> LeggiAsync(int id, CancellationToken ct) => Task.FromResult(id switch
        {
            1 => new SchedaFornitore { Id = 1, CodiceTipoFornitore = "CLO", Nominativo = "Carro attrezzi Rossi" },
            2 => new SchedaFornitore { Id = 2, CodiceTipoFornitore = "Per", Nominativo = "Perito Bianchi" },
            _ => (SchedaFornitore?)null,
        });

        public Task<bool> AggiornaAsync(int id, DatiModificabiliFornitore dati, int idUtente, DateTime ora, CancellationToken ct)
        { Aggiornati = dati; return Task.FromResult(true); }
    }

    private static FunzioneUtente F(int id, int? padre, string cod, bool vis = true, bool mod = false) =>
        new() { Id = id, IdPadre = padre, Codice = cod, Nome = cod, Visualizza = vis, Modifica = mod, Visibile = true };

    private static (FornitoriService, FakeRepo) Crea(params FunzioneUtente[] funzioni)
    {
        FakeFunzioniRepository.Funzioni = [.. funzioni];
        var repo = new FakeRepo();
        return (new FornitoriService(repo, new FunzioniService(new FakeFunzioniRepository()), new Orologio()), repo);
    }

    [Fact]
    public async Task Tipi_solo_con_visualizza()
    {
        var (s, _) = Crea(F(1, null, "CLO", mod: true), F(2, null, "Perito", vis: false), F(3, null, "Corpo"));
        var tipi = await s.TipiAsync(7, 1);
        Assert.Equal(["clo", "corpo"], tipi.Select(t => t.Codice));
        Assert.True(tipi[0].Modifica);
        Assert.False(tipi[1].Modifica);
    }

    [Fact]
    public async Task Ricerca_filtra_per_i_codici_del_tipo_e_pulisce_i_filtri()
    {
        var (s, repo) = Crea(F(1, null, "Corpo"));
        var r = await s.CercaAsync("corpo", new FiltriFornitori { Denominazione = "  vigili ", Comune = " ", Pagina = 0, Dimensione = 5000 }, 7, 1);
        Assert.True(r.Ok);
        Assert.Contains("VVFF", repo.CodiciCercati!);
        Assert.Equal("vigili", repo.Filtri!.Denominazione);
        Assert.Null(repo.Filtri.Comune);
        Assert.Equal(1, repo.Filtri.Pagina);
        Assert.Equal(200, repo.Filtri.Dimensione);
        Assert.True(repo.Filtri.Abilitato);

        Assert.Equal(TipoErrore.NonAutorizzato, (await s.CercaAsync("perito", new(), 7, 1)).Errore);
        Assert.Equal(TipoErrore.NonTrovato, (await s.CercaAsync("boh", new(), 7, 1)).Errore);
    }

    [Fact]
    public async Task Un_fornitore_si_apre_solo_dal_suo_tipo()
    {
        var (s, _) = Crea(F(1, null, "CLO"), F(2, null, "Perito"));
        Assert.True((await s.LeggiAsync("clo", 1, 7, 1)).Ok);
        Assert.Equal(TipoErrore.NonTrovato, (await s.LeggiAsync("clo", 2, 7, 1)).Errore);
        Assert.Equal(TipoErrore.NonTrovato, (await s.LeggiAsync("clo", 99, 7, 1)).Errore);
    }

    [Fact]
    public async Task Modifica_richiede_il_permesso_e_date_coerenti()
    {
        var (s, repo) = Crea(F(1, null, "CLO"), F(2, 1, "ModCLO", mod: true), F(3, null, "Perito"));
        var dati = new DatiModificabiliFornitore { Abilitato = true, Iban = " IT60 X054 2811 1010 0000 0123 456 ", Note = "  " };

        Assert.Equal(TipoErrore.NonAutorizzato, (await s.AggiornaAsync("perito", 2, dati, 7, 1)).Errore);

        Assert.True((await s.AggiornaAsync("clo", 1, dati, 7, 1)).Ok);
        Assert.Equal("IT60X0542811101000000123456", repo.Aggiornati!.Iban);
        Assert.Null(repo.Aggiornati.Note);

        var sbagliate = dati with { DataInizioAttivita = new(2026, 5, 1), DataFineAttivita = new(2026, 1, 1) };
        Assert.Equal(TipoErrore.NonValido, (await s.AggiornaAsync("clo", 1, sbagliate, 7, 1)).Errore);
    }

    [Fact]
    public void Il_menu_porta_i_fornitori_alla_nuova_pagina()
    {
        Assert.Equal("/fornitori/clo", FunzioniService.Percorso(F(1, null, "CLO") with { LinkUrl = "OggettiAnagrafica/Fornitori.aspx" }));
        Assert.Equal("/fornitori/perito", FunzioniService.Percorso(F(1, null, "Perito") with { LinkUrl = "Ricerche/ListeDinamiche.aspx?CodFun=Perito" }));
    }
}

[Collection("FunzioniFake")]
public class FornitoriApiTests(FornitoriApiTests.Factory factory) : IClassFixture<FornitoriApiTests.Factory>
{
    public sealed class Factory : Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactory<Program>
    {
        public static FiltriFornitori? Ultimi;

        protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.ConfigureServices(s =>
            {
                s.Replace(ServiceDescriptor.Scoped<SA.Application.Auth.ILoginRepository, FakeLoginRepository>());
                s.Replace(ServiceDescriptor.Scoped<IFunzioniRepository, FakeFunzioniRepository>());
                s.Replace(ServiceDescriptor.Scoped<IFornitoriRepository, Repo>());
            });
        }

        private sealed class Repo : IFornitoriRepository
        {
            public Task<ElencoFornitori> CercaAsync(IReadOnlyList<string> codiciTipo, FiltriFornitori filtri, CancellationToken ct)
            { Ultimi = filtri; return Task.FromResult(new ElencoFornitori([], 0, 1, 50)); }
            public Task<SchedaFornitore?> LeggiAsync(int id, CancellationToken ct) => Task.FromResult<SchedaFornitore?>(null);
            public Task<bool> AggiornaAsync(int id, DatiModificabiliFornitore dati, int idUtente, DateTime ora, CancellationToken ct) => Task.FromResult(true);
        }
    }

    private sealed record Login(string Token);

    [Fact]
    public async Task Filtro_abilitato_vuoto_vuol_dire_tutti()
    {
        var c = factory.CreateClient();
        var res = await c.PostAsJsonAsync("/api/auth/login",
            new { userName = FakeLoginRepository.ValidUser, password = FakeLoginRepository.ValidPassword });
        c.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", (await res.Content.ReadFromJsonAsync<Login>())!.Token);
        FakeFunzioniRepository.Funzioni = [new() { Id = 1, Codice = "CLO", Nome = "CLO", Visualizza = true, Visibile = true }];

        Assert.Equal(HttpStatusCode.OK, (await c.GetAsync("/api/fornitori/clo")).StatusCode);
        Assert.True(Factory.Ultimi!.Abilitato);
        await c.GetAsync("/api/fornitori/clo?abilitato=false&comune=Lis");
        Assert.False(Factory.Ultimi!.Abilitato);
        Assert.Equal("Lis", Factory.Ultimi.Comune);
        await c.GetAsync("/api/fornitori/clo?abilitato=");
        Assert.Null(Factory.Ultimi!.Abilitato);
        Assert.Equal(HttpStatusCode.NotFound, (await c.GetAsync("/api/fornitori/clo/5")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await c.GetAsync("/api/fornitori/perito")).StatusCode);
    }
}
