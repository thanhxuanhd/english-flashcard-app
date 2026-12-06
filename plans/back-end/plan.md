# Back-End Plan — Self-Learning Platform

## Goal
An ASP.NET Core API on **.NET 11**, backed by EF Core + PostgreSQL, with Aspire 17 for local development only. It serves every module of the subject-agnostic learning platform: Flashcards (decks, custom card types, spaced repetition), Customization (card types, tags, levels, preferences), Courses & Lessons, Exercises & Quizzes, Learning Plans, the Dashboard, Sharing and Instance admin. The same API runs self-hosted locally or online. Product scope and phases are in `plans/roadmap.md`. The full schema is in `plans/back-end/database.md`.

## Solution Structure
- `EnglishFlashcard.sln` (names kept, see roadmap)
  - `src/EnglishFlashcard.Api`: controllers, JWT auth, DI wiring. Services live in `Services/`, their interfaces in `Interfaces/` (one file per interface), and DTOs in `ApiContracts.cs`. Once that file grows, split the DTOs into one file per module (`Contracts/Courses.cs` and so on).
  - `src/EnglishFlashcard.Domain`: entities and enums (`Entities/`).
  - `src/EnglishFlashcard.Infrastructure`: `FlashcardDbContext`, fluent configuration, migrations (`Persistence/Migrations/`).
  - `src/EnglishFlashcard.AppHost`: Aspire orchestration. **Development only.**
  - `src/EnglishFlashcard.ServiceDefaults`: health checks, OpenTelemetry, resilience.
  - `tests/EnglishFlashcard.Api.ServiceTests`: NUnit service tests against PostgreSQL through Testcontainers.
- Shared build properties (`net11.0`, nullable, implicit usings) live in `backend/Directory.Build.props`.

## Content ownership
- All course content is created by the user. The API offers authoring endpoints (create, edit, reorder, delete) for every content type, and it never seeds learning content.
- Migrations contain the schema and data moves only, so the API can be self-hosted or deployed to any platform with an empty database.
- Dev and test sample data lives in test fixtures, never in migrations.
- The only automatic inserts are per-user defaults at registration (`UserProfile`, "Basic" `CardType`) and the `InstanceSettings` row on first start.

## Coding conventions (existing, kept)
- Controllers depend only on service interfaces. EF Core access stays inside service implementations.
- Explicit variable types and braces on every conditional.
- Every write is scoped to the owner (`OwnerUserId` / `UserId`). Reads are scoped to the owner, except shared content read through `/api/shared/...` (Phase 5). A private resource owned by another user returns `404`.
- No subject-specific logic in services: anything subject-specific is data (card type fields, tags, levels).
- Validation errors return `400` with problem details. Duplicates return `409` (or a no-op where noted).

## Domain Model
See `plans/back-end/database.md`. Summary by module:
- **Identity:** `User` (with `Role`), `UserProfile`.
- **Customization:** `CardType`, `Tag` (+ join tables), `Level`.
- **Flashcards:** `Category` (deck), `Flashcard` (`CardTypeId`, `FieldValues`), `FlashcardTranslation` (optional), `FlashcardNote`.
- **Spaced repetition:** `FlashcardReviewState`, `FlashcardReviewLog`.
- **Courses:** `Course`, `Unit`, `Lesson`, `LessonFlashcard`, `LessonProgress`.
- **Exercises:** `Exercise`, `Question`, `QuestionOption`, `ExerciseAttempt`, `AttemptAnswer`.
- **Plans:** `LearningPlan`, `LearningPlanItem` (typed items).
- **Activity:** `StudyActivity`.
- **Sharing & instance:** sharing columns, `ContentReport`, `InstanceSettings`, `InviteCode`.

Flashcard rules: `FieldValues` are validated against the card type (required fields present, unknown keys rejected, URL kinds must be absolute `http(s)` URLs); `FrontText` is derived from the first Front field. Translations keep their rules (unique `(FlashcardId, LanguageCode)`, one `IsPrimary`, no duplicate languages in one request) and are required only when the card type has `ShowTranslations`. `FlashcardNote` rows stay append-only and private, and are never shared or copied.

