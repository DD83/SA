using SA.Application.Common;

namespace SA.Application.InterventiAperti;

/// <summary>Un CLO chiamato su una pratica (vista VistaFornitoriPratiche, tipo fornitore 1).</summary>
public sealed record CloIntervento
{
    public int IdPratica { get; init; }
    public string? Nominativo { get; init; }
    public DateTime? DataChiamata { get; init; }
    public DateTime? DataArrivo { get; init; }
    public bool InRitardo { get; init; }
}

/// <summary>Una riga di Ricerche/COInterventiAperti.aspx (stored procedure pRicercaCOAperti, parte "sversamento").</summary>
public sealed record InterventoAperto
{
    public int Id { get; init; }
    public string? Numero { get; init; }
    public DateTime? DataCreazione { get; init; }
    public string? Gestore { get; init; }
    public string? Comune { get; init; }
    public string? Circoscrizione { get; init; }
    public string? Stato { get; init; }
    public int QtaVeicoli { get; init; }
    public int QtaFoto { get; init; }
    public string? TipoIntervento { get; init; }
    public IReadOnlyList<CloIntervento> Clo { get; init; } = [];
}

public interface IInterventiApertiRepository
{
    /// <summary>Pratiche di sversamento aperte negli ultimi 5 giorni, come pRicercaCOAperti.</summary>
    Task<IReadOnlyList<InterventoAperto>> ApertiAsync(CancellationToken ct);
    Task<IReadOnlyList<CloIntervento>> CloAsync(IReadOnlyCollection<int> idPratiche, CancellationToken ct);
}

public sealed class InterventiApertiService(IInterventiApertiRepository repo, IOrologio orologio)
{
    public async Task<IReadOnlyList<InterventoAperto>> ApertiAsync(CancellationToken ct = default)
    {
        var aperti = await repo.ApertiAsync(ct);
        if (aperti.Count == 0) return aperti;
        var ora = orologio.OraLocale();
        var clo = (await repo.CloAsync(aperti.Select(a => a.Id).ToList(), ct))
            .Select(c => c with
            {
                // Come la vecchia pagina: in rosso se chiamato da almeno 30 minuti e non ancora arrivato.
                InRitardo = c.DataChiamata is { } ch && c.DataArrivo is null && (ora - ch).TotalMinutes >= CentraleOperativa.CentraleOperativaService.MinutiRitardo,
            })
            .ToLookup(c => c.IdPratica);
        return aperti.Select(a => a with { Clo = clo[a.Id].OrderBy(c => c.DataChiamata).ToList() }).ToList();
    }
}
