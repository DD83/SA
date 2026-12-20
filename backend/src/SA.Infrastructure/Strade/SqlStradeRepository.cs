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

            SELECT IDTratta AS Id, DenominazioneTratta AS Denominazione, DirezioneTratta AS Direzione,
                   DalKm AS DalMetri, AlKm AS AlMetri, Comune, Provincia, Regione, Circoscrizione
            FROM VistaGeografia WHERE IDStrada = @id
            ORDER BY DalKm, DenominazioneTratta, IDTratta;

            SELECT IDTratta, IDFornitore AS IdFornitore, Nominativo, TipoFornitore
            FROM VistaFornitoriPerZona WHERE IDStrada = @id
            ORDER BY IDTratta, Ordine, Nominativo;
            """, new { id }, cancellationToken: ct));
        var s = await multi.ReadSingleOrDefaultAsync<SchedaStrada>();
        if (s is null) return null;
        var tratte = (await multi.ReadAsync<TrattaStrada>()).ToList();
        var gestori = (await multi.ReadAsync<RigaGestore>()).ToLookup(g => g.IdTratta);
        return s with
        {
            // VistaGeografia può ripetere la tratta (es. più circoscrizioni): una riga per tratta.
            Tratte = tratte.DistinctBy(t => t.Id)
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
}
