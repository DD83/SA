using System.Data;
using Dapper;
using SA.Application.Allegati;
using SA.Infrastructure.Data;

namespace SA.Infrastructure.Allegati;

/// <summary>
/// Stessa struttura del vecchio ElementoFascicoloController/RisorsaController:
/// una riga in CollegamentiDocumenti (tipo 3 = Allegato) e una risorsa creata con varie.InsertRisorseImmagini
/// con chiavi (-1, CollegamentiDocumenti, Allegato, IDCollegamentoDocumenti). Il file su Azure si chiama come l'ID della risorsa.
/// </summary>
public sealed class SqlAllegatiRepository(ISqlConnectionFactory connections) : IAllegatiRepository
{
    private const int TipoAllegato = 3;

    public async Task<int> AggiungiAsync(int idDocumento, string chiave, string nomeFile, int idUtente, DateTime ora,
        Func<int, Task> salvaFile, CancellationToken ct)
    {
        await using var c = await connections.OpenAsync(ct);
        await using var tx = await c.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);

        var idCollegamento = await c.ExecuteScalarAsync<int>(new CommandDefinition("""
            INSERT INTO CollegamentiDocumenti
                (IDDatiDocumento, Chiave, Descrizione, NomeAllegato, IDTipoCollegamentoDocumenti, IDUtenteInserimento, DataInserimento)
            VALUES (@idDocumento, @chiave, @nomeFile, @nomeFile, @tipo, @idUtente, @ora);
            SELECT CAST(SCOPE_IDENTITY() AS int);
            """, new { idDocumento, chiave, nomeFile, tipo = TipoAllegato, idUtente, ora }, tx, cancellationToken: ct));

        var idRisorsa = await c.ExecuteScalarAsync<int>(new CommandDefinition("varie.InsertRisorseImmagini", new
        {
            Chiave1 = "-1",
            Chiave2 = "CollegamentiDocumenti",
            Chiave3 = "Allegato",
            Chiave4 = idCollegamento.ToString(System.Globalization.CultureInfo.InvariantCulture),
            NomeFile = nomeFile,
            Versione = 0,
        }, tx, commandType: CommandType.StoredProcedure, cancellationToken: ct));

        // Come il vecchio servizio: la prima foto segna la data di acquisizione sulla pratica.
        await c.ExecuteAsync(new CommandDefinition(
            "UPDATE Pratiche SET DataAcquisizioneFoto = @ora WHERE IDDatiDocumento = @idDocumento AND DataAcquisizioneFoto IS NULL",
            new { ora, idDocumento }, tx, cancellationToken: ct));

        await salvaFile(idRisorsa);
        await tx.CommitAsync(ct);
        return idRisorsa;
    }
}
