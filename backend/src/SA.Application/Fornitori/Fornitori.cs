using SA.Application.Common;
using SA.Application.Funzioni;

namespace SA.Application.Fornitori;

/// <summary>
/// Un tipo di fornitore come voce del menu Anagrafiche del vecchio sito (CLO, Enti, Periti, ...).
/// Tutti usavano OggettiAnagrafica/Fornitori.aspx; l'elenco filtrava per codice in TipiFornitori
/// (valori presi da RicercheCampi, campo TipoFornitore.Codice, o dal filtro "Corpo" di FornitoreController).
/// </summary>
public sealed record TipoAnagraficaFornitore(string CodiceFunzione, string Titolo, IReadOnlyList<string> CodiciTipo)
{
    public string Codice => CodiceFunzione.ToLowerInvariant();
}

public static class CatalogoFornitori
{
    public static readonly IReadOnlyList<TipoAnagraficaFornitore> Tutti =
    [
        new("CLO", "ltl_CLOFornitori", ["CLO"]),
        new("Ente", "fornitori.enti", ["Enti"]),
        new("EntiConv", "fornitori.entiConvenzionati", ["EntConv"]),
        new("Corpo", "fornitori.autorita", ["CC", "GF", "CFS", "VVFF", "PM", "PP", "PS", "PC", "Altro", "118", "ATAC", "AMIA", "FFSS Cal", "TPL", "TE.AM.", "VAI", "AHBV", "ANBP", "ANPC"]),
        new("ForniExt", "ltl_FornitoriEsterni", ["Fe"]),
        new("CentroLiq", "fornitori.centriLiquidazione", ["CeLi"]),
        new("Liquidator", "fornitori.liquidatori", ["Liq"]),
        new("Perito", "fornitori.periti", ["Per"]),
        new("Commercial", "fornitori.commerciali", ["Com"]),
        new("Referente", "fornitori.referenti", ["Ref"]),
        new("SuperP", "fornitori.superPartes", ["Sup"]),
        new("Agenzia", "fornitori.agenzie", ["Agenzia"]),
        new("SoccStrad", "fornitori.soccorritori", ["Socc"]),
        new("EnteCS", "fornitori.entiCartaServizi", ["EnteCS"]),
    ];

    public static TipoAnagraficaFornitore? Trova(string codice) =>
        Tutti.FirstOrDefault(t => string.Equals(t.Codice, codice, StringComparison.OrdinalIgnoreCase));
}

public sealed record FiltriFornitori
{
    public string? Denominazione { get; init; }
    public string? Regione { get; init; }
    public string? Provincia { get; init; }
    public string? Comune { get; init; }
    /// <summary>Come il vecchio elenco: di default solo gli abilitati.</summary>
    public bool? Abilitato { get; init; } = true;
    public int Pagina { get; init; } = 1;
    public int Dimensione { get; init; } = 50;
}

public sealed record RigaFornitore
{
    public int Id { get; init; }
    public string? Nominativo { get; init; }
    public string? TipoFornitore { get; init; }
    public string? Comune { get; init; }
    public string? SiglaProvincia { get; init; }
    public string? Regione { get; init; }
    public bool Abilitato { get; init; }
    public bool NonOperativo { get; init; }
    public bool Trasparenza { get; init; }
    public string? PartitaIva { get; init; }
    public string? CodiceFiscale { get; init; }
}

public sealed record ElencoFornitori(IReadOnlyList<RigaFornitore> Righe, int Totale, int Pagina, int Dimensione);

public sealed record Contatto(string? Tipo, string? Valore, string? Referente, bool Predefinito);

public sealed record Veicolo(int Id, int? IdModello, string? Targa, string? Telaio, string? Marca, string? Modello, bool GpsAttivo, string? NumeroSerialeGps, string? MatricolaDotazione);

/// <summary>Dati di un veicolo del fornitore (tabelle Veicoli + CollegamentiFornitoriVeicoli).</summary>
public sealed record DatiVeicolo(string? Targa, string? Telaio, int IdModello, bool GpsAttivo, string? NumeroSerialeGps, string? MatricolaDotazione);

public sealed record ModelloVeicolo(int Id, string Nome);

public sealed record DatiModificabiliFornitore
{
    public bool Abilitato { get; init; }
    public bool NonOperativo { get; init; }
    public bool Trasparenza { get; init; }
    public DateTime? DataInizioAttivita { get; init; }
    public DateTime? DataFineAttivita { get; init; }
    public string? Iban { get; init; }
    public string? Note { get; init; }
    public string? NoteSalaOperativa { get; init; }
}

