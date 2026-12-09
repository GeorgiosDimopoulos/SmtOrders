# SmtOrders

A small system for managing SMT (surface-mount technology) assembly orders. An order contains boards, and each board contains components.

## Tech stack

- .NET 10, ASP.NET Core Web API
- Entity Framework Core with SQLite
- Blazor WebAssembly front end
- xUnit + Moq for tests

## Structure

Light Clean Architecture:

| Project | Role |
|---|---|
| `SmtOrders.Domain` | Entities (`Order`, `Board`, `Component`) |
| `SmtOrders.Application` | Interfaces, services, DTOs |
| `SmtOrders.Infrastructure` | `AppDbContext`, migrations, repositories |
| `SmtOrders.Api` | REST controllers, composition root |
| `SmtOrders.Web` | Blazor WebAssembly UI |
| `SmtOrders.Tests` | Unit tests |

## Getting started

```bash
dotnet build SmtOrders.slnx
dotnet ef database update --project SmtOrders.Infrastructure --startup-project SmtOrders.Api
dotnet run --project SmtOrders.Api     # https://localhost:7055
dotnet test
```

## Run with Docker

```bash
docker compose up --build
```

- Web UI: http://localhost:5044
- API: http://localhost:5119 (for example `GET /api/orders`)

The API creates or upgrades the SQLite database on startup. The database and the log files live in the `smtorders-data` and `smtorders-logs` volumes, so they survive a restart; `docker compose down -v` deletes them. The Web image is the published Blazor app served by nginx, and its `ApiBaseUrl` is set at build time from the `API_BASE_URL` build arg in `docker-compose.yml`.

## Status

Early development. The domain model and database are in place; the API endpoints and UI are in progress.

## Contributing

One feature branch per block, PR into `main`, [Conventional Commits](https://www.conventionalcommits.org/). See `CLAUDE.md` and `.claude/skills/` for project conventions.
