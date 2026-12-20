using Dapper;
using Microsoft.Data.SqlClient;
using SA.Application.Interventi;
using SA.Infrastructure.Data;
using SA.Infrastructure.Interventi;
using SA.Infrastructure.Allegati;
using SA.Application.CentraleOperativa;
using SA.Infrastructure.CentraleOperativa;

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
            INSERT Pratiche (IDDatiDocumento) VALUES (900);
            INSERT TipiFornitori VALUES (1, 'CLO'), (2, 'enti'), (3, 'ALTRO');
            SET IDENTITY_INSERT Utenti ON;
            INSERT Utenti (IDUtente, Nome, Cognome) VALUES (10, 'Mario', 'Rossi'), (20, 'Ana', 'Silva'), (30, NULL, N'Câmara de Lisboa');
            SET IDENTITY_INSERT Utenti OFF;
            INSERT Fornitori (IDFornitore, IDUtente, IDTipoFornitore, Abilitato) VALUES (1, 10, 1, 1), (2, 20, 1, 0), (3, 10, 3, 1), (4, 30, 2, 1);
            SET IDENTITY_INSERT Indirizzi ON;
            INSERT Indirizzi (IDIndirizzo, Indirizzo, Civico, Cap, Comune, Provincia, SiglaProvincia, Regione) VALUES (1, 'Rua Augusta', '10', '1100-053', 'Lisboa', 'Lisboa', 'LX', 'Lisboa');
            SET IDENTITY_INSERT Indirizzi OFF;
            UPDATE Fornitori SET IDIndirizzoResidenza = 1, IBAN = 'PT50000201231234567890154' WHERE IDFornitore = 1;
            INSERT ContattiTest (idutente, TipoContatto, Valore, Referente, predefinito) VALUES (10, 'Telefono', '+351 210 000 000', NULL, 1);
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

    [SkippableSqlFact]
    public async Task Centrale_operativa_con_filtri()
    {
        await using (var c = new SqlConnection(_cs))
            await c.ExecuteAsync("""
                INSERT DocumentiStati VALUES (1, '1', 'Aperta'), (2, '2', 'Chiusa');
                SET IDENTITY_INSERT Tratte ON; INSERT Tratte (IDTratta, Comune, Circoscrizione, Provincia, Regione) VALUES (1, 'Lisboa', 'Belém', 'Lisboa', 'Lisboa'); SET IDENTITY_INSERT Tratte OFF;
                UPDATE DatiDocumenti SET IDStatoDocumento = 1, DataCreazione = '2026-12-19 08:00';
                UPDATE Pratiche SET IDTratta = 1;
                UPDATE CollegamentiPraticheFornitori SET DataChiamata = '2026-12-19 08:05';
                INSERT CollegamentiPraticheFornitori(IDDatiDocPratica, IDFornitore) VALUES (900, 4);
                INSERT CollegamentiPraticheVeicoli(IDDatiDocPratica) VALUES (900), (900);
                """);
        var repo = new SqlCentraleOperativaRepository(new Factory(_cs));

        var r = Assert.Single(await repo.CercaAsync(new FiltriCentrale(), 500, default));
        Assert.Equal("PT-1", r.Numero);
        Assert.Equal("Rossi Mario", r.Clo);
        Assert.Equal("Câmara de Lisboa", r.Gestore);
        Assert.Equal(2, r.QtaVeicoli);
        Assert.Equal("Belém", r.Circoscrizione);
        Assert.Null(r.DataArrivo);

        Assert.Empty(await repo.CercaAsync(new FiltriCentrale { Stato = StatoRicerca.Chiuse }, 500, default));
        Assert.Single(await repo.CercaAsync(new FiltriCentrale { Stato = StatoRicerca.Tutte, Clo = "ross", Comune = "Lisboa" }, 500, default));
        Assert.Empty(await repo.CercaAsync(new FiltriCentrale { Clo = "%" }, 500, default));
        Assert.Empty(await repo.CercaAsync(new FiltriCentrale { Numero = "' OR 1=1 --" }, 500, default));
    }

    [SkippableSqlFact]
    public async Task Allegato_registrato_e_annullato_se_il_file_non_si_salva()
    {
        var repo = new SqlAllegatiRepository(new Factory(_cs));
        var ora = new DateTime(2026, 12, 20, 9, 30, 0);
        int? salvato = null;

        var id = await repo.AggiungiAsync(900, "Allegati Sversamento", "foto1.jpg", 10, ora, r => { salvato = r; return Task.CompletedTask; }, default);
        Assert.Equal(1000, id);
        Assert.Equal(1000, salvato);

        await Assert.ThrowsAsync<IOException>(() =>
            repo.AggiungiAsync(900, "Allegati Sversamento", "foto2.jpg", 10, ora.AddHours(1), _ => throw new IOException("blob giù"), default));

        await using var c = new SqlConnection(_cs);
        var coll = await c.QuerySingleAsync("SELECT IDCollegamentoDocumenti, Chiave, NomeAllegato, IDTipoCollegamentoDocumenti FROM CollegamentiDocumenti");
        Assert.Equal("foto1.jpg", (string)coll.NomeAllegato);
        Assert.Equal(3, (int)coll.IDTipoCollegamentoDocumenti);
        var ris = await c.QuerySingleAsync("SELECT Chiave1, Chiave2, Chiave3, Chiave4 FROM varie.RisorseImmaginiTest");
        Assert.Equal("CollegamentiDocumenti", (string)ris.Chiave2);
        Assert.Equal(((int)coll.IDCollegamentoDocumenti).ToString(), (string)ris.Chiave4);
        Assert.Equal(ora, await c.ExecuteScalarAsync<DateTime>("SELECT DataAcquisizioneFoto FROM Pratiche"));
    }

    [SkippableSqlFact]
    public async Task Funzioni_e_permessi_su_sql_server()
    {
        await using (var c = new SqlConnection(_cs))
            await c.ExecuteAsync("""
                INSERT Funzioni (IDFunzione, IDFunzionePadre, CodFunzione, Funzione, LinkUrl, Ordine, Visibile, DataCancellazione) VALUES
                    (1, NULL, 'Menu', 'Menu', NULL, 0, 1, NULL),
                    (2, 1, 'Ricerche', 'Ricerche', NULL, 1, 1, NULL),
                    (3, 2, 'CentrOp', 'Centrale Operativa', 'Ricerche/CentraleOperativa.aspx', 1, 1, NULL),
                    (4, 2, 'Vecchia', 'Cancellata', 'Ricerche/X.aspx', 2, 1, '2020-01-01');
                INSERT RuoliFunzioni VALUES (5, 2, 1, 0, 0, 0), (5, 3, 0, 0, 0, 0), (6, 3, 1, 1, 0, 0), (5, 4, 1, 0, 0, 0);
                INSERT UtentiCommittenti (IDUtente, IDCommittente, IDRuolo) VALUES (10, 1, 5), (10, 1, 6), (20, 1, 5), (10, 2, 6);
                """);

        var cache = new Microsoft.Extensions.Caching.Memory.MemoryCache(new Microsoft.Extensions.Caching.Memory.MemoryCacheOptions());
        var repo = new SA.Infrastructure.Funzioni.SqlFunzioniRepository(new Factory(_cs), cache);

        var p10 = await repo.PerUtenteAsync(10, 1, default);
        Assert.Equal(1, p10.IdRadiceMenu);
        Assert.Equal([2, 3], p10.Funzioni.Select(f => f.Id).Order());
        var co = p10.Funzioni.Single(f => f.Id == 3);
        Assert.True(co.Visualizza);   // il massimo tra i ruoli 5 e 6, come il vecchio getOggetto
        Assert.True(co.Modifica);

        var p20 = await repo.PerUtenteAsync(20, 1, default);
        Assert.False(p20.Funzioni.Single(f => f.Id == 3).Visualizza);

        var servizio = new SA.Application.Funzioni.FunzioniService(repo);
        Assert.True(await servizio.PuoVisualizzareAsync(10, 1, "CentraleOperativa.aspx"));
        Assert.False(await servizio.PuoVisualizzareAsync(20, 1, "CentraleOperativa.aspx"));
        var menu = await servizio.MenuAsync(10, 1);
        Assert.Equal("Centrale Operativa", Assert.Single(Assert.Single(menu.Voci).Voci).Nome);
    }

    [SkippableSqlFact]
    public async Task Anagrafiche_su_sql_server()
    {
        var cache = new Microsoft.Extensions.Caching.Memory.MemoryCache(new Microsoft.Extensions.Caching.Memory.MemoryCacheOptions());
        var repo = new SA.Infrastructure.Anagrafiche.SqlAnagraficheRepository(new Factory(_cs), cache);
        var marche = SA.Application.Anagrafiche.CatalogoAnagrafiche.Trova("marche-veicoli")!;
        var modelli = SA.Application.Anagrafiche.CatalogoAnagrafiche.Trova("modelli-veicoli")!;
        var rifiuti = SA.Application.Anagrafiche.CatalogoAnagrafiche.Trova("tipi-rifiuto")!;
        var ora = new DateTime(2026, 12, 20, 22, 0, 0);
        static SA.Application.Anagrafiche.ValoriDb V(params (string, object?)[] v) => new(v.ToDictionary(x => x.Item1, x => x.Item2));

        var fiat = await repo.InserisciAsync(marche, V(("Marca", "Fiat")), 7, ora, default);
        await repo.InserisciAsync(marche, V(("Marca", "Alfa_Romeo")), 7, ora, default);
        var panda = await repo.InserisciAsync(modelli, V(("IDMarcaVeicolo", fiat), ("Modello", "Panda")), 7, ora, default);
        await repo.InserisciAsync(rifiuti, V(("CodiceRifiuto", "B"), ("DescrizioneRifiuto", "Olio"), ("Pericoloso", true), ("Ordine", 2), ("VisibileDaCLO", null)), 7, ora, default);
        await repo.InserisciAsync(rifiuti, V(("CodiceRifiuto", "A"), ("DescrizioneRifiuto", "Vetro 100%"), ("Pericoloso", false), ("Ordine", 1), ("VisibileDaCLO", true)), 7, ora, default);

        // Colonne di servizio scritte solo dove esistono
        await using (var c = new SqlConnection(_cs))
        {
            var m = await c.QuerySingleAsync("SELECT IDUtenteInserimento, DataOperazione FROM ModelliVeicoli WHERE IDModelloVeicolo = @panda", new { panda });
            Assert.Equal(7, (int)m.IDUtenteInserimento);
            Assert.Equal(ora, (DateTime)m.DataOperazione);
        }

        var elenco = await repo.CercaAsync(rifiuti, null, 1, 50, default);
        Assert.Equal(2, elenco.Totale);
        Assert.Equal("A", elenco.Righe[0]["codice"]);   // ordinati per Ordine
        Assert.Equal(1, (await repo.CercaAsync(rifiuti, "100%", 1, 50, default)).Totale);   // % cercato come testo
        Assert.Equal(1, (await repo.CercaAsync(marche, "_", 1, 50, default)).Totale);
        Assert.Single((await repo.CercaAsync(rifiuti, null, 2, 1, default)).Righe);

        var letto = await repo.LeggiAsync(modelli, panda, default);
        Assert.Equal("Fiat", letto!["marcaNome"]);
        Assert.Null(await repo.LeggiAsync(modelli, 12345, default));

        Assert.True(await repo.AggiornaAsync(marche, fiat, V(("Marca", "FIAT")), 8, ora.AddHours(1), default));
        Assert.False(await repo.AggiornaAsync(marche, 12345, V(("Marca", "X")), 8, ora, default));
        Assert.Equal(["Alfa_Romeo", "FIAT"], (await repo.OpzioniAsync(marche, default)).Select(o => o.Nome));
        Assert.True(await repo.EsisteAsync(marche, fiat, default));
    }

    [SkippableSqlFact]
    public async Task Interventi_aperti_su_sql_server()
    {
        var repo = new SA.Infrastructure.InterventiAperti.SqlInterventiApertiRepository(new Factory(_cs));
        var aperti = await repo.ApertiAsync(default);
        var p = Assert.Single(aperti);
        Assert.Equal(900, p.Id);
        Assert.Equal(3, p.QtaFoto);
        Assert.Equal("Derrame", p.TipoIntervento);
        var clo = await repo.CloAsync([900], default);
        Assert.Equal("Rossi Mario", Assert.Single(clo).Nominativo);
    }

    [SkippableSqlFact]
    public async Task Strade_e_autostrade_su_sql_server()
    {
        await using (var c = new SqlConnection(_cs))
            await c.ExecuteAsync("""
                INSERT TipiStrade VALUES (1, 'A', 'Autoestrada'), (2, 'N', 'Nacional');
                SET IDENTITY_INSERT Strade ON;
                INSERT Strade (IDStrada, IDTipoStrada, NumeroStrada, NomeStrada) VALUES (10, 1, 'A1', 'Autoestrada do Norte'), (11, 2, 'N6', 'Marginal'), (12, 1, 'A2', 'Autoestrada do Sul');
                SET IDENTITY_INSERT Strade OFF;
                INSERT Regioni VALUES (1, 'Lisboa', 'LIS');
                INSERT Province VALUES (1, 1, 'LX', 'Lisboa');
                INSERT Comuni VALUES (100, 1, 'Lisboa', '1000');
                INSERT Circoscrizioni VALUES (9, 100, 'Belém');
                SET IDENTITY_INSERT Tratte ON;
                INSERT Tratte (IDTratta, IDStrada, Denominazione, Direzione, Dal, Al, IDComune)
                    VALUES (101, 10, 'Lisboa - Vila Franca', 'Norte', 0, 30000, 100), (102, 10, 'Vila Franca - Aveiras', 'Norte', 30000, 50000, NULL);
                SET IDENTITY_INSERT Tratte OFF;
                INSERT CollegamentiFornitoriZone (IDFornitore, IDTratta, Ordine) VALUES (1, 101, 1);
                INSERT Pratiche (IDDatiDocumento, IDTratta) VALUES (901, 101);
                """);
        var repo = new SA.Infrastructure.Strade.SqlStradeRepository(new Factory(_cs));

        var auto = await repo.CercaAsync(true, null, 1, 50, default);
        Assert.Equal(2, auto.Totale);
        Assert.Equal(2, auto.Righe.Single(r => r.Id == 10).Tratte);
        Assert.Equal(11, Assert.Single((await repo.CercaAsync(false, null, 1, 50, default)).Righe).Id);
        Assert.Equal(12, Assert.Single((await repo.CercaAsync(true, "sul", 1, 50, default)).Righe).Id);

        var s = await repo.LeggiAsync(10, default);
        Assert.Equal("A", s!.CodiceTipoStrada);
        Assert.Equal([101, 102], s.Tratte.Select(t => t.Id));
        Assert.Equal(30000, s.Tratte[0].AlMetri);
        Assert.Equal("Lisboa", s.Tratte[0].Regione);
        Assert.Equal("Rossi Mario", Assert.Single(s.Tratte[0].Gestori).Nominativo);

        Assert.True(await repo.AggiornaAsync(11, new SA.Application.Strade.DatiStrada("Marginal Lisboa-Cascais", null), default));
        Assert.Null((await repo.LeggiAsync(11, default))!.NumeroStrada);

        // Tratte: inserimento con gestori ordinati, modifica, uso nelle pratiche, eliminazione.
        Assert.Equal("Belém", Assert.Single(await repo.CircoscrizioniAsync(100, default)).Nome);
        Assert.True(await repo.ComuneEsisteAsync(100, default));
        Assert.Equal(2, (await repo.CercaGestoriAsync(null, [1, 2], default)).Count);
        Assert.Contains(await repo.CercaGestoriAsync("ross", null, default), g => g.IdFornitore == 1);
        var nuova = await repo.InserisciTrattaAsync(10, new SA.Application.Strade.TrattaDb("Aveiras - Santarém", "Norte", 50000, 70000, 100, 9, null, null, null, [2, 1]), default);
        s = await repo.LeggiAsync(10, default);
        Assert.Equal([2, 1], s!.Tratte.Single(t => t.Id == nuova).Gestori.Select(g => g.IdFornitore));
        Assert.Equal("Belém", s.Tratte.Single(t => t.Id == nuova).Circoscrizione);
        Assert.True(await repo.AggiornaTrattaAsync(10, nuova, new SA.Application.Strade.TrattaDb("Aveiras - Santarém", "Sul", 50000, 71000, null, null, null, null, null, []), default));
        Assert.Empty((await repo.LeggiAsync(10, default))!.Tratte.Single(t => t.Id == nuova).Gestori);
        Assert.True(await repo.TrattaUsataAsync(101, default));
        Assert.False(await repo.TrattaUsataAsync(nuova, default));
        await repo.EliminaTrattaAsync(10, nuova, default);
        Assert.Equal(2, (await repo.LeggiAsync(10, default))!.Tratte.Count);

        var idStrada = await repo.InserisciStradaAsync(2, "Avenida", null, new SA.Application.Strade.TrattaDb("Avenida", null, null, null, 100, null, null, null, null, []), default);
        Assert.Equal("Avenida", Assert.Single((await repo.LeggiAsync(idStrada, default))!.Tratte).Denominazione);
    }

    [SkippableSqlFact]
    public async Task Tariffari_su_sql_server()
    {
        await using (var c = new SqlConnection(_cs))
            await c.ExecuteAsync("""
                INSERT TipiTariffari (IDTipoTariffario, Codice, TipoTariffario) VALUES (1, 'DC', 'Diritto di chiamata'), (2, 'XX', 'Altro');
                INSERT DettagliTariffari (IDTipoTariffario, Valore, DataInizio, DataFine) VALUES
                    (1, 100, '2026-01-01', NULL), (1, 90, '2025-01-01', '2025-12-31'), (2, 5, '2026-01-01', NULL);
                """);
        var repo = new SA.Infrastructure.Tariffari.SqlTariffariRepository(new Factory(_cs));
        var codici = SA.Application.Tariffari.CatalogoTariffari.CodiciTipo;

        var righe = await repo.InVigoreAsync(codici, null, new DateTime(2026, 12, 20), default);
        var r = Assert.Single(righe);
        Assert.Equal(100m, r.Valore);
        Assert.Equal("DC", r.CodiceTipo);
        Assert.Equal("Diritto di chiamata", Assert.Single(await repo.TipiAsync(codici, default)).Nome);

        Assert.True(await repo.AggiornaAsync(r.Id, new SA.Application.Tariffari.DatiTariffa
            { Valore = 110.25m, GiorniPagamento = 60, DataInizio = new(2026, 1, 1), Principale = true }, 7, new DateTime(2026, 12, 20), default));
        var dopo = await repo.LeggiAsync(r.Id, default);
        Assert.Equal(110.25m, dopo!.Valore);
        Assert.True(dopo.Principale);
        Assert.Equal(60, dopo.GiorniPagamento);
    }

    [SkippableSqlFact]
    public async Task Utenti_su_sql_server()
    {
        await using (var c = new SqlConnection(_cs))
            await c.ExecuteAsync("""
                INSERT Logins (IDUtente, UserID, Password, DataInizio, DataFine) VALUES (10, 'mrossi', 'segreta', '2020-01-01', NULL), (20, 'asilva', 'segreta', '2020-01-01', '2025-01-01'), (30, 'camara', 'x', NULL, NULL);
                INSERT Ruoli VALUES (5, 1, 'Op', 'Operatore'), (6, 1, 'Root', 'Root'), (7, 2, 'Op', 'Operador');
                INSERT UtentiCommittenti (IDUtente, IDCommittente, IDRuolo) VALUES (10, 1, 5), (10, 1, 6), (20, 1, 5), (30, 2, 7);
                """);
        var repo = new SA.Infrastructure.Utenti.SqlUtentiRepository(new Factory(_cs));
        var ora = new DateTime(2026, 12, 20);

        var tutti = await repo.CercaAsync(1, new SA.Application.Utenti.FiltriUtenti(), ora, default);
        Assert.Equal(2, tutti.Totale);
        var rossi = tutti.Righe.Single(r => r.Id == 10);
        Assert.Equal("Rossi, Mario", rossi.Denominazione);
        Assert.Equal("Operatore, Root", rossi.Ruoli);
        Assert.False(tutti.Righe.Single(r => r.Id == 20).Attivo);
        Assert.Equal(20, Assert.Single((await repo.CercaAsync(1, new SA.Application.Utenti.FiltriUtenti { Denominazione = "asil" }, ora, default)).Righe).Id);
        Assert.Equal(["Op", "Root"], (await repo.CodiciRuoliUtenteAsync(10, 1, default)).Order());

        Assert.Null(await repo.LeggiAsync(30, 1, default));
        var s = await repo.LeggiAsync(20, 1, default);
        Assert.Equal("asilva", s!.UserName);
        Assert.Equal([5], s.Ruoli);

        await repo.AggiornaAsync(20, 1, [6], [5], null, default);
        s = await repo.LeggiAsync(20, 1, default);
        Assert.Equal([6], s!.Ruoli);
        Assert.Null(s.DataFine);
        await using var c2 = new SqlConnection(_cs);
        Assert.Equal("segreta", await c2.ExecuteScalarAsync<string>("SELECT Password FROM Logins WHERE IDUtente = 20"));

        Assert.True(await repo.UserNameUsatoAsync("asilva", default));
        var nuovo = await repo.InserisciAsync(new SA.Application.Utenti.NuovoUtente("Costa", "Rui", null, "rcosta", true, [5, 6]), "Pw123456789a", 1, ora, default);
        var letto = await repo.LeggiAsync(nuovo, 1, default);
        Assert.Equal("rcosta", letto!.UserName);
        Assert.Equal([5, 6], letto.Ruoli.Order());
        Assert.True(letto.Interno);
        await repo.ImpostaPasswordAsync(nuovo, "AltraPw12345", default);
        Assert.Equal("AltraPw12345", await c2.ExecuteScalarAsync<string>("SELECT Password FROM Logins WHERE IDUtente = @nuovo", new { nuovo }));
    }

    [SkippableSqlFact]
    public async Task Assicurazioni_su_sql_server()
    {
        await using (var c = new SqlConnection(_cs))
            await c.ExecuteAsync("""
                SET IDENTITY_INSERT Utenti ON;
                INSERT Utenti (IDUtente, Nome, Cognome) VALUES (40, NULL, 'Fidelidade'), (41, NULL, 'Grupo Fosun'), (42, NULL, 'Tranquilidade');
                SET IDENTITY_INSERT Utenti OFF;
                INSERT TipiAssicurazioni VALUES (1, 'Ass', 'Seguradora'), (2, 'GrupAss', 'Grupo');
                INSERT Assicurazioni (IDAssicurazione, IDUtente, IDTipoAssicurazione, IDAssicurazionePadre, Cancellato) VALUES
                    (1, 40, 1, 2, 0), (2, 41, 2, NULL, 0), (3, 42, 1, NULL, 1);
                INSERT ContattiTest VALUES (40, 'Email', 'info@fidelidade.pt', NULL, 1, 'Email');
                """);
        var repo = new SA.Infrastructure.Assicurazioni.SqlAssicurazioniRepository(new Factory(_cs));

        var compagnie = await repo.CercaAsync("Ass", null, 1, 50, default);
        var r = Assert.Single(compagnie.Righe);
        Assert.Equal("Fidelidade", r.Denominazione);
        Assert.Equal("Grupo Fosun", r.Gruppo);
        Assert.Equal("info@fidelidade.pt", r.Email);
        Assert.Equal("Grupo Fosun", Assert.Single(await repo.GruppiAsync(default)).Nome);

        var g = await repo.LeggiAsync(2, default);
        Assert.Equal("GrupAss", g!.CodiceTipo);
        Assert.Equal("Fidelidade", Assert.Single(g.Compagnie).Nome);

        Assert.True(await repo.AggiornaAsync(1, new SA.Application.Assicurazioni.DatiAssicurazione { Note = "Prova", IdGruppo = null, CodiceAnia = 123 }, 7, new DateTime(2026, 12, 20), default));
        var s = await repo.LeggiAsync(1, default);
        Assert.Null(s!.Dati.IdGruppo);
        Assert.Equal(123, s.Dati.CodiceAnia);
        Assert.Null(await repo.LeggiAsync(3, default));
    }

    [SkippableSqlFact]
    public async Task Soggetti_su_sql_server()
    {
        await using (var c = new SqlConnection(_cs))
            await c.ExecuteAsync("""
                INSERT Province VALUES (1, 1, 'LX', 'Lisboa'), (2, 2, 'PO', 'Porto');
                INSERT Comuni VALUES (100, 1, 'Lisboa', '1000'), (101, 1, 'Loures', '2670'), (200, 2, 'Porto', '4000');
                INSERT TipiContatti VALUES (1, 'Email', 'Email', 1), (2, 'Tel', 'Telefone', 2);
                """);
        var repo = new SA.Infrastructure.Soggetti.SqlSoggettiRepository(new Factory(_cs));
        Assert.Equal(["Lisboa", "Loures"], (await repo.CercaComuniAsync("L", default)).Select(c => c.Nome));
        Assert.Equal("PO", (await repo.ComuneAsync(200, default))!.SiglaProvincia);

        var s = await repo.LeggiAsync(20, default);
        Assert.Null(s!.Indirizzo);
        await repo.SalvaAsync(s with
        {
            Cognome = "Silva Reboques", Nome = null, PartitaIva = "501234567",
            Indirizzo = new() { Indirizzo = "Rua do Ouro", Civico = "5", IdComune = 100 },
            Contatti = [new() { IdTipoContatto = 1, Valore = "ana@example.pt", Predefinito = true }, new() { IdTipoContatto = 2, Valore = "210000000" }],
        }, default);
        s = await repo.LeggiAsync(20, default);
        Assert.Equal("Silva Reboques", s!.Cognome);
        Assert.Equal("Lisboa", s.Indirizzo!.Comune);
        Assert.Equal("LX", s.Indirizzo.SiglaProvincia);
        Assert.Equal(2, s.Contatti.Count);

        // Modifico l'email, tolgo il telefono, sposto l'indirizzo: la riga di Indirizzi resta la stessa.
        var email = s.Contatti.Single(c => c.IdTipoContatto == 1);
        await repo.SalvaAsync(s with { Indirizzo = s.Indirizzo with { IdComune = 200 }, Contatti = [email with { Valore = "geral@example.pt" }] }, default);
        s = await repo.LeggiAsync(20, default);
        Assert.Equal("geral@example.pt", Assert.Single(s!.Contatti).Valore);
        Assert.Equal("Porto", s.Indirizzo!.Comune);
        await using var c2 = new SqlConnection(_cs);
        Assert.Equal(1, await c2.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Contatti"));
        Assert.Equal(1, await c2.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Indirizzi WHERE IDComune IS NOT NULL"));
        Assert.Equal(1, await c2.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Utenti WHERE IDUtente = 20 AND IDIndirizzoRecapito = IDIndirizzoResidenza"));
    }

    private async Task SeedVeicoli()
    {
        await using var c = new SqlConnection(_cs);
        await c.ExecuteAsync("""
            INSERT MarcheVeicoli (Marca) VALUES ('Iveco');
            INSERT ModelliVeicoli (IDMarcaVeicolo, Modello) VALUES (1, 'Daily');
            INSERT Veicoli (IDModelloVeicolo, Targa, GPSAttivo, NumeroSerialeGPS, DataCancellazione) VALUES (1, 'AA-00-BB', 1, 'GPS1', NULL), (1, 'CC-11-DD', 0, NULL, '2026-01-01');
            INSERT CollegamentiFornitoriVeicoli (IDFornitore, IDVeicolo) VALUES (1, 1), (1, 2);
            """);
    }

    [SkippableSqlFact]
    public async Task Veicoli_fornitori_su_sql_server()
    {
        await SeedVeicoli();
        var repo = new SA.Infrastructure.Fornitori.SqlVeicoliFornitoriRepository(new Factory(_cs));
        var letti = new SA.Infrastructure.Fornitori.SqlFornitoriRepository(new Factory(_cs));
        Assert.Equal("Iveco Daily", Assert.Single(await repo.ModelliAsync(default)).Nome);

        var id = await repo.InserisciAsync(1, new SA.Application.Fornitori.DatiVeicolo("ZZ-99-ZZ", null, 1, false, null, "M1"), default);
        Assert.Equal(2, (await letti.LeggiAsync(1, default))!.Veicoli.Count);
        Assert.False(await repo.AggiornaAsync(2, id, new SA.Application.Fornitori.DatiVeicolo("XX", null, 1, false, null, null), default));
        Assert.True(await repo.AggiornaAsync(1, id, new SA.Application.Fornitori.DatiVeicolo("ZZ-99-ZY", null, 1, true, "G9", null), default));
        Assert.Contains((await letti.LeggiAsync(1, default))!.Veicoli, v => v.Targa == "ZZ-99-ZY" && v.GpsAttivo && v.Marca == "Iveco");
        Assert.True(await repo.EliminaAsync(1, id, 7, new DateTime(2026, 12, 20), default));
        Assert.Equal("AA-00-BB", Assert.Single((await letti.LeggiAsync(1, default))!.Veicoli).Targa);
    }

    [SkippableSqlFact]
    public async Task Fornitori_su_sql_server()
    {
        await SeedVeicoli();
        var repo = new SA.Infrastructure.Fornitori.SqlFornitoriRepository(new Factory(_cs));

        var abilitati = await repo.CercaAsync(["CLO"], new SA.Application.Fornitori.FiltriFornitori(), default);
        Assert.Equal(1, abilitati.Totale);
        var r = Assert.Single(abilitati.Righe);
        Assert.Equal("Rossi Mario", r.Nominativo);
        Assert.Equal("LX", r.SiglaProvincia);

        var tutti = await repo.CercaAsync(["CLO"], new SA.Application.Fornitori.FiltriFornitori { Abilitato = null, Denominazione = "silva" }, default);
        Assert.Equal(2, Assert.Single(tutti.Righe).Id);
        Assert.Empty((await repo.CercaAsync(["CLO"], new SA.Application.Fornitori.FiltriFornitori { Comune = "Porto" }, default)).Righe);
        Assert.Empty((await repo.CercaAsync(["CLO"], new SA.Application.Fornitori.FiltriFornitori { Denominazione = "%" }, default)).Righe);

        var s = await repo.LeggiAsync(1, default);
        Assert.NotNull(s);
        Assert.Equal("CLO", s.CodiceTipoFornitore);
        Assert.Equal("Rua Augusta", s.Indirizzo);
        Assert.Equal("+351 210 000 000", Assert.Single(s.Contatti).Valore);
        var v = Assert.Single(s.Veicoli);
        Assert.Equal("Iveco", v.Marca);
        Assert.True(v.GpsAttivo);

        Assert.True(await repo.AggiornaAsync(1, s.Dati with { NonOperativo = true, Note = "Prova" }, 7, new DateTime(2026, 12, 20), default));
        var dopo = await repo.LeggiAsync(1, default);
        Assert.True(dopo!.Dati.NonOperativo);
        Assert.Equal("Prova", dopo.Dati.Note);
        Assert.Equal("PT50000201231234567890154", dopo.Dati.Iban);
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
