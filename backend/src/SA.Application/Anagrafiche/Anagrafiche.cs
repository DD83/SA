using System.Globalization;
using System.Text.Json;
using SA.Application.Common;
using SA.Application.Funzioni;

namespace SA.Application.Anagrafiche;

public sealed record PermessiAnagrafica(bool Visualizza, bool Inserisci, bool Modifica);

public sealed record CampoDto(string Nome, string Tipo, string Etichetta, bool Obbligatorio, int? Lunghezza, bool InElenco, bool Ricercabile, string? Riferimento);

public sealed record AnagraficaDto(string Codice, string Titolo, IReadOnlyList<CampoDto> Campi, PermessiAnagrafica Permessi);

public sealed record PaginaElenco(IReadOnlyList<IReadOnlyDictionary<string, object?>> Righe, int Totale, int Pagina, int Dimensione);

public sealed record Opzione(int Id, string Nome);

/// <summary>Valori già convertiti, pronti per il database (chiave = nome della colonna).</summary>
public sealed record ValoriDb(IReadOnlyDictionary<string, object?> Colonne);

public interface IAnagraficheRepository
{
    Task<PaginaElenco> CercaAsync(DefinizioneAnagrafica def, string? testo, int pagina, int dimensione, CancellationToken ct);
    Task<IReadOnlyDictionary<string, object?>?> LeggiAsync(DefinizioneAnagrafica def, int id, CancellationToken ct);
    Task<IReadOnlyList<Opzione>> OpzioniAsync(DefinizioneAnagrafica def, CancellationToken ct);
    Task<bool> EsisteAsync(DefinizioneAnagrafica def, int id, CancellationToken ct);
    Task<int> InserisciAsync(DefinizioneAnagrafica def, ValoriDb valori, int idUtente, DateTime ora, CancellationToken ct);
    Task<bool> AggiornaAsync(DefinizioneAnagrafica def, int id, ValoriDb valori, int idUtente, DateTime ora, CancellationToken ct);
}

/// <summary>
/// Anagrafiche del vecchio sito (OggettiAnagrafica/*.aspx + Ricerche/ListeDinamiche.aspx).
/// Permessi come in PaginaBase: Visualizza/Inserisci/Modifica della funzione dell'elenco o delle sue figlie.
/// </summary>
public sealed class AnagraficheService(IAnagraficheRepository repo, FunzioniService funzioni, IOrologio orologio)
{
    public const int DimensioneMassima = 200;

    public async Task<IReadOnlyList<AnagraficaDto>> DisponibiliAsync(int idUtente, int idCommittente, CancellationToken ct = default)
    {
        var risultato = new List<AnagraficaDto>();
        foreach (var def in CatalogoAnagrafiche.Tutte)
        {
            var p = await funzioni.PermessiFunzioneAsync(idUtente, idCommittente, def.CodiceFunzione, ct);
            if (p.Visualizza) risultato.Add(Dto(def, p));
        }
        return risultato;
    }

    public async Task<Esito<AnagraficaDto>> DefinizioneAsync(string codice, int idUtente, int idCommittente, CancellationToken ct = default)
    {
        var (def, p, errore) = await Accesso(codice, idUtente, idCommittente, ct);
        return errore ?? Esito<AnagraficaDto>.Successo(Dto(def!, p));
    }

    public async Task<Esito<PaginaElenco>> CercaAsync(string codice, string? testo, int pagina, int dimensione,
        int idUtente, int idCommittente, CancellationToken ct = default)
    {
        var (def, _, errore) = await Accesso<PaginaElenco>(codice, idUtente, idCommittente, ct);
        if (errore is not null) return errore;
        testo = string.IsNullOrWhiteSpace(testo) ? null : testo.Trim()[..Math.Min(testo.Trim().Length, 100)];
        pagina = Math.Max(1, pagina);
        dimensione = Math.Clamp(dimensione, 1, DimensioneMassima);
        return Esito<PaginaElenco>.Successo(await repo.CercaAsync(def!, testo, pagina, dimensione, ct));
    }

    public async Task<Esito<IReadOnlyDictionary<string, object?>>> LeggiAsync(string codice, int id,
        int idUtente, int idCommittente, CancellationToken ct = default)
    {
        var (def, _, errore) = await Accesso<IReadOnlyDictionary<string, object?>>(codice, idUtente, idCommittente, ct);
        if (errore is not null) return errore;
        var riga = await repo.LeggiAsync(def!, id, ct);
        return riga is null ? Esito<IReadOnlyDictionary<string, object?>>.NonTrovato() : Esito<IReadOnlyDictionary<string, object?>>.Successo(riga);
    }

    /// <summary>Elementi per un menu a tendina: serve il permesso su un'anagrafica che la usa, o su lei stessa.</summary>
    public async Task<Esito<IReadOnlyList<Opzione>>> OpzioniAsync(string codice, int idUtente, int idCommittente, CancellationToken ct = default)
    {
        var def = CatalogoAnagrafiche.Trova(codice);
        if (def is null) return Esito<IReadOnlyList<Opzione>>.NonTrovato();
        var chiPuo = CatalogoAnagrafiche.Tutte.Where(d => d == def || d.Campi.Any(c => c.Riferimento == def.Codice));
        foreach (var d in chiPuo)
            if ((await funzioni.PermessiFunzioneAsync(idUtente, idCommittente, d.CodiceFunzione, ct)).Visualizza)
                return Esito<IReadOnlyList<Opzione>>.Successo(await repo.OpzioniAsync(def, ct));
        return Esito<IReadOnlyList<Opzione>>.NonAutorizzato();
    }

