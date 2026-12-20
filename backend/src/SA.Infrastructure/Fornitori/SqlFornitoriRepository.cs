using Dapper;
using SA.Application.Fornitori;
using SA.Infrastructure.Data;

namespace SA.Infrastructure.Fornitori;

/// <summary>Port parametrizzato di FornitoreController.RicercaFornitori / GetOggetto (VistaFornitori + VistaIndirizzi).</summary>
public sealed class SqlFornitoriRepository(ISqlConnectionFactory connections) : IFornitoriRepository
{
    private static string Like(string s) => s.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_").Replace("[", "\\[");

    public async Task<ElencoFornitori> CercaAsync(IReadOnlyList<string> codiciTipo, FiltriFornitori f, CancellationToken ct)
    {
        const string From = """
            FROM VistaFornitori vf
            LEFT JOIN VistaIndirizzi vi ON vf.IDIndirizzoResidenza = vi.IDIndirizzo
            WHERE ISNULL(vf.Cancellato, 0) = 0
              AND vf.CodiceTipoFornitore IN @codiciTipo
              AND (@abilitato IS NULL OR ISNULL(vf.Abilitato, 0) = @abilitato)
              AND (@denominazione IS NULL OR vf.Nominativo LIKE '%' + @denominazione + '%' ESCAPE '\')
              AND (@regione IS NULL OR vi.Regione LIKE @regione + '%' ESCAPE '\')
              AND (@provincia IS NULL OR vi.SiglaProvincia LIKE @provincia + '%' ESCAPE '\' OR vi.Provincia LIKE @provincia + '%' ESCAPE '\')
              AND (@comune IS NULL OR vi.Comune LIKE @comune + '%' ESCAPE '\')
            """;
        var sql = $"""
            SELECT COUNT(*) {From};
            SELECT vf.IDFornitore AS Id, vf.Nominativo, vf.TipoFornitore, vi.Comune, vi.SiglaProvincia, vi.Regione,
                   CAST(ISNULL(vf.Abilitato, 0) AS bit) AS Abilitato, CAST(ISNULL(vf.NonOperativo, 0) AS bit) AS NonOperativo,
                   CAST(ISNULL(vf.Trasparenza, 0) AS bit) AS Trasparenza, vf.PartitaIva, vf.CodiceFiscale
            {From}
            ORDER BY vf.Nominativo, vf.IDFornitore
            OFFSET @salta ROWS FETCH NEXT @dimensione ROWS ONLY;
            """;
        await using var conn = await connections.OpenAsync(ct);
        await using var multi = await conn.QueryMultipleAsync(new CommandDefinition(sql, new
        {
            codiciTipo,
            abilitato = f.Abilitato,
            denominazione = f.Denominazione is null ? null : Like(f.Denominazione),
            regione = f.Regione is null ? null : Like(f.Regione),
            provincia = f.Provincia is null ? null : Like(f.Provincia),
            comune = f.Comune is null ? null : Like(f.Comune),
            salta = (f.Pagina - 1) * f.Dimensione,
            dimensione = f.Dimensione,
        }, cancellationToken: ct));
        var totale = await multi.ReadSingleAsync<int>();
        var righe = (await multi.ReadAsync<RigaFornitore>()).ToList();
        return new ElencoFornitori(righe, totale, f.Pagina, f.Dimensione);
    }

    private sealed record RigaScheda
    {
        public int Id { get; init; }
        public string? CodiceTipoFornitore { get; init; }
        public string? TipoFornitore { get; init; }
        public string? Nominativo { get; init; }
        public string? Cognome { get; init; }
        public string? Nome { get; init; }
        public string? CodiceFiscale { get; init; }
        public string? PartitaIva { get; init; }
        public string? Indirizzo { get; init; }
        public string? Civico { get; init; }
        public string? Cap { get; init; }
        public string? Comune { get; init; }
        public string? SiglaProvincia { get; init; }
        public string? Regione { get; init; }
        public string? NumeroIscrizioneRea { get; init; }
        public string? NumeroIscrizioneAlbo { get; init; }
        public DateTime? DataConvenzione { get; init; }
        public DateTime? DataScadenzaConvenzione { get; init; }
        public bool Abilitato { get; init; }
        public bool NonOperativo { get; init; }
        public bool Trasparenza { get; init; }
        public DateTime? DataInizioAttivita { get; init; }
        public DateTime? DataFineAttivita { get; init; }
        public string? Iban { get; init; }
        public string? Note { get; init; }
        public string? NoteSalaOperativa { get; init; }
        public int? IdUtente { get; init; }
    }

    public async Task<SchedaFornitore?> LeggiAsync(int id, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        var r = await conn.QuerySingleOrDefaultAsync<RigaScheda>(new CommandDefinition("""
            SELECT vf.IDFornitore AS Id, vf.CodiceTipoFornitore, vf.TipoFornitore, vf.Nominativo, vf.Cognome, vf.Nome,
                   vf.CodiceFiscale, vf.PartitaIva, vi.Indirizzo, vi.Civico, vi.Cap, vi.Comune, vi.SiglaProvincia, vi.Regione,
                   CAST(vf.NumeroIscrizioneREA AS varchar(20)) AS NumeroIscrizioneRea, vf.NumeroIscrizioneAlbo,
                   vf.DataConvenzione, vf.DataScadConvenzione AS DataScadenzaConvenzione,
                   CAST(ISNULL(vf.Abilitato, 0) AS bit) AS Abilitato, CAST(ISNULL(vf.NonOperativo, 0) AS bit) AS NonOperativo,
                   CAST(ISNULL(vf.Trasparenza, 0) AS bit) AS Trasparenza,
                   vf.[DataInizioAttività] AS DataInizioAttivita, vf.[DataFineAttività] AS DataFineAttivita,
                   vf.IBAN AS Iban, vf.Note, vf.NoteSalaOperativa, vf.IDUtente AS IdUtente
            FROM VistaFornitori vf
            LEFT JOIN VistaIndirizzi vi ON vf.IDIndirizzoResidenza = vi.IDIndirizzo
            WHERE vf.IDFornitore = @id AND ISNULL(vf.Cancellato, 0) = 0
            """, new { id }, cancellationToken: ct));
        if (r is null) return null;

        var contatti = r.IdUtente is int u
            ? (await conn.QueryAsync<Contatto>(new CommandDefinition("""
                SELECT TipoContatto AS Tipo, Valore, Referente, CAST(ISNULL(predefinito, 0) AS bit) AS Predefinito
                FROM VistaContattiUtenti WHERE idutente = @u ORDER BY TipoContatto, Valore
                """, new { u }, cancellationToken: ct))).ToList()
            : [];
        var veicoli = (await conn.QueryAsync<Veicolo>(new CommandDefinition("""
            SELECT IDVeicolo AS Id, IDModelloVeicolo AS IdModello, Targa, Telaio, ISNULL(Marca, MarcaTesto) AS Marca, ISNULL(Modello, ModelloTesto) AS Modello,
                   CAST(ISNULL(GPSAttivo, 0) AS bit) AS GpsAttivo, NumeroSerialeGPS AS NumeroSerialeGps, MatricolaDotazione
            FROM VistaVeicoliFornitori WHERE idfornitore = @id AND DataCancellazione IS NULL ORDER BY Targa
            """, new { id }, cancellationToken: ct))).ToList();

        return new SchedaFornitore
        {
            Id = r.Id, IdUtente = r.IdUtente ?? 0, CodiceTipoFornitore = r.CodiceTipoFornitore, TipoFornitore = r.TipoFornitore, Nominativo = r.Nominativo,
            Cognome = r.Cognome, Nome = r.Nome, CodiceFiscale = r.CodiceFiscale, PartitaIva = r.PartitaIva,
            Indirizzo = r.Indirizzo, Civico = r.Civico, Cap = r.Cap, Comune = r.Comune, SiglaProvincia = r.SiglaProvincia, Regione = r.Regione,
            NumeroIscrizioneRea = r.NumeroIscrizioneRea, NumeroIscrizioneAlbo = r.NumeroIscrizioneAlbo,
            DataConvenzione = r.DataConvenzione, DataScadenzaConvenzione = r.DataScadenzaConvenzione,
            Dati = new DatiModificabiliFornitore
            {
                Abilitato = r.Abilitato, NonOperativo = r.NonOperativo, Trasparenza = r.Trasparenza,
                DataInizioAttivita = r.DataInizioAttivita, DataFineAttivita = r.DataFineAttivita,
                Iban = r.Iban, Note = r.Note, NoteSalaOperativa = r.NoteSalaOperativa,
            },
            Contatti = contatti,
            Veicoli = veicoli,
        };
    }

    public async Task<bool> AggiornaAsync(int id, DatiModificabiliFornitore d, int idUtente, DateTime ora, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        return await conn.ExecuteAsync(new CommandDefinition("""
            UPDATE Fornitori SET
                Abilitato = @Abilitato, NonOperativo = @NonOperativo, Trasparenza = @Trasparenza,
                [DataInizioAttività] = @DataInizioAttivita, [DataFineAttività] = @DataFineAttivita,
                IBAN = @Iban, Note = @Note, NoteSalaOperativa = @NoteSalaOperativa,
                IDUtenteOperatore = @idUtente, DataOperazione = @ora
            WHERE IDFornitore = @id
            """, new { d.Abilitato, d.NonOperativo, d.Trasparenza, d.DataInizioAttivita, d.DataFineAttivita, d.Iban, d.Note, d.NoteSalaOperativa, idUtente, ora, id },
            cancellationToken: ct)) > 0;
    }
}
