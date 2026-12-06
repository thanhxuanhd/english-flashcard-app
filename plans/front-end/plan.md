# Front-End Plan — Self-Learning Platform

## Goal
An Angular 22.3 + Tailwind CSS frontend for the subject-agnostic learning platform: Dashboard, Flashcards (decks, flashcards, study), Courses & Lessons, Exercises & Quizzes, Learning Plans, Settings (profile and customization), Shared library and Admin. It uses the API in `plans/back-end/plan.md`. Phases follow `plans/roadmap.md`.

## App Structure
- Standalone components (no NgModules), signals for state, lazy-loaded feature routes.
- Each feature has its own typed HTTP service that calls relative `/api/...` URLs (the dev proxy forwards them to the API).
- The shared shell is `shared/layouts/feature-layout.ts` (header with main navigation, footer). Auth pages stay outside the shell.
- Current visual style (glass surface, responsive, mobile-first) is kept for the new screens.
- **No subject-specific UI.** Labels come from user data (card type field labels, tags, levels). The product name, logo and primary color come from `GET /api/instance`, loaded once at startup by an `InstanceService` and applied as CSS variables that the Tailwind theme reads. Theme (light/dark/system) and UI language come from the profile.

## User-created content
- Users create all of the content: decks, courses, units, lessons and exercises. The app ships with no built-in content.
- Every list screen has a helpful empty state with a primary action ("Create your first course", "Create a deck"). The dashboard shows a getting-started checklist until the user has created content.
- Phase 5 import screens let a user bring in their own CSV or JSON files.

## Feature Areas (`frontend/src/app/features/`)
| Folder | Screens | Service | Phase |
|---|---|---|---|
| `auth` | Login / register | `AuthService`, `authGuard`, `authInterceptor` | exists, wire to API in Phase 1 |
| `settings` | Profile and preferences (theme, UI language, daily goal, time zone, cards per day), card type editor (fields, kind, side, live card preview), tags and levels manager | `ProfileService`, `CardTypeService`, `TagService`, `LevelService` | 1 |
| `categories`, `flashcards`, `study` (shown as **Flashcards**) | Deck list, flashcard list with tag/level filters, flashcard form rendered from the chosen card type (dynamic fields, optional translations, tags, level), study flip card with Again/Hard/Good/Easy, notes panel, add to plan | `CategoryService`, `FlashcardService`, `StudyService` | exists, wired and updated in Phase 1 |
| `courses` | Course list, course detail (units and lessons, drag to reorder, progress), lesson editor (Markdown with live preview, linked flashcards), lesson reader (rendered Markdown, linked cards, "Study these cards", "Mark complete") | `CourseService`, `LessonService` | 2 |
| `exercises` | Exercise list, exercise builder (question editor per type), exercise player (one question at a time, optional timer), result and review (correct answer, explanation, "Add to flashcards"), attempt history | `ExerciseService`, `AttemptService` | 3 |
| `learning-plans` | Plan list, plan detail with mixed item types, "Add item" picker (deck, flashcard, course, lesson, exercise), due dates, status | `LearningPlanService` | 4 |
| `dashboard` | Today's tasks, daily goal ring, streak, XP, weekly minutes chart, progress per module | `DashboardService` | 4 |
| `shared` | Share dialog (visibility, copy link) on decks/courses/exercises, public library (search, tag filter), read-only shared view with "Copy to my library" and "Report" | `SharingService` | 5 |
| `admin` (admin role only) | Instance settings (name, logo URL, color, default UI language, registration mode, public sharing), invites, users, reports | `AdminService`, `adminGuard` | 5 |

- Markdown rendering uses a small sanitized renderer library (for example `marked` + `DOMPurify`). Raw HTML from lesson content is never trusted.
- One shared question component per type (`shared/questions/`) is reused by the builder preview and the player.

## Routing Layout
- Public: `/login`, `/register` (shows an invite code field or a "registration closed" message per instance mode).
- Authenticated (inside the feature layout):
  - `/` → `/dashboard`
  - `/flashcards` (decks), `/flashcards/:categoryId` (cards), `/study`, `/study/:categoryId`
  - `/courses`, `/courses/:id`, `/lessons/:id` (reader), `/lessons/:id/edit`
  - `/exercises`, `/exercises/:id/edit`, `/exercises/:id/play`, `/attempts/:id`
  - `/plans`, `/plans/:id`
  - `/settings`, `/settings/card-types`, `/settings/card-types/:id`, `/settings/tags-levels`
  - `/library` (public library), `/s/:slug` (shared view)
  - `/admin` (admin only)
