# Self-Learning Platform

A self-hostable web platform for learning any subject on your own: languages, programming, exam prep, anything. You build your own curriculum, shape it to your subject, and study it:

- **Flashcards:** decks of cards built from your own card types (custom fields), optional meanings in several languages, private notes, tags, levels, and spaced-repetition review.
- **Courses & lessons:** courses split into units and Markdown lessons, with linked flashcards and progress tracking.
- **Exercises & quizzes:** auto-graded multiple choice, true/false, fill-in-the-blank, ordering and matching questions.
- **Learning plans:** plans that mix decks, lessons, courses and exercises, with due dates and a daily goal.
- **Dashboard:** today's tasks, streaks, XP and study time.
- **Sharing:** keep content private, or share a deck, course or exercise by link or in the public library so others can copy it.
- **Customization:** instance name, logo, colors and registration mode for the admin; theme, UI language and study settings for every user.

All learning content is created by you. The app ships with no built-in courses or decks, so you can self-host it locally (Docker Compose) or run it online (Azure, Kubernetes, AWS).

It consists of an Angular frontend, an ASP.NET Core backend, and PostgreSQL for data storage. Flashcards exist today; the other modules are planned. See [plans/roadmap.md](plans/roadmap.md) for the phases and [plans/back-end/database.md](plans/back-end/database.md) for the database design.

## Tech stack

- **Frontend:** Angular 22.3 with Tailwind CSS
- **Backend:** ASP.NET Core on .NET 11
- **Data access:** Entity Framework Core
- **Database:** PostgreSQL 16
- **Orchestration:** Aspire 17 (AppHost runs Postgres, API and frontend)
- **Local infrastructure:** Docker Compose

## Running the project

### Prerequisites

- .NET 11 SDK
- Node.js and npm
- Docker

### Start PostgreSQL

From the repository root:

```bash
cp .env.example .env
docker compose up -d
```

### Run database migrations

After PostgreSQL is healthy, run the current Entity Framework Core migrations from the repository root:

1. Install the EF Core command-line tool (if it is not already installed):

   ```bash
   dotnet tool install --global dotnet-ef --version 10.0.11
   ```

2. Apply the migrations:

   ```bash
   dotnet ef database update \
     --project backend/src/EnglishFlashcard.Infrastructure/EnglishFlashcard.Infrastructure.csproj \
     --startup-project backend/src/EnglishFlashcard.Api/EnglishFlashcard.Api.csproj
   ```

The command uses the `ConnectionStrings:FlashcardDb` setting in `backend/src/EnglishFlashcard.Api/appsettings.Development.json`.

### Run everything with Aspire (recommended)

```bash
cd backend/src/EnglishFlashcard.AppHost
dotnet user-secrets set "Parameters:jwt-key" "<long random secret>"
dotnet run   # or: aspire run
```

The AppHost starts PostgreSQL (+ pgAdmin), applies EF migrations through the API, runs the API, and runs the Angular dev server (`/api` is proxied to the API). Open the Aspire dashboard link from the console.

### Start the backend

In a separate terminal:

```bash
cd backend
dotnet run --project src/EnglishFlashcard.Api
```

The API is available at `http://localhost:5240`.

### Start the frontend

In another terminal:

```bash
cd frontend
npm install
npm start
```

Open `http://localhost:4200/` in a browser.
