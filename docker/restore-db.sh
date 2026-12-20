#!/usr/bin/env bash
# Ripristina un backup (.bak) del database nel SQL Server locale in Docker.
# Uso:  ./restore-db.sh SA_Application_PT.bak [NomeDatabase]
set -euo pipefail
cd "$(dirname "$0")"

BAK="${1:?Indica il file .bak messo nella cartella docker/backup}"
DB="${2:-SA_Application_PT}"
MSSQL_SA_PASSWORD="$(grep -E '^MSSQL_SA_PASSWORD=' .env | cut -d= -f2-)"

if [[ ! -f "backup/$BAK" ]]; then
  echo "File backup/$BAK non trovato" >&2
  exit 1
fi

SQLCMD=(docker compose exec -T sqlserver /opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -P "$MSSQL_SA_PASSWORD")

# Legge i nomi logici dei file contenuti nel backup e li sposta nella cartella dati del container.
MOVES=$("${SQLCMD[@]}" -h -1 -W -s '|' -Q "SET NOCOUNT ON; RESTORE FILELISTONLY FROM DISK = N'/backup/$BAK'" \
  | awk -F'|' -v db="$DB" 'NF>2 && $1!="" {
      ext = ($3=="L") ? "ldf" : "mdf"; n++;
      printf "%s MOVE N'\''%s'\'' TO N'\''/var/opt/mssql/data/%s_%d.%s'\''", (n>1?",":""), $1, db, n, ext }')

echo "Ripristino di $BAK come $DB…"
"${SQLCMD[@]}" -Q "RESTORE DATABASE [$DB] FROM DISK = N'/backup/$BAK' WITH REPLACE, $MOVES"
echo "Fatto."
