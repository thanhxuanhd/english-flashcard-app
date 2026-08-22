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
- **Flashcard**: Id, CategoryId, FrontText, Pronunciation (English term IPA/audio ref), Notes, CreatedAt, UpdatedAt. `BackText` is replaced by the `FlashcardTranslation` collection below.
- **FlashcardTranslation** *(new)*: Id, FlashcardId, LanguageCode (ISO 639-1 string, e.g. `vi`, `ja`, `zh`), Text (the meaning in that language), IsPrimary, CreatedAt, UpdatedAt.
- **LearningPlan**: Id, OwnerUserId, Name, StartDate, EndDate/TargetPace, CreatedAt.
- **LearningPlanItem**: Id, LearningPlanId, FlashcardId (or CategoryId grouping), Status (NotStarted/InProgress/Mastered), LastReviewedAt, NextReviewAt.

### Multi-language meanings & pronunciation
- Each `Flashcard` supports 0..N `FlashcardTranslation` rows (one per target language: Vietnamese, Japanese, Chinese, etc.) instead of a single hard-coded `BackText`.
- Language is stored as a free-form ISO 639-1 code string (`LanguageCode`) rather than an enum or a separate lookup table, so adding a new language is a data-only change with no schema/migration/deploy required.
- `Pronunciation` remains a single field on `Flashcard` itself, covering only the English front word (e.g. IPA text or a stored audio URL/reference) — it is not duplicated per language/translation.
- Enforce a unique constraint on `(FlashcardId, LanguageCode)` so a flashcard has at most one translation per language.
- `IsPrimary` marks which translation is shown by default in list/study views when a card has multiple language meanings.
- Flashcard API DTOs expose a `Translations: FlashcardTranslationDto[]` collection on read, and accept a `Translations` array on create/update so multiple language meanings can be set in one call.

### Data migration: retiring `BackText`
- Existing `Flashcard.BackText` values are migrated into a new `FlashcardTranslation` row per flashcard (`LanguageCode = "vi"`, `IsPrimary = true`), then the `BackText` column is dropped.
- Implemented as a single EF Core migration: add `FlashcardTranslation` table + `Pronunciation` column → data migration (copy `BackText` into `vi` translation rows) → drop `BackText` column. No dual-write/back-compat period needed since there is no production data yet.

## EF Core & PostgreSQL
- Add `Npgsql.EntityFrameworkCore.PostgreSQL` package to `Infrastructure`.
- Define `FlashcardDbContext` with `DbSet<T>` for each entity (including `DbSet<FlashcardTranslation>`), fluent configuration (keys, indexes, relationships: Category 1—N Flashcard, Flashcard 1—N FlashcardTranslation with cascade delete, User 1—N Category/LearningPlan, LearningPlan 1—N LearningPlanItem).
- Configure a unique index on `FlashcardTranslation(FlashcardId, LanguageCode)`, and length constraints for `LanguageCode` (short, e.g. max 10) and `Text`/`Pronunciation`.
- Generate initial migration (`dotnet ef migrations add InitialCreate`) targeting PostgreSQL, including the `FlashcardTranslation` table, `Flashcard.Pronunciation` column, and (if `BackText` already exists in a prior migration) the `BackText` → `vi` translation data migration plus column drop.
- Connection string sourced from configuration/environment (`ConnectionStrings:FlashcardDb`), supplied by Aspire `AppHost` locally and by docker-compose env in deployment.

## Authentication
- JWT bearer authentication; single `user` role (no role hierarchy for MVP).
- Endpoints: `POST /api/auth/register`, `POST /api/auth/login` (issues JWT + refresh token or short-lived JWT for MVP simplicity).
- Password hashing via `ASP.NET Core Identity` password hasher (or `BCrypt.Net`) — avoid storing plaintext.
- `[Authorize]` on all Category/Flashcard/LearningPlan endpoints; resources scoped to the authenticated user (`OwnerUserId`).

## API Endpoints (CRUD)
- `Categories`: `GET/POST /api/categories`, `GET/PUT/DELETE /api/categories/{id}`.
- `Flashcards`: `GET/POST /api/categories/{categoryId}/flashcards`, `GET/PUT/DELETE /api/flashcards/{id}`. Request/response payloads include `Pronunciation` and a `Translations` array (`LanguageCode`, `Text`, `IsPrimary`) in place of a single `BackText`; create/update requires at least one translation and rejects duplicate `LanguageCode` values within the same request.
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
