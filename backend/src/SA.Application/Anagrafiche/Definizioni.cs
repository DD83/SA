namespace SA.Application.Anagrafiche;

public enum TipoCampo
{
    Testo,
    Intero,
    Decimale,
    SiNo,
    Data,
    /// <summary>Chiave verso un'altra anagrafica (menu a tendina).</summary>
    Riferimento,
}

/// <summary>Un campo della scheda: colonna del database, etichetta (chiave di traduzione) e regole.</summary>
public sealed record CampoAnagrafica(
    string Nome,
    string Colonna,
    TipoCampo Tipo,
    string Etichetta,
    bool Obbligatorio = false,
    int? Lunghezza = null,
    bool InElenco = true,
    bool Ricercabile = false,
    string? Riferimento = null);

/// <summary>
/// Una tabella di anagrafica del vecchio sito. Nomi di tabella e colonne vengono solo da qui,
/// mai dalla richiesta: le query sono costruite su questi valori fissi e i dati passano come parametri.
/// </summary>
public sealed record DefinizioneAnagrafica(
    string Codice,
    string CodiceFunzione,
    string Titolo,
    string Tabella,
    string ColonnaId,
    IReadOnlyList<CampoAnagrafica> Campi,
    string Ordinamento)
{
    /// <summary>Campo mostrato come nome dell'elemento (nei menu a tendina e nei titoli).</summary>
    public CampoAnagrafica CampoNome => Campi.FirstOrDefault(c => c.Tipo == TipoCampo.Testo && c.Obbligatorio && c.Nome != "codice")
        ?? Campi.First(c => c.Tipo == TipoCampo.Testo);
}

/// <summary>
/// Le anagrafiche riscritte. Colonne e lunghezze verificate sullo schema di produzione (analisi/db/schema-produzione.txt);
/// colonne mostrate in elenco e ricercabili come in RicercheCampi. Ognuna ricalca la pagina del vecchio sito indicata nel commento
/// e la funzione (CodFun) usata dal menu per l'elenco in Ricerche/ListeDinamiche.aspx.
/// </summary>
public static class CatalogoAnagrafiche
{
    public static readonly IReadOnlyList<DefinizioneAnagrafica> Tutte =
    [
        // OggettiAnagrafica/TipoRifiuto.aspx, TipoRifiutoController
        new("tipi-rifiuto", "TipRifiuti", "ltl_TipoRifiuto", "TipiRifiuti", "IDTipoRifiuto",
        [
            new("codice", "CodiceRifiuto", TipoCampo.Testo, "ltl_Codice", Obbligatorio: true, Lunghezza: 50, Ricercabile: true),
            new("descrizione", "DescrizioneRifiuto", TipoCampo.Testo, "ltl_Descrizione", Obbligatorio: true, Lunghezza: 255, Ricercabile: true),
            new("pericoloso", "Pericoloso", TipoCampo.SiNo, "ltl_Pericoloso", InElenco: false),
            new("ordine", "Ordine", TipoCampo.Intero, "ltl_Ordine", InElenco: false),
            new("visibileDaClo", "VisibileDaCLO", TipoCampo.SiNo, "ltl_VisibileDaClo", InElenco: false),
        ], "Ordine, CodiceRifiuto"),

        // OggettiAnagrafica/TipiGenerici.aspx?CodFun=ModMarchVe (TipoGenerico.MarcaVeicolo)
        new("marche-veicoli", "MarcheVe", "ltl_MarcaVeicolo", "MarcheVeicoli", "IDMarcaVeicolo",
        [
            new("marca", "Marca", TipoCampo.Testo, "ltl_MarcaVeicolo", Obbligatorio: true, Lunghezza: 50, Ricercabile: true),
        ], "Marca"),

        // OggettiAnagrafica/TipiGenerici.aspx?CodFun=ModModeVe (TipoGenerico.ModelloVeicolo)
        new("modelli-veicoli", "ModelliVe", "ltl_ModelloVeicolo", "ModelliVeicoli", "IDModelloVeicolo",
        [
            new("marca", "IDMarcaVeicolo", TipoCampo.Riferimento, "ltl_MarcaVeicolo", Obbligatorio: true, Riferimento: "marche-veicoli"),
            new("modello", "Modello", TipoCampo.Testo, "ltl_ModelloVeicolo", Obbligatorio: true, Lunghezza: 50, Ricercabile: true),
        ], "Modello"),

        // OggettiAnagrafica/TipiGenerici.aspx?CodFun=ModMat (TipoGenerico.Materiale)
        new("materiali", "Materiale", "ltl_TipoMateriale", "TipiMateriali", "IDTipoMateriale",
        [
            new("codice", "Codice", TipoCampo.Testo, "ltl_CodiceMateriale", Obbligatorio: true, Lunghezza: 10, Ricercabile: true),
            new("tipoMateriale", "TipoMateriale", TipoCampo.Testo, "ltl_TipoMateriale", Obbligatorio: true, Lunghezza: 50, Ricercabile: true),
        ], "TipoMateriale"),

        // OggettiAnagrafica/Dotazioni.aspx, DotazioneController
        new("dotazioni", "Dotazione", "ltl_Dotazioni", "Dotazioni", "IDDotazione",
        [
            new("codice", "Codice", TipoCampo.Testo, "ltl_Codice", Obbligatorio: true, Lunghezza: 10, InElenco: false),
            new("dotazione", "Dotazione", TipoCampo.Testo, "ltl_Dotazione", Obbligatorio: true, Lunghezza: 50, Ricercabile: true),
        ], "Dotazione"),
    ];

    public static DefinizioneAnagrafica? Trova(string codice) =>
        Tutte.FirstOrDefault(d => string.Equals(d.Codice, codice, StringComparison.OrdinalIgnoreCase));
}
