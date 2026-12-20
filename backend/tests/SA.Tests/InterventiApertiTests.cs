using SA.Application.Common;
using SA.Application.InterventiAperti;

namespace SA.Tests;

public class InterventiApertiServiceTests
{
    private sealed class Orologio : IOrologio { public DateTime OraLocale() => new(2026, 12, 20, 10, 0, 0); }

    private sealed class Repo : IInterventiApertiRepository
    {
        public Task<IReadOnlyList<InterventoAperto>> ApertiAsync(CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<InterventoAperto>>([new() { Id = 1, Numero = "PT-1" }, new() { Id = 2, Numero = "PT-2" }]);

        public Task<IReadOnlyList<CloIntervento>> CloAsync(IReadOnlyCollection<int> idPratiche, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<CloIntervento>>(
            [
                new() { IdPratica = 1, Nominativo = "Rossi", DataChiamata = new(2026, 12, 20, 9, 20, 0) },
                new() { IdPratica = 1, Nominativo = "Silva", DataChiamata = new(2026, 12, 20, 9, 45, 0) },
                new() { IdPratica = 2, Nominativo = "Costa", DataChiamata = new(2026, 12, 20, 8, 0, 0), DataArrivo = new(2026, 12, 20, 8, 20, 0) },
            ]);
    }

    [Fact]
    public async Task Ogni_pratica_ha_i_suoi_clo_e_il_ritardo_dopo_30_minuti()
    {
        var aperti = await new InterventiApertiService(new Repo(), new Orologio()).ApertiAsync();
        var p1 = aperti.Single(a => a.Id == 1);
        Assert.Equal(["Rossi", "Silva"], p1.Clo.Select(c => c.Nominativo));
        Assert.True(p1.Clo[0].InRitardo);     // chiamato 40 minuti fa
        Assert.False(p1.Clo[1].InRitardo);    // 15 minuti fa
        Assert.False(aperti.Single(a => a.Id == 2).Clo.Single().InRitardo); // già arrivato
    }
}
