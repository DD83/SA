using System.Net.Mail;
using SA.Application.Assicurazioni;
using SA.Application.Common;
using SA.Application.Fornitori;
using SA.Application.Utenti;

namespace SA.Application.Soggetti;

/// <summary>
/// Anagrafica di un soggetto (riga di Utenti: persona fisica o giuridica) con indirizzo di residenza e contatti.
/// È la parte comune del vecchio controllo GePersona usato da Fornitori.aspx, Assicurazioni.aspx e Utenti.aspx.
/// </summary>
public static class TipiPersona
{
    public const int Fisica = 1;
    public const int Giuridica = 2;
}

public sealed record IndirizzoSoggetto
{
    public string? Indirizzo { get; init; }
    public string? Civico { get; init; }
    public string? Cap { get; init; }
    public int? IdComune { get; init; }
    public string? Comune { get; init; }
    public string? SiglaProvincia { get; init; }
}

public sealed record ContattoSoggetto
{
    /// <summary>Null per un contatto nuovo.</summary>
    public int? Id { get; init; }
    public int IdTipoContatto { get; init; }
    public string? Tipo { get; init; }
    public string? Valore { get; init; }
    public string? Referente { get; init; }
    public bool Predefinito { get; init; }
}

public sealed record Soggetto
{
    public int IdUtente { get; init; }
    public int TipoPersona { get; init; } = TipiPersona.Giuridica;
    public string? Cognome { get; init; }
    public string? Nome { get; init; }
    public string? CodiceFiscale { get; init; }
    public string? PartitaIva { get; init; }
    public IndirizzoSoggetto? Indirizzo { get; init; }
    public IReadOnlyList<ContattoSoggetto> Contatti { get; init; } = [];
}

public sealed record SoggettoDto(Soggetto Soggetto, bool Modifica);

public sealed record TipoContatto(int Id, string Codice, string Nome);

public sealed record ComuneDto(int Id, string Nome, string? SiglaProvincia, string? Cap);

/// <summary>Dati duplicati in un indice univoco (es. codice fiscale o nome utente già usati).</summary>
public sealed class DatiDuplicatiException(string messaggio) : Exception(messaggio);

public interface ISoggettiRepository
{
    Task<Soggetto?> LeggiAsync(int idUtente, CancellationToken ct);
    Task SalvaAsync(Soggetto soggetto, CancellationToken ct);
    Task<IReadOnlyList<TipoContatto>> TipiContattoAsync(CancellationToken ct);
    Task<IReadOnlyList<ComuneDto>> CercaComuniAsync(string testo, CancellationToken ct);
    Task<ComuneDto?> ComuneAsync(int id, CancellationToken ct);
}

/// <summary>Da dove si arriva al soggetto: decide quale riga di Utenti si apre e se si può modificare.</summary>
public sealed class AccessoSoggetti(FornitoriService fornitori, AssicurazioniService assicurazioni, UtentiService utenti)
{
    public async Task<Esito<(int IdUtente, bool Modifica)>> RisolviAsync(string contesto, string tipo, int id, int idUtente, int idCommittente, CancellationToken ct)
    {
        switch (contesto.ToLowerInvariant())
        {
            case "fornitori":
            {
                var s = await fornitori.LeggiAsync(tipo, id, idUtente, idCommittente, ct);
                if (!s.Ok) return Esito<(int, bool)>.Da(s);
                var modifica = (await fornitori.TipiAsync(idUtente, idCommittente, ct)).Any(t => t.Codice.Equals(tipo, StringComparison.OrdinalIgnoreCase) && t.Modifica);
                return Esito<(int, bool)>.Successo((s.Valore!.IdUtente, modifica));
            }
            case "assicurazioni":
            {
                var s = await assicurazioni.LeggiAsync(tipo, id, idUtente, idCommittente, ct);
                return s.Ok ? Esito<(int, bool)>.Successo((s.Valore!.Scheda.IdUtente, s.Valore.Modifica)) : Esito<(int, bool)>.Da(s);
            }
            case "utenti":
            {
                var s = await utenti.LeggiAsync(id, idUtente, idCommittente, ct);
                return s.Ok ? Esito<(int, bool)>.Successo((id, s.Valore!.Modifica)) : Esito<(int, bool)>.Da(s);
            }
            default:
                return Esito<(int, bool)>.NonTrovato();
        }
    }
}

public sealed class SoggettiService(ISoggettiRepository repo, AccessoSoggetti accesso)
{
    public async Task<Esito<SoggettoDto>> LeggiAsync(string contesto, string tipo, int id, int idUtente, int idCommittente, CancellationToken ct = default)
    {
        var a = await accesso.RisolviAsync(contesto, tipo, id, idUtente, idCommittente, ct);
        if (!a.Ok) return Esito<SoggettoDto>.Da(a);
        var s = await repo.LeggiAsync(a.Valore.IdUtente, ct);
        return s is null ? Esito<SoggettoDto>.NonTrovato() : Esito<SoggettoDto>.Successo(new(s, a.Valore.Modifica));
    }

