using SA.Application.Common;
using SA.Application.Interventi;

namespace SA.Tests;

public class InterventiServiceTests
{
    private static readonly DateTime Ora = new(2026, 12, 20, 10, 0, 0);

    private sealed class FakeOrologio : IOrologio { public DateTime OraLocale() => Ora; }

    private sealed class FakeRepo : IInterventiRepository
    {
        public Notifica? Notifica;
        public InterventoClo? Intervento;
        public List<string> Chiamate { get; } = [];

        public Task<IReadOnlyList<Notifica>> NotificheDaPrendereAsync(int idUtente, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<Notifica>>(Notifica is null ? [] : [Notifica]);
        public Task<int> ContaNotificheDaPrendereAsync(int idUtente, CancellationToken ct) => Task.FromResult(Notifica is null ? 0 : 1);
        public Task<Notifica?> NotificaAsync(int idNotifica, int idUtente, CancellationToken ct) =>
            Task.FromResult(Notifica?.IdNotifica == idNotifica ? Notifica : null);
        public Task PrendiInCaricoSversamentoAsync(int idNotifica, int idPratica, string dispositivo, DateTime ora, CancellationToken ct)
        { Chiamate.Add($"presa {idNotifica} {idPratica} {dispositivo} {ora:O}"); return Task.CompletedTask; }
        public Task AnnullaPresaInCaricoAsync(int idNotifica, CancellationToken ct)
        { Chiamate.Add($"annulla {idNotifica}"); return Task.CompletedTask; }
        public Task<InterventoClo?> InterventoCloAsync(string protocollo, int idUtente, CancellationToken ct) => Task.FromResult(Intervento);
        public Task RegistraTappaAsync(TappaIntervento tappa, int idIntervento, int idPratica, DateTime quando, Posizione? posizione, int idUtente, DateTime ora, CancellationToken ct)
        { Chiamate.Add($"{tappa} {idIntervento} {idPratica} {quando:O} {posizione?.Latitudine}"); return Task.CompletedTask; }
    }

    private static (InterventiService, FakeRepo) Crea()
    {
        var repo = new FakeRepo();
        return (new InterventiService(repo, new FakeOrologio()), repo);
    }

    private static Notifica NotificaSv(string? sn = null) => new()
    { IdNotifica = 5, IdOggetto = 900, TipoNotifica = "sversamento", Protocollo = "P1", SnDispositivo = sn };

    [Fact]
    public async Task Presa_in_carico_scrive_dispositivo_e_ora_locale()
    {
        var (s, repo) = Crea();
        repo.Notifica = NotificaSv();
        var esito = await s.PrendiInCaricoAsync(5, 1, " TAB-01 ");
        Assert.True(esito.Ok);
        Assert.Equal($"presa 5 900 TAB-01 {Ora:O}", Assert.Single(repo.Chiamate));
    }

    [Fact]
    public async Task Presa_in_carico_di_notifica_altrui_o_inesistente_da_404()
    {
        var (s, _) = Crea();
        var esito = await s.PrendiInCaricoAsync(5, 1, "TAB");
        Assert.Equal(TipoErrore.NonTrovato, esito.Errore);
    }

    [Fact]
    public async Task Presa_in_carico_gia_presa_da_altro_dispositivo_e_rifiutata()
    {
        var (s, repo) = Crea();
        repo.Notifica = NotificaSv("ALTRO");
        Assert.Equal(TipoErrore.NonValido, (await s.PrendiInCaricoAsync(5, 1, "TAB")).Errore);
        Assert.True((await s.PrendiInCaricoAsync(5, 1, "ALTRO")).Ok);
        Assert.Empty(repo.Chiamate);
    }

    [Fact]
    public async Task Senza_dispositivo_non_valido()
    {
        var (s, repo) = Crea();
        repo.Notifica = NotificaSv();
        Assert.Equal(TipoErrore.NonValido, (await s.PrendiInCaricoAsync(5, 1, "")).Errore);
    }

    [Fact]
    public async Task Arrivo_registrato_con_ora_attuale_se_non_indicata()
    {
        var (s, repo) = Crea();
        repo.Intervento = new() { IdPratica = 900, DataDocumento = Ora.AddDays(-2), IdIntervento = 77 };
        var esito = await s.RegistraAsync(TappaIntervento.Arrivo, "P1", 1, null, new Posizione(38.7, -9.1));
        Assert.True(esito.Ok);
        Assert.Equal($"Arrivo 77 900 {Ora:O} 38.7", Assert.Single(repo.Chiamate));
    }

    [Fact]
    public async Task Pratica_vecchia_di_oltre_30_giorni_non_modificabile()
    {
        var (s, repo) = Crea();
        repo.Intervento = new() { IdPratica = 900, DataDocumento = Ora.AddDays(-31), IdIntervento = 77 };
        Assert.Equal(TipoErrore.NonAutorizzato, (await s.RegistraAsync(TappaIntervento.TermineLavori, "P1", 1, null, null)).Errore);
        Assert.Empty(repo.Chiamate);
    }

    [Fact]
    public async Task Intervento_non_assegnato_al_clo_dell_utente_e_vietato()
    {
        var (s, repo) = Crea();
        repo.Intervento = new() { IdPratica = 900, DataDocumento = Ora, IdIntervento = null };
        Assert.Equal(TipoErrore.NonAutorizzato, (await s.RegistraAsync(TappaIntervento.Arrivo, "P1", 1, null, null)).Errore);
    }

    [Theory]
    [InlineData(91, 0)]
    [InlineData(0, 181)]
    public async Task Coordinate_fuori_range_rifiutate(double lat, double lng)
    {
        var (s, repo) = Crea();
        repo.Intervento = new() { IdPratica = 900, DataDocumento = Ora, IdIntervento = 1 };
        Assert.Equal(TipoErrore.NonValido, (await s.RegistraAsync(TappaIntervento.Arrivo, "P1", 1, null, new Posizione(lat, lng))).Errore);
    }
}