    public async Task<Esito<int>> SalvaAsync(string codice, int? id, IReadOnlyDictionary<string, JsonElement> valori,
        int idUtente, int idCommittente, CancellationToken ct = default)
    {
        var (def, p, errore) = await Accesso<int>(codice, idUtente, idCommittente, ct);
        if (errore is not null) return errore;
        if (id is null ? !p.Inserisci : !p.Modifica) return Esito<int>.NonAutorizzato();

        var colonne = new Dictionary<string, object?>();
        var errori = new List<string>();
        foreach (var campo in def!.Campi)
        {
            valori.TryGetValue(campo.Nome, out var v);
            if (!Converti(campo, v, out var valore))
            {
                errori.Add($"{campo.Nome}: valore non valido");
                continue;
            }
            if (campo.Obbligatorio && valore is null or "")
            {
                errori.Add($"{campo.Nome}: obbligatorio");
                continue;
            }
            if (campo.Lunghezza is int max && valore is string s && s.Length > max)
            {
                errori.Add($"{campo.Nome}: massimo {max} caratteri");
                continue;
            }
            if (campo.Riferimento is { } rif && valore is int idRif
                && !await repo.EsisteAsync(CatalogoAnagrafiche.Trova(rif)!, idRif, ct))
            {
                errori.Add($"{campo.Nome}: elemento inesistente");
                continue;
            }
            colonne[campo.Colonna] = valore;
        }
        if (errori.Count > 0) return Esito<int>.NonValido(string.Join("; ", errori));

        var ora = orologio.OraLocale();
        if (id is int esistente)
        {
            var ok = await repo.AggiornaAsync(def, esistente, new ValoriDb(colonne), idUtente, ora, ct);
            return ok ? Esito<int>.Successo(esistente) : Esito<int>.NonTrovato();
        }
        return Esito<int>.Successo(await repo.InserisciAsync(def, new ValoriDb(colonne), idUtente, ora, ct));
    }

    private static bool Converti(CampoAnagrafica campo, JsonElement v, out object? valore)
    {
        // Come la casella del vecchio sito: un Sì/No non indicato vale No.
        valore = campo.Tipo == TipoCampo.SiNo ? false : null;
        if (v.ValueKind is JsonValueKind.Undefined or JsonValueKind.Null) return true;
        switch (campo.Tipo)
        {
            case TipoCampo.Testo:
                if (v.ValueKind != JsonValueKind.String) return false;
                var s = v.GetString()!.Trim();
                valore = s.Length == 0 ? null : s;
                return true;
            case TipoCampo.Intero or TipoCampo.Riferimento:
                if (v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out var i)) { valore = i; return true; }
                if (v.ValueKind == JsonValueKind.String && string.IsNullOrWhiteSpace(v.GetString())) return true;
                if (v.ValueKind == JsonValueKind.String && int.TryParse(v.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out i)) { valore = i; return true; }
                return false;
            case TipoCampo.Decimale:
                if (v.ValueKind == JsonValueKind.Number) { valore = v.GetDecimal(); return true; }
                if (v.ValueKind == JsonValueKind.String && string.IsNullOrWhiteSpace(v.GetString())) return true;
                if (v.ValueKind == JsonValueKind.String && decimal.TryParse(v.GetString()!.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out var d)) { valore = d; return true; }
                return false;
            case TipoCampo.SiNo:
                if (v.ValueKind is JsonValueKind.True or JsonValueKind.False) { valore = v.GetBoolean(); return true; }
                return false;
            case TipoCampo.Data:
                if (v.ValueKind == JsonValueKind.String && string.IsNullOrWhiteSpace(v.GetString())) return true;
                if (v.ValueKind == JsonValueKind.String && DateTime.TryParse(v.GetString(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt)) { valore = dt; return true; }
                return false;
            default:
                return false;
        }
    }

    private static AnagraficaDto Dto(DefinizioneAnagrafica def, PermessiAnagrafica p) => new(
        def.Codice, def.Titolo,
        def.Campi.Select(c => new CampoDto(c.Nome, c.Tipo.ToString(), c.Etichetta, c.Obbligatorio, c.Lunghezza, c.InElenco, c.Ricercabile, c.Riferimento)).ToList(),
        p);

    private Task<(DefinizioneAnagrafica?, PermessiAnagrafica, Esito<AnagraficaDto>?)> Accesso(string codice, int u, int c, CancellationToken ct) =>
        Accesso<AnagraficaDto>(codice, u, c, ct);

    private async Task<(DefinizioneAnagrafica?, PermessiAnagrafica, Esito<T>?)> Accesso<T>(string codice, int idUtente, int idCommittente, CancellationToken ct)
    {
        var nessuno = new PermessiAnagrafica(false, false, false);
        var def = CatalogoAnagrafiche.Trova(codice);
        if (def is null) return (null, nessuno, Esito<T>.NonTrovato());
        var p = await funzioni.PermessiFunzioneAsync(idUtente, idCommittente, def.CodiceFunzione, ct);
        return p.Visualizza ? (def, p, null) : (def, p, Esito<T>.NonAutorizzato());
    }
}