    public async Task<Esito<int>> SalvaAsync(string contesto, string tipo, int id, Soggetto dati, int idUtente, int idCommittente, CancellationToken ct = default)
    {
        var a = await accesso.RisolviAsync(contesto, tipo, id, idUtente, idCommittente, ct);
        if (!a.Ok) return Esito<int>.Da(a);
        if (!a.Valore.Modifica) return Esito<int>.NonAutorizzato();
        var attuale = await repo.LeggiAsync(a.Valore.IdUtente, ct);
        if (attuale is null) return Esito<int>.NonTrovato();

        var (pulito, errori) = await ValidaAsync(dati with { IdUtente = a.Valore.IdUtente }, ct);
        if (errori.Count > 0) return Esito<int>.NonValido(string.Join("; ", errori));
        // Solo i contatti che il soggetto ha già possono essere modificati; gli altri id sono ignorati.
        var miei = attuale.Contatti.Select(c => c.Id).ToHashSet();
        pulito = pulito with { Contatti = pulito.Contatti.Select(c => c.Id is int i && !miei.Contains(i) ? c with { Id = null } : c).ToList() };
        try
        {
            await repo.SalvaAsync(pulito, ct);
        }
        catch (DatiDuplicatiException e)
        {
            return Esito<int>.NonValido(e.Message);
        }
        return Esito<int>.Successo(a.Valore.IdUtente);
    }

    public Task<IReadOnlyList<TipoContatto>> TipiContattoAsync(CancellationToken ct = default) => repo.TipiContattoAsync(ct);

    public async Task<IReadOnlyList<ComuneDto>> CercaComuniAsync(string? testo, CancellationToken ct = default) =>
        string.IsNullOrWhiteSpace(testo) || testo.Trim().Length < 2 ? [] : await repo.CercaComuniAsync(testo.Trim()[..Math.Min(testo.Trim().Length, 50)], ct);

    /// <summary>Controlli come nel vecchio GePersona, con le lunghezze delle colonne di produzione.</summary>
    public async Task<(Soggetto, List<string>)> ValidaAsync(Soggetto d, CancellationToken ct)
    {
        static string? T(string? v) => string.IsNullOrWhiteSpace(v) ? null : v.Trim();
        var errori = new List<string>();
        void Max(string nome, string? v, int max) { if (v?.Length > max) errori.Add($"{nome}: massimo {max} caratteri"); }

        var s = d with
        {
            Cognome = T(d.Cognome), Nome = T(d.Nome), CodiceFiscale = T(d.CodiceFiscale)?.ToUpperInvariant(), PartitaIva = T(d.PartitaIva)?.Replace(" ", ""),
        };
        if (s.TipoPersona is not (TipiPersona.Fisica or TipiPersona.Giuridica)) errori.Add("Tipo persona non valido");
        if (s.Cognome is null) errori.Add(s.TipoPersona == TipiPersona.Giuridica ? "ltl_Denominazione: obbligatorio" : "ltl_Cognome: obbligatorio");
        if (s.TipoPersona == TipiPersona.Giuridica) s = s with { Nome = null };
        Max("ltl_Cognome", s.Cognome, 100);
        Max("ltl_Nome", s.Nome, 20);
        Max("ltl_CodiceFiscale", s.CodiceFiscale, 16);
        Max("ltl_PartitaIva", s.PartitaIva, 11);

        if (d.Indirizzo is { } ind && (T(ind.Indirizzo) is not null || ind.IdComune is not null))
        {
            var i = ind with { Indirizzo = T(ind.Indirizzo), Civico = T(ind.Civico), Cap = T(ind.Cap) };
            if (i.Indirizzo is null) errori.Add("ltl_Indirizzo: obbligatorio");
            if (i.IdComune is not int idComune || await repo.ComuneAsync(idComune, ct) is null) errori.Add("ltl_Comune: obbligatorio");
            Max("ltl_Indirizzo", i.Indirizzo, 200);
            Max("Civico", i.Civico, 50);
            Max("CAP", i.Cap, 10);
            s = s with { Indirizzo = i };
        }
        else s = s with { Indirizzo = null };

        var tipi = (await repo.TipiContattoAsync(ct)).ToDictionary(t => t.Id);
        var contatti = new List<ContattoSoggetto>();
        foreach (var c in d.Contatti)
        {
            var v = T(c.Valore);
            if (!tipi.TryGetValue(c.IdTipoContatto, out var tipo)) { errori.Add("Tipo contatto non valido"); continue; }
            if (v is null) { errori.Add($"{tipo.Nome}: valore obbligatorio"); continue; }
            if (tipo.Codice.Contains("mail", StringComparison.OrdinalIgnoreCase) && !MailAddress.TryCreate(v, out _)) errori.Add($"{tipo.Nome}: email non valida");
            Max(tipo.Nome, v, 200);
            Max("ltl_Referente", T(c.Referente), 200);
            contatti.Add(c with { Valore = v, Referente = T(c.Referente), Tipo = tipo.Nome });
        }
        if (contatti.Where(c => c.Predefinito).GroupBy(c => c.IdTipoContatto).Any(g => g.Count() > 1))
            errori.Add("Un solo contatto predefinito per tipo");
        return (s with { Contatti = contatti }, errori);
    }
}
