# Deployment Change Log

## 2026-08-22
- Created `plans/deployment/` folder (new, extending the back-end/front-end convention in `AGENTS.md` since Docker/infra spans both sides) and initial deployment plan (`plans/deployment/plan.md`) covering backend/frontend Dockerfiles, docker-compose service design (postgres, api, frontend, aspire-dashboard), migration strategy, rollout steps, and health checks/restart policies.
- No implementation performed yet — planning only, as part of the 3-day build-out plan (Day 3 scope).
- Updated root `docker-compose.yml` to include a standalone Aspire AppHost service:
  - Added `aspire-apphost` using `.NET 10 SDK` image and `dotnet run --project backend/src/EnglishFlashcard.AppHost/EnglishFlashcard.AppHost.csproj`.
  - Added startup dependency on PostgreSQL health (`depends_on: condition: service_healthy`) so AppHost starts only after Postgres is ready.
  - Mounted repository source and a dedicated NuGet cache volume (`aspire_nuget`) for containerized local runs.
  - Exposed AppHost dashboard port `18888` and passed PostgreSQL environment variables (`POSTGRES_*`) plus `POSTGRES_HOST/PORT` for monitoring/integration wiring.
