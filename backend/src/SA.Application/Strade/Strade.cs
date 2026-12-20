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
    public int? IdComune { get; init; }
    public int? IdCircoscrizione { get; init; }
    public string? Inizio { get; init; }
    public string? Fine { get; init; }
    public string? Cap { get; init; }
    public IReadOnlyList<GestoreTratta> Gestori { get; init; } = [];
}

/// <summary>Tratta da salvare: chilometri come li scrive l'utente (nel database in metri).</summary>
public sealed record DatiTratta
{
    public string? Denominazione { get; init; }
    public string? Direzione { get; init; }
    public decimal? DalKm { get; init; }
    public decimal? AlKm { get; init; }
    public int? IdComune { get; init; }
    public int? IdCircoscrizione { get; init; }
    public string? Inizio { get; init; }
    public string? Fine { get; init; }
    public string? Cap { get; init; }
    /// <summary>IDFornitore dei gestori, nell'ordine (CollegamentiFornitoriZone.Ordine).</summary>
    public IReadOnlyList<int> Gestori { get; init; } = [];
}

public sealed record TrattaDb(string Denominazione, string? Direzione, int? Dal, int? Al, int? IdComune, int? IdCircoscrizione,
    string? Inizio, string? Fine, string? Cap, IReadOnlyList<int> Gestori);

public sealed record NuovaStrada(string? NomeStrada, string? NumeroStrada, int? IdTipoStrada, DatiTratta? PrimaTratta);

public sealed record TipoStradaDto(int Id, string Codice, string Nome);

