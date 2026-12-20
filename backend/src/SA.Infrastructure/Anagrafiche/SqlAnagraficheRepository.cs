using System.Data.Common;
using System.Text;
using Dapper;
using Microsoft.Extensions.Caching.Memory;
using SA.Application.Anagrafiche;
using SA.Infrastructure.Data;

namespace SA.Infrastructure.Anagrafiche;

/// <summary>
/// Query generiche sulle tabelle di anagrafica. Tabelle e colonne arrivano solo dal catalogo
/// (<see cref="CatalogoAnagrafiche"/>), i valori sempre come parametri.
/// Le colonne di servizio (chi e quando ha inserito/modificato) si scrivono solo se la tabella le ha,
/// come faceva il vecchio DataUtility.PutProprietaInCampoDB.
/// </summary>
public sealed class SqlAnagraficheRepository(ISqlConnectionFactory connections, IMemoryCache cache) : IAnagraficheRepository
{
    private static readonly string[] ColonneOperazione = ["DataOperazione", "IDUtenteOperatore"];
    private static readonly string[] ColonneInserimento = ["DataInserimento", "IDUtenteInserimento"];

    private static string Q(string nome) => "[" + nome.Replace("]", "]]") + "]";

    private static string Selezione(DefinizioneAnagrafica def)
    {
        var sb = new StringBuilder($"t.{Q(def.ColonnaId)} AS [id]");
        foreach (var c in def.Campi)
        {
            sb.Append($", t.{Q(c.Colonna)} AS {Q(c.Nome)}");
            if (c.Riferimento is { } r && CatalogoAnagrafiche.Trova(r) is { } rd)
                sb.Append($", (SELECT TOP (1) x.{Q(rd.CampoNome.Colonna)} FROM {Q(rd.Tabella)} x WHERE x.{Q(rd.ColonnaId)} = t.{Q(c.Colonna)}) AS {Q(c.Nome + "Nome")}");
        }
        return sb.ToString();
    }

