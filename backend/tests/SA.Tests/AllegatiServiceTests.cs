using SA.Application.Allegati;
using SA.Application.Common;
using SA.Application.Interventi;

namespace SA.Tests;

public class AllegatiServiceTests
{
    private static readonly DateTime Ora = new(2026, 12, 20, 10, 0, 0);

    private sealed class FakeOrologio : IOrologio { public DateTime OraLocale() => Ora; }

    private sealed class FakeInterventi(InterventoClo? i) : IInterventiRepository
    {
        public Task<IReadOnlyList<Notifica>> NotificheDaPrendereAsync(int idUtente, CancellationToken ct) => throw new NotImplementedException();
        public Task<int> ContaNotificheDaPrendereAsync(int idUtente, CancellationToken ct) => throw new NotImplementedException();
        public Task<Notifica?> NotificaAsync(int idNotifica, int idUtente, CancellationToken ct) => throw new NotImplementedException();
        public Task PrendiInCaricoSversamentoAsync(int a, int b, string c, DateTime d, CancellationToken ct) => throw new NotImplementedException();
        public Task AnnullaPresaInCaricoAsync(int idNotifica, CancellationToken ct) => throw new NotImplementedException();
        public Task<InterventoClo?> InterventoCloAsync(string protocollo, int idUtente, CancellationToken ct) => Task.FromResult(i);
        public Task RegistraTappaAsync(TappaIntervento t, int a, int b, DateTime q, Posizione? p, int u, DateTime o, CancellationToken ct) => throw new NotImplementedException();
    }

    private sealed class FakeAllegati : IAllegatiRepository
    {
        public string? Registrato;
        public async Task<int> AggiungiAsync(int idDocumento, string chiave, string nomeFile, int idUtente, DateTime ora, Func<int, Task> salvaFile, CancellationToken ct)
        {
            Registrato = $"{idDocumento} {chiave} {nomeFile}";
            await salvaFile(1234);
            return 1234;
        }
    }

    private sealed class FakeArchivio : IArchivioFile
    {
        public string? Salvato;
        public Task SalvaAsync(string nome, Stream contenuto, string contentType, CancellationToken ct)
        { Salvato = $"{nome} {contentType} {contenuto.Length}"; return Task.CompletedTask; }
    }

    private static readonly InterventoClo Mio = new() { IdPratica = 900, DataDocumento = Ora.AddDays(-1), IdIntervento = 7 };

    private static (AllegatiService, FakeAllegati, FakeArchivio) Crea(InterventoClo? i = null)
    {
        var a = new FakeAllegati();
        var f = new FakeArchivio();
        return (new AllegatiService(new FakeInterventi(i ?? Mio), a, f, new FakeOrologio()), a, f);
    }

    private static NuovoAllegato File(string nome, long size = 10, string prot = "PT-1") =>
        new(prot, nome, "application/octet-stream", size, new MemoryStream(new byte[10]));

    [Fact]
    public async Task Foto_valida_salvata_con_nome_uguale_all_id_risorsa()
    {
        var (s, a, f) = Crea();
        var (esito, id) = await s.AggiungiASversamentoAsync(File("C:\\\\foto\\\\IMG_01.JPG"), 10);
        Assert.True(esito.Ok);
        Assert.Equal(1234, id);
        Assert.Equal("900 Allegati Sversamento IMG_01.JPG", a.Registrato);
        Assert.Equal("1234 image/jpeg 10", f.Salvato);
    }

    [Theory]
    [InlineData("virus.exe")]
    [InlineData("senza_estensione")]
    [InlineData("")]
    public async Task Tipo_di_file_non_ammesso(string nome)
    {
        var (s, a, _) = Crea();
        Assert.Equal(TipoErrore.NonValido, (await s.AggiungiASversamentoAsync(File(nome), 10)).Esito.Errore);
        Assert.Null(a.Registrato);
    }

    [Fact]
    public async Task File_troppo_grande_o_vuoto()
    {
        var (s, _, _) = Crea();
        Assert.Equal(TipoErrore.NonValido, (await s.AggiungiASversamentoAsync(File("a.jpg", AllegatiService.DimensioneMassima + 1), 10)).Esito.Errore);
        Assert.Equal(TipoErrore.NonValido, (await s.AggiungiASversamentoAsync(File("a.jpg", 0), 10)).Esito.Errore);
    }

    [Fact]
    public async Task Pratica_non_del_proprio_clo_vietata()
    {
        var (s, a, _) = Crea(new InterventoClo { IdPratica = 900, DataDocumento = Ora, IdIntervento = null });
        Assert.Equal(TipoErrore.NonAutorizzato, (await s.AggiungiASversamentoAsync(File("a.jpg"), 10)).Esito.Errore);
        Assert.Null(a.Registrato);
    }
}
