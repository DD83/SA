namespace SA.Application.Interventi;

public static class TipiNotifica
{
    public const string Sversamento = "sversamento";
    public const string Trasparenza = "trasparenza";
}

/// <summary>Riga della tabella Notifiche: un intervento inviato dalla Centrale Operativa a un operatore.</summary>
public sealed record Notifica
{
    public int IdNotifica { get; init; }
    public int IdOggetto { get; init; }
    public string TipoNotifica { get; init; } = "";
    public string Protocollo { get; init; } = "";
    public string? Descrizione { get; init; }
    public DateTime? DataInserimento { get; init; }
    public string? SnDispositivo { get; init; }
}

/// <summary>La pratica cercata per protocollo e, se esiste, l'intervento assegnato al CLO dell'utente.</summary>
public sealed record InterventoClo
{
    public int IdPratica { get; init; }
    public DateTime? DataDocumento { get; init; }
    public int? IdIntervento { get; init; }
}

public sealed record Posizione(double Latitudine, double Longitudine);
