using SA.Application.Common;
using SA.Application.Funzioni;

namespace SA.Application.Utenti;

/// <summary>
/// Utenti del committente (vecchi ListeDinamiche?CodFun=Utenti e OggettiAnagrafica/Utenti.aspx).
/// La password non viene mai letta né restituita: nel vecchio database è in chiaro.
/// </summary>
public static class CatalogoUtenti
{
    public const string CodiceFunzione = "Utenti";

    /// <summary>Ruoli che solo chi ha il ruolo Root può assegnare (come in Utenti.aspx).</summary>
    public static readonly IReadOnlyList<string> RuoliRiservati = ["Root", "Amm", "Con", "Leg", "AnnSve", "AnnTra", "DelPro", "BlokCom", "HideVerb", "VediPwd"];
}

public sealed record FiltriUtenti
{
    public string? Denominazione { get; init; }
    public int? Ruolo { get; init; }
    public bool? Interno { get; init; }
    public int Pagina { get; init; } = 1;
    public int Dimensione { get; init; } = 50;
}

public sealed record RigaUtente
{
    public int Id { get; init; }
    public string? Denominazione { get; init; }
    public string? UserName { get; init; }
    public string? Ruoli { get; init; }
    public string? Comune { get; init; }
    public string? SiglaProvincia { get; init; }
    public bool Interno { get; init; }
    public bool Attivo { get; init; }
}

public sealed record ElencoUtenti(IReadOnlyList<RigaUtente> Righe, int Totale, int Pagina, int Dimensione);

public sealed record Ruolo(int Id, string Codice, string Nome);

public sealed record SchedaUtente
{
    public int Id { get; init; }
    public string? Cognome { get; init; }
    public string? Nome { get; init; }
    public string? CodiceFiscale { get; init; }
    public string? PartitaIva { get; init; }
    public string? UserName { get; init; }
    public bool Interno { get; init; }
    public DateTime? DataInizio { get; init; }
    public DateTime? DataFine { get; init; }
    public IReadOnlyList<int> Ruoli { get; init; } = [];
}

public sealed record DatiUtente(IReadOnlyList<int> Ruoli, DateTime? DataFine);

/// <param name="RuoliRiservati">Ruoli dell'utente che l'operatore non può cambiare (es. Root): restano come sono.</param>
public sealed record NuovoUtente(string? Cognome, string? Nome, string? CodiceFiscale, string? UserName, bool Interno, IReadOnlyList<int> Ruoli);

/// <summary>La password generata si mostra una volta sola a chi crea o reimposta l'accesso.</summary>
public sealed record PasswordGenerata(int IdUtente, string UserName, string Password);

public sealed record SchedaUtenteDto(SchedaUtente Utente, IReadOnlyList<Ruolo> RuoliAssegnabili, IReadOnlyList<Ruolo> RuoliRiservati, bool Modifica);

/// <param name="Assegnabili">Ruoli che l'operatore può dare a un nuovo utente (solo se può inserire).</param>
public sealed record ElencoUtentiDto(ElencoUtenti Elenco, IReadOnlyList<Ruolo> Ruoli, bool Modifica, bool Inserisci = false, IReadOnlyList<Ruolo>? Assegnabili = null);

public interface IUtentiRepository
{
    Task<ElencoUtenti> CercaAsync(int idCommittente, FiltriUtenti filtri, DateTime ora, CancellationToken ct);
    Task<IReadOnlyList<Ruolo>> RuoliAsync(int idCommittente, CancellationToken ct);
    Task<IReadOnlyList<string>> CodiciRuoliUtenteAsync(int idUtente, int idCommittente, CancellationToken ct);
    Task<SchedaUtente?> LeggiAsync(int idUtente, int idCommittente, CancellationToken ct);
    Task AggiornaAsync(int idUtente, int idCommittente, IReadOnlyList<int> aggiungi, IReadOnlyList<int> togli, DateTime? dataFine, CancellationToken ct);
    Task<bool> UserNameUsatoAsync(string userName, CancellationToken ct);
    Task<int> InserisciAsync(NuovoUtente utente, string password, int idCommittente, DateTime ora, CancellationToken ct);
    Task ImpostaPasswordAsync(int idUtente, string password, CancellationToken ct);
}

