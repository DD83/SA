using System.Data;
using Dapper;
using SA.Application.Interventi;
using SA.Infrastructure.Data;

namespace SA.Infrastructure.Interventi;

/// <summary>
/// Stesse tabelle del vecchio sistema: Notifiche, Pratiche, DatiDocumenti,
/// CollegamentiPraticheFornitori, VistaFornitori, VistaPratiche. Tutte le query sono parametrizzate.
/// </summary>
public sealed class SqlInterventiRepository(ISqlConnectionFactory connections) : IInterventiRepository
{
    private const string ColonneNotifica = """
        IDNotifica AS IdNotifica, IDOggetto AS IdOggetto, TipoNotifica, Protocollo,
        Descrizione, DataInserimento, SNDispositivo AS SnDispositivo
        """;

    public async Task<IReadOnlyList<Notifica>> NotificheDaPrendereAsync(int idUtente, CancellationToken ct)
    {
        await using var c = await connections.OpenAsync(ct);
        var rows = await c.QueryAsync<Notifica>(new CommandDefinition($"""
            SELECT {ColonneNotifica}
            FROM Notifiche
            WHERE (SNDispositivo IS NULL OR SNDispositivo = '') AND IDUtenteNotifica = @idUtente
            ORDER BY DataInserimento DESC
            """, new { idUtente }, cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<int> ContaNotificheDaPrendereAsync(int idUtente, CancellationToken ct)
    {
        await using var c = await connections.OpenAsync(ct);
        return await c.ExecuteScalarAsync<int>(new CommandDefinition("""
            SELECT COUNT(*) FROM Notifiche
            WHERE (SNDispositivo IS NULL OR SNDispositivo = '') AND IDUtenteNotifica = @idUtente
            """, new { idUtente }, cancellationToken: ct));
    }

    public async Task<Notifica?> NotificaAsync(int idNotifica, int idUtente, CancellationToken ct)
    {
        await using var c = await connections.OpenAsync(ct);
        return await c.QuerySingleOrDefaultAsync<Notifica>(new CommandDefinition($"""
            SELECT {ColonneNotifica}
            FROM Notifiche
            WHERE IDNotifica = @idNotifica AND IDUtenteNotifica = @idUtente
            """, new { idNotifica, idUtente }, cancellationToken: ct));
    }

    public async Task PrendiInCaricoSversamentoAsync(int idNotifica, int idPratica, string dispositivo, DateTime ora, CancellationToken ct)
    {
        await using var c = await connections.OpenAsync(ct);
        await using var tx = await c.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);

        var pratiche = await c.ExecuteAsync(new CommandDefinition(
            "UPDATE Pratiche SET DataPresaInCarico = @ora WHERE IDDatiDocumento = @idPratica",
            new { ora, idPratica }, tx, cancellationToken: ct));
        if (pratiche == 0)
            throw new InvalidOperationException($"Pratica {idPratica} non trovata.");

        await c.ExecuteAsync(new CommandDefinition(
            "UPDATE Notifiche SET SNDispositivo = @dispositivo WHERE IDNotifica = @idNotifica",
            new { dispositivo, idNotifica }, tx, cancellationToken: ct));

        await tx.CommitAsync(ct);
    }

    public async Task AnnullaPresaInCaricoAsync(int idNotifica, CancellationToken ct)
    {
        await using var c = await connections.OpenAsync(ct);
        await c.ExecuteAsync(new CommandDefinition(
            "UPDATE Notifiche SET SNDispositivo = '' WHERE IDNotifica = @idNotifica",
            new { idNotifica }, cancellationToken: ct));
    }

    public async Task<InterventoClo?> InterventoCloAsync(string protocollo, int idUtente, CancellationToken ct)
    {
        await using var c = await connections.OpenAsync(ct);
        return await c.QueryFirstOrDefaultAsync<InterventoClo>(new CommandDefinition("""
            SELECT TOP 1 dd.IDDatiDocumento AS IdPratica, dd.DataDocumento, cpf.IDCollegamentoPraticaFornitore AS IdIntervento
            FROM DatiDocumenti dd
            LEFT JOIN CollegamentiPraticheFornitori cpf
                   ON cpf.IDDatiDocPratica = dd.IDDatiDocumento
                  AND cpf.DataCancellazione IS NULL
                  AND cpf.IDTipoIntervento IS NULL
                  AND cpf.IDFornitore IN (SELECT f.IDFornitore FROM VistaFornitori f
                                          WHERE f.IDUtente = @idUtente AND f.CodiceTipoFornitore = 'CLO')
            WHERE dd.IDDatiDocumento IN (SELECT vp.IDDatiDocumento FROM VistaPratiche vp WHERE vp.Numero = @protocollo)
            ORDER BY cpf.IDCollegamentoPraticaFornitore DESC
            """, new { protocollo, idUtente }, cancellationToken: ct));
    }

    public async Task RegistraTappaAsync(TappaIntervento tappa, int idIntervento, int idPratica, DateTime quando,
        Posizione? posizione, int idUtente, DateTime ora, CancellationToken ct)
    {
        var sql = tappa switch
        {
            TappaIntervento.Arrivo => """
                UPDATE CollegamentiPraticheFornitori
                SET DataArrivo = @quando, CoordinataX = @lat, CoordinataY = @lng, DataOperazione = @ora
                WHERE IDCollegamentoPraticaFornitore = @idIntervento
                """,
            TappaIntervento.TermineLavori => """
                UPDATE CollegamentiPraticheFornitori
                SET DataTermineLavori = @quando, LatitudineTermine = @lat, LongitudineTermine = @lng, DataOperazione = @ora
                WHERE IDCollegamentoPraticaFornitore = @idIntervento
                """,
            _ => throw new ArgumentOutOfRangeException(nameof(tappa)),
        };

        await using var c = await connections.OpenAsync(ct);
        await using var tx = await c.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);

        await c.ExecuteAsync(new CommandDefinition(sql, new
        {
            quando,
            lat = posizione?.Latitudine,
            lng = posizione?.Longitudine,
            ora,
            idIntervento,
        }, tx, cancellationToken: ct));

        await c.ExecuteAsync(new CommandDefinition(
            "UPDATE DatiDocumenti SET DataOperazione = @ora, IDUtenteOperazione = @idUtente WHERE IDDatiDocumento = @idPratica",
            new { ora, idUtente, idPratica }, tx, cancellationToken: ct));

        await tx.CommitAsync(ct);
    }
}
