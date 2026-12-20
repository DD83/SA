using Dapper;
using Microsoft.Extensions.Caching.Memory;
using SA.Application.Funzioni;
using SA.Infrastructure.Data;

namespace SA.Infrastructure.Funzioni;

/// <summary>Stessa logica di FunzioneController.getOggetto e del menu di MasterPage, in una sola query per utente.</summary>
public sealed class SqlFunzioniRepository(ISqlConnectionFactory connections, IMemoryCache cache) : IFunzioniRepository
{
    private static readonly TimeSpan Durata = TimeSpan.FromMinutes(5);

    private const string Sql = """
        SELECT TOP (1) IDFunzione FROM Funzioni WHERE CodFunzione = 'Menu' AND DataCancellazione IS NULL;

        SELECT f.IDFunzione AS Id, f.IDFunzionePadre AS IdPadre, f.CodFunzione AS Codice, f.Funzione AS Nome,
               f.DescrizioneEstesa AS Descrizione, f.LinkUrl, f.Ordine,
               CAST(ISNULL(f.Visibile, 0) AS bit) AS Visibile,
               s.Visualizza, s.Modifica, s.Inserisci, s.Elimina
        FROM Funzioni f
        INNER JOIN (
            SELECT rf.IDFunzione,
                   CAST(MAX(CAST(ISNULL(rf.Visualizza, 0) AS int)) AS bit) AS Visualizza,
                   CAST(MAX(CAST(ISNULL(rf.Modifica, 0) AS int)) AS bit) AS Modifica,
                   CAST(MAX(CAST(ISNULL(rf.Inserisci, 0) AS int)) AS bit) AS Inserisci,
                   CAST(MAX(CAST(ISNULL(rf.Elimina, 0) AS int)) AS bit) AS Elimina
            FROM RuoliFunzioni rf
            INNER JOIN UtentiCommittenti uc ON uc.IDRuolo = rf.IDRuolo
            WHERE uc.IDUtente = @idUtente AND uc.IDCommittente = @idCommittente
            GROUP BY rf.IDFunzione
        ) s ON s.IDFunzione = f.IDFunzione
        WHERE f.DataCancellazione IS NULL;
        """;

    public async Task<PermessiUtente> PerUtenteAsync(int idUtente, int idCommittente, CancellationToken ct)
    {
        var chiave = $"funzioni:{idUtente}:{idCommittente}";
        if (cache.TryGetValue(chiave, out PermessiUtente? trovati) && trovati is not null)
            return trovati;

        await using var conn = await connections.OpenAsync(ct);
        await using var multi = await conn.QueryMultipleAsync(new CommandDefinition(
            Sql, new { idUtente, idCommittente }, cancellationToken: ct));
        var radice = (await multi.ReadAsync<int?>()).FirstOrDefault();
        var funzioni = (await multi.ReadAsync<FunzioneUtente>()).ToList();

        var permessi = new PermessiUtente(radice, funzioni);
        cache.Set(chiave, permessi, Durata);
        return permessi;
    }
}
