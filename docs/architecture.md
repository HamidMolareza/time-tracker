# Architecture

Time Tracker is a Dockerized modular monolith. The API owns all business rules and exposes a same-origin JSON API to the React application. PostgreSQL persists the data in a private Compose network.

## Time and money

The database stores work dates as `DateOnly` and timestamps in UTC. The domain converts dates with `PersianCalendar` to determine reporting periods. The UI uses the Jalali calendar, with Persian digits in Persian mode and Latin digits in English mode.

Rates are versioned by company and period start. The current version recalculates the active period and applies to future periods; older period rates are not mutated. A settlement records both estimated and actual paid amounts and locks the period.

## Reporting

The report pipeline is deliberately extensible:

1. `IReportStrategy` builds a structured report for a selected company/range.
2. `IReportExportStrategy` renders that report for browser printing or CSV.
3. API endpoints select strategies by stable report-kind values.

Initial strategies are summary, detailed, and unreported-worklog reports. New employer-specific variants should be added as strategies, not conditional branches in endpoints.
