# Database Design — Self-Learning Platform

Target PostgreSQL schema for every module in `plans/roadmap.md`. The schema is managed only through EF Core (entities in `EnglishFlashcard.Domain`, fluent configuration and migrations in `EnglishFlashcard.Infrastructure`). No hand-written SQL.

## Content source
- Every content row (decks, flashcards, courses, units, lessons, exercises, questions) is **created by a user**. Migrations create the schema only. They never insert learning content, and the API has no seed or catalog step.
- A new installation on any platform (self-hosted Docker, Azure, Kubernetes, AWS) therefore starts with an empty database apart from the schema.
- The only rows inserted automatically are per-user defaults (one "Basic" `CardType` and a `UserProfile` on registration) and the `InstanceSettings` singleton on first start.
- Optional sample data for local development or tests is created by test fixtures or a dev-only script. It is never part of the migrations or production images.

## Conventions
- Primary keys are `Guid` (`Id`). Timestamps are UTC `DateTime` (`CreatedAt`, `UpdatedAt`).
- **Ownership:** every root content entity has `OwnerUserId`. Writes are always scoped to the owner. Reads are scoped to the owner, except shared content (`Visibility` Unlisted/Public) which anyone signed in can read (Phase 5). Per-user state tables (progress, review state, attempts) use `UserId`.
- Enums are stored as strings (`HasConversion<string>()`) so the database stays readable and safe to reorder.
- `SortOrder` (int) sets the order of children inside a parent (units in a course, lessons in a unit, questions in an exercise).
- Flexible question data (answer keys and responses) uses PostgreSQL `jsonb` through EF Core JSON columns (`OwnsOne(...).ToJson()`).
- **No subject-specific enums.** Levels and tags are user-defined rows (`Level`, `Tag`), referenced by `LevelId?` and join tables.
- Text length limits are set in fluent configuration (for example Title 200, Name 100, LanguageCode 10, Markdown content unbounded `text`).

## Entity–relationship overview
```mermaid
erDiagram
    User ||--o| UserProfile : has
    User ||--o{ CardType : defines
    CardType ||--o{ Flashcard : shapes
    User ||--o{ Tag : defines
    User ||--o{ Level : defines
    Tag ||--o{ FlashcardTag : tags
    Flashcard ||--o{ FlashcardTag : tagged
    Level |o--o{ Flashcard : grades
    User ||--o{ Category : owns
    Category ||--o{ Flashcard : contains
    Flashcard ||--o{ FlashcardTranslation : has
    Flashcard ||--o{ FlashcardNote : has
    User ||--o{ FlashcardNote : writes
    User ||--o{ FlashcardReviewState : tracks
    Flashcard ||--o{ FlashcardReviewState : scheduled
    FlashcardReviewState ||--o{ FlashcardReviewLog : logs
    User ||--o{ Course : owns
    Course ||--o{ Unit : contains
    Unit ||--o{ Lesson : contains
    Lesson ||--o{ LessonFlashcard : links
    Flashcard ||--o{ LessonFlashcard : linked
    User ||--o{ LessonProgress : tracks
    Lesson ||--o{ LessonProgress : tracked
    User ||--o{ Exercise : owns
    Lesson |o--o{ Exercise : attaches
    Exercise ||--o{ Question : contains
    Question ||--o{ QuestionOption : offers
    User ||--o{ ExerciseAttempt : makes
    Exercise ||--o{ ExerciseAttempt : attempted
    ExerciseAttempt ||--o{ AttemptAnswer : contains
    Question ||--o{ AttemptAnswer : answered
    User ||--o{ LearningPlan : owns
    LearningPlan ||--o{ LearningPlanItem : contains
    User ||--o{ StudyActivity : logs
```

## Identity & profile
### User *(exists, extended in Phase 1)*
Id, Email (unique), PasswordHash, DisplayName, CreatedAt. New: **Role** (enum User / Admin, default User), **IsDisabled** (bool).

**Admin bootstrap** (no race on open instances):
1. If `Instance__AdminEmail` is set, the user with that email is Admin (promoted on registration, or on startup if the account already exists). This is the recommended setting for online instances.
2. Otherwise the first registered user becomes Admin only when registration is not `Open`, or when they supply the one-time setup code the API logs on first start. An `Open` instance with no admin and no setup code never auto-promotes.

### UserProfile *(new, Phase 1)*
| Column | Type | Notes |
|---|---|---|
| UserId | Guid | PK and FK → User, cascade delete |
| UiLanguage | string(10)? | BCP 47; null uses `InstanceSettings.DefaultUiLanguage` |
| Theme | enum | System / Light / Dark. Default System |
| DefaultTranslationLanguageCode | string(10)? | Optional, preselected in the translations field |
| DailyGoalMinutes | int | Default 15 |
| TimeZone | string(64) | IANA name, used for streak day boundaries. Default `UTC` |
| NewCardsPerDay | int | Default 20 |
| MaxReviewsPerDay | int | Default 200 |
| UpdatedAt | DateTime | |

