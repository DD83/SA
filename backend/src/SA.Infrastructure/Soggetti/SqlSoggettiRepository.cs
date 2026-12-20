using Dapper;
using Microsoft.Data.SqlClient;
using SA.Application.Soggetti;
using SA.Infrastructure.Data;

namespace SA.Infrastructure.Soggetti;

/// <summary>Port di PersonaController / IndirizzoController / ContattoController (Utenti, Indirizzi, Contatti, CollegamentiContattiUtenti).</summary>
public sealed class SqlSoggettiRepository(ISqlConnectionFactory connections) : ISoggettiRepository
{
    private sealed record Riga(int IdUtente, int TipoPersona, string? Cognome, string? Nome, string? CodiceFiscale, string? PartitaIva,
        int? IdIndirizzo, string? Indirizzo, string? Civico, string? Cap, int? IdComune, string? Comune, string? SiglaProvincia);

    public async Task<Soggetto?> LeggiAsync(int idUtente, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        await using var multi = await conn.QueryMultipleAsync(new CommandDefinition("""
            SELECT u.IDUtente AS IdUtente, u.IDTipoPersona AS TipoPersona, u.Cognome, u.Nome, u.CodiceFiscale, u.PartitaIva,
                   i.IDIndirizzo AS IdIndirizzo, i.Indirizzo, i.Civico, i.Cap, i.IDComune AS IdComune, c.Comune, p.Sigla AS SiglaProvincia
            FROM Utenti u
            LEFT JOIN Indirizzi i ON i.IDIndirizzo = u.IDIndirizzoResidenza
            LEFT JOIN Comuni c ON c.IDComune = i.IDComune
            LEFT JOIN Province p ON p.IDProvincia = c.IDProvincia
            WHERE u.IDUtente = @idUtente;

            SELECT k.IDContatto AS Id, k.IDTipoContatto AS IdTipoContatto, t.TipoContatto AS Tipo, k.Valore, k.Referente, k.Predefinito
            FROM CollegamentiContattiUtenti cu
            INNER JOIN Contatti k ON k.IDContatto = cu.IDContatto
            INNER JOIN TipiContatti t ON t.IDTipoContatto = k.IDTipoContatto
            WHERE cu.IDUtente = @idUtente
            ORDER BY t.Ordine, t.TipoContatto, k.IDContatto;
            """, new { idUtente }, cancellationToken: ct));
        var r = await multi.ReadSingleOrDefaultAsync<Riga>();
        if (r is null) return null;
        var contatti = (await multi.ReadAsync<ContattoSoggetto>()).ToList();
        return new Soggetto
        {
            IdUtente = r.IdUtente, TipoPersona = r.TipoPersona, Cognome = r.Cognome, Nome = r.Nome,
            CodiceFiscale = r.CodiceFiscale, PartitaIva = r.PartitaIva,
            Indirizzo = r.IdIndirizzo is null ? null : new IndirizzoSoggetto
            {
                Indirizzo = r.Indirizzo, Civico = r.Civico, Cap = r.Cap, IdComune = r.IdComune, Comune = r.Comune, SiglaProvincia = r.SiglaProvincia,
            },
            Contatti = contatti,
        };
    }

