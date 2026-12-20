using SA.Application.Common;
using SA.Application.Funzioni;

namespace SA.Application.Tariffari;

/// <summary>
/// Tariffario (vecchi ListeDinamiche?CodFun=Tariffario + OggettiAnagrafica/Tariffari.aspx).
/// L'elenco mostra le righe di DettagliTariffari in vigore per i tipi tariffa gestiti dall'anagrafica.
/// </summary>
public static class CatalogoTariffari
{
    public const string CodiceFunzione = "Tariffario";

    /// <summary>Codici di TipiTariffari mostrati dal vecchio TariffarioController.RicercaTariffari.</summary>
    public static readonly IReadOnlyList<string> CodiciTipo = ["DC", "Acc", "OLOA", "OL", "Enti", "Sup", "Ref", "Com"];
}

public sealed record RigaTariffa
{
    public int Id { get; init; }
    public int IdTipoTariffario { get; init; }
    public string? CodiceTipo { get; init; }
    public string? TipoTariffario { get; init; }
    public decimal Valore { get; init; }
    public decimal ValoreMinimo { get; init; }
    public int GiorniPagamento { get; init; }
    public DateTime DataInizio { get; init; }
    public DateTime? DataFine { get; init; }
    public bool Principale { get; init; }
    public bool SenzaVeicoli { get; init; }
    public bool ConFornitoreEsterno { get; init; }
    public bool Percentuale { get; init; }
}

public sealed record TipoTariffa(int Id, string Codice, string Nome);

public sealed record DatiTariffa
{
    public decimal Valore { get; init; }
    public int GiorniPagamento { get; init; }
    public DateTime DataInizio { get; init; }
    public DateTime? DataFine { get; init; }
    public bool Principale { get; init; }
    public bool SenzaVeicoli { get; init; }
    public bool ConFornitoreEsterno { get; init; }
}

public sealed record ElencoTariffe(IReadOnlyList<RigaTariffa> Righe, IReadOnlyList<TipoTariffa> Tipi, bool Modifica);

public interface ITariffariRepository
{
    Task<IReadOnlyList<RigaTariffa>> InVigoreAsync(IReadOnlyList<string> codiciTipo, int? idTipo, DateTime oggi, CancellationToken ct);
    Task<IReadOnlyList<TipoTariffa>> TipiAsync(IReadOnlyList<string> codiciTipo, CancellationToken ct);
    Task<RigaTariffa?> LeggiAsync(int id, CancellationToken ct);
    Task<bool> AggiornaAsync(int id, DatiTariffa dati, int idUtente, DateTime ora, CancellationToken ct);
}

public sealed class TariffariService(ITariffariRepository repo, FunzioniService funzioni, IOrologio orologio)
{
    public async Task<Esito<ElencoTariffe>> ElencoAsync(int? idTipo, int idUtente, int idCommittente, CancellationToken ct = default)
    {
        var p = await funzioni.PermessiFunzioneAsync(idUtente, idCommittente, CatalogoTariffari.CodiceFunzione, ct);
        if (!p.Visualizza) return Esito<ElencoTariffe>.NonAutorizzato();
        var righe = await repo.InVigoreAsync(CatalogoTariffari.CodiciTipo, idTipo, orologio.OraLocale(), ct);
        var tipi = await repo.TipiAsync(CatalogoTariffari.CodiciTipo, ct);
        return Esito<ElencoTariffe>.Successo(new(righe, tipi, p.Modifica));
    }

    public async Task<Esito<RigaTariffa>> LeggiAsync(int id, int idUtente, int idCommittente, CancellationToken ct = default)
    {
        var p = await funzioni.PermessiFunzioneAsync(idUtente, idCommittente, CatalogoTariffari.CodiceFunzione, ct);
        if (!p.Visualizza) return Esito<RigaTariffa>.NonAutorizzato();
        var r = await repo.LeggiAsync(id, ct);
        return r is null || !Gestita(r) ? Esito<RigaTariffa>.NonTrovato() : Esito<RigaTariffa>.Successo(r);
    }

    public async Task<Esito<int>> AggiornaAsync(int id, DatiTariffa dati, int idUtente, int idCommittente, CancellationToken ct = default)
    {
        var p = await funzioni.PermessiFunzioneAsync(idUtente, idCommittente, CatalogoTariffari.CodiceFunzione, ct);
        if (!p.Visualizza || !p.Modifica) return Esito<int>.NonAutorizzato();
        var r = await repo.LeggiAsync(id, ct);
        if (r is null || !Gestita(r)) return Esito<int>.NonTrovato();
        var errori = new List<string>();
        if (dati.DataInizio == default) errori.Add("ltl_DataInizio: obbligatorio");
        if (dati.DataFine is { } fine && fine < dati.DataInizio) errori.Add("La data di fine è precedente all'inizio.");
        if (dati.Valore < 0) errori.Add("Il valore non può essere negativo.");
        if (dati.GiorniPagamento is < 0 or > 3650) errori.Add("Giorni di pagamento non validi.");
        if (errori.Count > 0) return Esito<int>.NonValido(string.Join("; ", errori));
        await repo.AggiornaAsync(id, dati, idUtente, orologio.OraLocale(), ct);
        return Esito<int>.Successo(id);
    }

    private static bool Gestita(RigaTariffa r) =>
        CatalogoTariffari.CodiciTipo.Contains(r.CodiceTipo?.Trim() ?? "", StringComparer.OrdinalIgnoreCase);
}
