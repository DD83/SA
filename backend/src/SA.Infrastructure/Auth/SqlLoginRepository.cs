using System.Data;
using Dapper;
using SA.Application.Auth;
using SA.Infrastructure.Data;

namespace SA.Infrastructure.Auth;

/// <summary>
/// Usa la stessa stored procedure del vecchio sistema (<c>up_Login</c>), così il database resta invariato.
/// </summary>
public sealed class SqlLoginRepository(ISqlConnectionFactory connections) : ILoginRepository
{
    public async Task<UserSession?> FindUserAsync(string userName, string password, int idUtenteCommittente, CancellationToken ct)
    {
        await using var connection = await connections.OpenAsync(ct);

        var parameters = new DynamicParameters();
        parameters.Add("@userid", userName, DbType.String);
        parameters.Add("@password", password, DbType.String);
        parameters.Add("@IDUtenteCommittente", idUtenteCommittente, DbType.Int32);

        var command = new CommandDefinition("up_Login", parameters,
            commandType: CommandType.StoredProcedure, cancellationToken: ct);

        var row = (IDictionary<string, object?>?)await connection.QueryFirstOrDefaultAsync(command);
        return row is null ? null : Map(row, userName);
    }

    internal static UserSession Map(IDictionary<string, object?> row, string userName)
    {
        var r = new Dictionary<string, object?>(row, StringComparer.OrdinalIgnoreCase);

        return new UserSession(
            IdUtente: ToInt(r, "IDUtente"),
            UserName: userName,
            Nome: ToStr(r, "Nome"),
            Cognome: ToStr(r, "Cognome"),
            IdRuolo: ToInt(r, "IDRuolo"),
            CodRuolo: ToStr(r, "CodRuolo"),
            Ruolo: ToStr(r, "Ruolo"),
            IdCommittente: ToInt(r, "IDCommittente"),
            SiglaCommittente: ToStr(r, "Sigla"),
            IdUtenteCommittente: ToInt(r, "IDUtenteCommittente"),
            Interno: ToBool(r, "Interno"),
            IdDominio: r.TryGetValue("IDDominio", out var d) && d is not null and not DBNull ? Convert.ToInt32(d) : null,
            Benvenuto: ToBool(r, "Benvenuto"));
    }

    private static int ToInt(Dictionary<string, object?> r, string key) => Convert.ToInt32(r[key]);

    private static string ToStr(Dictionary<string, object?> r, string key) =>
        r.TryGetValue(key, out var v) && v is not null and not DBNull ? v.ToString()! : string.Empty;

    private static bool ToBool(Dictionary<string, object?> r, string key) =>
        r.TryGetValue(key, out var v) && v is not null and not DBNull && Convert.ToBoolean(v);
}
