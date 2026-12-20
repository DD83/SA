using Dapper;
using SA.Application.Assicurazioni;
using SA.Application.Fornitori;
using SA.Infrastructure.Data;

namespace SA.Infrastructure.Assicurazioni;

/// <summary>Port parametrizzato di AssicurazioneController.RicercaAssicurazioni / Aggiorna.</summary>
public sealed class SqlAssicurazioniRepository(ISqlConnectionFactory connections) : IAssicurazioniRepository
{
    private static string Like(string s) => s.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_").Replace("[", "\\[");

    private const string Nome = "u.Cognome + ISNULL(', ' + u.Nome, '')";

    public async Task<ElencoAssicurazioni> CercaAsync(string codiceTipo, string? testo, int pagina, int dimensione, CancellationToken ct)
    {
        var from = $"""
            FROM Assicurazioni a
            INNER JOIN Utenti u ON u.IDUtente = a.IDUtente
            INNER JOIN TipiAssicurazioni ta ON ta.IDTipoAssicurazione = a.IDTipoAssicurazione
            LEFT JOIN VistaIndirizzi vi ON vi.IDIndirizzo = u.IDIndirizzoResidenza
            WHERE ta.Codice = @codiceTipo AND ISNULL(a.Cancellato, 0) = 0
              AND (@testo IS NULL OR {Nome} LIKE '%' + @testo + '%' ESCAPE '\')
            """;
        var sql = $"""
            SELECT COUNT(*) {from};
            SELECT a.IDAssicurazione AS Id, {Nome} AS Denominazione,
                   (SELECT gu.Cognome + ISNULL(', ' + gu.Nome, '') FROM Assicurazioni g INNER JOIN Utenti gu ON gu.IDUtente = g.IDUtente
                    WHERE g.IDAssicurazione = a.IDAssicurazionePadre) AS Gruppo,
                   vi.Comune, vi.SiglaProvincia,
                   (SELECT TOP 1 Valore FROM VistaContattiUtenti c WHERE c.idutente = u.IDUtente AND c.Codice = 'Email' AND c.predefinito = 1) AS Email,
                   (SELECT TOP 1 Valore FROM VistaContattiUtenti c WHERE c.idutente = u.IDUtente AND c.Codice = 'Tel' AND c.predefinito = 1) AS Telefono
            {from}
            ORDER BY u.Cognome, u.Nome, a.IDAssicurazione
            OFFSET @salta ROWS FETCH NEXT @dimensione ROWS ONLY;
            """;
        await using var conn = await connections.OpenAsync(ct);
        await using var multi = await conn.QueryMultipleAsync(new CommandDefinition(sql, new
        {
            codiceTipo, testo = testo is null ? null : Like(testo), salta = (pagina - 1) * dimensione, dimensione,
        }, cancellationToken: ct));
        var totale = await multi.ReadSingleAsync<int>();
        return new ElencoAssicurazioni((await multi.ReadAsync<RigaAssicurazione>()).ToList(), totale, pagina, dimensione);
    }

    private sealed record RigaScheda
    {
        public int Id { get; init; }
        public int IdUtente { get; init; }
        public string? CodiceTipo { get; init; }
        public string? Denominazione { get; init; }
        public string? CodiceFiscale { get; init; }
        public string? PartitaIva { get; init; }
        public string? Indirizzo { get; init; }
        public string? Civico { get; init; }
        public string? Cap { get; init; }
        public string? Comune { get; init; }
        public string? SiglaProvincia { get; init; }
        public string? Regione { get; init; }
        public string? Gruppo { get; init; }
        public int? IdGruppo { get; init; }
        public string? Note { get; init; }
        public int? CodiceAnia { get; init; }
        public bool InvioMailTrasparenza { get; init; }
        public string? EmailTrasparenza { get; init; }
        public string? EmailResocontiTrasparenza { get; init; }
    }

    public async Task<SchedaAssicurazione?> LeggiAsync(int id, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        var r = await conn.QuerySingleOrDefaultAsync<RigaScheda>(new CommandDefinition($"""
            SELECT a.IDAssicurazione AS Id, u.IDUtente AS IdUtente, ta.Codice AS CodiceTipo, {Nome} AS Denominazione,
                   u.CodiceFiscale, u.PartitaIva, vi.Indirizzo, vi.Civico, vi.Cap, vi.Comune, vi.SiglaProvincia, vi.Regione,
                   (SELECT gu.Cognome + ISNULL(', ' + gu.Nome, '') FROM Assicurazioni g INNER JOIN Utenti gu ON gu.IDUtente = g.IDUtente
                    WHERE g.IDAssicurazione = a.IDAssicurazionePadre) AS Gruppo,
                   a.IDAssicurazionePadre AS IdGruppo, a.Note, a.CodiceAnia, CAST(ISNULL(a.InvioMailTrasparenza, 0) AS bit) AS InvioMailTrasparenza,
                   a.EmailTrasparenza, a.EmailResocontiTrasparenza
            FROM Assicurazioni a
            INNER JOIN Utenti u ON u.IDUtente = a.IDUtente
            INNER JOIN TipiAssicurazioni ta ON ta.IDTipoAssicurazione = a.IDTipoAssicurazione
            LEFT JOIN VistaIndirizzi vi ON vi.IDIndirizzo = u.IDIndirizzoResidenza
            WHERE a.IDAssicurazione = @id AND ISNULL(a.Cancellato, 0) = 0
            """, new { id }, cancellationToken: ct));
        if (r is null) return null;
        var contatti = (await conn.QueryAsync<Contatto>(new CommandDefinition("""
            SELECT TipoContatto AS Tipo, Valore, Referente, CAST(ISNULL(predefinito, 0) AS bit) AS Predefinito
            FROM VistaContattiUtenti WHERE idutente = @u ORDER BY TipoContatto, Valore
            """, new { u = r.IdUtente }, cancellationToken: ct))).ToList();
        var compagnie = (await conn.QueryAsync<VoceSemplice>(new CommandDefinition($"""
            SELECT a.IDAssicurazione AS Id, {Nome} AS Nome FROM Assicurazioni a INNER JOIN Utenti u ON u.IDUtente = a.IDUtente
            WHERE a.IDAssicurazionePadre = @id AND ISNULL(a.Cancellato, 0) = 0 ORDER BY u.Cognome, u.Nome
            """, new { id }, cancellationToken: ct))).ToList();
        return new SchedaAssicurazione
        {
            Id = r.Id, IdUtente = r.IdUtente, CodiceTipo = r.CodiceTipo, Denominazione = r.Denominazione, CodiceFiscale = r.CodiceFiscale, PartitaIva = r.PartitaIva,
            Indirizzo = r.Indirizzo, Civico = r.Civico, Cap = r.Cap, Comune = r.Comune, SiglaProvincia = r.SiglaProvincia, Regione = r.Regione,
            Gruppo = r.Gruppo,
            Dati = new DatiAssicurazione
            {
                Note = r.Note, IdGruppo = r.IdGruppo, CodiceAnia = r.CodiceAnia, InvioMailTrasparenza = r.InvioMailTrasparenza,
                EmailTrasparenza = r.EmailTrasparenza, EmailResocontiTrasparenza = r.EmailResocontiTrasparenza,
            },
            Contatti = contatti,
            Compagnie = compagnie,
        };
    }

    public async Task<IReadOnlyList<VoceSemplice>> GruppiAsync(CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        return (await conn.QueryAsync<VoceSemplice>(new CommandDefinition($"""
            SELECT a.IDAssicurazione AS Id, {Nome} AS Nome
            FROM Assicurazioni a
            INNER JOIN Utenti u ON u.IDUtente = a.IDUtente
            INNER JOIN TipiAssicurazioni ta ON ta.IDTipoAssicurazione = a.IDTipoAssicurazione
            WHERE ta.Codice = 'GrupAss' AND ISNULL(a.Cancellato, 0) = 0
            ORDER BY u.Cognome, u.Nome
            """, cancellationToken: ct))).ToList();
    }

    public async Task<bool> AggiornaAsync(int id, DatiAssicurazione d, int idUtente, DateTime ora, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        return await conn.ExecuteAsync(new CommandDefinition("""
            UPDATE Assicurazioni SET
                Note = @Note, IDAssicurazionePadre = @IdGruppo, CodiceAnia = @CodiceAnia, InvioMailTrasparenza = @InvioMailTrasparenza,
                EmailTrasparenza = @EmailTrasparenza, EmailResocontiTrasparenza = @EmailResocontiTrasparenza,
                IDUtenteOperatore = @idUtente, DataOperazione = @ora
            WHERE IDAssicurazione = @id
            """, new { d.Note, d.IdGruppo, d.CodiceAnia, d.InvioMailTrasparenza, d.EmailTrasparenza, d.EmailResocontiTrasparenza, idUtente, ora, id },
            cancellationToken: ct)) > 0;
    }
}
