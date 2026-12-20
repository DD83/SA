namespace SA.Application.Interventi;

public interface IInterventiRepository
{
    /// <summary>Notifiche dell'utente non ancora prese in carico da un dispositivo.</summary>
    Task<IReadOnlyList<Notifica>> NotificheDaPrendereAsync(int idUtente, CancellationToken ct);

    Task<int> ContaNotificheDaPrendereAsync(int idUtente, CancellationToken ct);

    /// <summary>Notifica indirizzata a quell'utente (null se non esiste o è di un altro).</summary>
    Task<Notifica?> NotificaAsync(int idNotifica, int idUtente, CancellationToken ct);

    /// <summary>Segna la notifica come presa dal dispositivo e la pratica come presa in carico (una transazione).</summary>
    Task PrendiInCaricoSversamentoAsync(int idNotifica, int idPratica, string dispositivo, DateTime ora, CancellationToken ct);

    Task AnnullaPresaInCaricoAsync(int idNotifica, CancellationToken ct);

    Task<InterventoClo?> InterventoCloAsync(string protocollo, int idUtente, CancellationToken ct);

    /// <summary>Scrive data e posizione di arrivo (o di fine lavori) sull'intervento e aggiorna la pratica.</summary>
    Task RegistraTappaAsync(TappaIntervento tappa, int idIntervento, int idPratica, DateTime quando, Posizione? posizione,
        int idUtente, DateTime ora, CancellationToken ct);
}

public enum TappaIntervento
{
    Arrivo,
    TermineLavori,
}
