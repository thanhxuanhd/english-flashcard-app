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