    public async Task SalvaAsync(Soggetto s, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);
        try
        {
            await conn.ExecuteAsync(new CommandDefinition("""
                UPDATE Utenti SET IDTipoPersona = @TipoPersona, Cognome = @Cognome, Nome = @Nome, CodiceFiscale = @CodiceFiscale, PartitaIva = @PartitaIva
                WHERE IDUtente = @IdUtente
                """, new { s.TipoPersona, s.Cognome, s.Nome, s.CodiceFiscale, s.PartitaIva, s.IdUtente }, tx, cancellationToken: ct));

            if (s.Indirizzo is { } i)
            {
                var idIndirizzo = await conn.ExecuteScalarAsync<int?>(new CommandDefinition(
                    "SELECT IDIndirizzoResidenza FROM Utenti WHERE IDUtente = @IdUtente", new { s.IdUtente }, tx, cancellationToken: ct));
                if (idIndirizzo is int id)
                    await conn.ExecuteAsync(new CommandDefinition(
                        "UPDATE Indirizzi SET Indirizzo = @Indirizzo, Civico = @Civico, Cap = @Cap, IDComune = @IdComune WHERE IDIndirizzo = @id",
                        new { i.Indirizzo, i.Civico, i.Cap, i.IdComune, id }, tx, cancellationToken: ct));
                else
                {
                    var nuovo = await conn.ExecuteScalarAsync<int>(new CommandDefinition("""
                        INSERT INTO Indirizzi (Indirizzo, Civico, Cap, IDComune) OUTPUT INSERTED.IDIndirizzo VALUES (@Indirizzo, @Civico, @Cap, @IdComune)
                        """, new { i.Indirizzo, i.Civico, i.Cap, i.IdComune }, tx, cancellationToken: ct));
                    // Come il vecchio PersonaController: senza recapito specifico, il recapito è la residenza.
                    await conn.ExecuteAsync(new CommandDefinition("""
                        UPDATE Utenti SET IDIndirizzoResidenza = @nuovo, IDIndirizzoRecapito = ISNULL(IDIndirizzoRecapito, @nuovo) WHERE IDUtente = @IdUtente
                        """, new { nuovo, s.IdUtente }, tx, cancellationToken: ct));
                }
            }

            var esistenti = (await conn.QueryAsync<int>(new CommandDefinition(
                "SELECT IDContatto FROM CollegamentiContattiUtenti WHERE IDUtente = @IdUtente", new { s.IdUtente }, tx, cancellationToken: ct))).ToHashSet();
            var tenuti = s.Contatti.Where(c => c.Id is int id && esistenti.Contains(id)).Select(c => c.Id!.Value).ToHashSet();
            var tolti = esistenti.Except(tenuti).ToList();
            if (tolti.Count > 0)
            {
                await conn.ExecuteAsync(new CommandDefinition(
                    "DELETE FROM CollegamentiContattiUtenti WHERE IDUtente = @IdUtente AND IDContatto IN @tolti", new { s.IdUtente, tolti }, tx, cancellationToken: ct));
                await conn.ExecuteAsync(new CommandDefinition("""
                    DELETE FROM Contatti WHERE IDContatto IN @tolti
                      AND NOT EXISTS (SELECT 1 FROM CollegamentiContattiUtenti x WHERE x.IDContatto = Contatti.IDContatto)
                      AND NOT EXISTS (SELECT 1 FROM CollegamentiSediAssicurazione x WHERE x.IDContatto = Contatti.IDContatto)
                    """, new { tolti }, tx, cancellationToken: ct));
            }
            foreach (var c in s.Contatti)
            {
                if (c.Id is int id && tenuti.Contains(id))
                    await conn.ExecuteAsync(new CommandDefinition("""
                        UPDATE Contatti SET IDTipoContatto = @IdTipoContatto, Valore = @Valore, Referente = @Referente, Predefinito = @Predefinito
                        WHERE IDContatto = @id
                        """, new { c.IdTipoContatto, c.Valore, c.Referente, c.Predefinito, id }, tx, cancellationToken: ct));
                else
                    await conn.ExecuteAsync(new CommandDefinition("""
                        DECLARE @n TABLE (id int);
                        INSERT INTO Contatti (IDTipoContatto, Valore, Referente, Predefinito) OUTPUT INSERTED.IDContatto INTO @n
                        VALUES (@IdTipoContatto, @Valore, @Referente, @Predefinito);
                        INSERT INTO CollegamentiContattiUtenti (IDUtente, IDContatto) SELECT @IdUtente, id FROM @n;
                        """, new { c.IdTipoContatto, c.Valore, c.Referente, c.Predefinito, s.IdUtente }, tx, cancellationToken: ct));
            }
            await tx.CommitAsync(ct);
        }
        catch (SqlException e) when (e.Number is 2601 or 2627)
        {
            await tx.RollbackAsync(ct);
            throw new DatiDuplicatiException("Dati già presenti in un altro soggetto (codice fiscale, partita IVA o contatto).");
        }
    }

    public async Task<IReadOnlyList<TipoContatto>> TipiContattoAsync(CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        return (await conn.QueryAsync<TipoContatto>(new CommandDefinition(
            "SELECT IDTipoContatto AS Id, Codice, TipoContatto AS Nome FROM TipiContatti ORDER BY Ordine, TipoContatto", cancellationToken: ct))).ToList();
    }

    public async Task<IReadOnlyList<ComuneDto>> CercaComuniAsync(string testo, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        var like = testo.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_").Replace("[", "\\[") + "%";
        return (await conn.QueryAsync<ComuneDto>(new CommandDefinition("""
            SELECT TOP 20 c.IDComune AS Id, c.Comune AS Nome, p.Sigla AS SiglaProvincia, c.Cap
            FROM Comuni c LEFT JOIN Province p ON p.IDProvincia = c.IDProvincia
            WHERE c.Comune LIKE @like ESCAPE '\'
            ORDER BY CASE WHEN c.Comune = @testo THEN 0 ELSE 1 END, c.Comune
            """, new { like, testo }, cancellationToken: ct))).ToList();
    }

    public async Task<ComuneDto?> ComuneAsync(int id, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        return await conn.QuerySingleOrDefaultAsync<ComuneDto>(new CommandDefinition("""
            SELECT c.IDComune AS Id, c.Comune AS Nome, p.Sigla AS SiglaProvincia, c.Cap
            FROM Comuni c LEFT JOIN Province p ON p.IDProvincia = c.IDProvincia WHERE c.IDComune = @id
            """, new { id }, cancellationToken: ct));
    }
}
