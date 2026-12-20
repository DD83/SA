using Dapper;
using SA.Application.Strade;
using SA.Infrastructure.Data;

namespace SA.Infrastructure.Strade;

/// <summary>Port parametrizzato di ZonaController.RicercaStrade / GetStrada / GetTratte (Strade, TipiStrade, VistaGeografia).</summary>
public sealed class SqlStradeRepository(ISqlConnectionFactory connections) : IStradeRepository
{
    private static string Like(string s) => s.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_").Replace("[", "\\[");

    public async Task<ElencoStrade> CercaAsync(bool autostrade, string? testo, int pagina, int dimensione, CancellationToken ct)
    {
        const string From = """
            FROM Strade s
            INNER JOIN TipiStrade ts ON ts.IDTipoStrada = s.IDTipoStrada
            WHERE ((@autostrade = 1 AND ts.Codice = 'A') OR (@autostrade = 0 AND ts.Codice <> 'A'))
              AND (@testo IS NULL OR s.NomeStrada LIKE '%' + @testo + '%' ESCAPE '\' OR s.NumeroStrada LIKE '%' + @testo + '%' ESCAPE '\')
            """;
        var sql = $"""
            SELECT COUNT(*) {From};
            SELECT s.IDStrada AS Id, s.NomeStrada, s.NumeroStrada, ts.TipoStrada,
                   (SELECT COUNT(*) FROM Tratte t WHERE t.IDStrada = s.IDStrada) AS Tratte
            {From}
            ORDER BY s.NomeStrada, s.IDStrada
            OFFSET @salta ROWS FETCH NEXT @dimensione ROWS ONLY;
            """;
        await using var conn = await connections.OpenAsync(ct);
        await using var multi = await conn.QueryMultipleAsync(new CommandDefinition(sql, new
        {
            autostrade,
            testo = testo is null ? null : Like(testo),
            salta = (pagina - 1) * dimensione,
            dimensione,
        }, cancellationToken: ct));
        var totale = await multi.ReadSingleAsync<int>();
        var righe = (await multi.ReadAsync<RigaStrada>()).ToList();
        return new ElencoStrade(righe, totale, pagina, dimensione);
    }

    private sealed record RigaGestore(int IdTratta, int IdFornitore, string? Nominativo, string? TipoFornitore);

    public async Task<SchedaStrada?> LeggiAsync(int id, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        await using var multi = await conn.QueryMultipleAsync(new CommandDefinition("""
            SELECT s.IDStrada AS Id, s.NomeStrada, s.NumeroStrada, ts.Codice AS CodiceTipoStrada, ts.TipoStrada
            FROM Strade s INNER JOIN TipiStrade ts ON ts.IDTipoStrada = s.IDTipoStrada
            WHERE s.IDStrada = @id;

            SELECT t.IDTratta AS Id, t.Denominazione, t.Direzione, t.Dal AS DalMetri, t.Al AS AlMetri, c.Comune, p.Provincia, r.Regione,
                   ci.Circoscrizione, t.IDComune AS IdComune, t.IDCircoscrizione AS IdCircoscrizione, t.Inizio, t.Fine, t.CAP AS Cap
            FROM Tratte t
            LEFT JOIN Comuni c ON c.IDComune = t.IDComune
            LEFT JOIN Province p ON p.IDProvincia = c.IDProvincia
            LEFT JOIN Regioni r ON r.IDRegione = p.IDRegione
            LEFT JOIN Circoscrizioni ci ON ci.IDCircoscrizione = t.IDCircoscrizione
            WHERE t.IDStrada = @id
            ORDER BY t.Dal, t.Denominazione, t.IDTratta;

            SELECT z.IDTratta, z.IDFornitore AS IdFornitore, vf.Nominativo, vf.TipoFornitore
            FROM CollegamentiFornitoriZone z
            INNER JOIN Tratte t ON t.IDTratta = z.IDTratta
            INNER JOIN VistaFornitori vf ON vf.IDFornitore = z.IDFornitore
            WHERE t.IDStrada = @id
            ORDER BY z.IDTratta, z.Ordine, vf.Nominativo;
            """, new { id }, cancellationToken: ct));
        var s = await multi.ReadSingleOrDefaultAsync<SchedaStrada>();
        if (s is null) return null;
        var tratte = (await multi.ReadAsync<TrattaStrada>()).ToList();
        var gestori = (await multi.ReadAsync<RigaGestore>()).ToLookup(g => g.IdTratta);
        return s with
        {
            Tratte = tratte
                .Select(t => t with { Gestori = gestori[t.Id].Select(g => new GestoreTratta(g.IdFornitore, g.Nominativo, g.TipoFornitore)).DistinctBy(g => g.IdFornitore).ToList() })
                .ToList(),
        };
    }

    public async Task<bool> AggiornaAsync(int id, DatiStrada dati, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        return await conn.ExecuteAsync(new CommandDefinition(
            "UPDATE Strade SET NomeStrada = @NomeStrada, NumeroStrada = @NumeroStrada WHERE IDStrada = @id",
            new { dati.NomeStrada, dati.NumeroStrada, id }, cancellationToken: ct)) > 0;
    }

    public async Task<IReadOnlyList<TipoStradaDto>> TipiStradaAsync(CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        return (await conn.QueryAsync<TipoStradaDto>(new CommandDefinition(
            "SELECT IDTipoStrada AS Id, Codice, TipoStrada AS Nome FROM TipiStrade ORDER BY TipoStrada", cancellationToken: ct))).ToList();
    }

    // Tratte ha un trigger (Tr_AssociaTratteCommerciali): niente OUTPUT diretto, si usa OUTPUT INTO una variabile tabella.
    private const string InserisciTratta = """
        DECLARE @n TABLE (id int);
        INSERT INTO Tratte (IDStrada, Denominazione, Direzione, Dal, Al, IDComune, IDCircoscrizione, Inizio, Fine, CAP)
        OUTPUT INSERTED.IDTratta INTO @n
        VALUES (@idStrada, @Denominazione, @Direzione, @Dal, @Al, @IdComune, @IdCircoscrizione, @Inizio, @Fine, @Cap);
        SELECT id FROM @n;
        """;

    private static object Par(int idStrada, TrattaDb t) =>
        new { idStrada, t.Denominazione, t.Direzione, t.Dal, t.Al, t.IdComune, t.IdCircoscrizione, t.Inizio, t.Fine, t.Cap };

    private static async Task SalvaGestori(System.Data.Common.DbConnection conn, System.Data.Common.DbTransaction tx, int idTratta, IReadOnlyList<int> gestori, CancellationToken ct)
    {
        await conn.ExecuteAsync(new CommandDefinition("DELETE FROM CollegamentiFornitoriZone WHERE IDTratta = @idTratta", new { idTratta }, tx, cancellationToken: ct));
        for (var i = 0; i < gestori.Count; i++)
            await conn.ExecuteAsync(new CommandDefinition(
                "INSERT INTO CollegamentiFornitoriZone (IDFornitore, IDTratta, Ordine) VALUES (@f, @idTratta, @o)",
                new { f = gestori[i], idTratta, o = i + 1 }, tx, cancellationToken: ct));
    }

    public async Task<int> InserisciStradaAsync(int idTipoStrada, string nome, string? numero, TrattaDb? primaTratta, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);
        var id = await conn.ExecuteScalarAsync<int>(new CommandDefinition("""
            INSERT INTO Strade (IDTipoStrada, NomeStrada, NumeroStrada) OUTPUT INSERTED.IDStrada VALUES (@idTipoStrada, @nome, @numero)
            """, new { idTipoStrada, nome, numero }, tx, cancellationToken: ct));
        if (primaTratta is not null)
        {
            var idTratta = await conn.ExecuteScalarAsync<int>(new CommandDefinition(InserisciTratta, Par(id, primaTratta), tx, cancellationToken: ct));
            await SalvaGestori(conn, tx, idTratta, primaTratta.Gestori, ct);
        }
        await tx.CommitAsync(ct);
        return id;
    }

    public async Task<int> InserisciTrattaAsync(int idStrada, TrattaDb tratta, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);
        var id = await conn.ExecuteScalarAsync<int>(new CommandDefinition(InserisciTratta, Par(idStrada, tratta), tx, cancellationToken: ct));
        await SalvaGestori(conn, tx, id, tratta.Gestori, ct);
        await tx.CommitAsync(ct);
        return id;
    }

