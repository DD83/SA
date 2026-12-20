using SA.Application.Common;

namespace SA.Application.CentraleOperativa;

public enum StatoRicerca
{
    Aperte,
    Chiuse,
    Tutte,
}

public sealed record FiltriCentrale
{
    public StatoRicerca Stato { get; init; } = StatoRicerca.Aperte;
    public string? Numero { get; init; }
    public string? Comune { get; init; }
    public string? Provincia { get; init; }
    public string? Regione { get; init; }
    public string? Clo { get; init; }
}

/// <summary>Una riga della Centrale Operativa (vecchia Ricerche/CentraleOperativa.aspx).</summary>
public sealed record PraticaCentrale
{
    public int IdPratica { get; init; }
    public string Numero { get; init; } = "";
    public DateTime? DataCreazione { get; init; }
    public DateTime? DataChiusura { get; init; }
    public string? Gestore { get; init; }
    public string? Comune { get; init; }
    public string? Circoscrizione { get; init; }
    public string? Stato { get; init; }
    public int QtaVeicoli { get; init; }
    public string? Clo { get; init; }
    public DateTime? DataChiamata { get; init; }
    public DateTime? DataArrivo { get; init; }

    /// <summary>Come la vecchia pagina: CLO chiamato da almeno 30 minuti e non ancora arrivato (riga in rosso).</summary>
    public bool InRitardo { get; init; }
}

public interface ICentraleOperativaRepository
{
    Task<IReadOnlyList<PraticaCentrale>> CercaAsync(FiltriCentrale filtri, int massimo, CancellationToken ct);
}

public sealed class CentraleOperativaService(ICentraleOperativaRepository repo, IOrologio orologio)
{
    public const int MinutiRitardo = 30;
    public const int MassimoRighe = 500;

    public async Task<IReadOnlyList<PraticaCentrale>> CercaAsync(FiltriCentrale filtri, CancellationToken ct = default)
    {
        static string? Pulisci(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim()[..Math.Min(s.Trim().Length, 100)];
        var f = filtri with
        {
            Numero = Pulisci(filtri.Numero),
            Comune = Pulisci(filtri.Comune),
            Provincia = Pulisci(filtri.Provincia),
            Regione = Pulisci(filtri.Regione),
            Clo = Pulisci(filtri.Clo),
        };

        var ora = orologio.OraLocale();
        var righe = await repo.CercaAsync(f, MassimoRighe, ct);
        return righe
            .Select(r => r with
            {
                InRitardo = r.DataChiamata is { } c && r.DataArrivo is null && (ora - c).TotalMinutes >= MinutiRitardo,
            })
            .ToList();
    }
}
