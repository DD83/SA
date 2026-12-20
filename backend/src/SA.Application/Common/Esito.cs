namespace SA.Application.Common;

public enum TipoErrore
{
    NonTrovato,
    NonAutorizzato,
    NonValido,
}

/// <summary>Risultato di un'operazione: ok, oppure un errore con messaggio per l'utente.</summary>
public sealed record Esito(TipoErrore? Errore, string? Messaggio)
{
    public bool Ok => Errore is null;

    public static readonly Esito Successo = new(null, null);
    public static Esito NonTrovato(string m) => new(TipoErrore.NonTrovato, m);
    public static Esito NonAutorizzato(string m) => new(TipoErrore.NonAutorizzato, m);
    public static Esito NonValido(string m) => new(TipoErrore.NonValido, m);
}
