# Roadmap — Self-Learning Platform

## Vision
The app grows from an English flashcard tool into a **generic self-learning platform for any subject**: languages, programming, exam prep, school subjects, professional skills. Learners build their own curriculum (flashcard decks, courses with lessons, exercises and quizzes), shape it to their subject with their own card types, tags and levels, study it, and track their progress over time.

- **All content is user-owned.** Every resource belongs to the authenticated user who created it, and is **private by default**.
- **Optional sharing.** An owner can make a deck, course or exercise **Unlisted** (anyone with the link) or **Public** (listed in the instance's public library). Other users can view it read-only and **copy it into their own library**; the copy is independent and fully editable. There is no curated catalog: the public library only contains what users chose to share.
- **No bundled content.** The app ships with **no seeded learning content** (no built-in courses, lessons, exercises, decks or card types beyond one generic "Basic" card type created per user). Each user builds or imports their own content (Phase 5), or copies shared content.
  - **Why:** the app is meant to be self-hosted or run online on any platform (Docker, Azure, Kubernetes, AWS). A fresh install needs only the schema migrations, has no licensed third-party content to distribute, and has no dependency on an external content service.
  - New users start from empty states that guide them to create their first deck, course or exercise.
- **Subject-agnostic by design.** No subject-specific fields (no CEFR levels, part of speech or pronunciation columns). Subject structure comes from user-defined **card types** (custom fields), **tags** and **levels**.
- **Two hosting modes, one codebase:**
  - **Local self-host:** `docker compose` on a laptop or home server, for one person or a small group. The instance admin is set by `Instance__AdminEmail`; the user who registers with that email becomes Admin (see Phase 1).
  - **Online:** a public or organisational instance on a cloud target, many users, with registration **Open**, **Invite-only** or **Closed**.
- **Instance customization.** The admin sets the app name, logo, primary color, default UI language and registration mode. Users set their own theme, UI language and study settings.
- **Same tech stack:** .NET 11 API, EF Core + PostgreSQL, Angular 22.3 + Tailwind CSS, and Aspire 17 for local development only. Deployment stays at two images (API and frontend).
- Project and repository names (`EnglishFlashcard.*`, `english-flashcard-app`) stay as they are to avoid code churn. Only docs and UI use the generic product name. Renaming the code later is optional.

## Modules
| Module | What the learner does | Status |
|---|---|---|
| **Flashcards** | Decks (`Category`) of cards built from a card type, with optional multi-language meanings, private notes, tags, levels, and spaced-repetition review | Exists (MVP), generalized in Phase 1 |
| **Customization** | Custom card types (fields and layout), tags, levels, personal preferences (theme, UI language, cards per day) | Phase 1 |
| **Courses & Lessons** | Course → Unit → Lesson in Markdown, linked flashcards, lesson progress | Phase 2 |
| **Exercises & Quizzes** | Build auto-graded exercises (multiple choice, true/false, fill-in-the-blank, ordering, matching), take attempts, review mistakes | Phase 3 |
| **Learning Plans** | Plans that mix flashcards, decks, lessons, courses and exercises, with due dates and a daily goal | Generalized in Phase 4 |
| **Progress & Dashboard** | Today's tasks, streaks, XP, study time, and progress per module | Phase 4 |
| **Sharing** | Unlisted/public decks, courses and exercises; public library; copy to my library | Phase 5 |
| **Instance admin** | Branding, registration mode, user list, unpublish reported content | Phase 5 |

The database design for all modules is in `plans/back-end/database.md`.

## Phases
Each phase includes backend, frontend and tests (service tests + Playwright). Record each change in the matching `plans/*/log.md`.

**Commitment level.** Only **Phase 1 is committed**. Phases 2–5 are a direction, not a promise: at the end of each phase, re-plan the next one from what was learned (scope, schema, effort) and update this file before starting it. Phase 5 in particular is several features; split it when it is reached.

### Phase 0: Re-plan (done 2026-12-02, generalized 2026-12-03)
- Rewrite the product docs: roadmap, database design, and the back-end, front-end and deployment plans.
- 2026-12-03: re-scope from an English app to a generic, self-hostable learning platform.

### Phase 1: Foundation refactor + customization *(committed)*
- Finish the flashcard MVP gaps: wire the frontend preview components to the API, add backend service tests and Playwright specs.
- Add `UserProfile` (UI language, theme, daily goal, time zone, new cards per day, max reviews per day) and `/api/profile`.
- Add `CardType` (user-defined fields) and `Flashcard.FieldValues`. Each user gets a default "Basic" card type (Front, Back). Existing `Pronunciation` values move into a field of that type.
- Add user-defined `Tag` and `Level`, attachable to flashcards (and later courses and exercises).
- Translations stay as an optional multi-value field for language learners.
- Move spaced-repetition state out of `LearningPlanItem` into `FlashcardReviewState` (per user per flashcard) and add `FlashcardReviewLog`. The study API now works without a learning plan.
- Add the `StudyActivity` log. Each review writes one activity row.
- Add `User.Role` (User / Admin). Admin bootstrap: the user whose email matches `Instance__AdminEmail` becomes Admin on registration (or on startup if already registered). Fallback when `AdminEmail` is not set: the first registered user becomes Admin **only** when registration is not `Open`, or when they enter the one-time setup code printed to the API log on first start, so a stranger cannot claim an open online instance.
- Add `Flashcard.OwnerUserId` (denormalized from the deck) so card queries, sharing and copying do not need to join `Category`.
- Spaced repetition runs behind `ISpacedRepetitionScheduler` (SM-2 first); the review log keeps enough data to switch to FSRS later without a schema change.
- The UI groups decks, flashcards and study under **Flashcards**.

### Phase 2: Courses & Lessons *(tentative, re-plan after Phase 1)*
- CRUD for Course, Unit and Lesson, with ordering inside each parent.
- Markdown lesson editor with preview, and a lesson reader.
- Link flashcards to lessons ("cards in this lesson"), and study them from the lesson.
- Lesson progress (not started, in progress, completed) and course completion percentage.
- Tags and levels on courses.

### Phase 3: Exercises & Quizzes *(tentative)*
- Exercise builder with question types: multiple choice, true/false, fill-in-the-blank, ordering, matching.
- Exercises can stand alone or be attached to a lesson.
- Exercise player: start an attempt, submit answers, get a server-side grade with explanations.
- Attempt history and mistake review. A wrong answer can be turned into a flashcard.

### Phase 4: Generalized Learning Plans + Dashboard *(tentative)*
- Plan items can point to a flashcard, deck, lesson, course or exercise, with a sort order, due date and status.
- Dashboard: today's tasks (due reviews, plan items due), streak, XP, weekly study time, and progress per module.

### Phase 5: Sharing, instance admin & polish *(tentative, split into 5a sharing / 5b admin / 5c import-export & polish when reached)*
- Visibility (Private / Unlisted / Public) and share links on decks, courses and exercises; public library with search by tag and level; "Copy to my library" (deep copy, keeps a `CopiedFromId` reference).
- `InstanceSettings`: app name, logo URL, primary color, default UI language, registration mode (Open / InviteOnly / Closed) and invite codes.
- Admin screens: instance settings, user list (disable user), reports on shared content and unpublish.
- Search across decks, flashcards, courses, lessons and exercises.
- Import and export: CSV for decks, JSON for courses, exercises and card types. This moves content between installations (local ↔ online).
- Accessibility pass, UI translations (i18n), performance (pagination, indexes), and empty or error states.

## Out of scope (future ideas)
- File uploads and object storage (images and audio are referenced by URL for now).
- Audio lessons, recording and pronunciation scoring.
- AI tutor and AI feedback.
- Federation between instances, paid content, a curated catalog.
- Native mobile apps.
