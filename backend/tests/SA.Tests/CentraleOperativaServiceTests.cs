using SA.Application.CentraleOperativa;
using SA.Application.Common;

namespace SA.Tests;

public class CentraleOperativaServiceTests
{
    private static readonly DateTime Ora = new(2026, 12, 20, 10, 0, 0);

    private sealed class FakeOrologio : IOrologio { public DateTime OraLocale() => Ora; }

    private sealed class FakeRepo(params PraticaCentrale[] righe) : ICentraleOperativaRepository
    {
        public FiltriCentrale? Filtri;
        public Task<IReadOnlyList<PraticaCentrale>> CercaAsync(FiltriCentrale filtri, int massimo, CancellationToken ct)
        { Filtri = filtri; return Task.FromResult<IReadOnlyList<PraticaCentrale>>(righe); }
    }

    [Fact]
    public async Task Segna_in_ritardo_il_clo_chiamato_da_30_minuti_e_non_arrivato()
    {
        var repo = new FakeRepo(
            new PraticaCentrale { IdPratica = 1, DataChiamata = Ora.AddMinutes(-30) },
            new PraticaCentrale { IdPratica = 2, DataChiamata = Ora.AddMinutes(-29) },
            new PraticaCentrale { IdPratica = 3, DataChiamata = Ora.AddHours(-2), DataArrivo = Ora.AddHours(-1) },
            new PraticaCentrale { IdPratica = 4 });
        var r = await new CentraleOperativaService(repo, new FakeOrologio()).CercaAsync(new FiltriCentrale());
        Assert.Equal([true, false, false, false], r.Select(x => x.InRitardo));
    }

    [Fact]
    public async Task Filtri_vuoti_diventano_null_e_vengono_ripuliti()
    {
        var repo = new FakeRepo();
        await new CentraleOperativaService(repo, new FakeOrologio()).CercaAsync(new FiltriCentrale { Numero = "  ", Comune = " Lisboa " });
        Assert.Null(repo.Filtri!.Numero);
        Assert.Equal("Lisboa", repo.Filtri.Comune);
    }
}
