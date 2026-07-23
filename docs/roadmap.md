# Roadmap

## 0. Foundation

- [x] Initialize Git, solution layout, documentation, quality defaults, and test projects.
- [x] Commit the foundation as `chore: scaffold time tracker workspace`.

## 1. Domain and API

- [x] Add company, rate-version, period, settlement, and worklog persistence.
- [x] Implement Jalali period calculation, pay calculation, validation, and CRUD APIs.
- [x] Add API tests for worklog validation and seeded company profiles.

## 2. Worklog UI

- [x] Add bilingual RTL/LTR React shell and Jalali date input.
- [x] Add dashboard, company settings, quick worklog form, period filtering, and history navigation.

## 3. Reports and salary

- [x] Add summary, detailed, and Jira-pending report strategies.
- [x] Add browser-print view, CSV exports, period settlement, and per-period statistics.

## 4. Operations

- [x] Add production Docker images, WireGuard-only binding, health checks, and backup/restore guidance.
- [x] Verify the Compose build and internal reverse-proxy health path.
