using Dapper;
using SA.Application.Tariffari;
using SA.Infrastructure.Data;

namespace SA.Infrastructure.Tariffari;

/// <summary>Port parametrizzato di TariffarioController.RicercaTariffari / Aggiorna (DettagliTariffari + TipiTariffari).</summary>
public sealed class SqlTariffariRepository(ISqlConnectionFactory connections) : ITariffariRepository
{
    private const string Colonne = """
        d.IDDettaglioTariffario AS Id, d.IDTipoTariffario AS IdTipoTariffario, t.Codice AS CodiceTipo, t.TipoTariffario,
        d.Valore, d.ValoreMinimo, d.GiorniPagamento, d.DataInizio, d.DataFine, d.Principale, d.SenzaVeicoli,
        d.ConFornitoreEsterno, t.Percentuale
        """;

    public async Task<IReadOnlyList<RigaTariffa>> InVigoreAsync(IReadOnlyList<string> codiciTipo, int? idTipo, DateTime oggi, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        return (await conn.QueryAsync<RigaTariffa>(new CommandDefinition($"""
            SELECT {Colonne}
            FROM DettagliTariffari d
            INNER JOIN TipiTariffari t ON d.IDTipoTariffario = t.IDTipoTariffario
            WHERE t.Codice IN @codiciTipo
              AND ISNULL(d.Cancellato, 0) = 0
              AND (d.DataFine IS NULL OR d.DataFine > @oggi)
              AND (@idTipo IS NULL OR d.IDTipoTariffario = @idTipo)
            ORDER BY t.TipoTariffario, d.Principale, d.SenzaVeicoli, d.ConFornitoreEsterno, d.IDDettaglioTariffario
            """, new { codiciTipo, idTipo, oggi }, cancellationToken: ct))).ToList();
    }

    public async Task<IReadOnlyList<TipoTariffa>> TipiAsync(IReadOnlyList<string> codiciTipo, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        return (await conn.QueryAsync<TipoTariffa>(new CommandDefinition("""
            SELECT IDTipoTariffario AS Id, Codice, TipoTariffario AS Nome FROM TipiTariffari
            WHERE Codice IN @codiciTipo ORDER BY TipoTariffario
            """, new { codiciTipo }, cancellationToken: ct))).ToList();
    }

    public async Task<RigaTariffa?> LeggiAsync(int id, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        return await conn.QuerySingleOrDefaultAsync<RigaTariffa>(new CommandDefinition($"""
            SELECT {Colonne}
            FROM DettagliTariffari d
            INNER JOIN TipiTariffari t ON d.IDTipoTariffario = t.IDTipoTariffario
            WHERE d.IDDettaglioTariffario = @id AND ISNULL(d.Cancellato, 0) = 0
            """, new { id }, cancellationToken: ct));
    }

    public async Task<bool> AggiornaAsync(int id, DatiTariffa d, int idUtente, DateTime ora, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        return await conn.ExecuteAsync(new CommandDefinition("""
            UPDATE DettagliTariffari SET
                Valore = @Valore, GiorniPagamento = @GiorniPagamento, DataInizio = @DataInizio, DataFine = @DataFine,
                Principale = @Principale, SenzaVeicoli = @SenzaVeicoli, ConFornitoreEsterno = @ConFornitoreEsterno,
                IDUtenteOperatore = @idUtente, DataOperazione = @ora
            WHERE IDDettaglioTariffario = @id
            """, new { d.Valore, d.GiorniPagamento, d.DataInizio, d.DataFine, d.Principale, d.SenzaVeicoli, d.ConFornitoreEsterno, idUtente, ora, id },
            cancellationToken: ct)) > 0;
    }
}