Created lazily on first `GET /api/profile`, or at registration.

## Customization *(Phase 1)*
### CardType
User-defined shape of a flashcard.
| Column | Type | Notes |
|---|---|---|
| Id | Guid | PK |
| OwnerUserId | Guid | FK → User, cascade |
| Name | string(100) | Unique `(OwnerUserId, Name)` |
| Fields | jsonb | `[{ key, label, kind: Text \| Markdown \| ImageUrl \| AudioUrl \| Url, side: Front \| Back, required, sortOrder }]`. Keys are stable; labels can change |
| ShowTranslations | bool | Shows the multi-language translations field on cards of this type |
| IsDefault | bool | One per user; the "Basic" type (Front, Back) created at registration |
| CreatedAt, UpdatedAt | DateTime | |

Deleting a card type that still has cards is refused (`409`). Removing a field from `Fields` leaves old values in `FieldValues` (ignored on display).

### Tag
Id, OwnerUserId → User (cascade), Name (50), Color (string(9)?). Unique `(OwnerUserId, Name)`.
Join tables (composite PK, both FKs cascade): **FlashcardTag** (Phase 1), **CourseTag** (Phase 2), **ExerciseTag** (Phase 3).

### Level
User-defined ordered difficulty scale (for example `A1..C2`, `Beginner/Intermediate/Advanced`, `Grade 7`).
Id, OwnerUserId → User (cascade), Name (50), SortOrder. Unique `(OwnerUserId, Name)`. Referenced by `LevelId?` (**set null** on delete) on Flashcard, Course and Exercise.

## Flashcards
### Category *(exists, shown as "Deck" in the UI)*
Id, OwnerUserId → User, Name, Description, CreatedAt. Index: `(OwnerUserId, Name)`. Sharing columns in Phase 5 (see Sharing).

### Flashcard *(exists, generalized in Phase 1)*
Id, CategoryId → Category (cascade), FrontText, Notes, CreatedAt, UpdatedAt.
- New: **OwnerUserId** → User (restrict, to avoid a second cascade path), denormalized from `Category.OwnerUserId` and set by the service on create and on move between decks. Index `(OwnerUserId, CategoryId)`. Card queries filter on it directly instead of joining `Category`.
- New: **CardTypeId** → CardType (restrict), **FieldValues** (jsonb, `{ [fieldKey]: string }`), **LevelId?** → Level (set null).
- `FrontText` stays as the display and search text: it is the value of the first Front field, kept in sync by the service.
- **Pronunciation** is dropped; its values move into `FieldValues` (see migration strategy).

### FlashcardTranslation *(exists, optional)*
Id, FlashcardId (cascade), LanguageCode, Text, IsPrimary, CreatedAt, UpdatedAt. Unique `(FlashcardId, LanguageCode)`. Only used when the card type has `ShowTranslations`; then at least one translation is required.

### FlashcardNote *(exists)*
Id, FlashcardId (cascade), UserId (restrict), Text, CreatedAt, UpdatedAt. Non-unique index `(FlashcardId, UserId)`.

## Spaced repetition
### FlashcardReviewState *(new, Phase 1)*
Per-user scheduling state for a flashcard, independent of learning plans. The algorithm is behind `ISpacedRepetitionScheduler` (SM-2 first). Columns stay algorithm-neutral: SM-2 uses `EaseFactor`; an FSRS scheduler would add nullable `Stability` / `Difficulty` columns and can rebuild them from `FlashcardReviewLog`.
| Column | Type | Notes |
|---|---|---|
| Id | Guid | PK |
| UserId | Guid | FK → User, cascade |
| FlashcardId | Guid | FK → Flashcard, cascade |
| Status | enum | NotStarted / Learning / Reviewing / Mastered |
| Repetitions | int | Successful reviews in a row |
| IntervalDays | int | Current interval |
| EaseFactor | decimal(4,2) | Default 2.50 |
| DueAt | DateTime? | Next review time |
| LastReviewedAt | DateTime? | |

Unique `(UserId, FlashcardId)`. Index `(UserId, DueAt)` for "next due cards".

### FlashcardReviewLog *(new, Phase 1)*
Id, ReviewStateId → FlashcardReviewState (cascade), ReviewedAt, Rating (enum: Again / Hard / Good / Easy, where known maps to Good and unknown maps to Again), IntervalBefore, IntervalAfter, **ElapsedDays** (days since the previous review), **DurationMs?** (answer time), **Scheduler** (string(20), e.g. `sm2`). Index `(ReviewStateId, ReviewedAt)`. The log is append-only and is the source of truth for replaying history into a different scheduler.

