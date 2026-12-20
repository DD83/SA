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

/// <summary>Come <see cref="Esito"/>, con un valore quando l'operazione riesce.</summary>
public sealed record Esito<T>(TipoErrore? Errore, string? Messaggio, T? Valore)
{
    public bool Ok => Errore is null;

    public static Esito<T> Successo(T valore) => new(null, null, valore);
    public static Esito<T> NonTrovato(string m = "Elemento non trovato.") => new(TipoErrore.NonTrovato, m, default);
    public static Esito<T> NonAutorizzato(string m = "Permessi insufficienti.") => new(TipoErrore.NonAutorizzato, m, default);
    public static Esito<T> NonValido(string m) => new(TipoErrore.NonValido, m, default);
    /// <summary>Riporta l'errore di un altro esito (senza valore).</summary>
    public static Esito<T> Da<U>(Esito<U> altro) => new(altro.Errore, altro.Messaggio, default);

    public Esito SenzaValore() => new(Errore, Messaggio);
}
