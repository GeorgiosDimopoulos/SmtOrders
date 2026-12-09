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
dotnet run --project SmtOrders.Api --launch-profile https   # https://localhost:7055
dotnet run --project SmtOrders.Web --launch-profile https   # https://localhost:7008
dotnet test
```

Run the API and the Web app side by side, then open https://localhost:7008. The Web app reads the API address from `SmtOrders.Web/wwwroot/appsettings.json` (`ApiBaseUrl`), and the API only accepts browser calls from the origins in `Cors:AllowedOrigins` in `SmtOrders.Api/appsettings.json`. Change both if you use other ports.

## Status

The domain model, database, CRUD API with Serilog logging, unit tests, and a Blazor UI for orders, boards, and components are in place. Login and deployment are next.

## Contributing

One feature branch per block, PR into `main`, [Conventional Commits](https://www.conventionalcommits.org/). See `CLAUDE.md` and `.claude/skills/` for project conventions.