## Courses & lessons *(Phase 2)*
### Course
Id, OwnerUserId → User (cascade), Title (200), Description, LevelId? → Level (set null), IsArchived (bool), CreatedAt, UpdatedAt. Index `(OwnerUserId, IsArchived)`.

### Unit
Id, CourseId → Course (cascade), Title (200), Description?, SortOrder, CreatedAt, UpdatedAt. Index `(CourseId, SortOrder)`.

### Lesson
| Column | Type | Notes |
|---|---|---|
| Id | Guid | PK |
| UnitId | Guid | FK → Unit, cascade |
| Title | string(200) | |
| LessonType | enum | Reading / Practice / Reference / Mixed |
| ContentMarkdown | text | Lesson body, rendered on the client |
| EstimatedMinutes | int? | |
| SortOrder | int | Index `(UnitId, SortOrder)` |
| CreatedAt, UpdatedAt | DateTime | |

### LessonFlashcard (join)
LessonId → Lesson (cascade), FlashcardId → Flashcard (cascade), SortOrder. Composite PK `(LessonId, FlashcardId)`. A user can only link flashcards from decks they own (checked in the service layer).

### LessonProgress
Id, UserId → User (cascade), LessonId → Lesson (cascade), Status (NotStarted / InProgress / Completed), StartedAt?, CompletedAt?. Unique `(UserId, LessonId)`.

## Exercises & quizzes *(Phase 3)*
### Exercise
Id, OwnerUserId → User (cascade), LessonId? → Lesson (**set null** on delete), Title (200), Instructions?, LevelId? → Level (set null), TimeLimitSeconds?, PassingScorePercent (int, default 70), CreatedAt, UpdatedAt. Indexes `(OwnerUserId)`, `(LessonId)`.

### Question
| Column | Type | Notes |
|---|---|---|
| Id | Guid | PK |
| ExerciseId | Guid | FK → Exercise, cascade |
| QuestionType | enum | MultipleChoice / TrueFalse / FillInBlank / Ordering / Matching |
| Prompt | text | For FillInBlank, blanks are written as `{{1}}`, `{{2}}` |
| Explanation | text? | Shown after grading |
| Points | int | Default 1 |
| SortOrder | int | Index `(ExerciseId, SortOrder)` |
| AnswerKey | jsonb | Only for types that options cannot express: FillInBlank `{ blanks: [{ index, accepted: [..], caseSensitive }] }`, Ordering `{ order: [optionId..] }`, Matching `{ pairs: [{ leftOptionId, rightOptionId }] }` |

### QuestionOption
Id, QuestionId → Question (cascade), Text (500), IsCorrect (bool, used by MultipleChoice and TrueFalse), Side (enum? Left / Right, used by Matching), SortOrder.

### ExerciseAttempt
Id, UserId → User (cascade), ExerciseId → Exercise (cascade), StartedAt, SubmittedAt?, Score (int?), MaxScore (int), Passed (bool?). Index `(UserId, ExerciseId, StartedAt)`.

### AttemptAnswer
Id, AttemptId → ExerciseAttempt (cascade), QuestionId → Question (cascade), Response (jsonb: `{ optionIds: [..] }`, `{ blanks: [..] }` or `{ order: [..] }`), IsCorrect, PointsAwarded. Unique `(AttemptId, QuestionId)`.

Grading runs on the server only (`ExerciseGradingService`). The `AnswerKey` and `IsCorrect` fields are never sent to the client before an attempt is submitted.

## Learning plans *(generalized in Phase 4)*
### LearningPlan *(exists, extended)*
Id, OwnerUserId, Name, StartDate, EndDate?, TargetPace?, CreatedAt. New: **Description?**, **DailyGoalMinutes?**, **Status** (Active / Completed / Archived).

### LearningPlanItem *(exists, reshaped)*
| Column | Type | Notes |
|---|---|---|
| Id | Guid | PK |
| LearningPlanId | Guid | FK → LearningPlan, cascade |
| ItemType | enum | Flashcard / Category / Lesson / Course / Exercise |
| TargetId | Guid | Id of the target row. **No FK** (polymorphic), like `StudyActivity.ReferenceId` |
| SortOrder | int | |
| DueDate | DateOnly? | |
| Status | enum | NotStarted / InProgress / Completed |
| CompletedAt | DateTime? | |

- Unique `(LearningPlanId, ItemType, TargetId)`. This replaces the current unique `(LearningPlanId, FlashcardId)`.
- Adding a module adds an enum value, not a column.
- **Integrity is kept by services:** `LearningPlanService` checks the target exists and is owned by (or shared with) the user when adding. Deleting a deck, flashcard, course, lesson or exercise also deletes plan items pointing at it, in the same transaction (`ExecuteDeleteAsync` on `(ItemType, TargetId)`). When reading a plan, items whose target no longer exists are shown as "removed" and can be cleaned up.
- Scheduling columns (`LastReviewedAt`, `NextReviewAt`) move to `FlashcardReviewState` in Phase 1.
- Item status is derived and updated by services: for example, a Lesson item is completed when its `LessonProgress` is completed, and an Exercise item when a passing attempt exists.

