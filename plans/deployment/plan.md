# Deployment Plan — English Flashcard App

> Note: This is a new folder extending the `plans/back-end` / `plans/front-end` convention from `AGENTS.md`, since Docker/infra work spans both the backend and frontend. Both plans reference this file for packaging/runtime details.

## Goal
Package the backend API and Angular frontend as Docker images and deploy them, along with PostgreSQL and the Aspire dashboard, to a single server via `docker-compose`. Part of the 3-day build-out (Day 3 focus, following `plans/back-end/plan.md` and `plans/front-end/plan.md`).

## Images
- **`api` image**: Multi-stage `Dockerfile` for `EnglishFlashcard.Api`:
  - Build stage: `mcr.microsoft.com/dotnet/sdk:10.0` — restore, publish.
  - Runtime stage: `mcr.microsoft.com/dotnet/aspnet:10.0` — copy published output, expose port (e.g. 8080), set `ASPNETCORE_URLS`.
- **`frontend` image**: Multi-stage `Dockerfile` for the Angular app:
  - Build stage: `node:lts` — `npm ci`, `ng build --configuration production`.
  - Runtime stage: `nginx:alpine` — copy `dist/` output, custom `nginx.conf` (SPA fallback to `index.html`, reverse-proxy `/api` to the `api` service).
- **`postgres` image**: Official `postgres:16-alpine` (or matching supported version), with a named volume for data persistence.
- **`aspire-dashboard` image**: `mcr.microsoft.com/dotnet/aspire-dashboard` for observability (logs/traces/metrics) in the deployed environment, matching local dev via Aspire `AppHost`.

## docker-compose.yml Design
Services:
- `postgres`: image, env (`POSTGRES_USER`, `POSTGRES_PASSWORD`, `POSTGRES_DB`), named volume `pgdata:/var/lib/postgresql/data`, internal network only (no published port).
- `api`: build from backend Dockerfile, env (`ConnectionStrings__FlashcardDb`, JWT signing key/secret via env or secrets file), depends_on `postgres` (with healthcheck condition), internal network + published port for reverse proxy/frontend access.
- `frontend`: build from frontend Dockerfile, depends_on `api`, published port (e.g. 80/443) as the public entry point; nginx proxies `/api/*` to `api` service.
- `aspire-dashboard`: image, published port for dashboard UI (internal/VPN-only access recommended), configured to receive OTLP data from `api`.
- Shared `app-network` (bridge) for internal service-to-service communication.
- `.env` file (not committed) for secrets: DB password, JWT key, etc.

## Migrations
- Run EF Core migrations on `api` container startup (`dbContext.Database.Migrate()` in `Program.cs`) — acceptable for MVP single-server deployment; document as a known trade-off vs. a separate migration job.

## Rollout Steps (single server)
1. Build images locally or in CI: `docker build` for `api` and `frontend`.
2. Transfer/push images to the target server or a registry accessible from it.
3. Copy `docker-compose.yml` + `.env` to the server.
4. `docker compose pull` (if using a registry) or load images, then `docker compose up -d`.
5. Verify `api` health endpoint and `frontend` root load; check Aspire dashboard for telemetry.
6. Confirm Postgres volume persists across `docker compose down`/`up` cycles.

## Health Checks & Restart Policies
- `api`: `HEALTHCHECK` hitting `/health`; `restart: unless-stopped`.
- `postgres`: built-in `pg_isready` healthcheck; `restart: unless-stopped`.
- `frontend`: basic HTTP check on `/`; `restart: unless-stopped`.

## Sequencing (Day 3)
1. Write backend Dockerfile.
2. Write frontend Dockerfile + nginx config.
3. Write `docker-compose.yml` (all 4 services) + `.env.example`.
4. Document rollout steps and healthcheck/restart policies (this file).

## Dependencies / Cross-References
- Backend API/config — `plans/back-end/plan.md`.
- Frontend build output/config — `plans/front-end/plan.md`.
