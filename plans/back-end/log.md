# Back-End Change Log

## 2026-08-22
- Created initial back-end plan (`plans/back-end/plan.md`) covering solution structure, domain model, EF Core/PostgreSQL setup, JWT authentication, CRUD API endpoints (Categories, Flashcards, Study mode, Learning Plans), and Aspire orchestration for local development.
- No implementation performed yet — planning only, as part of the 3-day build-out plan (Day 1 scope).
- Initialized backend solution under `backend/` following the plan structure:
  - `backend/EnglishFlashcard.sln`
  - `backend/src/EnglishFlashcard.Api`
  - `backend/src/EnglishFlashcard.Domain`
  - `backend/src/EnglishFlashcard.Infrastructure`
  - `backend/src/EnglishFlashcard.AppHost` (Aspire AppHost template)
  - `backend/src/EnglishFlashcard.ServiceDefaults` (Aspire Service Defaults template)
- Wired `EnglishFlashcard.Api` to use `EnglishFlashcard.ServiceDefaults`:
  - Added project reference from API to ServiceDefaults.
  - Called `builder.AddServiceDefaults()` and `app.MapDefaultEndpoints()` in API startup so OpenTelemetry/health defaults are enabled through shared Aspire extensions.
- Implemented the initial domain model in `backend/src/EnglishFlashcard.Domain`:
  - Added `User`, `Category`, `Flashcard`, `LearningPlan`, and `LearningPlanItem` entity models.
  - Added `LearningPlanItemStatus` enum with the planned study workflow states (`NotStarted`, `InProgress`, `Mastered`).
  - Kept the model EF-friendly with the expected key, ownership, and relationship fields from the back-end plan.
  - Included navigation properties so the domain can express the user/category/learning-plan relationships without forcing infrastructure logic into the API layer.
- Added `docker-compose.yml` at the repo root to initialize a local PostgreSQL 16 (alpine) service, per `plans/deployment/plan.md` conventions:
  - Named volume (`pgdata`) for data persistence, `pg_isready` healthcheck, `restart: unless-stopped`, dedicated `app-network` bridge network.
  - Credentials/DB name sourced from environment variables with local defaults; added `.env.example` documenting the expected variables.
  - File created only — image pull/`docker compose up` not run as part of this step.

- Updated `plans/back-end/plan.md` (planning only, no code changes) to redesign the Flashcard domain model for multi-language support:
  - Replaced `Flashcard.BackText` with a new `FlashcardTranslation` entity (Id, FlashcardId, LanguageCode, Text, IsPrimary, CreatedAt, UpdatedAt), allowing 0..N language meanings (Vietnamese, Japanese, Chinese, etc.) per flashcard.
  - `LanguageCode` is a free-form ISO 639-1 string (no enum/lookup table) so new languages require no schema change.
  - Added `Pronunciation` field on `Flashcard` (English front word only, not per-language).
  - Documented unique constraint on `(FlashcardId, LanguageCode)` and `IsPrimary` for default-translation selection.
  - Documented the `BackText` → `vi` translation data migration plan (single combined EF Core migration: add table/column → data copy → drop `BackText`).
  - Updated EF Core & PostgreSQL section and API Endpoints (CRUD) section to reflect `Translations`/`Pronunciation` in Flashcard DTOs.
- Documented the `User` domain entity contract, including authentication fields and category/learning-plan ownership relationships.
- Updated the domain entities to match the redesigned flashcard model:
  - Replaced `Flashcard.BackText` with nullable `Pronunciation` and a `Translations` navigation collection.
  - Added `FlashcardTranslation` with language code, translated text, primary-language flag, timestamps, and its flashcard relationship.

- Updated `plans/back-end/plan.md` (planning only, no code changes) to add two new requirements: per-user flashcard notes and a quick add-to-learning-plan flow.
  - **Domain Model**: added `FlashcardNote` entity (Id, FlashcardId, UserId, Text, CreatedAt, UpdatedAt) — a private, per-user note on a flashcard, distinct from and additive to the existing `Flashcard.Notes` (owner/author-level note). Users can create multiple notes over time per flashcard (history), so no uniqueness constraint on `(FlashcardId, UserId)`.
  - **EF Core & PostgreSQL**: documented `DbSet<FlashcardNote>`, cascade delete from `Flashcard`, restrict/no-action delete from `User` (preserve history), a non-unique index on `FlashcardNote(FlashcardId, UserId)`, and a new **unique** index on `LearningPlanItem(LearningPlanId, FlashcardId)` to prevent duplicate plan assignments at the DB level.
  - **API Endpoints**: added `Flashcard Notes` CRUD (`GET/POST/PUT/DELETE /api/flashcards/{id}/notes[/{noteId}]`, user-scoped) and a new `Flashcard Quick Add-to-Plan` endpoint (`POST /api/flashcards/{id}/add-to-plan`) that creates a `LearningPlanItem` for a single flashcard with duplicate-prevention, complementing the existing bulk `POST /api/learning-plans/{id}/items`.
  - **Flow review**: added a "Flow Review: Study Mode Interactions" section describing how personal notes and quick add-to-plan fit into the existing study/review flow without changing the scheduling algorithm.
  - No code implemented as part of this change — planning only, per user request.

