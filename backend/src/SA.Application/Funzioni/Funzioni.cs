namespace SA.Application.Funzioni;

/// <summary>
/// Una "funzione" del vecchio sistema (tabella Funzioni) con i permessi dell'utente,
/// presi da RuoliFunzioni tramite il ruolo che l'utente ha per il committente (UtentiCommittenti).
/// </summary>
public sealed record FunzioneUtente
{
    public int Id { get; init; }
    public int? IdPadre { get; init; }
    public string Codice { get; init; } = "";
    public string Nome { get; init; } = "";
    public string? Descrizione { get; init; }
    public string? LinkUrl { get; init; }
    public int? Ordine { get; init; }
    public bool Visibile { get; init; }
    public bool Visualizza { get; init; }
    public bool Modifica { get; init; }
    public bool Inserisci { get; init; }
    public bool Elimina { get; init; }

    /// <summary>Nome della pagina del vecchio sito, es. "CentraleOperativa.aspx" (senza cartella né query string).</summary>
    public string? Pagina => FunzioniService.NomePagina(LinkUrl);
}

public sealed record PermessiUtente(int? IdRadiceMenu, IReadOnlyList<FunzioneUtente> Funzioni);

public interface IFunzioniRepository
{
    Task<PermessiUtente> PerUtenteAsync(int idUtente, int idCommittente, CancellationToken ct);
}

/// <summary>Voce di menu, come la barra in alto e il box a sinistra del vecchio MasterPage.</summary>
public sealed record VoceMenu(
    string Codice,
    string Nome,
    string? Descrizione,
    string? PaginaLegacy,
    string? Percorso,
    IReadOnlyList<VoceMenu> Voci);

public sealed record MenuUtente(IReadOnlyList<VoceMenu> Voci, IReadOnlyList<string> Percorsi);

public sealed class FunzioniService(IFunzioniRepository repo)
{
    /// <summary>
    /// Pagine del vecchio sito già riscritte: nome pagina .aspx → percorso nella nuova applicazione.
    /// Si allunga a ogni tappa della migrazione.
    /// </summary>
    public static readonly IReadOnlyDictionary<string, string> PagineMigrate =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["blank.aspx"] = "/",
            ["welcome.aspx"] = "/",
            ["default.aspx"] = "/",
            ["CentraleOperativa.aspx"] = "/centrale-operativa",
            // Nel menu di produzione la Centrale è CentraleOperativa1.aspx (Pratiche aperte/chiuse).
            ["CentraleOperativa1.aspx"] = "/centrale-operativa",
            ["COInterventiAperti.aspx"] = "/interventi-aperti",
        };

    public static string? NomePagina(string? linkUrl)
    {
        if (string.IsNullOrWhiteSpace(linkUrl)) return null;
        var s = linkUrl.Trim();
        var q = s.IndexOf('?');
        if (q >= 0) s = s[..q];
        var slash = s.LastIndexOfAny(['/', '\\']);
        s = slash >= 0 ? s[(slash + 1)..] : s;
        return s.Length == 0 ? null : s;
    }

    /// <summary>
    /// Funzioni che nel vecchio sito aprono una pagina generica (es. Ricerche/ListeDinamiche.aspx?CodFun=...):
    /// si riconoscono dal codice funzione. Le anagrafiche riscritte si aggiungono da sole.
    /// </summary>
    public static readonly IReadOnlyDictionary<string, string> FunzioniMigrate =
        Anagrafiche.CatalogoAnagrafiche.Tutte.Select(d => (d.CodiceFunzione, Percorso: "/anagrafiche/" + d.Codice))
            .Concat(Fornitori.CatalogoFornitori.Tutti.Select(t => (t.CodiceFunzione, Percorso: "/fornitori/" + t.Codice)))
            .Concat(Strade.CatalogoStrade.Tutti.Select(t => (t.CodiceFunzione, Percorso: "/strade/" + t.Codice)))
            .Append((Tariffari.CatalogoTariffari.CodiceFunzione, Percorso: "/tariffari"))
            .Append((Utenti.CatalogoUtenti.CodiceFunzione, Percorso: "/utenti"))
            .Concat(Assicurazioni.CatalogoAssicurazioni.Tutti.Select(t => (t.CodiceFunzione, Percorso: "/assicurazioni/" + t.Codice)))
            .ToDictionary(x => x.CodiceFunzione, x => x.Percorso, StringComparer.OrdinalIgnoreCase);

    public static string? Percorso(string? pagina) =>
        pagina is not null && PagineMigrate.TryGetValue(pagina, out var p) ? p : null;

    public static string? Percorso(FunzioneUtente f) =>
        FunzioniMigrate.TryGetValue(f.Codice, out var p) ? p : Percorso(f.Pagina);

    public async Task<MenuUtente> MenuAsync(int idUtente, int idCommittente, CancellationToken ct = default)
    {
        var permessi = await repo.PerUtenteAsync(idUtente, idCommittente, ct);
        var visibili = permessi.Funzioni.Where(f => f.Visualizza).ToList();
        var figli = visibili.ToLookup(f => f.IdPadre);

        IEnumerable<FunzioneUtente> Ordina(IEnumerable<FunzioneUtente> l) => l.OrderBy(f => f.Ordine ?? int.MaxValue).ThenBy(f => f.Nome);

        VoceMenu Voce(FunzioneUtente f, bool conFigli) => new(
            f.Codice, f.Nome.Trim(), f.Descrizione?.Trim(), f.Pagina, Percorso(f),
            conFigli ? Ordina(figli[f.Id]).Select(c => Voce(c, false)).ToList() : []);

        // Barra in alto del vecchio sito: figli della funzione "Menu" con Visibile=1; box a sinistra: i loro figli.
        var voci = permessi.IdRadiceMenu is int radice
            ? Ordina(figli[radice].Where(f => f.Visibile)).Select(f => Voce(f, true)).ToList()
            : [];

        var percorsi = visibili.Select(Percorso).OfType<string>().Distinct().Order().ToList();
        return new MenuUtente(voci, percorsi);
    }

    /// <summary>
    /// Permessi su una funzione per codice (CodFun), come FunzioneController.getOggetto.
    /// Inserisci/Modifica valgono anche se concessi su una funzione figlia (la pagina di modifica dell'elenco).
    /// </summary>
    public async Task<Anagrafiche.PermessiAnagrafica> PermessiFunzioneAsync(int idUtente, int idCommittente, string codice, CancellationToken ct = default)
    {
        var permessi = await repo.PerUtenteAsync(idUtente, idCommittente, ct);
        var f = permessi.Funzioni.FirstOrDefault(x => string.Equals(x.Codice, codice, StringComparison.OrdinalIgnoreCase));
        if (f is null || !f.Visualizza) return new(false, false, false);
        var figlie = permessi.Funzioni.Where(x => x.IdPadre == f.Id).ToList();
        return new(true, f.Inserisci || figlie.Any(x => x.Inserisci), f.Modifica || figlie.Any(x => x.Modifica));
    }

    /// <summary>Come PaginaBase del vecchio sito: si può aprire una pagina se una funzione che la punta ha Visualizza.</summary>
    public async Task<bool> PuoVisualizzareAsync(int idUtente, int idCommittente, string pagina, CancellationToken ct = default)
    {
        var permessi = await repo.PerUtenteAsync(idUtente, idCommittente, ct);
        return permessi.Funzioni.Any(f => f.Visualizza && string.Equals(f.Pagina, pagina, StringComparison.OrdinalIgnoreCase));
    }
}