public sealed record VoceGeo(int Id, string Nome);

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
    Task<IReadOnlyList<TipoStradaDto>> TipiStradaAsync(CancellationToken ct);
    Task<int> InserisciStradaAsync(int idTipoStrada, string nome, string? numero, TrattaDb? primaTratta, CancellationToken ct);
    Task<int> InserisciTrattaAsync(int idStrada, TrattaDb tratta, CancellationToken ct);
    Task<bool> AggiornaTrattaAsync(int idStrada, int idTratta, TrattaDb tratta, CancellationToken ct);
    Task<bool> TrattaUsataAsync(int idTratta, CancellationToken ct);
    Task EliminaTrattaAsync(int idStrada, int idTratta, CancellationToken ct);
    Task<bool> ComuneEsisteAsync(int idComune, CancellationToken ct);
    Task<IReadOnlyList<VoceGeo>> CircoscrizioniAsync(int idComune, CancellationToken ct);
    Task<IReadOnlyList<GestoreTratta>> CercaGestoriAsync(string? testo, IReadOnlyList<int>? ids, CancellationToken ct);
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

    public Task<IReadOnlyList<TipoStradaDto>> TipiStradaAsync(CancellationToken ct = default) => repo.TipiStradaAsync(ct);
    public Task<IReadOnlyList<VoceGeo>> CircoscrizioniAsync(int idComune, CancellationToken ct = default) => repo.CircoscrizioniAsync(idComune, ct);
    public async Task<IReadOnlyList<GestoreTratta>> CercaGestoriAsync(string? testo, CancellationToken ct = default) =>
        string.IsNullOrWhiteSpace(testo) || testo.Trim().Length < 2 ? [] : await repo.CercaGestoriAsync(testo.Trim()[..Math.Min(testo.Trim().Length, 100)], null, ct);

    /// <summary>Nuova strada (come Strade.aspx): un'autostrada nasce con la sua prima tratta, una strada con una tratta che ha il suo nome.</summary>
    public async Task<Esito<int>> NuovaAsync(string tipo, NuovaStrada dati, int idUtente, int idCommittente, CancellationToken ct = default)
    {
        var (t, errore) = await Accesso<int>(tipo, idUtente, idCommittente, true, ct);
        if (errore is not null) return errore;
        var nome = dati.NomeStrada?.Trim();
        var numero = string.IsNullOrWhiteSpace(dati.NumeroStrada) ? null : dati.NumeroStrada.Trim();
        var errori = new List<string>();
        if (string.IsNullOrEmpty(nome)) errori.Add("ltl_Strada: obbligatorio");
        if (nome?.Length > 250 || numero?.Length > 50) errori.Add("Testo troppo lungo.");
        var tipi = await repo.TipiStradaAsync(ct);
        var tipoStrada = t!.Autostrade
            ? tipi.FirstOrDefault(x => x.Codice.Trim() == "A")
            : tipi.FirstOrDefault(x => x.Id == dati.IdTipoStrada && x.Codice.Trim() != "A");
        if (tipoStrada is null) errori.Add("ltl_TipoStrada: obbligatorio");
        var tratta = dati.PrimaTratta ?? new DatiTratta();
        if (!t.Autostrade) tratta = tratta with { Denominazione = nome };
        var (db, erroriTratta) = await ValidaTrattaAsync(tratta, ct);
        errori.AddRange(erroriTratta);
        if (errori.Count > 0) return Esito<int>.NonValido(string.Join("; ", errori));
        return Esito<int>.Successo(await repo.InserisciStradaAsync(tipoStrada!.Id, nome!, numero, db, ct));
    }

    public async Task<Esito<int>> SalvaTrattaAsync(string tipo, int idStrada, int? idTratta, DatiTratta dati, int idUtente, int idCommittente, CancellationToken ct = default)
    {
        var (s, errore) = await StradaModificabile(tipo, idStrada, idUtente, idCommittente, ct);
        if (errore is not null) return errore;
        if (idTratta is int id0 && s!.Tratte.All(x => x.Id != id0)) return Esito<int>.NonTrovato();
        var (db, errori) = await ValidaTrattaAsync(dati, ct);
        if (errori.Count > 0) return Esito<int>.NonValido(string.Join("; ", errori));
        if (idTratta is int id)
        {
            await repo.AggiornaTrattaAsync(idStrada, id, db!, ct);
            return Esito<int>.Successo(id);
        }
        return Esito<int>.Successo(await repo.InserisciTrattaAsync(idStrada, db!, ct));
    }

    public async Task<Esito<int>> EliminaTrattaAsync(string tipo, int idStrada, int idTratta, int idUtente, int idCommittente, CancellationToken ct = default)
    {
        var (s, errore) = await StradaModificabile(tipo, idStrada, idUtente, idCommittente, ct);
        if (errore is not null) return errore;
        if (s!.Tratte.All(x => x.Id != idTratta)) return Esito<int>.NonTrovato();
        if (s.Tratte.Count == 1) return Esito<int>.NonValido("Una strada deve avere almeno una tratta.");
        if (await repo.TrattaUsataAsync(idTratta, ct)) return Esito<int>.NonValido("La tratta è usata da pratiche: non si può eliminare.");
        await repo.EliminaTrattaAsync(idStrada, idTratta, ct);
        return Esito<int>.Successo(idTratta);
    }

    private async Task<(SchedaStrada?, Esito<int>?)> StradaModificabile(string tipo, int idStrada, int idUtente, int idCommittente, CancellationToken ct)
    {
        var (t, errore) = await Accesso<int>(tipo, idUtente, idCommittente, true, ct);
        if (errore is not null) return (null, errore);
        var s = await repo.LeggiAsync(idStrada, ct);
        return s is null || EAutostrada(s) != t!.Autostrade ? (null, Esito<int>.NonTrovato()) : (s, null);
    }

    public async Task<(TrattaDb?, List<string>)> ValidaTrattaAsync(DatiTratta d, CancellationToken ct)
    {
        static string? T(string? v) => string.IsNullOrWhiteSpace(v) ? null : v.Trim();
        var errori = new List<string>();
        var den = T(d.Denominazione);
        if (den is null) errori.Add("ltl_Tratta: obbligatoria");
        if (den?.Length > 900) errori.Add("ltl_Tratta: troppo lunga");
        if (T(d.Direzione)?.Length > 40 || T(d.Inizio)?.Length > 250 || T(d.Fine)?.Length > 250) errori.Add("Testo troppo lungo.");
        if (T(d.Cap)?.Length > 5) errori.Add("CAP: massimo 5 caratteri");
        if (d.DalKm < 0 || d.AlKm < 0 || d.DalKm > 2_000_000 || d.AlKm > 2_000_000) errori.Add("Chilometri non validi");
        if (d.DalKm is { } dal && d.AlKm is { } al && al < dal) errori.Add("Il km finale è minore di quello iniziale.");
        if (d.IdComune is int c && !await repo.ComuneEsisteAsync(c, ct)) errori.Add("ltl_Comune: inesistente");
        if (d.IdCircoscrizione is int ci && (d.IdComune is not int c2 || (await repo.CircoscrizioniAsync(c2, ct)).All(x => x.Id != ci)))
            errori.Add("Circoscrizione non del comune");
        var gestori = d.Gestori.Distinct().ToList();
        if (gestori.Count > 0 && (await repo.CercaGestoriAsync(null, gestori, ct)).Count != gestori.Count) errori.Add("Gestore inesistente");
        if (errori.Count > 0) return (null, errori);
        static int? M(decimal? km) => km is null ? null : (int)Math.Round(km.Value * 1000m);
        return (new TrattaDb(den!, T(d.Direzione), M(d.DalKm), M(d.AlKm), d.IdComune, d.IdCircoscrizione, T(d.Inizio), T(d.Fine), T(d.Cap), gestori), errori);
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
