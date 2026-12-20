using Dapper;
using SA.Application.Utenti;
using SA.Infrastructure.Data;

namespace SA.Infrastructure.Utenti;

/// <summary>Port parametrizzato di UtenteController.RicercaUtenti / Aggiorna (Utenti, Logins, UtentiCommittenti, Ruoli). Mai la password.</summary>
public sealed class SqlUtentiRepository(ISqlConnectionFactory connections) : IUtentiRepository
{
    private static string Like(string s) => s.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_").Replace("[", "\\[");

    public async Task<ElencoUtenti> CercaAsync(int idCommittente, FiltriUtenti f, DateTime ora, CancellationToken ct)
    {
        const string From = """
            FROM Utenti u
            INNER JOIN Logins l ON l.IDUtente = u.IDUtente
            LEFT JOIN VistaIndirizzi vi ON vi.IDIndirizzo = u.IDIndirizzoResidenza
            WHERE EXISTS (SELECT 1 FROM UtentiCommittenti uc WHERE uc.IDUtente = u.IDUtente AND uc.IDCommittente = @idCommittente
                          AND (@ruolo IS NULL OR uc.IDRuolo = @ruolo))
              AND (@interno IS NULL OR ISNULL(u.Interno, 0) = @interno)
              AND (@testo IS NULL OR u.Cognome + ISNULL(', ' + u.Nome, '') LIKE '%' + @testo + '%' ESCAPE '\' OR l.UserID LIKE '%' + @testo + '%' ESCAPE '\')
            """;
        var sql = $"""
            SELECT COUNT(*) {From};
            SELECT u.IDUtente AS Id, u.Cognome + ISNULL(', ' + u.Nome, '') AS Denominazione, l.UserID AS UserName,
                   STUFF((SELECT ', ' + r.Ruolo FROM UtentiCommittenti uc INNER JOIN Ruoli r ON r.IDRuolo = uc.IDRuolo
                          WHERE uc.IDUtente = u.IDUtente AND uc.IDCommittente = @idCommittente ORDER BY r.Ruolo FOR XML PATH('')), 1, 2, '') AS Ruoli,
                   vi.Comune, vi.SiglaProvincia, CAST(ISNULL(u.Interno, 0) AS bit) AS Interno,
                   CAST(CASE WHEN l.DataFine IS NULL OR l.DataFine > @ora THEN 1 ELSE 0 END AS bit) AS Attivo
            {From}
            ORDER BY u.Cognome, u.Nome, u.IDUtente
            OFFSET @salta ROWS FETCH NEXT @dimensione ROWS ONLY;
            """;
        await using var conn = await connections.OpenAsync(ct);
        await using var multi = await conn.QueryMultipleAsync(new CommandDefinition(sql, new
        {
            idCommittente, ruolo = f.Ruolo, interno = f.Interno, ora,
            testo = f.Denominazione is null ? null : Like(f.Denominazione),
            salta = (f.Pagina - 1) * f.Dimensione, dimensione = f.Dimensione,
        }, cancellationToken: ct));
        var totale = await multi.ReadSingleAsync<int>();
        return new ElencoUtenti((await multi.ReadAsync<RigaUtente>()).ToList(), totale, f.Pagina, f.Dimensione);
    }

    public async Task<IReadOnlyList<Ruolo>> RuoliAsync(int idCommittente, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        return (await conn.QueryAsync<Ruolo>(new CommandDefinition(
            "SELECT IDRuolo AS Id, CodRuolo AS Codice, Ruolo AS Nome FROM Ruoli WHERE IDCommittente = @idCommittente ORDER BY Ruolo",
            new { idCommittente }, cancellationToken: ct))).ToList();
    }

    public async Task<IReadOnlyList<string>> CodiciRuoliUtenteAsync(int idUtente, int idCommittente, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        return (await conn.QueryAsync<string>(new CommandDefinition("""
            SELECT r.CodRuolo FROM UtentiCommittenti uc INNER JOIN Ruoli r ON r.IDRuolo = uc.IDRuolo
            WHERE uc.IDUtente = @idUtente AND uc.IDCommittente = @idCommittente
            """, new { idUtente, idCommittente }, cancellationToken: ct))).ToList();
    }

    private sealed record RigaScheda(int Id, string? Cognome, string? Nome, string? CodiceFiscale, string? PartitaIva, string? UserName,
        bool Interno, DateTime? DataInizio, DateTime? DataFine);

    public async Task<SchedaUtente?> LeggiAsync(int idUtente, int idCommittente, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        var ruoli = (await conn.QueryAsync<int>(new CommandDefinition(
            "SELECT IDRuolo FROM UtentiCommittenti WHERE IDUtente = @idUtente AND IDCommittente = @idCommittente",
            new { idUtente, idCommittente }, cancellationToken: ct))).ToList();
        if (ruoli.Count == 0) return null; // utente di un altro committente
        var r = await conn.QuerySingleOrDefaultAsync<RigaScheda>(new CommandDefinition("""
            SELECT u.IDUtente AS Id, u.Cognome, u.Nome, u.CodiceFiscale, u.PartitaIva, l.UserID AS UserName,
                   CAST(ISNULL(u.Interno, 0) AS bit) AS Interno, l.DataInizio, l.DataFine
            FROM Utenti u LEFT JOIN Logins l ON l.IDUtente = u.IDUtente
            WHERE u.IDUtente = @idUtente
            """, new { idUtente }, cancellationToken: ct));
        return r is null ? null : new SchedaUtente
        {
            Id = r.Id, Cognome = r.Cognome, Nome = r.Nome, CodiceFiscale = r.CodiceFiscale, PartitaIva = r.PartitaIva,
            UserName = r.UserName, Interno = r.Interno, DataInizio = r.DataInizio, DataFine = r.DataFine, Ruoli = ruoli.Distinct().ToList(),
        };
    }

    public async Task AggiornaAsync(int idUtente, int idCommittente, IReadOnlyList<int> aggiungi, IReadOnlyList<int> togli, DateTime? dataFine, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);
        if (togli.Count > 0)
            await conn.ExecuteAsync(new CommandDefinition(
                "DELETE FROM UtentiCommittenti WHERE IDUtente = @idUtente AND IDCommittente = @idCommittente AND IDRuolo IN @togli",
                new { idUtente, idCommittente, togli }, tx, cancellationToken: ct));
        foreach (var ruolo in aggiungi)
            await conn.ExecuteAsync(new CommandDefinition(
                "INSERT INTO UtentiCommittenti (IDUtente, IDRuolo, IDCommittente) VALUES (@idUtente, @ruolo, @idCommittente)",
                new { idUtente, ruolo, idCommittente }, tx, cancellationToken: ct));
        await conn.ExecuteAsync(new CommandDefinition(
            "UPDATE Logins SET DataFine = @dataFine WHERE IDUtente = @idUtente",
            new { idUtente, dataFine }, tx, cancellationToken: ct));
        await tx.CommitAsync(ct);
    }

    public async Task<bool> UserNameUsatoAsync(string userName, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "SELECT COUNT(*) FROM Logins WHERE UserID = @userName", new { userName }, cancellationToken: ct)) > 0;
    }

    public async Task<int> InserisciAsync(NuovoUtente u, string password, int idCommittente, DateTime ora, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);
        var id = await conn.ExecuteScalarAsync<int>(new CommandDefinition("""
            INSERT INTO Utenti (IDTipoPersona, Cognome, Nome, CodiceFiscale, Interno) OUTPUT INSERTED.IDUtente
            VALUES (1, @Cognome, @Nome, @CodiceFiscale, @Interno)
            """, new { u.Cognome, u.Nome, u.CodiceFiscale, u.Interno }, tx, cancellationToken: ct));
        await conn.ExecuteAsync(new CommandDefinition("""
            INSERT INTO Logins (IDUtente, UserID, Password, DataInizio, Benvenuto) VALUES (@id, @UserName, @password, @ora, 1)
            """, new { id, u.UserName, password, ora }, tx, cancellationToken: ct));
        foreach (var ruolo in u.Ruoli)
            await conn.ExecuteAsync(new CommandDefinition(
                "INSERT INTO UtentiCommittenti (IDUtente, IDRuolo, IDCommittente) VALUES (@id, @ruolo, @idCommittente)",
                new { id, ruolo, idCommittente }, tx, cancellationToken: ct));
        await tx.CommitAsync(ct);
        return id;
    }

    public async Task ImpostaPasswordAsync(int idUtente, string password, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition(
            "UPDATE Logins SET Password = @password WHERE IDUtente = @idUtente", new { idUtente, password }, cancellationToken: ct));
    }
}
