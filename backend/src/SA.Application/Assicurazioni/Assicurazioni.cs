using SA.Application.Common;
using SA.Application.Funzioni;

namespace SA.Application.Assicurazioni;

/// <summary>
/// Compagnie e Gruppi assicurativi (vecchi ListeDinamiche?CodFun=Assicura/GrupAss e OggettiAnagrafica/Assicurazioni.aspx).
/// Stessa tabella Assicurazioni, distinte da TipiAssicurazioni.Codice ('Ass' / 'GrupAss').
/// </summary>
public sealed record TipoElencoAssicurazioni(string Codice, string CodiceFunzione, string CodiceTipo, string Titolo);

public static class CatalogoAssicurazioni
{
    public static readonly IReadOnlyList<TipoElencoAssicurazioni> Tutti =
    [
        new("compagnie", "Assicura", "Ass", "assicurazioni.compagnie"),
        new("gruppi", "GrupAss", "GrupAss", "assicurazioni.gruppi"),
    ];

    public static TipoElencoAssicurazioni? Trova(string codice) =>
        Tutti.FirstOrDefault(t => string.Equals(t.Codice, codice, StringComparison.OrdinalIgnoreCase));
}

public sealed record RigaAssicurazione
{
    public int Id { get; init; }
    public string? Denominazione { get; init; }
    public string? Gruppo { get; init; }
    public string? Comune { get; init; }
    public string? SiglaProvincia { get; init; }
    public string? Email { get; init; }
    public string? Telefono { get; init; }
}

public sealed record ElencoAssicurazioni(IReadOnlyList<RigaAssicurazione> Righe, int Totale, int Pagina, int Dimensione);

public sealed record DatiAssicurazione
{
    public string? Note { get; init; }
    public int? IdGruppo { get; init; }
    public int? CodiceAnia { get; init; }
    public bool InvioMailTrasparenza { get; init; }
    public string? EmailTrasparenza { get; init; }
    public string? EmailResocontiTrasparenza { get; init; }
}

public sealed record VoceSemplice(int Id, string? Nome);

public sealed record SchedaAssicurazione
{
    public int Id { get; init; }
    public int IdUtente { get; init; }
    public string? CodiceTipo { get; init; }
    public string? Denominazione { get; init; }
    public string? CodiceFiscale { get; init; }
    public string? PartitaIva { get; init; }
    public string? Indirizzo { get; init; }
    public string? Civico { get; init; }
    public string? Cap { get; init; }
    public string? Comune { get; init; }
    public string? SiglaProvincia { get; init; }
    public string? Regione { get; init; }
    public string? Gruppo { get; init; }
    public DatiAssicurazione Dati { get; init; } = new();
    public IReadOnlyList<Fornitori.Contatto> Contatti { get; init; } = [];
    /// <summary>Per un gruppo: le compagnie che ne fanno parte.</summary>
    public IReadOnlyList<VoceSemplice> Compagnie { get; init; } = [];
}

public sealed record SchedaAssicurazioneDto(SchedaAssicurazione Scheda, IReadOnlyList<VoceSemplice> Gruppi, bool Modifica);

public sealed record TipoAssicurazioniDto(string Codice, string Titolo, bool Modifica);

public interface IAssicurazioniRepository
{
    Task<ElencoAssicurazioni> CercaAsync(string codiceTipo, string? testo, int pagina, int dimensione, CancellationToken ct);
    Task<SchedaAssicurazione?> LeggiAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<VoceSemplice>> GruppiAsync(CancellationToken ct);
    Task<bool> AggiornaAsync(int id, DatiAssicurazione dati, int idUtente, DateTime ora, CancellationToken ct);
}

public sealed class AssicurazioniService(IAssicurazioniRepository repo, FunzioniService funzioni, IOrologio orologio)
{
    public async Task<IReadOnlyList<TipoAssicurazioniDto>> TipiAsync(int idUtente, int idCommittente, CancellationToken ct = default)
    {
        var r = new List<TipoAssicurazioniDto>();
        foreach (var t in CatalogoAssicurazioni.Tutti)
        {
            var p = await funzioni.PermessiFunzioneAsync(idUtente, idCommittente, t.CodiceFunzione, ct);
            if (p.Visualizza) r.Add(new(t.Codice, t.Titolo, p.Modifica));
        }
        return r;
    }