public sealed class UtentiService(IUtentiRepository repo, FunzioniService funzioni, IOrologio orologio)
{
    public async Task<Esito<ElencoUtentiDto>> CercaAsync(FiltriUtenti filtri, int idUtente, int idCommittente, CancellationToken ct = default)
    {
        var p = await funzioni.PermessiFunzioneAsync(idUtente, idCommittente, CatalogoUtenti.CodiceFunzione, ct);
        if (!p.Visualizza) return Esito<ElencoUtentiDto>.NonAutorizzato();
        var testo = string.IsNullOrWhiteSpace(filtri.Denominazione) ? null : filtri.Denominazione.Trim()[..Math.Min(filtri.Denominazione.Trim().Length, 100)];
        var f = filtri with { Denominazione = testo, Pagina = Math.Max(1, filtri.Pagina), Dimensione = Math.Clamp(filtri.Dimensione, 1, 200) };
        var elenco = await repo.CercaAsync(idCommittente, f, orologio.OraLocale(), ct);
        var assegnabili = p.Inserisci ? await AssegnabiliAsync(idUtente, idCommittente, ct) : [];
        return Esito<ElencoUtentiDto>.Successo(new(elenco, await repo.RuoliAsync(idCommittente, ct), p.Modifica, p.Inserisci, assegnabili));
    }

    public async Task<Esito<SchedaUtenteDto>> LeggiAsync(int id, int idUtente, int idCommittente, CancellationToken ct = default)
    {
        var p = await funzioni.PermessiFunzioneAsync(idUtente, idCommittente, CatalogoUtenti.CodiceFunzione, ct);
        if (!p.Visualizza) return Esito<SchedaUtenteDto>.NonAutorizzato();
        var u = await repo.LeggiAsync(id, idCommittente, ct);
        if (u is null) return Esito<SchedaUtenteDto>.NonTrovato();
        var tutti = await repo.RuoliAsync(idCommittente, ct);
        var assegnabili = await AssegnabiliAsync(idUtente, idCommittente, ct);
        var riservati = tutti.Where(r => u.Ruoli.Contains(r.Id) && assegnabili.All(a => a.Id != r.Id)).ToList();
        return Esito<SchedaUtenteDto>.Successo(new(u, assegnabili, riservati, p.Modifica));
    }

    public async Task<Esito<int>> AggiornaAsync(int id, DatiUtente dati, int idUtente, int idCommittente, CancellationToken ct = default)
    {
        var p = await funzioni.PermessiFunzioneAsync(idUtente, idCommittente, CatalogoUtenti.CodiceFunzione, ct);
        if (!p.Visualizza || !p.Modifica) return Esito<int>.NonAutorizzato();
        var u = await repo.LeggiAsync(id, idCommittente, ct);
        if (u is null) return Esito<int>.NonTrovato();

        var tutti = await repo.RuoliAsync(idCommittente, ct);
        var assegnabili = (await AssegnabiliAsync(idUtente, idCommittente, ct)).Select(r => r.Id).ToHashSet();
        var richiesti = dati.Ruoli.Distinct().ToList();
        if (richiesti.Count == 0) return Esito<int>.NonValido("Assegnare almeno un ruolo.");
        if (richiesti.Any(r => tutti.All(t => t.Id != r))) return Esito<int>.NonValido("Ruolo inesistente.");

        // Si toccano solo i ruoli che l'operatore può assegnare: quelli riservati restano come sono.
        var aggiungi = richiesti.Where(r => !u.Ruoli.Contains(r)).ToList();
        var togli = u.Ruoli.Where(r => !richiesti.Contains(r)).ToList();
        if (aggiungi.Concat(togli).Any(r => !assegnabili.Contains(r))) return Esito<int>.NonAutorizzato();
        if (id == idUtente && dati.DataFine is not null) return Esito<int>.NonValido("Non puoi disattivare il tuo utente.");
        if (dati.DataFine is { } fine && u.DataInizio is { } inizio && fine < inizio) return Esito<int>.NonValido("La data di fine è precedente all'inizio.");

        await repo.AggiornaAsync(id, idCommittente, aggiungi, togli, dati.DataFine, ct);
        return Esito<int>.Successo(id);
    }

