# Project Instructions

## Project overview

- This is an English flashcard app for end users.
- Backend: ASP .NET Core API on .NET 10.
- Frontend: Angular (latest version) with Tailwind CSS.
- Database: PostgreSQL.
- Backend data access uses EF Core.
- The app is monitored and orchestrated by a standalone .NET Aspire app.

## High-level architecture

- Keep backend and frontend changes separate unless a change crosses the API boundary.
- The backend owns flashcard, category, and learning-plan data and exposes it through the API.
- The frontend consumes the API and handles the user experience for studying flashcards and navigating categories.
- Treat PostgreSQL as the system of record for application data.
- Use EF Core for backend query and persistence logic instead of hand-written SQL.
- Treat the Aspire orchestration app as the top-level runtime entry point for local/service coordination.

## Repository workflow

- Back-end plans live under `plans/back-end/`.
- Front-end plans live under `plans/front-end/`.
- Record every change in the `log.md` file inside the matching folder.

## Conventions

- Follow the existing back-end / front-end split when adding new work.
- Keep planning notes in the `plans/` tree rather than scattering them through the repo.
- Keep implementation work aligned with the recorded plan and change log for the same area.
- Use Tailwind CSS conventions for frontend styling work.
- Keep Aspire-related configuration and service wiring consistent with the orchestration app.

## Commands

- Use the project’s actual .NET and Angular commands when solution files and package manifests are present.
- Backend tasks typically use `dotnet` commands; frontend tasks typically use Angular/Node package scripts.

## Agent Skill
- Skills for agent can find in ./agent/skills