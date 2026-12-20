/*
  Utente SQL in SOLA LETTURA per provare il nuovo codice sul database di Produzione.
  Lo esegue chi amministra il database (non l'API).

  1. Sostituisci <PASSWORD_FORTE> con una password nuova (non riusare quelle del vecchio Web.config).
  2. Esegui la parte A se il server è un SQL Server "classico" (VM o on-premise),
     oppure la parte B se è un Azure SQL Database.
  3. Esegui la parte C sul database SA_Application_PT.

  Cosa può fare l'utente:
  - leggere tutte le tabelle e viste (db_datareader);
  - eseguire SOLO la procedura di login up_Login.
  Non può inserire, modificare o cancellare dati (db_denydatawriter).

  Nota: se up_Login scrive al suo interno (es. un log degli accessi), quella scrittura
  avviene lo stesso, perché SQL Server applica i permessi del proprietario della procedura.
  È la stessa scrittura che fa già il vecchio sito a ogni login.
*/

-- A) SQL Server classico: crea il login a livello di server
USE master;
CREATE LOGIN sa_nuovo_lettura WITH PASSWORD = N'<PASSWORD_FORTE>', CHECK_POLICY = ON;
GO
USE SA_Application_PT;
CREATE USER sa_nuovo_lettura FOR LOGIN sa_nuovo_lettura;
GO

-- B) Azure SQL Database: al posto della parte A, collegati DIRETTAMENTE a SA_Application_PT ed esegui
-- CREATE USER sa_nuovo_lettura WITH PASSWORD = N'<PASSWORD_FORTE>';
-- GO

-- C) Permessi (su SA_Application_PT)
ALTER ROLE db_datareader ADD MEMBER sa_nuovo_lettura;
ALTER ROLE db_denydatawriter ADD MEMBER sa_nuovo_lettura;
GRANT EXECUTE ON OBJECT::dbo.up_Login TO sa_nuovo_lettura;
GO

-- Verifica: deve restituire 0 righe con permessi di scrittura
EXECUTE AS USER = 'sa_nuovo_lettura';
SELECT permission_name FROM fn_my_permissions(NULL, 'DATABASE')
WHERE permission_name IN ('INSERT', 'UPDATE', 'DELETE', 'ALTER', 'EXECUTE');
REVERT;
GO

-- Quando le prove sono finite:
-- DROP USER sa_nuovo_lettura;          (su SA_Application_PT)
-- DROP LOGIN sa_nuovo_lettura;         (su master, solo per la parte A)
