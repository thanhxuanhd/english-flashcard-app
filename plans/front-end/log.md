# Front-End Change Log

## 2026-11-30
- Planned Playwright end-to-end automation tests in `plans/front-end/plan.md`, and added a Testing section to `AGENTS.md`. Planning only, no code yet.
- Upgraded Angular 22.1 → 22.3 (framework, build, CLI and compiler-cli) and regenerated `package-lock.json`. The production build passes.
- Added `proxy.conf.js` (wired in `angular.json` serve options) to forward `/api` to the Aspire-discovered API URL.
- `npm start` now runs `ng serve --port ${PORT:-4200}` so Aspire can assign the port.
- The scaffold test `app.spec.ts > should render title` was already failing before this change; it is not fixed here.

## 2026-08-24
- Restyled `features/flashcards/flashcard-form.ts` and `features/learning-plans/learning-plan-detail.html` to use the glass surfaces, design tokens, responsive spacing, typography, and Material Symbol treatment established by `features/flashcards/flashcard-list.html`.
- Preserved all existing form fields, Angular bindings, validation, signals, status logic, and actions; the change is visual only.

## 2026-08-22
- Created initial front-end plan (`plans/front-end/plan.md`) covering Angular app structure, auth UI/guards, category & flashcard management UI, study/review mode UI, and learning plan UI, wired to the back-end API.
- No implementation performed yet — planning only, as part of the 3-day build-out plan (Day 2 scope).
- Scaffolded the initial Angular app under `frontend/` (standalone components, Angular ~22.1, routing enabled, no NgModules).
- Tailwind CSS pre-wired via `@tailwindcss/postcss`/`tailwindcss` dev dependencies and `.postcssrc.json`, per the plan's styling conventions.
- No feature code (auth, categories, flashcards, study, learning plans) implemented yet — this is only the base Angular CLI scaffold; dependency install/build not run as part of this step.

## 2026-08-23
- Added 7 standalone preview components under `frontend/src/app/features/`, each with inline Tailwind-styled templates and realistic mock data (no HTTP calls/services yet):
  - `features/auth/auth.ts` — `AuthComponent` (login/register card, reactive forms, mock JWT, toggle link).
  - `features/categories/category-list.ts` — `CategoryListComponent` (responsive grid, create/edit/delete).
  - `features/flashcards/flashcard-list.ts` — `FlashcardListComponent` (table/card list, edit/delete, add).
  - `features/flashcards/flashcard-form.ts` — `FlashcardFormComponent` (reactive form + `FormArray` translations).
  - `features/study/study-mode.ts` — `StudyModeComponent` (mobile-first 3D flip card, progress bar, Known/Unknown buttons, notes panel, Add to Learning Plan dropdown).
  - `features/learning-plans/learning-plan-list.ts` — `LearningPlanListComponent` (grid, progress bar, create).
  - `features/learning-plans/learning-plan-detail.ts` — `LearningPlanDetailComponent` (header stats, status badges, next-review dates, Add Flashcards).
- Wired all 7 components into `frontend/src/app/app.routes.ts` via lazy `loadComponent` routes, with a default redirect to `/categories`.
- Introduced a shared feature layout component at `frontend/src/app/shared/layouts/feature-layout.ts` that applies `app-header` and `app-footer` once for all non-auth feature routes.
- Refactored routing in `frontend/src/app/app.routes.ts` so `auth` is excluded from the shared header/footer layout, while categories/flashcards/study/learning-plans are routed as children under the layout.
- Simplified `frontend/src/app/app.html` to a root `router-outlet` and moved auth-specific centered page shell classes into `frontend/src/app/features/auth/auth.html` so auth keeps its dedicated layout without duplicating shared feature shell code.

## 2026-12-02
- Re-planned the frontend for the self-learning app (docs only). `plans/front-end/plan.md` now covers the dashboard, profile, Vocabulary group, courses, exercises and generalized learning plans, the new route layout with redirects from old routes, and Playwright specs per phase.
- Added a "User-created content" section: no built-in content, empty states with create actions, and a getting-started checklist on the dashboard.

## 2026-12-03
- Generalized the frontend plan for the subject-agnostic platform (docs only): Vocabulary → Flashcards (`/flashcards`), dynamic flashcard form from card types, `settings` feature (preferences, card types, tags and levels), instance branding via `/api/instance` and CSS variables, `shared` (share dialog, public library, copy) and `admin` features, new routes and Playwright specs.

## 2026-12-05
- Testing plan (docs only): Vitest unit/component tests (services with `HttpTestingController`, components with `TestBed`, guards, interceptors, pipes) plus Playwright E2E in two modes (mocked API and full stack), cross-browser/mobile nightly, axe accessibility checks, and CI.
