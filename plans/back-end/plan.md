# Back-End Plan — English Flashcard App

## Goal
Stand up the ASP .NET Core (.NET 10) API, backed by EF Core + PostgreSQL, orchestrated locally via .NET Aspire, covering categories, flashcards, study mode, learning plans, and authentication. Part of the 3-day build-out (Day 1 focus, referenced from `plans/front-end/plan.md` and `plans/deployment/plan.md`).

## Solution Structure
- `EnglishFlashcard.sln`
  - `src/EnglishFlashcard.Api` — ASP .NET Core Web API (controllers/minimal APIs, JWT auth, DI wiring).
  - `src/EnglishFlashcard.Domain` — Entities and domain logic (Category, Flashcard, LearningPlan, LearningPlanItem, User).
  - `src/EnglishFlashcard.Infrastructure` — EF Core `DbContext`, migrations, Npgsql configuration, repository/query logic.
  - `src/EnglishFlashcard.AppHost` — .NET Aspire orchestration host (wires Postgres, Api, and dashboard for local dev).
  - `src/EnglishFlashcard.ServiceDefaults` — Aspire shared service defaults (telemetry, health checks, resilience).

## Domain Model
- **User**: Id, Email, PasswordHash, DisplayName, CreatedAt.
- **Category**: Id, Name, Description, OwnerUserId, CreatedAt.
- **Flashcard**: Id, CategoryId, FrontText, BackText, Notes, CreatedAt, UpdatedAt.
- **LearningPlan**: Id, OwnerUserId, Name, StartDate, EndDate/TargetPace, CreatedAt.
- **LearningPlanItem**: Id, LearningPlanId, FlashcardId (or CategoryId grouping), Status (NotStarted/InProgress/Mastered), LastReviewedAt, NextReviewAt.

## EF Core & PostgreSQL
- Add `Npgsql.EntityFrameworkCore.PostgreSQL` package to `Infrastructure`.
- Define `FlashcardDbContext` with `DbSet<T>` for each entity, fluent configuration (keys, indexes, relationships: Category 1—N Flashcard, User 1—N Category/LearningPlan, LearningPlan 1—N LearningPlanItem).
- Generate initial migration (`dotnet ef migrations add InitialCreate`) targeting PostgreSQL.
- Connection string sourced from configuration/environment (`ConnectionStrings:FlashcardDb`), supplied by Aspire `AppHost` locally and by docker-compose env in deployment.

## Authentication
- JWT bearer authentication; single `user` role (no role hierarchy for MVP).
- Endpoints: `POST /api/auth/register`, `POST /api/auth/login` (issues JWT + refresh token or short-lived JWT for MVP simplicity).
- Password hashing via `ASP.NET Core Identity` password hasher (or `BCrypt.Net`) — avoid storing plaintext.
- `[Authorize]` on all Category/Flashcard/LearningPlan endpoints; resources scoped to the authenticated user (`OwnerUserId`).

## API Endpoints (CRUD)
- `Categories`: `GET/POST /api/categories`, `GET/PUT/DELETE /api/categories/{id}`.
- `Flashcards`: `GET/POST /api/categories/{categoryId}/flashcards`, `GET/PUT/DELETE /api/flashcards/{id}`.
- `Study/Review mode`: `GET /api/study/next?categoryId=` (returns due/next flashcards), `POST /api/study/{flashcardId}/result` (mark known/unknown, updates `LearningPlanItem` scheduling).
- `Learning Plans`: `GET/POST /api/learning-plans`, `GET/PUT/DELETE /api/learning-plans/{id}`, `POST /api/learning-plans/{id}/items` (assign flashcards/categories).

## Aspire Orchestration (local/dev)
- `AppHost` references a Postgres container resource, the `Api` project, and enables the Aspire dashboard for logs/traces/metrics.
- `ServiceDefaults` adds standard health checks (`/health`), OpenTelemetry, and resilience policies to `Api`.
- This same container topology (minus Aspire's dev-only wiring) is mirrored by the production `docker-compose.yml` — see `plans/deployment/plan.md`.

## Testing Considerations (for future implementation, not part of this 3-day plan)
- Unit tests for domain logic (scheduling/study algorithm).
- Integration tests for API endpoints using an in-memory or test-container Postgres.

## Sequencing (Day 1)
1. Scaffold solution/projects.
2. Define EF Core models + initial migration.
3. Implement JWT auth (register/login).
4. Implement CRUD endpoints for Categories, Flashcards, Learning Plans, and Study mode.
5. Verify local run via Aspire `AppHost` (Postgres container + Api).

## Dependencies / Cross-References
- Frontend consumes these endpoints — see `plans/front-end/plan.md`.
- Docker/runtime packaging — see `plans/deployment/plan.md`.
