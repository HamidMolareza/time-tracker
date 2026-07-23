# Time Tracker Agent Guide

## Purpose

Time Tracker is a private, self-hosted personal worklog application. Keep the product simple: manual worklog entry, accurate Jalali reporting periods, correct pay history, and useful reports are more important than generic project-management features.

## Architecture

- `src/TimeTracker.Domain`: entities, enums, Jalali period calculation, and pure pay calculation.
- `src/TimeTracker.Application`: report contracts and report strategies. New report shapes must implement `IReportStrategy`; new delivery formats must implement `IReportExportStrategy`.
- `src/TimeTracker.Infrastructure`: EF Core persistence and PostgreSQL configuration.
- `src/TimeTracker.Api`: HTTP endpoints, validation, and orchestration.
- `src/TimeTracker.Web`: React UI. Keep all visible text in i18n resources and preserve RTL/LTR switching.
- `tests`: unit tests for domain behavior and API integration tests for public workflows.

## Business invariants

- All work dates are real `DateOnly` values. Display and reporting-period calculation use the Jalali calendar in `Asia/Tehran`.
- A company defines the Jalali day on which its period starts. Day `1` means a calendar month; day `15` means the 15th through the following 14th.
- A worklog needs a title and a positive duration. Its external task ID and note are optional because Jira tasks can be created late.
- Store money as `decimal` toman values; never use `float` or `double` for pay calculations.
- Editing a reported but unsettled worklog resets it to unreported. Settling a period captures the actual payment and locks its worklogs.
- Rate versions are effective from a reporting-period start. Do not rewrite historical rate versions or settled periods.
- The `1.40` overtime multiplier is a configurable default, not a legal assertion.

## Security and deployment

- Authentication is intentionally absent because WireGuard is the access boundary. Do not add public host bindings or public database/API ports.
- The web container is the only exposed service and must bind to `TIME_TRACKER_BIND_ADDRESS`.
- Keep secrets only in `.env`; never commit `.env`, database dumps, or backups.
- Use `docker compose`, not `docker-compose`, and keep health checks for all runtime services.

## Workflow

- Run `dotnet test TimeTracker.sln` after backend changes and `npm run build` inside `src/TimeTracker.Web` after frontend changes.
- Update `README.md`, `docs/roadmap.md`, and `docs/architecture.md` when product behavior changes.
- Keep commits narrow and use Conventional Commit messages. The user has authorized automatic commits after each completed roadmap task; do not push unless explicitly requested.
- Avoid Jira API integration, multi-user support, live timers, and public authentication until a roadmap item explicitly enables them.
