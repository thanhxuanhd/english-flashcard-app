# Project Instructions

A generic, subject-agnostic self-learning platform for end users: flashcards with custom card types and spaced repetition, courses and lessons, exercises and quizzes, learning plans, and a progress dashboard. All content is user-owned, private by default and optionally shared for others to copy; users customize card types, tags, levels and preferences, and the instance admin customizes branding and registration. The app ships with no built-in or seeded content so it can be self-hosted locally or run online on any platform. Keep features subject-agnostic (no English-only fields). Code names (`EnglishFlashcard.*`) stay as they are. See `plans/roadmap.md` for the phases and `plans/back-end/database.md` for the database design.

## Tech stack

- **Backend:** ASP.NET Core API on **.NET 11** (`backend/`). Shared build settings are in `backend/Directory.Build.props`.
- **Data:** **PostgreSQL** via **EF Core**. Use EF Core, not hand-written SQL.
- **Frontend:** **Angular 22.3** with **Tailwind CSS** (`frontend/`). Calls `/api` through the dev proxy.
- **Deployment:** two Docker images, **backend API** and **frontend**, that run on **Docker**, **Azure**, **Kubernetes** or **AWS**. See `plans/deployment/plan.md`.
- **Orchestration:** **Aspire 17** AppHost (`backend/src/EnglishFlashcard.AppHost`). **Development only**: the local entry point (Postgres, API, frontend). It is never deployed.

## Testing

- **Backend** (NUnit, `backend/tests/`):
  - **Unit tests** (`EnglishFlashcard.UnitTests`): pure logic without a database (scheduler, validation, grading, streaks).
  - **Service tests** (`EnglishFlashcard.Api.ServiceTests`): services against real PostgreSQL through Testcontainers.
  - **API E2E tests** (`EnglishFlashcard.Api.E2ETests`): the HTTP API through `WebApplicationFactory` + Testcontainers (routing, auth, status codes, contracts).
- **Frontend** (`frontend/`):
  - **Unit / component tests** (Vitest via `ng test`, `*.spec.ts` next to the code).
  - **E2E tests** (Playwright, `frontend/e2e/`): main user flows, with a mocked API and against the full stack.
- New features should come with matching tests at each layer they touch. Details: the Testing sections of `plans/back-end/plan.md` and `plans/front-end/plan.md`.

## Rules

- Keep backend and frontend changes separate unless they cross the API boundary.
- Plans live in `plans/back-end/` and `plans/front-end/` (product roadmap in `plans/roadmap.md`, schema in `plans/back-end/database.md`). Record every change in that folder's `log.md`.
- Agent skills: `./.agents/skills`.
