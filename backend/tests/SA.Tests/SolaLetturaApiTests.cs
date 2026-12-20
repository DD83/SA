using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SA.Application.Auth;

namespace SA.Tests;

public class SolaLetturaApiTests(SolaLetturaApiTests.Factory factory) : IClassFixture<SolaLetturaApiTests.Factory>
{
    public sealed class Factory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.UseSetting("Sa:SolaLettura", "true");
            builder.ConfigureServices(s => s.Replace(ServiceDescriptor.Scoped<ILoginRepository, FakeLoginRepository>()));
        }
    }

    private sealed record LoginResponse(string Token);

    private async Task<HttpClient> ClientConLogin()
    {
        var client = factory.CreateClient();
        var res = await client.PostAsJsonAsync("/api/auth/login",
            new { userName = FakeLoginRepository.ValidUser, password = FakeLoginRepository.ValidPassword });
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        Assert.Equal("true", res.Headers.GetValues("X-SA-Sola-Lettura").Single());
        var body = await res.Content.ReadFromJsonAsync<LoginResponse>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", body!.Token);
        return client;
    }

    [Fact]
    public async Task Login_e_letture_funzionano()
    {
        var client = await ClientConLogin();
        var me = await client.GetAsync("/api/auth/me");
        Assert.Equal(HttpStatusCode.OK, me.StatusCode);
    }

    [Theory]
    [InlineData("POST", "/api/interventi/notifiche/1/presa-in-carico")]
    [InlineData("DELETE", "/api/interventi/notifiche/1/presa-in-carico")]
    [InlineData("POST", "/api/interventi/arrivo")]
    [InlineData("POST", "/api/interventi/termine-lavori")]
    [InlineData("POST", "/api/allegati/sversamento")]
    [InlineData("PUT", "/api/qualsiasi")]
    [InlineData("PATCH", "/api/qualsiasi")]
    public async Task Le_scritture_sono_bloccate(string metodo, string url)
    {
        var client = await ClientConLogin();
        var res = await client.SendAsync(new HttpRequestMessage(new HttpMethod(metodo), url)
        {
            Content = JsonContent.Create(new { }),
        });
        Assert.Equal(HttpStatusCode.Forbidden, res.StatusCode);
        Assert.Contains("sola lettura", await res.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Senza_impostazione_manca_l_header()
    {
        using var normale = new AuthApiTests.Factory();
        var res = await normale.CreateClient().GetAsync("/health");
        Assert.False(res.Headers.Contains("X-SA-Sola-Lettura"));
    }
}