## Authentication (existing)
- JWT bearer with a `role` claim (`User` or `Admin`) read from `User.Role`. Admin bootstrap follows `database.md` (`Instance__AdminEmail`, else first user only on a non-Open instance or with the logged setup code). Admin only manages the instance (settings, users, reports); it never edits other users' private content.
- `POST /api/auth/register` (respects `InstanceSettings.RegistrationMode`; `InviteOnly` requires an invite code), `POST /api/auth/login` (refused for disabled users). Passwords are hashed with the ASP.NET Core Identity password hasher.
- `[Authorize]` on every endpoint except auth, health and `GET /api/instance`. Admin endpoints use an `Admin` policy.

## API Endpoints by module

### Profile *(Phase 1)*
- `GET /api/profile`, `PUT /api/profile` (UI language, theme, default translation language, daily goal, time zone, new cards per day, max reviews per day).

### Customization *(Phase 1)*
- `GET/POST /api/card-types`, `GET/PUT/DELETE /api/card-types/{id}` (delete returns `409` while cards use it).
- `GET/POST /api/tags`, `PUT/DELETE /api/tags/{id}`.
- `GET/POST /api/levels`, `PUT/DELETE /api/levels/{id}`, `PUT /api/levels/order`.

### Flashcards *(existing, generalized in Phase 1)*
- `GET/POST /api/categories`, `GET/PUT/DELETE /api/categories/{id}`.
- `GET/POST /api/categories/{categoryId}/flashcards`, `GET/PUT/DELETE /api/flashcards/{id}`. Phase 1 adds `cardTypeId`, `fieldValues`, `levelId` and `tagIds`, and removes `pronunciation`. List filters: `?tagId=&levelId=&q=`.
- `GET/POST /api/flashcards/{id}/notes`, `PUT/DELETE /api/flashcards/{id}/notes/{noteId}` (private, append-only).
- `POST /api/flashcards/{id}/add-to-plan` (quick add, no-op if already present).

### Study / spaced repetition *(reworked in Phase 1)*
- `GET /api/study/next?categoryId=&lessonId=&limit=` returns due cards first (`FlashcardReviewState.DueAt <= now`), then new cards.
- `POST /api/study/{flashcardId}/result` with body `{ rating: Again|Hard|Good|Easy }` (the existing known/unknown maps to Good/Again). It updates `FlashcardReviewState` with SM-2, appends a `FlashcardReviewLog` row, and writes a `StudyActivity` row.
- `GET /api/study/stats?categoryId=` returns counts by status and due today.

### Courses & Lessons *(Phase 2)*
- `GET/POST /api/courses`, `GET/PUT/DELETE /api/courses/{id}`. `GET` with an id returns units and lesson summaries plus the user's progress.
- `POST /api/courses/{id}/units`, `PUT/DELETE /api/units/{id}`, `PUT /api/courses/{id}/units/order` (reorder).
- `POST /api/units/{id}/lessons`, `GET/PUT/DELETE /api/lessons/{id}`, `PUT /api/units/{id}/lessons/order`.
- `POST /api/lessons/{id}/start`, `POST /api/lessons/{id}/complete` update `LessonProgress` and write `StudyActivity`.
- `GET/PUT /api/lessons/{id}/flashcards` sets the linked flashcard ids. The flashcards must belong to the user.

### Exercises & Quizzes *(Phase 3)*
- `GET/POST /api/exercises` (filter `?lessonId=`), `GET/PUT/DELETE /api/exercises/{id}`. The owner's edit view includes answer keys.
- `POST /api/exercises/{id}/questions`, `PUT/DELETE /api/questions/{id}`, `PUT /api/exercises/{id}/questions/order`. Validation is per type: MultipleChoice needs at least 2 options and at least 1 correct; TrueFalse has exactly 2 options; FillInBlank needs every `{{n}}` blank to have accepted answers; Ordering and Matching need consistent options and keys.
- `POST /api/exercises/{id}/attempts` starts an attempt and returns the questions **without** answer keys.
- `POST /api/attempts/{id}/submit` grades on the server, stores the `AttemptAnswer` rows and the score, writes `StudyActivity`, and returns the results with explanations.
- `GET /api/attempts/{id}`, `GET /api/exercises/{id}/attempts` (history).
- `POST /api/attempts/{id}/answers/{questionId}/to-flashcard` turns a mistake into a flashcard in a chosen deck.

