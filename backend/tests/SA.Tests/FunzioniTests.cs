using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SA.Application.Auth;
using SA.Application.CentraleOperativa;
using SA.Application.Funzioni;

namespace SA.Tests;

internal sealed class FakeFunzioniRepository : IFunzioniRepository
{
    public static List<FunzioneUtente> Funzioni { get; set; } = [];

    public static FunzioneUtente F(int id, int? padre, string cod, string nome, string? url = null, int ordine = 0,
        bool visibile = true, bool visualizza = true) =>
        new() { Id = id, IdPadre = padre, Codice = cod, Nome = nome, LinkUrl = url, Ordine = ordine, Visibile = visibile, Visualizza = visualizza };

    public Task<PermessiUtente> PerUtenteAsync(int idUtente, int idCommittente, CancellationToken ct) =>
        Task.FromResult(new PermessiUtente(1, Funzioni));
}

[Collection("FunzioniFake")]
public class FunzioniServiceTests
{
    private static readonly List<FunzioneUtente> Esempio =
    [
        FakeFunzioniRepository.F(10, 1, "Home", "Home", "blank.aspx", 1),
        FakeFunzioniRepository.F(20, 1, "Ricerche", " Ricerche ", null, 2),
        FakeFunzioniRepository.F(21, 20, "CentrOp", "Centrale Operativa", "Ricerche/CentraleOperativa.aspx?x=1", 2),
        FakeFunzioniRepository.F(22, 20, "RicPrat", "Ricerca pratiche", "Ricerche/RicercaPratiche.aspx", 1),
        FakeFunzioniRepository.F(23, 20, "Nascosta", "Senza permesso", "Ricerche/Altro.aspx", 3, visualizza: false),
        FakeFunzioniRepository.F(30, 1, "Invisibile", "Non nel menu", "Funzioni/X.aspx", 0, visibile: false),
    ];

    [Fact]
    public async Task Menu_come_il_vecchio_masterpage()
    {
        FakeFunzioniRepository.Funzioni = Esempio;
        var menu = await new FunzioniService(new FakeFunzioniRepository()).MenuAsync(7, 1);

        Assert.Equal(["Home", "Ricerche"], menu.Voci.Select(v => v.Nome));
        Assert.Equal("/", menu.Voci[0].Percorso);
        var ricerche = menu.Voci[1].Voci;
        Assert.Equal(["Ricerca pratiche", "Centrale Operativa"], ricerche.Select(v => v.Nome));
        Assert.Equal("/centrale-operativa", ricerche[1].Percorso);
        Assert.Equal("CentraleOperativa.aspx", ricerche[1].PaginaLegacy);
        Assert.Null(ricerche[0].Percorso);
        Assert.Equal(["/", "/centrale-operativa"], menu.Percorsi);
    }

    [Theory]
    [InlineData("CentraleOperativa.aspx", true)]
    [InlineData("centraleoperativa.ASPX", true)]
    [InlineData("Altro.aspx", false)]
    [InlineData("X.aspx", true)]
    public async Task Permesso_per_pagina(string pagina, bool atteso)
    {
        FakeFunzioniRepository.Funzioni = Esempio;
        Assert.Equal(atteso, await new FunzioniService(new FakeFunzioniRepository()).PuoVisualizzareAsync(7, 1, pagina));
    }

    [Theory]
    [InlineData("~/Ricerche/CentraleOperativa.aspx?CodFun=a", "CentraleOperativa.aspx")]
    [InlineData("Ricerche\\Pagina.aspx", "Pagina.aspx")]
    [InlineData("  ", null)]
    [InlineData(null, null)]
    public void Nome_pagina(string? url, string? atteso) => Assert.Equal(atteso, FunzioniService.NomePagina(url));
}

[Collection("FunzioniFake")]
public class PermessiApiTests(PermessiApiTests.Factory factory) : IClassFixture<PermessiApiTests.Factory>
{
    public sealed class Factory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.ConfigureServices(s =>
            {
                s.Replace(ServiceDescriptor.Scoped<ILoginRepository, FakeLoginRepository>());
                s.Replace(ServiceDescriptor.Scoped<IFunzioniRepository, FakeFunzioniRepository>());
                s.Replace(ServiceDescriptor.Scoped<ICentraleOperativaRepository, VuotoCentrale>());
            });
        }
    }

    private sealed class VuotoCentrale : ICentraleOperativaRepository
    {
        public Task<IReadOnlyList<PraticaCentrale>> CercaAsync(FiltriCentrale filtri, int massimo, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<PraticaCentrale>>([]);
    }

    private sealed record Login(string Token);

    private async Task<HttpClient> Client()
    {
        var c = factory.CreateClient();
        var res = await c.PostAsJsonAsync("/api/auth/login",
            new { userName = FakeLoginRepository.ValidUser, password = FakeLoginRepository.ValidPassword });
        c.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", (await res.Content.ReadFromJsonAsync<Login>())!.Token);
        return c;
    }

    [Fact]
    public async Task Centrale_dipende_dalle_funzioni_del_ruolo()
    {
        var c = await Client();

        FakeFunzioniRepository.Funzioni = [FakeFunzioniRepository.F(10, 1, "Home", "Home", "blank.aspx")];
        Assert.Equal(HttpStatusCode.Forbidden, (await c.GetAsync("/api/centrale-operativa/pratiche")).StatusCode);

        FakeFunzioniRepository.Funzioni = [FakeFunzioniRepository.F(21, 1, "CO", "Centrale", "Ricerche/CentraleOperativa.aspx")];
        Assert.Equal(HttpStatusCode.OK, (await c.GetAsync("/api/centrale-operativa/pratiche")).StatusCode);

        var menu = await c.GetFromJsonAsync<MenuUtente>("/api/menu");
        Assert.Equal("/centrale-operativa", Assert.Single(menu!.Voci).Percorso);
    }
}

[CollectionDefinition("FunzioniFake", DisableParallelization = true)]
public class FunzioniFakeCollection;
