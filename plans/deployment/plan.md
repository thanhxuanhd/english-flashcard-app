# Deployment Plan — Self-Learning Platform

> Note: This is a new folder extending the `plans/back-end` / `plans/front-end` convention from `AGENTS.md`, since Docker/infra work spans both the backend and frontend.

## Goal
Deploy **two applications**, the same two for every roadmap phase (the new modules add no containers or services), the **backend API** and the **frontend**, as portable Docker images that run on Docker, Azure, Kubernetes or AWS.

**Aspire is Development-only.** The AppHost (`backend/src/EnglishFlashcard.AppHost`) is used just for local orchestration and the dashboard. It is never deployed, never builds the deploy artifacts, and nothing in production depends on it. PostgreSQL is a managed or separately run dependency, not part of the app images.

## Hosting modes
The same two images serve both modes; only configuration differs.
| Mode | Who | Where | Defaults |
|---|---|---|---|
| **Local self-host** | One person, a family, a small team | `deploy/docker/docker-compose.yml` on a laptop, home server or NAS, with the bundled `postgres` service and a volume | `Instance__AdminEmail` set to the owner's email; `Instance__RegistrationMode=Open` (switch to `Closed` after the first users register) |
| **Online** | Public or organisational instance | Azure, Kubernetes or AWS (or compose on a VPS behind a TLS reverse proxy) with managed Postgres | `Instance__AdminEmail` **required**; `Instance__RegistrationMode=InviteOnly` or `Open`; HTTPS required |

- Moving between modes: export content as CSV/JSON from one instance and import it into the other (Phase 5), or move the whole database with `pg_dump`/`pg_restore`.
- Images and audio are referenced by URL only, so no file storage volume is needed. Uploads with object storage are a future option (see roadmap).

## Images
- **`api`**: `backend/Dockerfile`, multi-stage.
  - Build stage: `mcr.microsoft.com/dotnet/sdk:11.0`, which runs restore and `dotnet publish` of `EnglishFlashcard.Api` only (the AppHost is not built).
  - Runtime stage: `mcr.microsoft.com/dotnet/aspnet:11.0`, non-root user, `ASPNETCORE_URLS=http://+:8080`, port `8080`.
- **`frontend`**: `frontend/Dockerfile`, multi-stage.
  - Build stage: `node:lts`, which runs `npm ci` and `ng build --configuration production`.
  - Runtime stage: `nginx:alpine` with `nginx.conf` (SPA fallback to `index.html`, `/api` reverse proxy to `API_URL` via an env-substituted template), port `8080`.
- CI builds both images, tags them with the git SHA, and pushes them to a registry (GHCR by default, or ACR/ECR per target).

## Portability rules (apply to every target)
- All configuration comes from environment variables:
  - `ConnectionStrings__FlashcardDb`
  - `Jwt__Key`, `Jwt__Issuer`
  - `ASPNETCORE_ENVIRONMENT=Production`
  - `Instance__AdminEmail`: the account that becomes Admin (recommended everywhere, required online)
  - `Instance__AppName`, `Instance__RegistrationMode`, `Instance__DefaultUiLanguage`, `Instance__AllowPublicSharing`: defaults used once to create `InstanceSettings` on first start; afterwards the admin edits them in the app
  - `API_URL` (frontend only)
- No Aspire wiring outside Development. `ServiceDefaults` stays in the API, because health checks and OpenTelemetry are ordinary libraries. OTLP export is only enabled when `OTEL_EXPORTER_OTLP_ENDPOINT` is set.
- The API exposes `/health` (readiness) and `/alive` (liveness). Both containers stay stateless and log to stdout.
- `appsettings.json` holds the full default (local) configuration. Every deployed environment **overrides** values through environment variables injected by the platform or the CI/CD pipeline. Production must override `ConnectionStrings__FlashcardDb` and `Jwt__Key`, and real secrets come only from the platform secret store.

## Content
- Branding is not baked into the images: the generic default name is used until the admin sets it per instance.
- The images and migrations contain **no learning content**. All courses, lessons, exercises and decks are created by users after deployment.
- A fresh deployment on any target needs only the migration step. There is no content seeding step, no external content service and no licensed content to distribute.

## Database migrations
- Development: the API migrates on startup (already implemented, Development only).
- Each feature step ships its own migration, some with data steps (see `plans/back-end/database.md`). Take a database backup before applying a phase migration in production.
- Deployed targets: run an EF Core **migration bundle** (`dotnet ef migrations bundle`, shipped as its own image or a CI artifact) as a one-off step before the API rolls out.

## Deployment targets
| Target | Backend + frontend run as | Database | Secrets | Migration step |
|---|---|---|---|---|
| **Docker** | `deploy/docker/docker-compose.yml` with `api` and `frontend` services (+ optional `postgres` for self-hosting) | Postgres container or external | `.env` (not committed) | one-shot `migrate` service |
| **Azure** | Azure Container Apps (2 apps, frontend has external ingress) | Azure Database for PostgreSQL Flexible Server | Key Vault / Container Apps secrets | Container Apps Job |
| **Kubernetes** | `deploy/k8s` Helm chart: 2 Deployments + Services, Ingress for the frontend | external/managed Postgres (or Bitnami chart for dev clusters) | K8s `Secret` | `Job` as a Helm pre-upgrade hook |
| **AWS** | ECS Fargate (2 services) behind an ALB | Amazon RDS for PostgreSQL | Secrets Manager | ECS run-task |

- Azure and AWS infra lives as IaC in `deploy/azure` (Bicep) and `deploy/aws` (CDK or Terraform).
- Kubernetes probes map to `/alive` (liveness) and `/health` (readiness). Compose healthchecks and `restart: unless-stopped` are kept for Docker.

## Sequencing
1. Write the backend and frontend Dockerfiles plus `nginx.conf`. Check both run locally with `docker run`.
2. Write `deploy/docker/docker-compose.yml` + `.env.example` and verify with `docker compose up`.
3. Write the Helm chart in `deploy/k8s` and verify on kind/minikube.
4. Write the Azure Bicep (Container Apps + Flexible Server) and deploy to a dev subscription.
5. Write the AWS IaC (ECS Fargate + RDS + ALB) and deploy to a dev account.
6. Set up the CI pipeline: build, test, push images, and run per-target deploy jobs with manual approval for production.

## Dependencies / Cross-References
- Backend API/config — `plans/back-end/plan.md`.
- Frontend build output/config — `plans/front-end/plan.md`.
- Local development orchestration (Aspire, Development only) — `plans/back-end/plan.md` "Aspire Orchestration".
