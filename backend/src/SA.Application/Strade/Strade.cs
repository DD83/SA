using SA.Application.Common;
using SA.Application.Funzioni;

namespace SA.Application.Strade;

/// <summary>
/// Strade e Autostrade (vecchia OggettiAnagrafica/Strade.aspx, elenco ZonaController.RicercaStrade).
/// Un'autostrada è una strada con TipiStrade.Codice = 'A'; le sue tratte hanno chilometri e gestori.
/// </summary>
public sealed record TipoElencoStrade(string Codice, string CodiceFunzione, string Titolo, bool Autostrade);

public static class CatalogoStrade
{
    public static readonly IReadOnlyList<TipoElencoStrade> Tutti =
    [
        new("strade", "Strada", "strade.strade", false),
        new("autostrade", "AutoStrada", "strade.autostrade", true),
    ];

    public static TipoElencoStrade? Trova(string codice) =>
        Tutti.FirstOrDefault(t => string.Equals(t.Codice, codice, StringComparison.OrdinalIgnoreCase));
}

public sealed record RigaStrada(int Id, string? NomeStrada, string? NumeroStrada, string? TipoStrada, int Tratte);

public sealed record ElencoStrade(IReadOnlyList<RigaStrada> Righe, int Totale, int Pagina, int Dimensione);

public sealed record GestoreTratta(int IdFornitore, string? Nominativo, string? TipoFornitore);

public sealed record TrattaStrada
{
    public int Id { get; init; }
    public string? Denominazione { get; init; }
    public string? Direzione { get; init; }
    /// <summary>Progressive in metri, come nel database (il vecchio sito moltiplicava i km per 1000).</summary>
    public int? DalMetri { get; init; }
    public int? AlMetri { get; init; }
    public string? Comune { get; init; }
    public string? Provincia { get; init; }
    public string? Regione { get; init; }
    public string? Circoscrizione { get; init; }
    public IReadOnlyList<GestoreTratta> Gestori { get; init; } = [];
}

public sealed record SchedaStrada
{
    public int Id { get; init; }
    public string? NomeStrada { get; init; }
    public string? NumeroStrada { get; init; }
    public string? CodiceTipoStrada { get; init; }
    public string? TipoStrada { get; init; }
    public IReadOnlyList<TrattaStrada> Tratte { get; init; } = [];
}

public sealed record DatiStrada(string? NomeStrada, string? NumeroStrada);

public sealed record TipoStradeDto(string Codice, string Titolo, bool Modifica);

public interface IStradeRepository
{
    Task<ElencoStrade> CercaAsync(bool autostrade, string? testo, int pagina, int dimensione, CancellationToken ct);
    Task<SchedaStrada?> LeggiAsync(int id, CancellationToken ct);
    Task<bool> AggiornaAsync(int id, DatiStrada dati, CancellationToken ct);
}

public sealed class StradeService(IStradeRepository repo, FunzioniService funzioni)
{
    public async Task<IReadOnlyList<TipoStradeDto>> TipiAsync(int idUtente, int idCommittente, CancellationToken ct = default)
    {
        var r = new List<TipoStradeDto>();
        foreach (var t in CatalogoStrade.Tutti)
        {
            var p = await funzioni.PermessiFunzioneAsync(idUtente, idCommittente, t.CodiceFunzione, ct);
            if (p.Visualizza) r.Add(new(t.Codice, t.Titolo, p.Modifica));
        }
        return r;
    }

    public async Task<Esito<ElencoStrade>> CercaAsync(string tipo, string? testo, int pagina, int dimensione, int idUtente, int idCommittente, CancellationToken ct = default)
    {
        var (t, errore) = await Accesso<ElencoStrade>(tipo, idUtente, idCommittente, false, ct);
        if (errore is not null) return errore;
        var filtro = string.IsNullOrWhiteSpace(testo) ? null : testo.Trim()[..Math.Min(testo.Trim().Length, 100)];
        return Esito<ElencoStrade>.Successo(await repo.CercaAsync(t!.Autostrade, filtro, Math.Max(1, pagina), Math.Clamp(dimensione, 1, 200), ct));
    }

    public async Task<Esito<SchedaStrada>> LeggiAsync(string tipo, int id, int idUtente, int idCommittente, CancellationToken ct = default)
    {
        var (t, errore) = await Accesso<SchedaStrada>(tipo, idUtente, idCommittente, false, ct);
        if (errore is not null) return errore;
        var s = await repo.LeggiAsync(id, ct);
        return s is null || EAutostrada(s) != t!.Autostrade ? Esito<SchedaStrada>.NonTrovato() : Esito<SchedaStrada>.Successo(s);
    }

    public async Task<Esito<int>> AggiornaAsync(string tipo, int id, DatiStrada dati, int idUtente, int idCommittente, CancellationToken ct = default)
    {
        var (t, errore) = await Accesso<int>(tipo, idUtente, idCommittente, true, ct);
        if (errore is not null) return errore;
        var s = await repo.LeggiAsync(id, ct);
        if (s is null || EAutostrada(s) != t!.Autostrade) return Esito<int>.NonTrovato();
        var nome = dati.NomeStrada?.Trim();
        var numero = string.IsNullOrWhiteSpace(dati.NumeroStrada) ? null : dati.NumeroStrada.Trim();
        // Come Strade.aspx: il nome è obbligatorio. Lunghezze dal database (NomeStrada 250, NumeroStrada 50).
        if (string.IsNullOrEmpty(nome)) return Esito<int>.NonValido("ltl_Strada: obbligatorio");
        if (nome.Length > 250 || numero?.Length > 50) return Esito<int>.NonValido("Testo troppo lungo.");
        await repo.AggiornaAsync(id, new DatiStrada(nome, numero), ct);
        return Esito<int>.Successo(id);
    }

    private static bool EAutostrada(SchedaStrada s) => string.Equals(s.CodiceTipoStrada?.Trim(), "A", StringComparison.OrdinalIgnoreCase);

    private async Task<(TipoElencoStrade?, Esito<T>?)> Accesso<T>(string tipo, int idUtente, int idCommittente, bool modifica, CancellationToken ct)
    {
        var t = CatalogoStrade.Trova(tipo);
        if (t is null) return (null, Esito<T>.NonTrovato());
        var p = await funzioni.PermessiFunzioneAsync(idUtente, idCommittente, t.CodiceFunzione, ct);
        return !p.Visualizza || (modifica && !p.Modifica) ? (t, Esito<T>.NonAutorizzato()) : (t, null);
    }
}