    private static string Ordine(DefinizioneAnagrafica def) =>
        string.Join(", ", def.Ordinamento.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).Select(o => "t." + Q(o)))
        + $", t.{Q(def.ColonnaId)}";

    public async Task<PaginaElenco> CercaAsync(DefinizioneAnagrafica def, string? testo, int pagina, int dimensione, CancellationToken ct)
    {
        var where = "";
        if (testo is not null)
        {
            var ricercabili = def.Campi.Where(c => c.Ricercabile).ToList();
            if (ricercabili.Count > 0)
                where = " WHERE " + string.Join(" OR ", ricercabili.Select(c => $"t.{Q(c.Colonna)} LIKE @testo ESCAPE '\\'"));
        }
        var sql = $"""
            SELECT COUNT(*) FROM {Q(def.Tabella)} t{where};
            SELECT {Selezione(def)} FROM {Q(def.Tabella)} t{where}
            ORDER BY {Ordine(def)} OFFSET @salta ROWS FETCH NEXT @dimensione ROWS ONLY;
            """;
        var like = testo is null ? null : "%" + testo.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_").Replace("[", "\\[") + "%";

        await using var conn = await connections.OpenAsync(ct);
        await using var multi = await conn.QueryMultipleAsync(new CommandDefinition(sql,
            new { testo = like, salta = (pagina - 1) * dimensione, dimensione }, cancellationToken: ct));
        var totale = await multi.ReadSingleAsync<int>();
        var righe = (await multi.ReadAsync()).Select(Riga).ToList();
        return new PaginaElenco(righe, totale, pagina, dimensione);
    }

    public async Task<IReadOnlyDictionary<string, object?>?> LeggiAsync(DefinizioneAnagrafica def, int id, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        var riga = await conn.QuerySingleOrDefaultAsync(new CommandDefinition(
            $"SELECT {Selezione(def)} FROM {Q(def.Tabella)} t WHERE t.{Q(def.ColonnaId)} = @id", new { id }, cancellationToken: ct));
        return riga is null ? null : Riga(riga);
    }

    public async Task<IReadOnlyList<Opzione>> OpzioniAsync(DefinizioneAnagrafica def, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        var nome = def.CampoNome.Colonna;
        var righe = await conn.QueryAsync<Opzione>(new CommandDefinition(
            $"SELECT TOP (2000) t.{Q(def.ColonnaId)} AS Id, CAST(t.{Q(nome)} AS nvarchar(500)) AS Nome FROM {Q(def.Tabella)} t ORDER BY t.{Q(nome)}",
            cancellationToken: ct));
        return righe.ToList();
    }

    public async Task<bool> EsisteAsync(DefinizioneAnagrafica def, int id, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            $"SELECT COUNT(*) FROM {Q(def.Tabella)} WHERE {Q(def.ColonnaId)} = @id", new { id }, cancellationToken: ct)) > 0;
    }

    public async Task<int> InserisciAsync(DefinizioneAnagrafica def, ValoriDb valori, int idUtente, DateTime ora, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        var esistenti = await ColonneAsync(conn, def.Tabella, ct);
        var p = new DynamicParameters();
        var colonne = Parametri(valori, p);
        Servizio(esistenti, colonne, p, [.. ColonneOperazione, .. ColonneInserimento], idUtente, ora);

        var sql = $"INSERT INTO {Q(def.Tabella)} ({string.Join(", ", colonne.Keys.Select(Q))}) " +
                  $"OUTPUT INSERTED.{Q(def.ColonnaId)} VALUES ({string.Join(", ", colonne.Values)})";
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(sql, p, cancellationToken: ct));
    }

    public async Task<bool> AggiornaAsync(DefinizioneAnagrafica def, int id, ValoriDb valori, int idUtente, DateTime ora, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        var esistenti = await ColonneAsync(conn, def.Tabella, ct);
        var p = new DynamicParameters();
        var colonne = Parametri(valori, p);
        Servizio(esistenti, colonne, p, ColonneOperazione, idUtente, ora);
        p.Add("id", id);

        var sql = $"UPDATE {Q(def.Tabella)} SET {string.Join(", ", colonne.Select(c => $"{Q(c.Key)} = {c.Value}"))} WHERE {Q(def.ColonnaId)} = @id";
        return await conn.ExecuteAsync(new CommandDefinition(sql, p, cancellationToken: ct)) > 0;
    }

    private static Dictionary<string, string> Parametri(ValoriDb valori, DynamicParameters p)
    {
        var colonne = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var i = 0;
        foreach (var (colonna, valore) in valori.Colonne)
        {
            var nome = "p" + i++;
            p.Add(nome, valore);
            colonne[colonna] = "@" + nome;
        }
        return colonne;
    }

    private static void Servizio(ISet<string> esistenti, Dictionary<string, string> colonne, DynamicParameters p,
        IEnumerable<string> servizio, int idUtente, DateTime ora)
    {
        foreach (var c in servizio.Where(esistenti.Contains))
        {
            p.Add("s_" + c, c.StartsWith("IDUtente", StringComparison.OrdinalIgnoreCase) ? idUtente : ora);
            colonne[c] = "@s_" + c;
        }
    }

    private async Task<ISet<string>> ColonneAsync(DbConnection conn, string tabella, CancellationToken ct)
    {
        if (cache.TryGetValue("colonne:" + tabella, out ISet<string>? c) && c is not null) return c;
        var nomi = await conn.QueryAsync<string>(new CommandDefinition(
            "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @tabella", new { tabella }, cancellationToken: ct));
        c = new HashSet<string>(nomi, StringComparer.OrdinalIgnoreCase);
        cache.Set("colonne:" + tabella, c, TimeSpan.FromHours(1));
        return c;
    }

    private static IReadOnlyDictionary<string, object?> Riga(dynamic riga) =>
        new Dictionary<string, object?>((IDictionary<string, object?>)riga);
}
