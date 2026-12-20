-- Schema MINIMO per i test di integrazione: solo le tabelle/colonne usate dal nuovo codice,
-- con i nomi del database SA. Non è lo schema reale completo e non va mai eseguito sul DB vero.
CREATE TABLE DatiDocumenti (
    IDDatiDocumento int IDENTITY PRIMARY KEY, Numero nvarchar(50), DataDocumento datetime,
    DataOperazione datetime NULL, IDUtenteOperazione int NULL);
GO
CREATE TABLE Pratiche (IDDatiDocumento int PRIMARY KEY, DataPresaInCarico datetime NULL);
GO
CREATE VIEW VistaPratiche AS SELECT d.IDDatiDocumento, d.Numero FROM DatiDocumenti d INNER JOIN Pratiche p ON p.IDDatiDocumento = d.IDDatiDocumento;
GO
CREATE TABLE Fornitori (IDFornitore int PRIMARY KEY, IDUtente int, CodiceTipoFornitore nvarchar(10));
GO
CREATE VIEW VistaFornitori AS SELECT * FROM Fornitori;
GO
CREATE TABLE CollegamentiPraticheFornitori (
    IDCollegamentoPraticaFornitore int IDENTITY PRIMARY KEY, IDDatiDocPratica int, IDFornitore int,
    IDTipoIntervento int NULL, DataCancellazione datetime NULL, DataArrivo datetime NULL,
    CoordinataX float NULL, CoordinataY float NULL, DataTermineLavori datetime NULL,
    LatitudineTermine float NULL, LongitudineTermine float NULL, DataOperazione datetime NULL);
GO
CREATE TABLE Notifiche (
    IDNotifica int IDENTITY PRIMARY KEY, IDOggetto int, TipoNotifica nvarchar(50), Protocollo nvarchar(50),
    IDUtenteNotifica int, Descrizione nvarchar(500) NULL, DataInserimento datetime NULL,
    SNDispositivo nvarchar(100) NULL, DataInvio datetime NULL);
GO