- Implemented EF Core `FlashcardDbContext` in `backend/src/EnglishFlashcard.Infrastructure/Persistence/FlashcardDbContext.cs` using the current domain entities under `EnglishFlashcard.Domain.Entities`.
- Added `DbSet<T>` mappings for `User`, `Category`, `Flashcard`, `FlashcardTranslation`, `FlashcardNote`, `LearningPlan`, and `LearningPlanItem`.
- Added Fluent API configuration for keys, required fields, max lengths, indexes, and relationships, including:
  - Unique index on `FlashcardTranslation (FlashcardId, LanguageCode)`.
  - Non-unique index on `FlashcardNote (FlashcardId, UserId)`.
  - Unique index on `LearningPlanItem (LearningPlanId, FlashcardId)`.
  - Cascade delete for `Category -> Flashcards`, `Flashcard -> Translations`, `Flashcard -> FlashcardNotes`, and `LearningPlan -> LearningPlanItems`.
  - Restrict delete for `User -> Categories`, `User -> LearningPlans`, and `User -> FlashcardNotes`.
- Updated `backend/src/EnglishFlashcard.Infrastructure/EnglishFlashcard.Infrastructure.csproj`:
  - Added project reference to `EnglishFlashcard.Domain`.
  - Added package references: `Microsoft.EntityFrameworkCore` and `Npgsql.EntityFrameworkCore.PostgreSQL`.

- Refactored EF Core entity configuration out of `FlashcardDbContext.OnModelCreating` into dedicated configuration classes under `backend/src/EnglishFlashcard.Infrastructure/Persistence/Configurations/`.
- Added one `IEntityTypeConfiguration<T>` file per entity:
  - `UserConfiguration`
  - `CategoryConfiguration`
  - `FlashcardConfiguration`
  - `FlashcardTranslationConfiguration`
  - `FlashcardNoteConfiguration`
  - `LearningPlanConfiguration`
  - `LearningPlanItemConfiguration`
- Updated `FlashcardDbContext` to apply mappings with `modelBuilder.ApplyConfigurationsFromAssembly(typeof(FlashcardDbContext).Assembly)`, keeping all previously defined keys, constraints, indexes, and relationship delete behaviors unchanged.

- Wired `EnglishFlashcard.Api` to use Infrastructure EF Core:
  - Added project reference from `EnglishFlashcard.Api` to `EnglishFlashcard.Infrastructure`.
  - Registered `FlashcardDbContext` in `Program.cs` with `AddDbContext<FlashcardDbContext>(...)` and `UseNpgsql(...)`.
  - Added explicit startup failure if `ConnectionStrings:FlashcardDb` is missing.
- Added default `ConnectionStrings:FlashcardDb` to `backend/src/EnglishFlashcard.Api/appsettings.json` using `.env` PostgreSQL defaults:
  - `Database=flashcard_db`
  - `Username=flashcard_user`
  - `Password=flashcard_password`

- Added the initial EF Core migration in `backend/src/EnglishFlashcard.Infrastructure/Persistence/Migrations/`:
  - `20260822134207_InitialCreate.cs`
  - `20260822134207_InitialCreate.Designer.cs`
  - `FlashcardDbContextModelSnapshot.cs`
- To enable `dotnet ef` tooling from `EnglishFlashcard.Api` as startup project, added `Microsoft.EntityFrameworkCore.Design` package reference to `backend/src/EnglishFlashcard.Api/EnglishFlashcard.Api.csproj`.

- Configured the API to export OpenTelemetry data to the local Aspire dashboard over OTLP gRPC at `http://localhost:4317`, matching the Docker Compose port mapping.
- Set `OTEL_EXPORTER_OTLP_PROTOCOL` to `grpc` in `backend/src/EnglishFlashcard.Api/appsettings.json`.
- Configured the shared Aspire OpenTelemetry setup to register `builder.Environment.ApplicationName` as the resource `service.name`.
- This ensures API logs, metrics, and traces identify the service as `EnglishFlashcard.Api` instead of `unknown_service`.

## 2026-08-23
- Started API implementation with a service-layer boundary: controllers depend on `IAuthService`, `ICategoryService`, and `IFlashcardService`; EF Core access remains inside service implementations.
- Added JWT bearer authentication configuration, Identity password hashing, registration/login endpoints, authenticated-user claims, and development JWT settings.
- Added user-scoped Category CRUD endpoints and Flashcard CRUD endpoints with multi-language translation request/response models and duplicate-language validation.
- API project builds successfully; learning plans, study/review, quick add-to-plan, and private-note endpoints remain to be implemented.
- Added private flashcard-note service/controller CRUD with authenticated-user and flashcard scoping; note creation remains append-only.
- Added user-scoped Learning Plan CRUD through `ILearningPlanService`; bulk items, quick add-to-plan, and study/review endpoints remain to be implemented.
- Added learning-plan item quick-add and study next/review-result service/controller endpoints, plus Aspire AppHost PostgreSQL/API resource wiring.
- Split the API service abstractions into one interface file per service under `backend/src/EnglishFlashcard.Api/Interfaces/`.
- Updated API service implementations to use explicit variable types and braces for conditional logic; API build remains successful.
- Applied the same explicit-type and braced-conditional style to all API controllers.
