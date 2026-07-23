# Time Tracker

Personal, self-hosted worklog tracking for multiple companies. It records manual worklogs, Jalali reporting periods, reporting status, estimated pay, and employer-ready reports.

## Stack

- Backend: ASP.NET Core on .NET 10, EF Core, PostgreSQL
- Frontend: React, TypeScript, Vite, MUI
- Deployment: Docker Compose, with the web port bound only to the WireGuard address

## Product rules

- Tadvin Hesab defaults to a Jalali calendar-month period; Dade Pardaz Sama defaults to the 15th through 14th.
- Worklogs have an external task ID, title, date, duration, ordinary/overtime kind, optional note, and reported status.
- Rate changes apply from the active period forward. Settled periods are immutable unless explicitly reopened.
- Money is stored in toman using decimal values. Overtime defaults to a configurable 1.40 multiplier.

## Local development

```bash
dotnet test TimeTracker.sln
cd src/TimeTracker.Web && npm install && npm run dev
dotnet run --project src/TimeTracker.Api
```

## Deployment

```bash
cp .env.example .env
docker compose up -d --build
```

Set `TIME_TRACKER_BIND_ADDRESS` to the server WireGuard address before deployment. Do not expose PostgreSQL or the API directly.
The checked-in NuGet configuration uses the Liara mirror for restricted networks; enable `nuget.org` locally only if the mirror lacks a required package.

## Documentation

- [Agent guidance](AGENTS.md)
- [Architecture](docs/architecture.md)
- [Roadmap](docs/roadmap.md)
- [Deployment and backup](docs/deployment.md)
