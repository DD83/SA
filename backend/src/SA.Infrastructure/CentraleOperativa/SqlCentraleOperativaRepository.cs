using System.Text;
using Dapper;
using SA.Application.CentraleOperativa;
using SA.Infrastructure.Data;

namespace SA.Infrastructure.CentraleOperativa;

/// <summary>Stessa query di PraticaController.RicercaCentrale, con i filtri passati come parametri.</summary>
public sealed class SqlCentraleOperativaRepository(ISqlConnectionFactory connections) : ICentraleOperativaRepository
{
    private const string Base = """
        SELECT TOP (@massimo)
            p.IDDatiDocumento AS IdPratica, dd.Numero, dd.DataCreazione, p.DataChiusura,
            e.Nominativo AS Gestore, t.Comune, t.Circoscrizione, ds.Stato,
            (SELECT COUNT(*) FROM CollegamentiPraticheVeicoli c
              WHERE c.IDDatiDocPratica = p.IDDatiDocumento AND c.DataCancellazione IS NULL) AS QtaVeicoli,
            f.Nominativo AS Clo, f.DataChiamata, f.DataArrivo
        FROM Pratiche p
        INNER JOIN DatiDocumenti dd ON p.IDDatiDocumento = dd.IDDatiDocumento
        INNER JOIN DocumentiStati ds ON dd.IDStatoDocumento = ds.IDStatoDocumento
        INNER JOIN VistaGeografia t ON p.IDTratta = t.IDTratta
        LEFT JOIN (
            SELECT pf.IDDatiDocPratica, u.Cognome + ISNULL(' ' + u.Nome, '') AS Nominativo, pf.DataChiamata, pf.DataArrivo
            FROM CollegamentiPraticheFornitori pf WITH (NOLOCK)
            INNER JOIN Fornitori fo WITH (NOLOCK) ON pf.IDFornitore = fo.IDFornitore
            INNER JOIN TipiFornitori tf WITH (NOLOCK) ON fo.IDTipoFornitore = tf.IDTipoFornitore AND tf.Codice = 'clo'
            INNER JOIN Utenti u WITH (NOLOCK) ON fo.IDUtente = u.IDUtente
            WHERE pf.IDTipoIntervento IS NULL AND pf.DataCancellazione IS NULL
        ) f ON p.IDDatiDocumento = f.IDDatiDocPratica
        LEFT JOIN (
            SELECT pf.IDDatiDocPratica, u.Cognome + ISNULL(' ' + u.Nome, '') AS Nominativo
            FROM CollegamentiPraticheFornitori pf WITH (NOLOCK)
            INNER JOIN Fornitori fo WITH (NOLOCK) ON pf.IDFornitore = fo.IDFornitore
            INNER JOIN TipiFornitori tf WITH (NOLOCK) ON fo.IDTipoFornitore = tf.IDTipoFornitore AND tf.Codice = 'enti'
            INNER JOIN Utenti u WITH (NOLOCK) ON fo.IDUtente = u.IDUtente
            WHERE pf.IDTipoIntervento IS NULL AND pf.DataCancellazione IS NULL
        ) e ON p.IDDatiDocumento = e.IDDatiDocPratica
        WHERE 1 = 1
        """;

    public async Task<IReadOnlyList<PraticaCentrale>> CercaAsync(FiltriCentrale filtri, int massimo, CancellationToken ct)
    {
        var sql = new StringBuilder(Base);
        var p = new DynamicParameters();
        p.Add("massimo", massimo);

        switch (filtri.Stato)
        {
            case StatoRicerca.Aperte: sql.Append(" AND ds.Codice IN ('1', '7')"); break;
            case StatoRicerca.Chiuse: sql.Append(" AND ds.Codice = '2'"); break;
        }
        if (filtri.Numero is { } n) { sql.Append(" AND dd.Numero = @numero"); p.Add("numero", n); }
        if (filtri.Comune is { } c) { sql.Append(" AND t.Comune = @comune"); p.Add("comune", c); }
        if (filtri.Provincia is { } pr) { sql.Append(" AND t.Provincia = @provincia"); p.Add("provincia", pr); }
        if (filtri.Regione is { } r) { sql.Append(" AND t.Regione = @regione"); p.Add("regione", r); }
        if (filtri.Clo is { } clo) { sql.Append(" AND f.Nominativo LIKE @clo"); p.Add("clo", "%" + EscapeLike(clo) + "%"); }

        sql.Append(" ORDER BY dd.DataCreazione DESC, dd.Numero DESC");

        await using var conn = await connections.OpenAsync(ct);
        var rows = await conn.QueryAsync<PraticaCentrale>(new CommandDefinition(sql.ToString(), p, cancellationToken: ct));
        return rows.AsList();
    }

    private static string EscapeLike(string s) => s.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
}