    public async Task<bool> AggiornaTrattaAsync(int idStrada, int idTratta, TrattaDb t, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);
        var n = await conn.ExecuteAsync(new CommandDefinition("""
            UPDATE Tratte SET Denominazione = @Denominazione, Direzione = @Direzione, Dal = @Dal, Al = @Al, IDComune = @IdComune,
                IDCircoscrizione = @IdCircoscrizione, Inizio = @Inizio, Fine = @Fine, CAP = @Cap
            WHERE IDTratta = @idTratta AND IDStrada = @idStrada
            """, new { t.Denominazione, t.Direzione, t.Dal, t.Al, t.IdComune, t.IdCircoscrizione, t.Inizio, t.Fine, t.Cap, idTratta, idStrada },
            tx, cancellationToken: ct));
        if (n > 0) await SalvaGestori(conn, tx, idTratta, t.Gestori, ct);
        await tx.CommitAsync(ct);
        return n > 0;
    }

    public async Task<bool> TrattaUsataAsync(int idTratta, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition("""
            SELECT CASE WHEN EXISTS (SELECT 1 FROM Pratiche WHERE IDTratta = @idTratta)
                          OR EXISTS (SELECT 1 FROM Trasparenza WHERE IDTratta = @idTratta) THEN 1 ELSE 0 END
            """, new { idTratta }, cancellationToken: ct)) == 1;
    }

    public async Task EliminaTrattaAsync(int idStrada, int idTratta, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition("""
            DELETE z FROM CollegamentiFornitoriZone z INNER JOIN Tratte t ON t.IDTratta = z.IDTratta WHERE z.IDTratta = @idTratta AND t.IDStrada = @idStrada;
            DELETE FROM Tratte WHERE IDTratta = @idTratta AND IDStrada = @idStrada;
            """, new { idTratta, idStrada }, tx, cancellationToken: ct));
        await tx.CommitAsync(ct);
    }

    public async Task<bool> ComuneEsisteAsync(int idComune, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "SELECT COUNT(*) FROM Comuni WHERE IDComune = @idComune", new { idComune }, cancellationToken: ct)) > 0;
    }

    public async Task<IReadOnlyList<VoceGeo>> CircoscrizioniAsync(int idComune, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        return (await conn.QueryAsync<VoceGeo>(new CommandDefinition(
            "SELECT IDCircoscrizione AS Id, Circoscrizione AS Nome FROM Circoscrizioni WHERE IDComune = @idComune ORDER BY Circoscrizione",
            new { idComune }, cancellationToken: ct))).ToList();
    }

    public async Task<IReadOnlyList<GestoreTratta>> CercaGestoriAsync(string? testo, IReadOnlyList<int>? ids, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        var like = testo is null ? null : "%" + Like(testo) + "%";
        var filtro = ids is null ? @"AND ISNULL(Abilitato, 0) = 1 AND Nominativo LIKE @like ESCAPE '\'" : "AND IDFornitore IN @ids";
        return (await conn.QueryAsync<GestoreTratta>(new CommandDefinition($"""
            SELECT TOP 30 IDFornitore AS IdFornitore, Nominativo, TipoFornitore FROM VistaFornitori
            WHERE ISNULL(Cancellato, 0) = 0
              {filtro}
            ORDER BY Nominativo
            """, new { like, ids = ids ?? [] }, cancellationToken: ct))).ToList();
    }
}
