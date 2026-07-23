# Deployment and Backup

## WireGuard-only deployment

1. Copy `.env.example` to `.env` and choose a strong PostgreSQL password.
2. Set `TIME_TRACKER_BIND_ADDRESS` to the server's WireGuard interface address, not `0.0.0.0`.
3. Run `docker compose up -d --build`.
4. Confirm `docker compose ps` shows healthy database and API services.

The browser reaches the web container through WireGuard. The web container proxies `/api` internally; the API and database have no host port.

## Backup

Run `scripts/backup.sh` on the server and copy encrypted backups off the server. Test restoration into a separate PostgreSQL database before relying on a backup.

## Restore

Stop the API, restore the dump with `pg_restore` into the Compose PostgreSQL service, start the API, and verify the dashboard and a known historical period.
