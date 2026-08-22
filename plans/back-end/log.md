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

## 2026-08-22 (later)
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
