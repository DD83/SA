using Dapper;
using Microsoft.Data.SqlClient;
using SA.Application.Interventi;
using SA.Infrastructure.Data;
using SA.Infrastructure.Interventi;

namespace SA.Tests;

/// <summary>
/// Test delle query su un vero SQL Server. Partono solo se la variabile d'ambiente SA_TEST_SQL
/// contiene una connessione a un SQL Server di prova (es. quello in Docker, database master):
/// creano un database temporaneo, lo riempiono e lo cancellano alla fine.
/// </summary>
public sealed class SqlInterventiRepositoryTests : IAsyncLifetime
{
    private static readonly string? Master = Environment.GetEnvironmentVariable("SA_TEST_SQL");
    private readonly string _db = "SA_Test_" + Guid.NewGuid().ToString("N")[..8];
    private string _cs = "";

    private sealed class Factory(string cs) : ISqlConnectionFactory
    {
        public async Task<System.Data.Common.DbConnection> OpenAsync(CancellationToken ct)
        { var c = new SqlConnection(cs); await c.OpenAsync(ct); return c; }
    }

    public async Task InitializeAsync()
    {
        if (Master is null) return;
        await using (var m = new SqlConnection(Master)) await m.ExecuteAsync($"CREATE DATABASE [{_db}]");
        _cs = new SqlConnectionStringBuilder(Master) { InitialCatalog = _db }.ConnectionString;
        var schema = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "Sql", "schema-test.sql"));
        await using var c = new SqlConnection(_cs);
        foreach (var batch in schema.Split("\nGO", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            if (batch.Contains("CREATE")) await c.ExecuteAsync(batch);
        await c.ExecuteAsync("""
            SET IDENTITY_INSERT DatiDocumenti ON;
            INSERT DatiDocumenti(IDDatiDocumento, Numero, DataDocumento) VALUES (900, 'PT-1', '2026-12-19');
            SET IDENTITY_INSERT DatiDocumenti OFF;
            INSERT Pratiche VALUES (900, NULL);
            INSERT Fornitori VALUES (1, 10, 'CLO'), (2, 20, 'CLO'), (3, 10, 'ALTRO');
            INSERT CollegamentiPraticheFornitori(IDDatiDocPratica, IDFornitore) VALUES (900, 1);
            INSERT Notifiche(IDOggetto, TipoNotifica, Protocollo, IDUtenteNotifica, Descrizione, DataInserimento)
                VALUES (900, 'sversamento', 'PT-1', 10, 'Lisboa A1', '2026-12-19 08:00');
            """);
    }

    public async Task DisposeAsync()
    {
        if (Master is null) return;
        SqlConnection.ClearAllPools();
        await using var m = new SqlConnection(Master);
        await m.ExecuteAsync($"ALTER DATABASE [{_db}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{_db}]");
    }

    [SkippableSqlFact]
    public async Task Flusso_completo_su_sql_server()
    {
        var repo = new SqlInterventiRepository(new Factory(_cs));
        var ora = new DateTime(2026, 12, 20, 9, 30, 0);

        var lista = await repo.NotificheDaPrendereAsync(10, default);
        var n = Assert.Single(lista);
        Assert.Equal("Lisboa A1", n.Descrizione);
        Assert.Equal(1, await repo.ContaNotificheDaPrendereAsync(10, default));
        Assert.Null(await repo.NotificaAsync(n.IdNotifica, 20, default));

        await repo.PrendiInCaricoSversamentoAsync(n.IdNotifica, n.IdOggetto, "TAB-01", ora, default);
        Assert.Empty(await repo.NotificheDaPrendereAsync(10, default));

        var mio = await repo.InterventoCloAsync("PT-1", 10, default);
        Assert.Equal(900, mio!.IdPratica);
        Assert.NotNull(mio.IdIntervento);
        var altrui = await repo.InterventoCloAsync("PT-1", 20, default);
        Assert.Null(altrui!.IdIntervento);
        Assert.Null(await repo.InterventoCloAsync("NON-ESISTE", 10, default));

        await repo.RegistraTappaAsync(TappaIntervento.Arrivo, mio.IdIntervento!.Value, 900, ora, new Posizione(38.72, -9.14), 10, ora, default);
        await repo.RegistraTappaAsync(TappaIntervento.TermineLavori, mio.IdIntervento!.Value, 900, ora.AddHours(1), null, 10, ora, default);

        await using var c = new SqlConnection(_cs);
        var r = await c.QuerySingleAsync("SELECT DataArrivo, CoordinataX, DataTermineLavori, LatitudineTermine FROM CollegamentiPraticheFornitori");
        Assert.Equal(ora, (DateTime)r.DataArrivo);
        Assert.Equal(38.72, (double)r.CoordinataX);
        Assert.Equal(ora.AddHours(1), (DateTime)r.DataTermineLavori);
        Assert.Null(r.LatitudineTermine);
        Assert.Equal(ora, await c.ExecuteScalarAsync<DateTime>("SELECT DataPresaInCarico FROM Pratiche"));
        Assert.Equal(10, await c.ExecuteScalarAsync<int>("SELECT IDUtenteOperazione FROM DatiDocumenti"));

        await repo.AnnullaPresaInCaricoAsync(n.IdNotifica, default);
        Assert.Single(await repo.NotificheDaPrendereAsync(10, default));
    }
}

public sealed class SkippableSqlFactAttribute : FactAttribute
{
    public SkippableSqlFactAttribute()
    {
        if (Environment.GetEnvironmentVariable("SA_TEST_SQL") is null)
            Skip = "Imposta SA_TEST_SQL per eseguire i test su SQL Server.";
    }
}
