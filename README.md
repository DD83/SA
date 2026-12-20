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

## Test

```bash
cd backend && dotnet test
cd frontend && npm test
```

## Configurazione in produzione

Nessun segreto nel codice: tutto arriva da variabili d'ambiente.

| Variabile | Uso |
|---|---|
| `ConnectionStrings__SaDatabase` | Stringa di connessione SQL Server |
| `Jwt__Key` | Chiave di firma dei token (min. 32 caratteri casuali) |

## Note sul login

- Stessa logica del vecchio `SicurezzaUtente.Autentica` (stored procedure `up_Login`, committente ricordato dall'ultimo accesso).
- **Rimossa la "password passepartout"**: nel vecchio codice la password dell'utente `root` permetteva di entrare come qualsiasi utente.
- Massimo 10 tentativi di login al minuto per indirizzo IP.
- Le password nel database sono ancora in chiaro (vincolo del DB attuale): da migrare a hash in un passo successivo.