### Learning Plans *(generalized in Phase 4)*
- `GET/POST /api/learning-plans`, `GET/PUT/DELETE /api/learning-plans/{id}`.
- `POST /api/learning-plans/{id}/items` with typed items `{ itemType, targetId, dueDate? }[]`. Duplicates are skipped.
- `PUT/DELETE /api/learning-plans/{id}/items/{itemId}`, `PUT /api/learning-plans/{id}/items/order`.
- Item status is derived from module progress (review state, lesson progress, passing attempt) when the plan is read.

### Sharing *(Phase 5)*
- `PUT /api/{categories|courses|exercises}/{id}/visibility` with `{ visibility }` (refused when `AllowPublicSharing` is off for Public).
- `GET /api/shared?type=&q=&tagName=&page=` lists Public content (public library).
- `GET /api/shared/{slug}` returns a read-only view (no answer keys, no per-user state).
- `POST /api/shared/{slug}/copy` deep-copies into the caller's library, mapping the source card types, tags and levels onto new rows owned by the caller.
- `POST /api/shared/{slug}/report`.

### Instance & admin *(Phase 5; `GET /api/instance` in Phase 1)*
- `GET /api/instance` (anonymous): app name, logo, primary color, default UI language, registration mode.
- `GET/PUT /api/admin/settings`, `GET/POST/DELETE /api/admin/invites`.
- `GET /api/admin/users`, `PUT /api/admin/users/{id}` (disable, role).
- `GET /api/admin/reports`, `PUT /api/admin/reports/{id}` (dismiss or unpublish: sets the target to Private).

### Dashboard *(Phase 4)*
- `GET /api/dashboard/today`: due flashcards, plan items due, and daily goal progress.
- `GET /api/dashboard/stats?range=7d|30d`: streak, XP, minutes per day, and progress per module, computed from `StudyActivity` in the profile time zone.

## Services
| Service | Phase | Notes |
|---|---|---|
| `AuthService`, `CategoryService`, `FlashcardService`, `FlashcardNoteService` | exists | Card type validation, tags, levels, first-user admin |
| `CardTypeService`, `TagService`, `LevelService` | 1 | Customization |
| `InstanceSettingsService` | 1 (read), 5 (admin) | Seeds the row from `Instance__*` config on first start |
| `StudyService` | 1 | Reworked on `FlashcardReviewState`. Calls `ISpacedRepetitionScheduler` (pure logic, registered in DI); `Sm2Scheduler` is the first implementation, FSRS can be added later and chosen by configuration |
| `ProfileService`, `StudyActivityService` | 1 | Activity is written by the other services |
| `CourseService`, `LessonService` | 2 | Includes reordering and progress |
| `ExerciseService`, `ExerciseGradingService`, `AttemptService` | 3 | Grading is pure logic and unit-testable |
| `LearningPlanService` | 4 | Typed items (`ItemType` + `TargetId`, no FK), target ownership check on add, derived status. Services that delete a target call `IPlanItemCleanup.RemoveTargetAsync(itemType, id)` |
| `DashboardService` | 4 | Read-only aggregate queries |
| `SharingService`, `ContentCopyService`, `AdminService` | 5 | Visibility, public library, deep copy, reports, users, invites |

## EF Core & PostgreSQL
- `Npgsql.EntityFrameworkCore.PostgreSQL`, with one `IEntityTypeConfiguration<T>` per entity in `Infrastructure`.
- Indexes, unique constraints, check constraints, `jsonb` columns and delete behaviour follow `database.md`.
- One migration per feature step (see `database.md`, Migration strategy). Merged migrations are never edited.
- The connection string is `ConnectionStrings:FlashcardDb` (from Aspire locally, from environment variables when deployed).

## Aspire Orchestration (local/dev only)
- Never deployed (see `plans/deployment/plan.md`).
- The AppHost runs PostgreSQL (+ pgAdmin), the API, and the Angular app (`AddJavaScriptApp` with `WithReference(api)`). The JWT key is the secret parameter `jwt-key`, passed as `Jwt__Key`.
- In Development the API applies migrations on startup and enables a dev CORS policy.

## Testing
Three layers, all NUnit, run with `dotnet test backend/EnglishFlashcard.sln`. Every feature PR adds tests at the layers it touches.

