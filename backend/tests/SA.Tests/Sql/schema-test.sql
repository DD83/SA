-- Schema MINIMO per i test di integrazione: solo le tabelle/colonne usate dal nuovo codice,
-- con i nomi del database SA. Non è lo schema reale completo e non va mai eseguito sul DB vero.
CREATE TABLE DatiDocumenti (
    IDDatiDocumento int IDENTITY PRIMARY KEY, Numero nvarchar(50), DataDocumento datetime,
    DataOperazione datetime NULL, IDUtenteOperazione int NULL, DataCreazione datetime NULL, IDStatoDocumento int NULL);
GO
CREATE TABLE Pratiche (IDDatiDocumento int PRIMARY KEY, DataPresaInCarico datetime NULL, DataAcquisizioneFoto datetime NULL,
    IDTratta int NULL, DataChiusura datetime NULL);
GO
CREATE VIEW VistaPratiche AS SELECT d.IDDatiDocumento, d.Numero FROM DatiDocumenti d INNER JOIN Pratiche p ON p.IDDatiDocumento = d.IDDatiDocumento;
GO
CREATE TABLE TipiFornitori (IDTipoFornitore int PRIMARY KEY, Codice nvarchar(10));
GO
CREATE TABLE Utenti (IDUtente int IDENTITY PRIMARY KEY, Nome nvarchar(100), Cognome nvarchar(100), Interno bit NULL, IDIndirizzoResidenza int NULL,
    IDIndirizzoRecapito int NULL, IDTipoPersona int NOT NULL DEFAULT 2,
    CodiceFiscale varchar(16) NULL, PartitaIva varchar(11) NULL);
GO
CREATE TABLE Logins (IDUtente int PRIMARY KEY, UserID varchar(50), Password varchar(50), DataInizio datetime NULL, DataFine datetime NULL, Benvenuto bit NULL);
GO
CREATE TABLE Ruoli (IDRuolo int PRIMARY KEY, IDCommittente int, CodRuolo varchar(10), Ruolo varchar(50));
GO
CREATE TABLE Fornitori (IDFornitore int PRIMARY KEY, IDUtente int, IDTipoFornitore int,
    Abilitato bit NULL, NonOperativo bit NOT NULL DEFAULT 0, Trasparenza bit NOT NULL DEFAULT 0, Cancellato bit NULL,
    [DataInizioAttività] datetime NULL, [DataFineAttività] datetime NULL, NumeroIscrizioneREA int NULL, NumeroIscrizioneAlbo varchar(50) NULL,
    DataConvenzione datetime NULL, DataScadConvenzione datetime NULL, IBAN varchar(50) NULL, Note varchar(max) NULL,
    NoteSalaOperativa varchar(max) NULL, IDUtenteOperatore int NULL, DataOperazione datetime NULL, IDIndirizzoResidenza int NULL);
GO
CREATE VIEW VistaFornitori AS
    SELECT f.*, tf.Codice AS CodiceTipoFornitore, tf.Codice AS TipoFornitore,
           LTRIM(ISNULL(u.Cognome, '') + ' ' + ISNULL(u.Nome, '')) AS Nominativo, u.Cognome, u.Nome,
           CAST(NULL AS varchar(16)) AS CodiceFiscale, CAST(NULL AS varchar(11)) AS PartitaIva
    FROM Fornitori f INNER JOIN TipiFornitori tf ON tf.IDTipoFornitore = f.IDTipoFornitore
    LEFT JOIN Utenti u ON u.IDUtente = f.IDUtente;
GO
CREATE TABLE Indirizzi (IDIndirizzo int IDENTITY PRIMARY KEY, IDComune int NULL, Indirizzo nvarchar(200), Civico nvarchar(20), Cap nvarchar(10),
    Comune nvarchar(100), Provincia nvarchar(100), SiglaProvincia nvarchar(5), Regione nvarchar(100));
