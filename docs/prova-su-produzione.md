# Provare il nuovo codice sul database di Produzione

Obiettivo: vedere login e Centrale Operativa con i dati veri, **senza poter modificare nulla**.

Ci sono due protezioni, entrambe da usare:

1. **Utente SQL in sola lettura**: il database stesso rifiuta le scritture.
2. **API in sola lettura** (`SA_SOLA_LETTURA=true`): l'API rifiuta ogni richiesta di modifica
   (presa in carico, arrivo, termine lavori, foto…) prima ancora di toccare il database.
   Resta permesso solo il login. Nel sito compare una barra gialla "Sola lettura".

## 1. Crea l'utente in sola lettura

Chi amministra il database esegue `docker/sql/utente-sola-lettura.sql`
(le istruzioni sono nel file). Serve anche che il server SQL accetti connessioni
dall'IP del tuo Mac (firewall / regole di rete di Azure).

## 2. Configura `docker/.env`

```bash
cd docker
cp .env.example .env     # se non l'hai già fatto
open -e .env
```

Imposta:

```
SA_DB_CONNECTION=Server=<host di produzione>,1433;Database=SA_Application_PT;User Id=sa_nuovo_lettura;Password=<PASSWORD_FORTE>;Encrypt=True;TrustServerCertificate=False;Application Name=SA.Api-prova
JWT_KEY=<incolla l'output di: openssl rand -base64 48>
SA_SOLA_LETTURA=true
```

- Se il server ha un certificato non riconosciuto, usa `TrustServerCertificate=True`.
- `.env` è escluso da Git: la password non finisce nel repository.

## 3. Avvia

```bash
docker compose up --build
```

(senza `--profile localdb`: il SQL Server locale non serve.)

Apri http://localhost:8080, entra con un utente vero e prova:

- login con un utente interno e con uno di una squadra CLO;
- Centrale Operativa: filtri, pratiche aperte, CLO in ritardo in rosso.

Per controllare che il blocco sia attivo:

```bash
curl -i -X POST http://localhost:5080/api/interventi/arrivo
```

Deve rispondere `403` con "Modalità sola lettura".

## 4. Se qualcosa non va

- **Errore di login / 500**: guarda `docker compose logs api`. Probabilmente una colonna
  o tabella ha un nome diverso da quello dedotto dal vecchio codice: mandami il messaggio d'errore.
- **Timeout di connessione**: il firewall del database non accetta il tuo IP.

## 5. Alla fine

- `docker compose down`
- Rimetti `SA_SOLA_LETTURA=false` solo quando `SA_DB_CONNECTION` punta di nuovo a un database di prova.
- Fai eliminare l'utente `sa_nuovo_lettura` (comandi in fondo allo script SQL).

L'app Flutter per ora non va provata su Produzione: le sue funzioni sono quasi tutte scritture.