- Old routes (`/categories`, `/learning-plans`, `/profile`) redirect to the new ones.

## Styling
- Tailwind utilities with the existing glass-surface tokens; the primary color is a CSS variable set from instance settings, and dark mode uses the `class` strategy driven by the profile theme. Mobile-first, because studying, reading and quizzes are common on phones.
- Accessible controls: keyboard support for flip cards and question answers, visible focus, ARIA labels.

## Testing
Two layers. Every feature PR adds tests at the layers it touches.

### 1. Unit / component tests (Vitest)
- `ng test` with the `@angular/build:unit-test` builder (Vitest + jsdom), already configured. Specs sit next to the code as `*.spec.ts`.
- **Services:** HTTP services tested with `provideHttpClientTesting()` / `HttpTestingController` (correct URL, method, body, error mapping).
- **Components:** `TestBed` with signal inputs set and services replaced by simple fakes; check rendering, form validation, emitted outputs and empty/error states. Use Angular CDK component harnesses where available.
- **Pure logic:** guards, interceptors (token attached, 401 → logout), pipes, the dynamic flashcard form builder from a card type, Markdown sanitizing, question components per type, theme/branding CSS variables.
- Fast and offline: no real API, no browser. Run on every build.

### 2. End-to-end tests (Playwright)
- `@playwright/test` with `frontend/playwright.config.ts`, specs in `frontend/e2e/`, page objects in `frontend/e2e/pages/`, role or `data-testid` locators. Run with `npm run e2e`.
- Projects: desktop Chromium on every PR; Firefox, WebKit and a mobile viewport (Pixel / iPhone) nightly.
- **Two modes:**
  - **Mocked API** (`page.route('/api/**')` with fixtures): UI-only flows, error and empty states, slow responses. Runs without the backend; usable before the frontend is wired to the API.
  - **Full stack:** frontend + real API + PostgreSQL (Aspire locally, `docker compose` in CI). Each test registers its own user through the API (`request` fixture) so tests are independent and can run in parallel.
- Extras: accessibility checks with `@axe-core/playwright` on main screens; traces and screenshots kept on failure.
- Specs per phase:
  - Phase 1: register/login, deck CRUD, card type CRUD and a flashcard using custom fields, tags and levels filter, study with ratings, settings update (theme applies).
  - Phase 2: create a course with units and lessons, reorder, read a lesson and mark it complete, study the linked cards.
  - Phase 3: build an exercise with every question type, take it, see the score and explanations, turn a mistake into a flashcard.
  - Phase 4: plan with mixed items, item status updates after studying, dashboard shows streak and today's tasks.
  - Phase 5: share a deck as Unlisted, a second user opens the link and copies it, public library search, admin changes app name and registration mode, invite-only registration.

### CI
- Vitest on every push; Playwright (mocked + full-stack Chromium) on every pull request; the cross-browser/mobile matrix nightly.
- Coverage from Vitest (`--coverage`), reported but not blocking at first.
## Sequencing (frontend tasks per phase)
1. **Phase 1:** wire auth and flashcard preview components to the API, replace mock data, add the Flashcards nav group, settings pages (preferences, card types, tags and levels), dynamic flashcard form, instance branding, rating buttons in study, Vitest specs for new services and components, Playwright setup (mocked-API specs first, full-stack once wired) and Phase 1 specs.
2. **Phase 2:** courses feature (list, detail, editor, reader) and Markdown renderer.
3. **Phase 3:** exercises feature (builder, player, results, history) and shared question components.
4. **Phase 4:** learning plans with typed items, and the dashboard as the home page.
5. **Phase 5:** share dialog, public library, shared view and copy, admin area, UI translations, global search, import/export screens, accessibility pass, empty and error states.

## Local Runtime (Aspire)
- `npm start` uses the `PORT` that Aspire injects.
- `proxy.conf.js` forwards `/api` using the Aspire service-discovery variables (`services__api__https__0` / `services__api__http__0`) and falls back to `http://localhost:5240`.

## Dependencies / Cross-References
- API contracts: `plans/back-end/plan.md`. Roadmap: `plans/roadmap.md`.
- Production packaging (Dockerfile, nginx): `plans/deployment/plan.md`.
