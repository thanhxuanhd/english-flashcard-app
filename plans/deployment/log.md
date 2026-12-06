# Deployment Change Log

## 2026-11-30
- Rewrote `plans/deployment/plan.md`. Deployment now covers only the backend API and frontend images, which run on Docker, Azure, Kubernetes or AWS. Aspire is Development-only: the Aspire-publisher approach and the deployed `aspire-dashboard` are removed. Added plain Dockerfiles/nginx, a per-target table (Compose, Container Apps, Helm, ECS Fargate) and IaC folders.
- Superseded: the earlier entry's Aspire-publisher approach.
- Extended `plans/deployment/plan.md` to support multiple targets: Docker Compose, Azure Container Apps, Kubernetes (Helm) and AWS (ECS Fargate + RDS), through Aspire 17 publishers (`Aspire.Hosting.Docker`, `.Kubernetes`, `.Azure.AppContainers`, `.AWS`).
- Added a portability section (env-var config, port 8080, health endpoints, secrets per platform, registry strategy), migration bundles for deployed environments, and updated sequencing.
- Fixed the build image to `dotnet/sdk:11.0`. Added a deployment line to `AGENTS.md`. Planning only, no code yet.
- Updated the planned API runtime image to `mcr.microsoft.com/dotnet/aspnet:11.0`, following the .NET 11 upgrade.

## 2026-08-22
- Created `plans/deployment/` folder (new, extending the back-end/front-end convention in `AGENTS.md` since Docker/infra spans both sides) and initial deployment plan (`plans/deployment/plan.md`) covering backend/frontend Dockerfiles, docker-compose service design (postgres, api, frontend, aspire-dashboard), migration strategy, rollout steps, and health checks/restart policies.
- No implementation performed yet — planning only, as part of the 3-day build-out plan (Day 3 scope).
- Updated root `docker-compose.yml` to include a standalone Aspire AppHost service:
  - Added `aspire-apphost` using `.NET 10 SDK` image and `dotnet run --project backend/src/EnglishFlashcard.AppHost/EnglishFlashcard.AppHost.csproj`.
  - Added startup dependency on PostgreSQL health (`depends_on: condition: service_healthy`) so AppHost starts only after Postgres is ready.
  - Mounted repository source and a dedicated NuGet cache volume (`aspire_nuget`) for containerized local runs.
  - Exposed AppHost dashboard port `18888` and passed PostgreSQL environment variables (`POSTGRES_*`) plus `POSTGRES_HOST/PORT` for monitoring/integration wiring.

## 2026-12-02
- Renamed the plan to the English Self-Learning App. Noted that the new modules add no containers (still two images), and that each roadmap phase ships one migration, some with data steps, so a backup comes first in production.
- Added a "Content" section: images and migrations have no learning content, and a fresh deployment needs only the migration step.

## 2026-12-03
- Generalized to the Self-Learning Platform. Added "Hosting modes" (local self-host via compose vs online), `Instance__*` environment defaults, and the note that media are URL-only (no storage volume).

## 2026-12-05
- Added `Instance__AdminEmail` (required for online instances) and changed migrations to one per feature step, following the back-end design-risk fixes.