    /// <summary>Nuovo utente del committente (come Utenti.aspx senza ID): persona fisica, accesso e ruoli.</summary>
    public async Task<Esito<PasswordGenerata>> NuovoAsync(NuovoUtente dati, int idUtente, int idCommittente, CancellationToken ct = default)
    {
        var p = await funzioni.PermessiFunzioneAsync(idUtente, idCommittente, CatalogoUtenti.CodiceFunzione, ct);
        if (!p.Visualizza || !p.Inserisci) return Esito<PasswordGenerata>.NonAutorizzato();
        static string? T(string? v) => string.IsNullOrWhiteSpace(v) ? null : v.Trim();
        var d = dati with
        {
            Cognome = T(dati.Cognome), Nome = T(dati.Nome), CodiceFiscale = T(dati.CodiceFiscale)?.ToUpperInvariant(), UserName = T(dati.UserName),
            Ruoli = dati.Ruoli.Distinct().ToList(),
        };
        var errori = new List<string>();
        if (d.Cognome is null) errori.Add("ltl_Cognome: obbligatorio");
        if (d.Cognome?.Length > 100 || d.Nome?.Length > 20 || d.CodiceFiscale?.Length > 16) errori.Add("Testo troppo lungo (cognome 100, nome 20, codice fiscale 16).");
        if (d.UserName is null) errori.Add("Nome utente obbligatorio");
        else if (d.UserName.Length > 50 || d.UserName.Any(char.IsWhiteSpace)) errori.Add("Nome utente: massimo 50 caratteri, senza spazi");
        else if (await repo.UserNameUsatoAsync(d.UserName, ct)) errori.Add("Nome utente già usato");
        if (d.Ruoli.Count == 0) errori.Add("Assegnare almeno un ruolo.");
        var assegnabili = (await AssegnabiliAsync(idUtente, idCommittente, ct)).Select(r => r.Id).ToHashSet();
        if (d.Ruoli.Any(r => !assegnabili.Contains(r))) errori.Add("Ruolo non assegnabile.");
        if (errori.Count > 0) return Esito<PasswordGenerata>.NonValido(string.Join("; ", errori));

        var password = GeneraPassword();
        var id = await repo.InserisciAsync(d, password, idCommittente, orologio.OraLocale(), ct);
        return Esito<PasswordGenerata>.Successo(new(id, d.UserName!, password));
    }

    /// <summary>
    /// Nuova password generata (il vecchio "Genera password" di Utenti.aspx). Nel database resta in chiaro come la legge
    /// up_Login, finché il vecchio sito è in uso: va cambiata insieme quando si spegne il vecchio sito.
    /// </summary>
    public async Task<Esito<PasswordGenerata>> ReimpostaPasswordAsync(int id, int idUtente, int idCommittente, CancellationToken ct = default)
    {
        var p = await funzioni.PermessiFunzioneAsync(idUtente, idCommittente, CatalogoUtenti.CodiceFunzione, ct);
        if (!p.Visualizza || !p.Modifica) return Esito<PasswordGenerata>.NonAutorizzato();
        var u = await repo.LeggiAsync(id, idCommittente, ct);
        if (u is null || u.UserName is null) return Esito<PasswordGenerata>.NonTrovato();
        if (string.Equals(u.UserName, "root", StringComparison.OrdinalIgnoreCase)) return Esito<PasswordGenerata>.NonAutorizzato();
        // Chi non è Root non tocca l'accesso di chi ha ruoli riservati.
        var assegnabili = (await AssegnabiliAsync(idUtente, idCommittente, ct)).Select(r => r.Id).ToHashSet();
        if (u.Ruoli.Any(r => !assegnabili.Contains(r))) return Esito<PasswordGenerata>.NonAutorizzato();
        var password = GeneraPassword();
        await repo.ImpostaPasswordAsync(id, password, ct);
        return Esito<PasswordGenerata>.Successo(new(id, u.UserName, password));
    }

    private const string Caratteri = "abcdefghjkmnpqrstuvwxyzABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    public static string GeneraPassword() =>
        string.Concat(Enumerable.Range(0, 12).Select(_ => Caratteri[System.Security.Cryptography.RandomNumberGenerator.GetInt32(Caratteri.Length)]));

    private async Task<IReadOnlyList<Ruolo>> AssegnabiliAsync(int idUtente, int idCommittente, CancellationToken ct)
    {
        var ruoli = await repo.RuoliAsync(idCommittente, ct);
        var miei = await repo.CodiciRuoliUtenteAsync(idUtente, idCommittente, ct);
        return miei.Any(c => string.Equals(c?.Trim(), "Root", StringComparison.OrdinalIgnoreCase))
            ? ruoli
            : ruoli.Where(r => !CatalogoUtenti.RuoliRiservati.Contains(r.Codice.Trim(), StringComparer.OrdinalIgnoreCase)).ToList();
    }
}
