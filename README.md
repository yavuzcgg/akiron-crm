# Akiron CRM

[Türkçe](docs/README.tr.md) · [![CI](https://github.com/yavuzcgg/akiron-crm/actions/workflows/ci.yml/badge.svg)](https://github.com/yavuzcgg/akiron-crm/actions/workflows/ci.yml)

A CRM and pre-accounting platform for agencies, built for the Turkish market.

It follows a job from the first contact to the payment: **lead → quote → contract → work order → collection**. Every step lands on one customer timeline. Clients get their own portal, where they follow work, approve quotes and content, and open support tickets.

**Stack:** ASP.NET Core 10 (modular monolith) · Next.js · PostgreSQL

> **Status: active development, not production-ready.** The features below work locally and are covered by tests. Card payments, WhatsApp and a real SMS provider are not connected yet. E-invoicing is the next phase.

## Screenshots

| Dashboard | Team |
| --- | --- |
| ![Dashboard with a getting-started list, activity feed and files](docs/screenshots/dashboard.png) | ![Team page with invitations](docs/screenshots/team.png) |
| ![Sign-in page](docs/screenshots/login.png) | ![Dashboard in the dark theme](docs/screenshots/dashboard-dark.png) |

The interface is in Turkish by default, with English available.

## What works today

| Area | Features |
| --- | --- |
| Customers | Single account card for customers and suppliers, contacts, custom fields, Turkish-aware search, lead board, web form |
| Work | Kanban work orders, checklists, templates, time tracking, cost and margin per job |
| People | Team profiles, leave requests with approval |
| Sales | Catalog, quotes with VAT and withholding, PDF, public approval link, retainer contracts |
| Money | Append-only account ledger, payment plans, collections matched to open items, reminders, daily central bank exchange rates |
| Client portal | Password-free sign-in, job progress, quote approval, messages, files, support tickets |
| Content | Monthly content calendar with internal review and client approval |
| Automation | "When this happens, do that" rules for e-mail and notifications |

## Design decisions

- **One deployable, strict module boundaries.** Each module has its own database schema. Modules talk through contracts and integration events, and architecture tests enforce it. [ADR-0001](docs/adr/0001-modular-monolith.md)
- **Tenant isolation lives in the data layer.** Handlers never filter by tenant themselves. [ADR-0002](docs/adr/0002-multi-tenancy.md)
- **Financial records are never deleted.** A cancellation is a reversing entry. [ADR-0004](docs/adr/0004-document-chain-money-tax.md)
- **Portal users are a separate identity type.** A portal session cannot open staff endpoints, and the reverse is also true. [ADR-0011](docs/adr/0011-client-portal.md)

All decisions are in [docs/adr/](docs/adr/README.md).

## Project layout

```text
backend/    ASP.NET Core Web API: BuildingBlocks, Contracts, Modules/*, Akiron.Api
frontend/   Next.js (App Router, TypeScript, Tailwind, shadcn/ui)
docs/       Plan, module catalog, integrations, ADRs
```

## Getting started

You need .NET SDK 10, Node.js 22+ and Docker.

```bash
# PostgreSQL (5434), MinIO file storage (9010, console 9011), Mailpit inbox (http://localhost:8026)
docker compose up -d

# Backend: http://localhost:5080, API reference at /scalar. Migrations run on first start.
dotnet run --project backend/src/Akiron.Api

# Frontend: http://localhost:3100
cd frontend
npm install
npm run dev
```

Open `http://localhost:3100/register` to create an agency and sign in.

## Tests

```bash
dotnet test --solution backend/Akiron.slnx   # needs Docker
cd frontend && npm test
```

Backend integration tests run against a real PostgreSQL in Testcontainers. CI also checks formatting, types and lint, and treats warnings as errors.

## Documentation

The planning documents are in Turkish.

| Document | Contents |
| --- | --- |
| [docs/PLAN.md](docs/PLAN.md) | Product scope and the eight-phase roadmap |
| [docs/MODULES.md](docs/MODULES.md) | Module catalog: scope, dependencies, phase |
| [docs/INTEGRATIONS.md](docs/INTEGRATIONS.md) | Provider plans for payments, WhatsApp, e-invoicing and Logo |
| [design-system/akiron-crm/MASTER.md](design-system/akiron-crm/MASTER.md) | Design system |
| [AGENTS.md](AGENTS.md) | Development rules |

## License

Not yet licensed. All rights reserved.