GO
CREATE VIEW VistaIndirizzi AS SELECT * FROM Indirizzi;
GO
CREATE TABLE ContattiTest (idutente int, TipoContatto nvarchar(50), Valore nvarchar(200), Referente nvarchar(100), predefinito bit NOT NULL, Codice nvarchar(10) NULL);
GO
CREATE VIEW VistaContattiUtenti AS SELECT * FROM ContattiTest;
GO
CREATE TABLE CollegamentiPraticheFornitori (
    IDCollegamentoPraticaFornitore int IDENTITY PRIMARY KEY, IDDatiDocPratica int, IDFornitore int,
    IDTipoIntervento int NULL, DataCancellazione datetime NULL, DataChiamata datetime NULL, DataArrivo datetime NULL,
    CoordinataX float NULL, CoordinataY float NULL, DataTermineLavori datetime NULL,
    LatitudineTermine float NULL, LongitudineTermine float NULL, DataOperazione datetime NULL);
GO
CREATE TABLE Notifiche (
    IDNotifica int IDENTITY PRIMARY KEY, IDOggetto int, TipoNotifica nvarchar(50), Protocollo nvarchar(50),
    IDUtenteNotifica int, Descrizione nvarchar(500) NULL, DataInserimento datetime NULL,
    SNDispositivo nvarchar(100) NULL, DataInvio datetime NULL);
GO
CREATE TABLE CollegamentiDocumenti (
    IDCollegamentoDocumenti int IDENTITY PRIMARY KEY, IDDatiDocumento int, Chiave nvarchar(100), Descrizione nvarchar(500),
    NomeAllegato nvarchar(500), IDTipoCollegamentoDocumenti int, IDUtenteInserimento int, DataInserimento datetime,
    DataCancellazione datetime NULL);
GO
CREATE SCHEMA varie;
GO
CREATE TABLE varie.RisorseImmaginiTest (
    IDRisorsaImmagine int IDENTITY(1000,1) PRIMARY KEY, Chiave1 nvarchar(50), Chiave2 nvarchar(50), Chiave3 nvarchar(50),
    Chiave4 nvarchar(50), NomeFile nvarchar(500), Versione int);
GO
-- Simula la stored procedure del DB reale (stessi parametri, restituisce il nuovo ID).
CREATE PROCEDURE varie.InsertRisorseImmagini @Chiave1 nvarchar(50), @Chiave2 nvarchar(50), @Chiave3 nvarchar(50),
    @Chiave4 nvarchar(50), @NomeFile nvarchar(500), @Versione int AS
BEGIN
    INSERT varie.RisorseImmaginiTest (Chiave1, Chiave2, Chiave3, Chiave4, NomeFile, Versione)
    VALUES (@Chiave1, @Chiave2, @Chiave3, @Chiave4, @NomeFile, @Versione);
    SELECT CAST(SCOPE_IDENTITY() AS int);
END
GO
CREATE TABLE DocumentiStati (IDStatoDocumento int PRIMARY KEY, Codice nvarchar(10), Stato nvarchar(100));
GO
CREATE TABLE Tratte (IDTratta int IDENTITY PRIMARY KEY, Comune nvarchar(100), Circoscrizione nvarchar(100), Provincia nvarchar(100), Regione nvarchar(100),
    IDStrada int NULL, Denominazione varchar(900) NULL, Direzione varchar(40) NULL, Dal int NULL, Al int NULL, IDComune int NULL, IDCircoscrizione int NULL,
    Inizio varchar(250) NULL, Fine varchar(250) NULL, CAP char(5) NULL);
