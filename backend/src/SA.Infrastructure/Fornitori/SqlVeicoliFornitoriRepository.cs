using Dapper;
using SA.Application.Fornitori;
using SA.Infrastructure.Data;

namespace SA.Infrastructure.Fornitori;

/// <summary>Veicoli dei fornitori: Veicoli + CollegamentiFornitoriVeicoli (port di VeicoloController).</summary>
public sealed class SqlVeicoliFornitoriRepository(ISqlConnectionFactory connections) : IVeicoliFornitoriRepository
{
    public async Task<IReadOnlyList<ModelloVeicolo>> ModelliAsync(CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        return (await conn.QueryAsync<ModelloVeicolo>(new CommandDefinition("""
            SELECT mo.IDModelloVeicolo AS Id, ma.Marca + ' ' + mo.Modello AS Nome
            FROM ModelliVeicoli mo INNER JOIN MarcheVeicoli ma ON ma.IDMarcaVeicolo = mo.IDMarcaVeicolo
            ORDER BY ma.Marca, mo.Modello
            """, cancellationToken: ct))).ToList();
    }

    public async Task<int> InserisciAsync(int idFornitore, DatiVeicolo d, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);
        var id = await conn.ExecuteScalarAsync<int>(new CommandDefinition("""
            INSERT INTO Veicoli (IDModelloVeicolo, Targa, Telaio, GPSAttivo, NumeroSerialeGPS, MatricolaDotazione)
            OUTPUT INSERTED.IDVeicolo
            VALUES (@IdModello, @Targa, @Telaio, @GpsAttivo, @NumeroSerialeGps, @MatricolaDotazione)
            """, new { d.IdModello, d.Targa, d.Telaio, d.GpsAttivo, d.NumeroSerialeGps, d.MatricolaDotazione }, tx, cancellationToken: ct));
        await conn.ExecuteAsync(new CommandDefinition(
            "INSERT INTO CollegamentiFornitoriVeicoli (IDFornitore, IDVeicolo) VALUES (@idFornitore, @id)",
            new { idFornitore, id }, tx, cancellationToken: ct));
        await tx.CommitAsync(ct);
        return id;
    }

    public async Task<bool> AggiornaAsync(int idFornitore, int idVeicolo, DatiVeicolo d, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        return await conn.ExecuteAsync(new CommandDefinition("""
            UPDATE v SET IDModelloVeicolo = @IdModello, Targa = @Targa, Telaio = @Telaio, GPSAttivo = @GpsAttivo,
                         NumeroSerialeGPS = @NumeroSerialeGps, MatricolaDotazione = @MatricolaDotazione
            FROM Veicoli v INNER JOIN CollegamentiFornitoriVeicoli c ON c.IDVeicolo = v.IDVeicolo
            WHERE v.IDVeicolo = @idVeicolo AND c.IDFornitore = @idFornitore AND v.DataCancellazione IS NULL
            """, new { d.IdModello, d.Targa, d.Telaio, d.GpsAttivo, d.NumeroSerialeGps, d.MatricolaDotazione, idVeicolo, idFornitore },
            cancellationToken: ct)) > 0;
    }

    public async Task<bool> EliminaAsync(int idFornitore, int idVeicolo, int idUtente, DateTime ora, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        return await conn.ExecuteAsync(new CommandDefinition("""
            UPDATE v SET DataCancellazione = @ora, IDUtenteCancellazione = @idUtente
            FROM Veicoli v INNER JOIN CollegamentiFornitoriVeicoli c ON c.IDVeicolo = v.IDVeicolo
            WHERE v.IDVeicolo = @idVeicolo AND c.IDFornitore = @idFornitore AND v.DataCancellazione IS NULL
            """, new { ora, idUtente, idVeicolo, idFornitore }, cancellationToken: ct)) > 0;
    }
}
