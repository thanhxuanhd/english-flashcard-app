# Front-End Plan — English Flashcard App

## Goal
Build the Angular (latest) + Tailwind CSS frontend consuming the ASP .NET Core API, covering auth, category/flashcard management, study/review mode, and learning plans. Part of the 3-day build-out (Day 2 focus, following `plans/back-end/plan.md`).

## App Structure
- Standalone Angular app (no NgModules), signals-based state where practical, per `angular-developer`/`angular-new-app` skill guidance.
- Tailwind CSS configured for styling per the project's Tailwind conventions.
- Routing via Angular Router with lazy-loaded feature routes.

## Feature Areas
- **Auth**
  - `LoginComponent`, `RegisterComponent`.
  - `AuthService` (login/register calls, JWT storage — e.g. in-memory + refresh via httpOnly cookie or localStorage for MVP).
  - `authGuard` (functional route guard) protecting authenticated routes; `authInterceptor` (functional HTTP interceptor) attaching JWT to outgoing requests and handling 401s.
- **Categories**
  - List/create/edit/delete categories.
  - `CategoryService` (typed HTTP client wrapping `/api/categories`).
- **Flashcards**
  - List/create/edit/delete flashcards within a category.
  - `FlashcardService` (typed HTTP client wrapping `/api/categories/{id}/flashcards`, `/api/flashcards/{id}`).
- **Study / Review Mode**
  - Flip-card UI component (front/back reveal), "mark known/unknown" controls.
  - Session progress indicator (cards remaining, correct/incorrect count).
  - `StudyService` calling `/api/study/next` and `/api/study/{id}/result`.
- **Learning Plans**
  - Create a plan, assign categories/flashcards to it, view/track progress.
  - `LearningPlanService` wrapping `/api/learning-plans` endpoints.

## Routing Layout
- `/login`, `/register` (public).
- `/categories`, `/categories/:id/flashcards` (authenticated).
- `/study` or `/study/:categoryId` (authenticated).
- `/learning-plans`, `/learning-plans/:id` (authenticated).

## Styling
- Tailwind CSS utility classes for layout/components; shared design tokens (colors, spacing) kept minimal for MVP.
- Responsive-first (mobile + desktop) given flashcard study is a common mobile use case.

## Sequencing (Day 2)
1. Scaffold Angular app + Tailwind config.
2. Implement `AuthService`, guard, interceptor, login/register pages.
3. Implement Category & Flashcard management UI.
4. Implement Study/Review mode UI.
5. Implement Learning Plan UI.
6. Wire all services to the backend API (confirm endpoint contracts against `plans/back-end/plan.md`).

## Dependencies / Cross-References
- API contracts defined in `plans/back-end/plan.md`.
- Production packaging (Dockerfile, nginx serving) — see `plans/deployment/plan.md`.