public sealed record SchedaFornitore
{
    public int Id { get; init; }
    /// <summary>Riga di Utenti con anagrafica, indirizzo e contatti del fornitore.</summary>
    public int IdUtente { get; init; }
    public string? CodiceTipoFornitore { get; init; }
    public string? TipoFornitore { get; init; }
    public string? Nominativo { get; init; }
    public string? Cognome { get; init; }
    public string? Nome { get; init; }
    public string? CodiceFiscale { get; init; }
    public string? PartitaIva { get; init; }
    public string? Indirizzo { get; init; }
    public string? Civico { get; init; }
    public string? Cap { get; init; }
    public string? Comune { get; init; }
    public string? SiglaProvincia { get; init; }
    public string? Regione { get; init; }
    public string? NumeroIscrizioneRea { get; init; }
    public string? NumeroIscrizioneAlbo { get; init; }
    public DateTime? DataConvenzione { get; init; }
    public DateTime? DataScadenzaConvenzione { get; init; }
    public DatiModificabiliFornitore Dati { get; init; } = new();
    public IReadOnlyList<Contatto> Contatti { get; init; } = [];
    public IReadOnlyList<Veicolo> Veicoli { get; init; } = [];
}

public sealed record TipoFornitoreDto(string Codice, string Titolo, bool Modifica);

public interface IFornitoriRepository
{
    Task<ElencoFornitori> CercaAsync(IReadOnlyList<string> codiciTipo, FiltriFornitori filtri, CancellationToken ct);
    Task<SchedaFornitore?> LeggiAsync(int id, CancellationToken ct);
    Task<bool> AggiornaAsync(int id, DatiModificabiliFornitore dati, int idUtente, DateTime ora, CancellationToken ct);
}

public interface IVeicoliFornitoriRepository
{
    Task<IReadOnlyList<ModelloVeicolo>> ModelliAsync(CancellationToken ct);
    Task<int> InserisciAsync(int idFornitore, DatiVeicolo dati, CancellationToken ct);
    Task<bool> AggiornaAsync(int idFornitore, int idVeicolo, DatiVeicolo dati, CancellationToken ct);
    Task<bool> EliminaAsync(int idFornitore, int idVeicolo, int idUtente, DateTime ora, CancellationToken ct);
}

/// <summary>Veicoli dei fornitori (vecchia sezione mezzi di Fornitori.aspx). Eliminazione logica come nel vecchio sito.</summary>
public sealed class VeicoliFornitoriService(IVeicoliFornitoriRepository repo, FornitoriService fornitori, IOrologio orologio)
{
    public Task<IReadOnlyList<ModelloVeicolo>> ModelliAsync(CancellationToken ct = default) => repo.ModelliAsync(ct);

    public async Task<Esito<int>> SalvaAsync(string tipo, int idFornitore, int? idVeicolo, DatiVeicolo dati, int idUtente, int idCommittente, CancellationToken ct = default)
    {
        var (scheda, errore) = await AccessoAsync(tipo, idFornitore, idUtente, idCommittente, ct);
        if (errore is not null) return errore;
        static string? T(string? v) => string.IsNullOrWhiteSpace(v) ? null : v.Trim();
        var d = dati with
        {
            Targa = T(dati.Targa)?.ToUpperInvariant(), Telaio = T(dati.Telaio)?.ToUpperInvariant(),
            NumeroSerialeGps = T(dati.NumeroSerialeGps), MatricolaDotazione = T(dati.MatricolaDotazione),
        };
        var errori = new List<string>();
        if (d.Targa is null) errori.Add("ltl_Targa: obbligatoria");
        if (d.Targa?.Length > 20 || d.Telaio?.Length > 20) errori.Add("Targa e telaio: massimo 20 caratteri");
        if (d.NumeroSerialeGps?.Length > 50 || d.MatricolaDotazione?.Length > 50) errori.Add("Seriale GPS e matricola: massimo 50 caratteri");
        if (d.GpsAttivo && d.NumeroSerialeGps is null) errori.Add("ltl_NumeroSerialeGPS: obbligatorio con GPS attivo");
        if ((await repo.ModelliAsync(ct)).All(m => m.Id != d.IdModello)) errori.Add("ltl_Modello: obbligatorio");
        if (scheda!.Veicoli.Any(v => v.Id != idVeicolo && string.Equals(v.Targa, d.Targa, StringComparison.OrdinalIgnoreCase)))
            errori.Add("Targa già presente tra i veicoli del fornitore");
        if (idVeicolo is int v0 && scheda.Veicoli.All(v => v.Id != v0)) return Esito<int>.NonTrovato();
        if (errori.Count > 0) return Esito<int>.NonValido(string.Join("; ", errori));

        if (idVeicolo is int v1)
        {
            await repo.AggiornaAsync(idFornitore, v1, d, ct);
            return Esito<int>.Successo(v1);
        }
        return Esito<int>.Successo(await repo.InserisciAsync(idFornitore, d, ct));
    }

    public async Task<Esito<int>> EliminaAsync(string tipo, int idFornitore, int idVeicolo, int idUtente, int idCommittente, CancellationToken ct = default)
    {
        var (scheda, errore) = await AccessoAsync(tipo, idFornitore, idUtente, idCommittente, ct);
        if (errore is not null) return errore;
        if (scheda!.Veicoli.All(v => v.Id != idVeicolo)) return Esito<int>.NonTrovato();
        await repo.EliminaAsync(idFornitore, idVeicolo, idUtente, orologio.OraLocale(), ct);
        return Esito<int>.Successo(idVeicolo);
    }