GO
CREATE TABLE TipiStrade (IDTipoStrada int PRIMARY KEY, Codice varchar(50) NOT NULL, TipoStrada varchar(50) NOT NULL);
GO
CREATE TABLE Strade (IDStrada int IDENTITY PRIMARY KEY, IDTipoStrada int NOT NULL, NumeroStrada varchar(50) NULL, NomeStrada varchar(250) NOT NULL);
GO
CREATE TABLE CollegamentiFornitoriZone (IDCollegamentoFornitoreZona int IDENTITY PRIMARY KEY, IDFornitore int NOT NULL, IDTratta int NULL, Ordine int NULL);
GO
CREATE TABLE Trasparenza (ID int IDENTITY PRIMARY KEY, IDTratta int NULL);
GO
CREATE TABLE Regioni (IDRegione int PRIMARY KEY, Regione varchar(30), Sigla char(3));
GO
CREATE TABLE Circoscrizioni (IDCircoscrizione int PRIMARY KEY, IDComune int, Circoscrizione varchar(50));
GO
CREATE VIEW VistaGeografia AS SELECT * FROM Tratte;
GO
CREATE TABLE CollegamentiPraticheVeicoli (ID int IDENTITY PRIMARY KEY, IDDatiDocPratica int, DataCancellazione datetime NULL);
GO
GO
-- Permessi per funzione (menu e accesso alle pagine), come nel vecchio MasterPage/PaginaBase.
CREATE TABLE Funzioni (IDFunzione int PRIMARY KEY, IDFunzionePadre int NULL, CodFunzione nvarchar(20), Funzione nvarchar(100),
    DescrizioneEstesa nvarchar(255) NULL, LinkImmagine nvarchar(255) NULL, LinkUrl nvarchar(255) NULL, Ordine int NULL,
    Visibile bit NULL, DataCancellazione datetime NULL);
GO
CREATE TABLE RuoliFunzioni (IDRuolo int, IDFunzione int, Visualizza bit, Modifica bit, Inserisci bit, Elimina bit);
GO
CREATE TABLE UtentiCommittenti (IDUtenteCommittente int IDENTITY PRIMARY KEY, IDUtente int, IDCommittente int, IDRuolo int);
GO

-- Anagrafiche (solo le colonne usate dal catalogo, più quelle di servizio).
CREATE TABLE TipiRifiuti (IDTipoRifiuto int IDENTITY PRIMARY KEY, CodiceRifiuto nvarchar(50), DescrizioneRifiuto nvarchar(500),
    Pericoloso bit NULL, Ordine int NULL, VisibileDaCLO bit NULL);
GO
CREATE TABLE MarcheVeicoli (IDMarcaVeicolo int IDENTITY PRIMARY KEY, Marca nvarchar(100), DataOperazione datetime NULL, IDUtenteOperatore int NULL);
GO
CREATE TABLE ModelliVeicoli (IDModelloVeicolo int IDENTITY PRIMARY KEY, IDMarcaVeicolo int, Modello nvarchar(100),
    DataInserimento datetime NULL, IDUtenteInserimento int NULL, DataOperazione datetime NULL, IDUtenteOperatore int NULL);
GO
-- Interventi aperti: versioni ridotte di pRicercaCOAperti e VistaFornitoriPratiche (stesse colonne in uscita).
CREATE VIEW VistaFornitoriPratiche AS
SELECT pf.IDDatiDocPratica, pf.DataChiamata, pf.DataArrivo, f.IDTipoFornitore, u.Cognome + ISNULL(' ' + u.Nome, '') AS Nominativo
FROM CollegamentiPraticheFornitori pf
INNER JOIN Fornitori f ON pf.IDFornitore = f.IDFornitore
INNER JOIN Utenti u ON f.IDUtente = u.IDUtente
WHERE pf.DataCancellazione IS NULL;
GO
CREATE PROCEDURE pRicercaCOAperti AS
SELECT 1 AS ID WHERE 1 = 0;
SELECT dd.IDDatiDocumento AS ID, dd.Numero, dd.DataCreazione, 'Câmara' AS Gestore, 'Lisboa' AS Comune, '' AS Circoscrizione,
    'Aberto' AS Stato, 2 AS QtaVeicoli, 3 AS [Qtà Foto], 'Derrame' AS [Tipo Intervento]
FROM DatiDocumenti dd ORDER BY dd.IDDatiDocumento DESC;
GO