    public async Task<Esito<ElencoAssicurazioni>> CercaAsync(string tipo, string? testo, int pagina, int dimensione, int idUtente, int idCommittente, CancellationToken ct = default)
    {
        var (t, _, errore) = await Accesso<ElencoAssicurazioni>(tipo, idUtente, idCommittente, false, ct);
        if (errore is not null) return errore;
        var filtro = string.IsNullOrWhiteSpace(testo) ? null : testo.Trim()[..Math.Min(testo.Trim().Length, 100)];
        return Esito<ElencoAssicurazioni>.Successo(await repo.CercaAsync(t!.CodiceTipo, filtro, Math.Max(1, pagina), Math.Clamp(dimensione, 1, 200), ct));
    }

    public async Task<Esito<SchedaAssicurazioneDto>> LeggiAsync(string tipo, int id, int idUtente, int idCommittente, CancellationToken ct = default)
    {
        var (t, modifica, errore) = await Accesso<SchedaAssicurazioneDto>(tipo, idUtente, idCommittente, false, ct);
        if (errore is not null) return errore;
        var s = await repo.LeggiAsync(id, ct);
        if (s is null || !Stesso(s, t!)) return Esito<SchedaAssicurazioneDto>.NonTrovato();
        return Esito<SchedaAssicurazioneDto>.Successo(new(s, t!.CodiceTipo == "Ass" ? await repo.GruppiAsync(ct) : [], modifica));
    }

    public async Task<Esito<int>> AggiornaAsync(string tipo, int id, DatiAssicurazione dati, int idUtente, int idCommittente, CancellationToken ct = default)
    {
        var (t, _, errore) = await Accesso<int>(tipo, idUtente, idCommittente, true, ct);
        if (errore is not null) return errore;
        var s = await repo.LeggiAsync(id, ct);
        if (s is null || !Stesso(s, t!)) return Esito<int>.NonTrovato();

        static string? T(string? v) => string.IsNullOrWhiteSpace(v) ? null : v.Trim();
        var d = dati with
        {
            Note = T(dati.Note), EmailTrasparenza = T(dati.EmailTrasparenza), EmailResocontiTrasparenza = T(dati.EmailResocontiTrasparenza),
            // Solo una compagnia appartiene a un gruppo.
            IdGruppo = t!.CodiceTipo == "Ass" ? dati.IdGruppo : s.Dati.IdGruppo,
        };
        var errori = new List<string>();
        if (d.Note?.Length > 500) errori.Add("ltl_Note: massimo 500 caratteri");
        foreach (var (nome, v) in new[] { ("EmailTrasparenza", d.EmailTrasparenza), ("EmailResocontiTrasparenza", d.EmailResocontiTrasparenza) })
            if (v is not null && (v.Length > 100 || !v.Split(';', ',').All(m => System.Net.Mail.MailAddress.TryCreate(m.Trim(), out _))))
                errori.Add($"{nome}: email non valida");
        if (d.InvioMailTrasparenza && d.EmailTrasparenza is null) errori.Add("EmailTrasparenza: obbligatoria per l'invio");
        if (d.IdGruppo is int g && t.CodiceTipo == "Ass" && (await repo.GruppiAsync(ct)).All(x => x.Id != g)) errori.Add("Gruppo inesistente");
        if (errori.Count > 0) return Esito<int>.NonValido(string.Join("; ", errori));

        await repo.AggiornaAsync(id, d, idUtente, orologio.OraLocale(), ct);
        return Esito<int>.Successo(id);
    }

    private static bool Stesso(SchedaAssicurazione s, TipoElencoAssicurazioni t) =>
        string.Equals(s.CodiceTipo?.Trim(), t.CodiceTipo, StringComparison.OrdinalIgnoreCase);

    private async Task<(TipoElencoAssicurazioni?, bool, Esito<T>?)> Accesso<T>(string tipo, int idUtente, int idCommittente, bool modifica, CancellationToken ct)
    {
        var t = CatalogoAssicurazioni.Trova(tipo);
        if (t is null) return (null, false, Esito<T>.NonTrovato());
        var p = await funzioni.PermessiFunzioneAsync(idUtente, idCommittente, t.CodiceFunzione, ct);
        return !p.Visualizza || (modifica && !p.Modifica) ? (t, p.Modifica, Esito<T>.NonAutorizzato()) : (t, p.Modifica, null);
    }
}
