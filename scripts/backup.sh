#!/usr/bin/env bash
set -euo pipefail

repository_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$repository_root"

if [[ ! -f .env ]]; then
  echo "Create .env from .env.example before running a backup." >&2
  exit 1
fi

set -a
source .env
set +a

mkdir -p backups
timestamp="$(date -u +%Y%m%dT%H%M%SZ)"
output_path="backups/time-tracker-${timestamp}.dump"

docker compose exec -T postgres pg_dump --format=custom --username="$POSTGRES_USER" "$POSTGRES_DB" > "$output_path"
echo "Backup written to $output_path"
