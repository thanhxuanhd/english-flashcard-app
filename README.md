# English Flashcard App

English Flashcard App is a web application for learning English with flashcards, categories, and learning plans. It consists of an Angular frontend, an ASP.NET Core backend, and PostgreSQL for data storage.

## Tech stack

- **Frontend:** Angular 22 with Tailwind CSS
- **Backend:** ASP.NET Core on .NET 10
- **Data access:** Entity Framework Core
- **Database:** PostgreSQL 16
- **Orchestration:** .NET Aspire
- **Local infrastructure:** Docker Compose

## Running the project

### Prerequisites

- .NET 10 SDK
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

The command uses the `ConnectionStrings:FlashcardDb` setting in `backend/src/EnglishFlashcard.Api/appsettings.json`.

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