    private async Task<(SchedaFornitore?, Esito<int>?)> AccessoAsync(string tipo, int idFornitore, int idUtente, int idCommittente, CancellationToken ct)
    {
        var s = await fornitori.LeggiAsync(tipo, idFornitore, idUtente, idCommittente, ct);
        if (!s.Ok) return (null, Esito<int>.Da(s));
        var modifica = (await fornitori.TipiAsync(idUtente, idCommittente, ct)).Any(t => t.Codice.Equals(tipo, StringComparison.OrdinalIgnoreCase) && t.Modifica);
        return modifica ? (s.Valore, null) : (null, Esito<int>.NonAutorizzato());
    }
}

public sealed class FornitoriService(IFornitoriRepository repo, FunzioniService funzioni, IOrologio orologio)
{
    public async Task<IReadOnlyList<TipoFornitoreDto>> TipiAsync(int idUtente, int idCommittente, CancellationToken ct = default)
    {
        var r = new List<TipoFornitoreDto>();
        foreach (var t in CatalogoFornitori.Tutti)
        {
            var p = await funzioni.PermessiFunzioneAsync(idUtente, idCommittente, t.CodiceFunzione, ct);
            if (p.Visualizza) r.Add(new(t.Codice, t.Titolo, p.Modifica));
        }
        return r;
    }

    public async Task<Esito<ElencoFornitori>> CercaAsync(string tipo, FiltriFornitori filtri, int idUtente, int idCommittente, CancellationToken ct = default)
    {
        var (t, errore) = await Accesso<ElencoFornitori>(tipo, idUtente, idCommittente, false, ct);
        if (errore is not null) return errore;
        static string? P(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim()[..Math.Min(s.Trim().Length, 100)];
        var f = filtri with
        {
            Denominazione = P(filtri.Denominazione), Regione = P(filtri.Regione), Provincia = P(filtri.Provincia), Comune = P(filtri.Comune),
            Pagina = Math.Max(1, filtri.Pagina), Dimensione = Math.Clamp(filtri.Dimensione, 1, 200),
        };
        return Esito<ElencoFornitori>.Successo(await repo.CercaAsync(t!.CodiciTipo, f, ct));
    }

    public async Task<Esito<SchedaFornitore>> LeggiAsync(string tipo, int id, int idUtente, int idCommittente, CancellationToken ct = default)
    {
        var (t, errore) = await Accesso<SchedaFornitore>(tipo, idUtente, idCommittente, false, ct);
        if (errore is not null) return errore;
        var s = await repo.LeggiAsync(id, ct);
        // Un fornitore si apre solo dall'anagrafica del suo tipo (permessi diversi per tipo).
        return s is null || !t!.CodiciTipo.Contains(s.CodiceTipoFornitore ?? "", StringComparer.OrdinalIgnoreCase)
            ? Esito<SchedaFornitore>.NonTrovato()
            : Esito<SchedaFornitore>.Successo(s);
    }

    public async Task<Esito<int>> AggiornaAsync(string tipo, int id, DatiModificabiliFornitore dati, int idUtente, int idCommittente, CancellationToken ct = default)
    {
        var (t, errore) = await Accesso<int>(tipo, idUtente, idCommittente, true, ct);
        if (errore is not null) return errore;
        var s = await repo.LeggiAsync(id, ct);
        if (s is null || !t!.CodiciTipo.Contains(s.CodiceTipoFornitore ?? "", StringComparer.OrdinalIgnoreCase))
            return Esito<int>.NonTrovato();
        if (dati.DataFineAttivita is { } fine && dati.DataInizioAttivita is { } inizio && fine < inizio)
            return Esito<int>.NonValido("La data di fine attività è precedente all'inizio.");
        static string? T(string? v, int max) => string.IsNullOrWhiteSpace(v) ? null : v.Trim()[..Math.Min(v.Trim().Length, max)];
        var pulito = dati with { Iban = T(dati.Iban, 50)?.Replace(" ", ""), Note = T(dati.Note, 4000), NoteSalaOperativa = T(dati.NoteSalaOperativa, 4000) };
        await repo.AggiornaAsync(id, pulito, idUtente, orologio.OraLocale(), ct);
        return Esito<int>.Successo(id);
    }

    private async Task<(TipoAnagraficaFornitore?, Esito<T>?)> Accesso<T>(string tipo, int idUtente, int idCommittente, bool modifica, CancellationToken ct)
    {
        var t = CatalogoFornitori.Trova(tipo);
        if (t is null) return (null, Esito<T>.NonTrovato());
        var p = await funzioni.PermessiFunzioneAsync(idUtente, idCommittente, t.CodiceFunzione, ct);
        return !p.Visualizza || (modifica && !p.Modifica) ? (t, Esito<T>.NonAutorizzato()) : (t, null);
    }
}
