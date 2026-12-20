# SA

Riscrittura del gestionale SA (ripristino post-incidente, pratiche e recupero crediti verso le assicurazioni).

| Cartella | Contenuto |
|---|---|
| `legacy/` | Vecchio codice (SAwebMulti, ServiceWebMulti e app SAMobile), solo come riferimento. Password e chiavi sono state rimosse e sostituite da `***RIMOSSO***`. |
| `backend/` | API in .NET 10 (C#). Progetti: `SA.Api`, `SA.Application`, `SA.Infrastructure`, `SA.Tests`. |
| `frontend/` | Applicazione web Angular. |
| `mobile/` | Nuova app Flutter (Android e iOS), vedi `mobile/README.md`. |
| `docker/` | `docker-compose` per avviare tutto in locale o su un server Linux. |

Il database resta **lo stesso SQL Server di oggi** (`SA_Application_PT`). Il login usa la stessa stored procedure `up_Login` del vecchio sistema.

## Cosa installare sul Mac

1. **Docker Desktop**: https://www.docker.com/products/docker-desktop/
   Su Mac con chip Apple: *Settings → General → "Use Rosetta for x86_64/amd64 emulation on Apple Silicon"* (serve solo per SQL Server locale).
2. **.NET 10 SDK**: `brew install --cask dotnet-sdk` oppure https://dotnet.microsoft.com/download
3. **Node.js 22 o 24 LTS**: `brew install node@24`
4. Editor consigliato: **VS Code** (estensioni C# Dev Kit e Angular Language Service) oppure **JetBrains Rider**.

## Avviare tutto con Docker (il modo più semplice)

```bash
cd docker
cp .env.example .env          # poi apri .env e completa i valori
# genera la chiave per i token e incollala in JWT_KEY:
openssl rand -base64 48
```

**A) Con un database remoto** (es. copia di sviluppo su un server): metti la stringa di connessione in `SA_DB_CONNECTION` e avvia:

```bash
docker compose up --build
```

**B) Con SQL Server in locale sul Mac**: metti un backup del database (`.bak`) in `docker/backup/`, poi:

```bash
docker compose --profile localdb up -d sqlserver
./restore-db.sh SA_Application_PT.bak        # ripristina il backup nel container
docker compose --profile localdb up --build
```

Poi apri http://localhost:8080 (applicazione) — l'API risponde su http://localhost:5080.

### Provare sul database di Produzione

Solo in **sola lettura**: utente SQL senza permessi di scrittura e `SA_SOLA_LETTURA=true`
nel file `.env`. Istruzioni passo passo in [docs/prova-su-produzione.md](docs/prova-su-produzione.md).

## Sviluppo (con ricaricamento automatico)

Avvia solo il database con Docker (opzione B sopra) oppure usa quello remoto, poi in due terminali:

```bash
# Terminale 1 – API su http://localhost:5080
cd backend
dotnet run --project src/SA.Api
```

```bash
# Terminale 2 – Angular su http://localhost:4200 (le chiamate /api vanno all'API)
cd frontend
npm install
npm start
```

In sviluppo l'API legge `backend/src/SA.Api/appsettings.Development.json`. Per un database diverso da quello locale, non modificare quel file ma usa i *user secrets*:

```bash
cd backend/src/SA.Api
dotnet user-secrets set "ConnectionStrings:SaDatabase" "Server=...;Database=SA_Application_PT;User Id=...;Password=...;TrustServerCertificate=True"
```

## Moduli disponibili

