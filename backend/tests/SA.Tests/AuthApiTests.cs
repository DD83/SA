using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SA.Application.Auth;

namespace SA.Tests;

public class AuthApiTests(AuthApiTests.Factory factory) : IClassFixture<AuthApiTests.Factory>
{
    public sealed class Factory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.ConfigureServices(s => s.Replace(ServiceDescriptor.Scoped<ILoginRepository, FakeLoginRepository>()));
        }
    }

    private sealed record LoginResponse(string Token, DateTimeOffset ExpiresAt, bool Benvenuto, UserDto User);
    private sealed record UserDto(string UserName, string Nome, string Cognome, string CodRuolo, string Ruolo, int IdUtenteCommittente, bool Interno);

    [Fact]
    public async Task Login_valido_restituisce_token_utilizzabile()
    {
        var client = factory.CreateClient();

        var res = await client.PostAsJsonAsync("/api/auth/login",
            new { userName = FakeLoginRepository.ValidUser, password = FakeLoginRepository.ValidPassword });
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        var body = await res.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.False(string.IsNullOrEmpty(body!.Token));
        Assert.Equal("Rossi", body.User.Cognome);

        var req = new HttpRequestMessage(HttpMethod.Get, "/api/auth/me");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", body.Token);
        var me = await client.SendAsync(req);
        Assert.Equal(HttpStatusCode.OK, me.StatusCode);
        var user = await me.Content.ReadFromJsonAsync<UserDto>();
        Assert.Equal("mario", user!.UserName);
        Assert.Equal("Amministratore", user.Ruolo);
        Assert.Equal(11, user.IdUtenteCommittente);
        Assert.True(user.Interno);
    }

    [Fact]
    public async Task Login_errato_restituisce_401()
    {
        var res = await factory.CreateClient().PostAsJsonAsync("/api/auth/login", new { userName = "mario", password = "no" });
        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    [Fact]
    public async Task Me_senza_token_restituisce_401()
    {
        var res = await factory.CreateClient().GetAsync("/api/auth/me");
        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    [Fact]
    public async Task Me_con_token_falsificato_restituisce_401()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "eyJhbGciOiJIUzI1NiJ9.eyJzdWIiOiJ4In0.abc");
        var res = await client.GetAsync("/api/auth/me");
        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    [Theory]
    [InlineData("/api/interventi/notifiche")]
    [InlineData("/api/interventi/notifiche/conteggio")]
    public async Task Api_interventi_richiede_login(string url)
    {
        var res = await factory.CreateClient().GetAsync(url);
        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    [Fact]
    public async Task Health_risponde()
    {
        var res = await factory.CreateClient().GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
    }
}
