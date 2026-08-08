# Job Application Tracker API

ASP.NET Core 8 + EF Core + PostgreSQL + Docker. Single-user JWT auth.

## Structure

```
JobTrackerApi/
├── Controllers/   ApplicationsController (apps + nested contacts/documents + stats), AuthController
├── Models/        JobApplication, Contact, Document, StatusHistory, AppStatus
├── DTOs/          Dtos.cs — request/response shapes + mapping extensions
├── Data/          AppDbContext
├── Services/      ApplicationService — all business logic lives here
```

Two controllers, one service class, no interface — this is a single-user app
with one implementation, so an interface would just be indirection with
nothing to swap in.

## Status workflow

`Submitted → UnderReview → InterviewScheduled → InterviewDone → OfferReceived`,
with `Rejected` reachable from any non-terminal status. Every `PATCH .../status`
call appends to `StatusHistories` — that's the audit trail.

## Endpoints

| Method | Route |
|---|---|
| POST | `/api/auth/login` |
| POST | `/api/auth/hash-password` *(local use only — see below)* |
| POST | `/api/applications` |
| GET | `/api/applications?status=&company=` |
| GET | `/api/applications/needs-followup?daysSilent=30` |
| GET | `/api/applications/{id}` |
| PATCH | `/api/applications/{id}/status` |
| POST / GET | `/api/applications/{id}/contacts` |
| POST / GET | `/api/applications/{id}/documents` |
| GET | `/api/stats` |

## Running locally

```bash
cd JobTrackerApi
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "$(openssl rand -base64 48)"
dotnet user-secrets set "Auth:Username" "yourname"

dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

Then hit `POST /api/auth/hash-password` with `{"username":"yourname","password":"..."}`
via Swagger, copy the returned hash into `Auth:PasswordHash` with
`dotnet user-secrets set`, restart, and log in for real via `/api/auth/login`.

## Running with Docker

```bash
cp .env.example .env   # fill in JWT_KEY, AUTH_USERNAME, AUTH_PASSWORD_HASH
docker compose up --build
```

## Trade-offs, on purpose

- Auto-migrate on startup — fine for one user, wouldn't do this in prod.
- `hash-password` is a real, unauthenticated endpoint. That's acceptable for
  a local dev convenience but you should remove it (or restrict it) before
  deploying anywhere reachable by the public internet.