| Modulo | API | Web (Angular) | App (Flutter) |
|---|---|---|---|
| Login | `/api/auth` | ✓ | ✓ |
| Interventi squadre (notifiche, presa in carico, arrivo, fine lavori) | `/api/interventi` | – | ✓ |
| Foto e allegati | `/api/allegati` | – | ✓ (con coda senza rete) |
| Menu e permessi (tabelle Funzioni/RuoliFunzioni del vecchio sito) | `/api/menu` | ✓ menu laterale | – |
| Cruscotto (numeri della Centrale) | – | ✓ | – |
| Lingua (it, pt, fr, ro, testi del vecchio sito) | – | ✓ menu in alto | – |
| Anagrafiche: Tipi rifiuto, Marche e Modelli veicoli, Materiali, Dotazioni | `/api/anagrafiche` | ✓ | – |
| Fornitori: CLO, Enti, Enti convenzionati, Autorità, Fornitori esterni, Centri liquidazione, Liquidatori, Periti, Commerciali, Referenti, Super partes, Agenzie, Soccorritori, Enti carta servizi (stato, date, IBAN, note, veicoli) | `/api/fornitori` | ✓ | – |
| Strade e Autostrade (nuova strada/autostrada, nome/numero, tratte con comune, circoscrizione e gestori in ordine) | `/api/strade` | ✓ | – |
| Tariffario in vigore (valore, giorni, date, opzioni) | `/api/tariffari` | ✓ | – |
| Utenti (nuovo utente, ruoli per committente, disattivazione, nuova password generata e mostrata una volta; la password salvata non è mai letta) | `/api/utenti` | ✓ | – |
| Compagnie e Gruppi assicurativi (gruppo, codice ANIA, email trasparenza, note) | `/api/assicurazioni` | ✓ | – |
| Anagrafica, indirizzo e contatti di fornitori, compagnie e utenti (tabelle Utenti, Indirizzi, Contatti) | `/api/soggetti` | ✓ | – |
| Interventi aperti (pRicercaCOAperti) | `/api/interventi-aperti` | ✓ | – |
| Centrale Operativa (chi ha "Visualizza" su CentraleOperativa.aspx) | `/api/centrale-operativa` | ✓ | – |

Per far comparire una pagina riscritta nel menu, aggiungi la vecchia pagina .aspx e il nuovo percorso
in `FunzioniService.PagineMigrate` (backend) e la rotta in `app.routes.ts` (frontend).

Attenzione al database: Pratiche, Tratte, Fornitori, CollegamentiPratiche*, DatiDocumenti e altre tabelle hanno trigger.
Su queste tabelle gli INSERT usano `OUTPUT ... INTO @tabella`, mai un `OUTPUT INSERTED` diretto (SQL Server lo rifiuta).
Le password in Logins restano in chiaro perché il vecchio sito (up_Login) le legge così: vanno cifrate quando il vecchio sito si spegne.

## Test

```bash
cd backend && dotnet test
cd frontend && npm test
cd mobile && flutter test
```

I test sulle query SQL partono solo se indichi un SQL Server **di prova** (creano e cancellano un database temporaneo, mai quello vero):

```bash
SA_TEST_SQL="Server=localhost,1433;Database=master;User Id=sa;Password=...;TrustServerCertificate=True" dotnet test
```

## Foto e allegati

- In sviluppo i file finiscono nella cartella `backend/src/SA.Api/storage` (`Allegati:Archivio = Cartella`).
- In produzione vanno su Azure Blob, nel container e con le credenziali che il vecchio sistema legge da `varie.AppConfig_Keys` (plugin `SaApplication`). In alternativa si possono indicare `Allegati__AzureConnectionString` e `Allegati__AzureContainer`.

## Configurazione in produzione

Nessun segreto nel codice: tutto arriva da variabili d'ambiente.

| Variabile | Uso |
|---|---|
| `ConnectionStrings__SaDatabase` | Stringa di connessione SQL Server |
| `Jwt__Key` | Chiave di firma dei token (min. 32 caratteri casuali) |
| `Sa__FusoOrario` | Fuso orario delle date nel database (default `Europe/Lisbon`) |

## Note sul login

- Stessa logica del vecchio `SicurezzaUtente.Autentica` (stored procedure `up_Login`, committente ricordato dall'ultimo accesso).
- **Rimossa la "password passepartout"**: nel vecchio codice la password dell'utente `root` permetteva di entrare come qualsiasi utente.
- Massimo 10 tentativi di login al minuto per indirizzo IP.
- Le password nel database sono ancora in chiaro (vincolo del DB attuale): da migrare a hash in un passo successivo.

## Traduzioni

I testi tradotti vengono dal vecchio sito (`legacy/.../App_GlobalResources/*.resx`).
Quelli nuovi si aggiungono in `frontend/src/i18n/<lingua>.json`; poi si rigenera con:

```bash
python3 tools/resx2json.py
```

## Struttura del database di produzione

In `/mnt/project-files/analisi/db/` (fuori dal repository): schema, chiavi esterne, menu/ricerche e codice delle stored procedure.
