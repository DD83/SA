using SA.Application.Common;

namespace SA.Application.Interventi;

/// <summary>
/// Flusso dell'operatore sul campo, come nei vecchi ServiceNotifica e ServiceSversamento:
/// riceve la notifica, la prende in carico, segna arrivo sul posto e fine lavori.
/// </summary>
public sealed class InterventiService(IInterventiRepository repo, IOrologio orologio)
{
    /// <summary>Oltre questi giorni dalla data del documento la pratica non è più modificabile dall'app.</summary>
    public const int GiorniModificabile = 30;

    public Task<IReadOnlyList<Notifica>> NotificheAsync(int idUtente, CancellationToken ct = default) =>
        repo.NotificheDaPrendereAsync(idUtente, ct);

    public Task<int> ContaNotificheAsync(int idUtente, CancellationToken ct = default) =>
        repo.ContaNotificheDaPrendereAsync(idUtente, ct);

    public async Task<Esito> PrendiInCaricoAsync(int idNotifica, int idUtente, string? dispositivo, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dispositivo) || dispositivo.Length > 100)
            return Esito.NonValido("Identificativo del dispositivo mancante o non valido.");

        var notifica = await repo.NotificaAsync(idNotifica, idUtente, ct);
        if (notifica is null)
            return Esito.NonTrovato("Notifica non trovata.");
        if (!string.IsNullOrEmpty(notifica.SnDispositivo))
            return notifica.SnDispositivo == dispositivo
                ? Esito.Successo
                : Esito.NonValido("Intervento già preso in carico da un altro dispositivo.");
        if (!string.Equals(notifica.TipoNotifica, TipiNotifica.Sversamento, StringComparison.OrdinalIgnoreCase))
            return Esito.NonValido($"Tipo di notifica '{notifica.TipoNotifica}' non ancora gestito.");

        await repo.PrendiInCaricoSversamentoAsync(idNotifica, notifica.IdOggetto, dispositivo.Trim(), orologio.OraLocale(), ct);
        return Esito.Successo;
    }

    public async Task<Esito> AnnullaPresaInCaricoAsync(int idNotifica, int idUtente, CancellationToken ct = default)
    {
        var notifica = await repo.NotificaAsync(idNotifica, idUtente, ct);
        if (notifica is null)
            return Esito.NonTrovato("Notifica non trovata.");

        await repo.AnnullaPresaInCaricoAsync(idNotifica, ct);
        return Esito.Successo;
    }

    public async Task<Esito> RegistraAsync(TappaIntervento tappa, string? protocollo, int idUtente, DateTime? quando,
        Posizione? posizione, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(protocollo))
            return Esito.NonValido("Protocollo mancante.");
        if (posizione is { } p && (p.Latitudine is < -90 or > 90 || p.Longitudine is < -180 or > 180))
            return Esito.NonValido("Coordinate non valide.");

        var ora = orologio.OraLocale();
        var intervento = await repo.InterventoCloAsync(protocollo.Trim(), idUtente, ct);
        if (intervento is null)
            return Esito.NonTrovato("Pratica non trovata.");
        if (intervento.DataDocumento is { } data && (ora - data).TotalDays > GiorniModificabile)
            return Esito.NonAutorizzato($"La pratica ha più di {GiorniModificabile} giorni e non è più modificabile.");
        if (intervento.IdIntervento is not int idIntervento)
            return Esito.NonAutorizzato("Questo intervento non è assegnato al tuo CLO.");

        await repo.RegistraTappaAsync(tappa, idIntervento, intervento.IdPratica, quando ?? ora, posizione, idUtente, ora, ct);
        return Esito.Successo;
    }
}
