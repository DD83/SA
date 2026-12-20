using SA.Application.Auth;

namespace SA.Tests;

public class AuthServiceTests
{
    [Theory]
    [InlineData(null, "pwd")]
    [InlineData("", "pwd")]
    [InlineData("   ", "pwd")]
    [InlineData("mario", null)]
    [InlineData("mario", "")]
    public async Task Credenziali_vuote_non_interrogano_il_database(string? user, string? pwd)
    {
        var repo = new FakeLoginRepository();
        var result = await new AuthService(repo).AuthenticateAsync(user, pwd, null);
        Assert.Null(result);
        Assert.Equal(0, repo.Calls);
    }

    [Fact]
    public async Task Campi_troppo_lunghi_vengono_rifiutati()
    {
        var repo = new FakeLoginRepository();
        var result = await new AuthService(repo).AuthenticateAsync(new string('a', 300), "pwd", null);
        Assert.Null(result);
        Assert.Equal(0, repo.Calls);
    }

    [Fact]
    public async Task Username_viene_ripulito_e_committente_default_zero()
    {
        var repo = new FakeLoginRepository();
        var result = await new AuthService(repo).AuthenticateAsync("  mario  ", FakeLoginRepository.ValidPassword, null);
        Assert.NotNull(result);
        Assert.Equal("mario", repo.LastUser);
        Assert.Equal(0, repo.LastCommittente);
    }

    [Fact]
    public async Task Password_errata_restituisce_null()
    {
        var result = await new AuthService(new FakeLoginRepository()).AuthenticateAsync("mario", "sbagliata", 3);
        Assert.Null(result);
    }
}