### 1. Unit tests: `backend/tests/EnglishFlashcard.UnitTests`
- Pure logic with **no database and no web host**. Fast (milliseconds), run on every build.
- Targets: `ISpacedRepetitionScheduler` implementations (SM-2 intervals, ease bounds, rating mapping), card type field validation (`FieldValues` vs `Fields`: required, unknown keys, URL kinds), `FrontText` derivation, translation rules, `ExerciseGradingService` per question type (case sensitivity, partial answers, ordering, matching), streak/XP calculation across time zones, Result → `ProblemDetails` mapping, request validators.
- Rule: logic that does not need the database goes into a pure class or static function so it can be unit tested here; services stay thin over it.
- No mocking of `FlashcardDbContext`. Code that needs the database is tested in layer 2.

### 2. Service tests: `backend/tests/EnglishFlashcard.Api.ServiceTests`
- Services in `EnglishFlashcard.Api/Services` against a real `FlashcardDbContext` on PostgreSQL through **Testcontainers**, migrations applied once per run. No in-memory provider. Each test runs in its own data (new users per test, or a transaction / Respawn reset).
- Covers CRUD, user scoping (another user's private data → not found), duplicate prevention, delete behaviour, and data migrations.
- Per phase:
  - Phase 1: due ordering, review log and activity rows, profile defaults, tag/level scoping, `Flashcard.OwnerUserId` kept in sync when a card moves deck, admin bootstrap (AdminEmail, non-Open first user, Open instance never auto-promotes), Basic card type and review-state data migrations.
  - Phase 2: reordering, cascade deletes, lesson progress transitions, linking only owned flashcards.
  - Phase 3: answer keys hidden before submit, attempt storage, mistake to flashcard.
  - Phase 4: duplicate typed items rejected, plan items removed when their target is deleted, target ownership on add, derived status.
  - Phase 5: visibility rules (private stays 404), answer keys hidden in shared views, deep copy independence, registration modes and invites.

### 3. API end-to-end tests: `backend/tests/EnglishFlashcard.Api.E2ETests`
- The real API pipeline in-process with `WebApplicationFactory<Program>` + Testcontainers PostgreSQL, called over HTTP with `HttpClient`. Verifies what unit and service tests cannot: routing, JSON contracts, model binding, JWT auth and the `Admin` policy, status codes (`400` problem details, `401`, `403`, `404`, `409`), CORS and health endpoints.
- One flow per module rather than every case: register → login → create deck → add card → study → result; course → unit → lesson → complete; exercise → attempt → submit; share → copy by a second user; admin settings.
- The OpenAPI document is generated in this suite and checked in (`backend/openapi.json`), so contract changes show up in review and the frontend can rely on it.

### Coverage and CI
- CI runs unit tests on every push, and service + API E2E tests (need Docker) on every pull request.
- Coverage collected with `coverlet`; target ≥ 80% line coverage for `Services/` and pure logic, reported but not blocking at first.
## Sequencing (backend tasks per phase)
1. **Phase 1 (committed):** test projects (unit, service, API E2E) + tests for the existing services → `Flashcard.OwnerUserId` → `UserProfile` + profile API → `ISpacedRepetitionScheduler` + `FlashcardReviewState`/`FlashcardReviewLog` + data migration → `StudyActivity` → `CardType`/`Tag`/`Level` + flashcard generalization + data migration → `User.Role` + admin bootstrap and `GET /api/instance`. Each arrow is one PR with its own migration and tests.

Phases 2–5 are tentative; re-plan each at the end of the previous one.

2. **Phase 2:** Course/Unit/Lesson entities + migration → CRUD and reorder → lesson flashcards → progress.
3. **Phase 3:** Exercise/Question/Option entities + JSON columns + migration → builder API with validation → attempts and grading → mistake to flashcard.
4. **Phase 4:** typed `LearningPlanItem` + migration → plan API → dashboard queries.
5. **Phase 5:** sharing columns + `ContentReport`/`InviteCode` + migration → visibility and public library → copy → admin API → search, CSV/JSON import and export, pagination on list endpoints.

## Dependencies / Cross-References
- Roadmap: `plans/roadmap.md`. Schema: `plans/back-end/database.md`.
- Frontend: `plans/front-end/plan.md`. Deployment: `plans/deployment/plan.md`.