CREATE TABLE TipiTariffari (IDTipoTariffario int PRIMARY KEY, Codice varchar(10) NOT NULL, TipoTariffario varchar(60) NOT NULL, Percentuale bit NOT NULL DEFAULT 0);
GO
CREATE TABLE DettagliTariffari (IDDettaglioTariffario int IDENTITY PRIMARY KEY, IDTariffario int NOT NULL DEFAULT 1, IDTipoTariffario int NOT NULL,
    SenzaVeicoli bit NOT NULL DEFAULT 0, Principale bit NOT NULL DEFAULT 0, ConFornitoreEsterno bit NOT NULL DEFAULT 0,
    Valore decimal(18, 4) NOT NULL, ValoreMinimo decimal(18, 4) NOT NULL DEFAULT 0, GiorniPagamento int NOT NULL DEFAULT 0,
    DataInizio datetime NOT NULL, DataFine datetime NULL, IDUtenteOperatore int NOT NULL DEFAULT 0, DataOperazione datetime NOT NULL DEFAULT GETDATE(),
    Cancellato bit NOT NULL DEFAULT 0);
GO

CREATE TABLE TipiAssicurazioni (IDTipoAssicurazione int PRIMARY KEY, Codice varchar(50), TipoAssicurazione varchar(50));
GO
CREATE TABLE Assicurazioni (IDAssicurazione int PRIMARY KEY, IDUtente int, Note varchar(500) NULL, IDTipoAssicurazione int, IDAssicurazionePadre int NULL,
    IDUtenteOperatore int NULL, DataOperazione datetime NULL, Cancellato bit NULL, InvioMailTrasparenza bit NULL, EmailTrasparenza varchar(100) NULL,
    EmailResocontiTrasparenza varchar(100) NULL, CodiceAnia int NULL);
GO

CREATE TABLE Province (IDProvincia int PRIMARY KEY, IDRegione int, Sigla char(2), Provincia varchar(30));
GO
CREATE TABLE Comuni (IDComune int PRIMARY KEY, IDProvincia int, Comune varchar(50), Cap nvarchar(10));
GO
CREATE TABLE TipiContatti (IDTipoContatto int PRIMARY KEY, Codice varchar(50), TipoContatto varchar(50), Ordine int NULL);
GO
CREATE TABLE Contatti (IDContatto int IDENTITY PRIMARY KEY, IDTipoContatto int NOT NULL, Valore varchar(200) NOT NULL, Referente varchar(200) NULL, Predefinito bit NOT NULL);
GO
CREATE TABLE CollegamentiContattiUtenti (IDCollegamentoContattoUtente int IDENTITY PRIMARY KEY, IDUtente int, IDContatto int);
GO
CREATE TABLE CollegamentiSediAssicurazione (ID int IDENTITY PRIMARY KEY, IDContatto int NULL);
GO

CREATE TABLE Veicoli (IDVeicolo int IDENTITY PRIMARY KEY, IDModelloVeicolo int NOT NULL, Targa varchar(20) NOT NULL, Telaio varchar(20) NULL,
    NumeroSerialeGPS varchar(50) NULL, GPSAttivo bit NULL, MatricolaDotazione varchar(50) NULL, IDUtenteCancellazione int NULL, DataCancellazione datetime NULL,
    MarcaTesto varchar(50) NULL, ModelloTesto varchar(50) NULL);
GO
CREATE TABLE CollegamentiFornitoriVeicoli (IDCollegamentoFornitoreVeicolo int IDENTITY PRIMARY KEY, IDFornitore int NOT NULL, IDVeicolo int NOT NULL);
GO
CREATE VIEW VistaVeicoliFornitori AS
    SELECT c.IDFornitore AS idfornitore, v.*, mo.Modello, ma.Marca
    FROM CollegamentiFornitoriVeicoli c INNER JOIN Veicoli v ON v.IDVeicolo = c.IDVeicolo
    LEFT JOIN ModelliVeicoli mo ON mo.IDModelloVeicolo = v.IDModelloVeicolo LEFT JOIN MarcheVeicoli ma ON ma.IDMarcaVeicolo = mo.IDMarcaVeicolo;
GO
