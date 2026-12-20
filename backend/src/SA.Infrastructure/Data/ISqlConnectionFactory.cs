using System.Data.Common;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace SA.Infrastructure.Data;

public interface ISqlConnectionFactory
{
    Task<DbConnection> OpenAsync(CancellationToken ct);
}

/// <summary>
/// Connessione al database SQL Server esistente (SA_Application_*).
/// La stringa di connessione arriva da configurazione/variabili d'ambiente, mai dal codice.
/// </summary>
public sealed class SqlConnectionFactory : ISqlConnectionFactory
{
    public const string ConnectionStringName = "SaDatabase";
    private readonly string _connectionString;

    public SqlConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString(ConnectionStringName)
            ?? throw new InvalidOperationException(
                $"Manca la stringa di connessione '{ConnectionStringName}' (variabile d'ambiente ConnectionStrings__{ConnectionStringName}).");
    }

    public async Task<DbConnection> OpenAsync(CancellationToken ct)
    {
        var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(ct);
        return connection;
    }
}