## Activity & progress *(Phase 1, used by the dashboard in Phase 4)*
### StudyActivity
| Column | Type | Notes |
|---|---|---|
| Id | Guid | PK |
| UserId | Guid | FK → User, cascade |
| ActivityType | enum | FlashcardReview / LessonRead / LessonCompleted / ExerciseAttempt |
| ReferenceId | Guid | Id of the flashcard, lesson or attempt (no FK, the row survives deletes) |
| StartedAt | DateTime | Index `(UserId, StartedAt)` |
| DurationSeconds | int | |
| XpEarned | int | |

Streaks, daily minutes and XP are computed from `StudyActivity` in the user's `TimeZone`. Add a summary table only if a measurement shows queries are slow.

## Sharing & instance *(Phase 5)*
### Sharing columns
Added to **Category**, **Course** and **Exercise**:
| Column | Type | Notes |
|---|---|---|
| Visibility | enum | Private / Unlisted / Public. Default Private |
| ShareSlug | string(32)? | Random, unique where not null; set when first made Unlisted or Public |
| PublishedAt | DateTime? | |
| CopiedFromId | Guid? | Source root id when created by "Copy to my library" (no FK, the source may be deleted) |

Index `(Visibility, PublishedAt)` for the public library. A shared course exposes its units, lessons, linked flashcards and attached exercises read-only. Answer keys of a shared exercise are never exposed; copying it copies them server-side. Per-user state (review state, progress, attempts, notes) is never shared or copied.

### ContentReport
Id, ReporterUserId → User (cascade), TargetType (Category / Course / Exercise), TargetId, Reason (500), Status (Open / Dismissed / Unpublished), CreatedAt, ResolvedAt?.

### InstanceSettings
Single row (`Id = 1`), created on first start from configuration defaults (`Instance__*`), then edited by the admin.
AppName (100), LogoUrl (500)?, PrimaryColor (string(9)), DefaultUiLanguage (10), RegistrationMode (Open / InviteOnly / Closed), AllowPublicSharing (bool), UpdatedAt.

### InviteCode
Id, Code (32, unique), CreatedByUserId → User (cascade), ExpiresAt?, MaxUses?, UseCount.

## Delete behaviour summary
- Deleting a user cascades to everything they own and their per-user state. `FlashcardNote.UserId` stays **restrict** (as today), so the user-delete flow deletes notes explicitly first.
- Deleting a deck, course, unit or lesson cascades to its children, progress and links. Plan items (no FK) are deleted by the owning service in the same transaction.
- Deleting a lesson sets `Exercise.LessonId` to null (the exercise is kept).
- Deleting a level sets `LevelId` to null; deleting a tag removes its join rows; a card type in use cannot be deleted.
- Deleting shared content leaves copies untouched (`CopiedFromId` is a plain value).

## Migration strategy
- **One migration per feature step**, not per phase, named after the step (`AddFlashcardOwner`, `AddUserProfile`, `AddFlashcardReviewState`, `MoveReviewStateFromPlanItems`, `AddCardTypes`, ...). Each is small and merged with its feature. A migration merged to `main` is never edited or regenerated; fixes go into a new migration.
- Schema change and data move go in **separate** migrations when the data step is non-trivial, so a failed data step is easy to find and retry.
- Squashing old migrations into a baseline is optional and only done between releases.
- **Phase 1 data migration:** for each `LearningPlanItem` with a status or review dates, insert or merge a `FlashcardReviewState` for the plan owner (latest `LastReviewedAt` wins, `NextReviewAt` becomes `DueAt`, status is mapped). Then drop `LastReviewedAt` and `NextReviewAt` from `LearningPlanItem`.
- **Phase 1 customization migration:** for each user, insert a default "Basic" `CardType` (fields `front`, `back` and `pronunciation`, `ShowTranslations = true`), set every flashcard's `CardTypeId` to it, and copy `FrontText` and `Pronunciation` into `FieldValues`. Then drop `Flashcard.Pronunciation`. Existing installs: the first user by `CreatedAt` gets `Role = Admin` (existing data, no race).
- **Phase 1 owner migration:** add `Flashcard.OwnerUserId` as nullable, fill it from `Category.OwnerUserId`, then make it non-null.
- **Phase 4 data migration:** existing plan items get `ItemType = Flashcard` and `TargetId = FlashcardId`; then `FlashcardId` and its FK are dropped and the old unique index is replaced by `(LearningPlanId, ItemType, TargetId)`.
- Service tests (Testcontainers PostgreSQL) apply all migrations once per run, so every migration is covered.
