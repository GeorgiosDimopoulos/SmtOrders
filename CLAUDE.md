# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

SMT (surface-mount) orders system on .NET 10: an ASP.NET Core Web API, a Blazor WebAssembly front end, and EF Core with SQLite. The solution file is `SmtOrders.slnx`. Work is in progress: the Application layer (DTOs, mappings, interfaces, services) is in place, repository implementations and the API CRUD controllers are being built, `SmtOrders.Tests` has service unit tests, and `SmtOrders.Web` has CRUD pages for orders, boards, and components (no login yet).

## Commands

```bash
dotnet build SmtOrders.slnx
dotnet run --project SmtOrders.Api          # https://localhost:7055, http://localhost:5119
dotnet run --project SmtOrders.Web          # Blazor WASM dev server, https://localhost:7008, http://localhost:5044
dotnet test                                 # xUnit (SmtOrders.Tests)
dotnet test --filter "FullyQualifiedName~SomeTestName"   # single test
```

EF migrations live in the Infrastructure project, but the Api project is the startup project (it holds the connection string and `Microsoft.EntityFrameworkCore.Design`):

```bash
dotnet ef migrations add <Name> --project SmtOrders.Infrastructure --startup-project SmtOrders.Api
dotnet ef database update --project SmtOrders.Infrastructure --startup-project SmtOrders.Api
```

## Architecture

Clean-architecture layering. Project references run: `Api → Application, Infrastructure`; `Application → Domain`; `Infrastructure → Application`. `Web → Application` (for the DTOs only). `Domain` has no dependencies.

- **Domain** (`Entities/`): `Order` 1─* `Board` 1─* `Component`, all deriving from `BaseEntity` (`Id`, `CreatedAt`, nullable `UpdatedAt`).
- **Application**: `DTOs/` (records with data-annotation validation), `Mappings/` (`ToDto()` / `ToEntity()` / `UpdateEntity()` extensions), `Interfaces/Repositories/` (generic `IRepository<T>`, `IOrderRepository`, `IBoardRepository`) and `Interfaces/Services/`, `IUnitOfWork`, and `Services/` (`OrderService`, `BoardService`, `ComponentService`, which log through `ILogger<T>` and return `null`/`false` for missing entities). `AddApplicationServices()` in `ServiceCollectionExtensions.cs` registers the services.
- **Infrastructure**: `AppDbContext` (`DataAccess/`) and `Migrations/`. The context configures the relationships with cascade delete and requires `Description` (max 500) on all three entities. It also overrides both `SaveChanges` and `SaveChangesAsync` to stamp `UpdatedAt` on modified `BaseEntity` entries, so keep any new save path going through those. Repository implementations go in `Repositories/` and are registered through `AddInfrastructureServices()`.
- **Api**: controllers go in `Controllers/`. `Program.cs` registers `AppDbContext` with SQLite using the `DefaultConnection` connection string (`Data Source=smtorders.db`, resolved relative to the working directory). OpenAPI is mapped only in Development. Serilog is configured only here (`AddSerilog` + `UseSerilogRequestLogging` in `Program.cs`, sinks and levels in the `Serilog` section of appsettings, files under `logs/`); the other layers log through `ILogger<T>` only. Use `SmtOrders.Api.http` for manual requests. `*.db` files are gitignored. CORS allows the Web origins listed in `Cors:AllowedOrigins`.
- **Web** (Blazor WebAssembly, runs in the browser): references Application on purpose, to reuse its DTOs and their data annotations for form validation, so a DTO change breaks the build in both the API and the UI instead of drifting. Web must only use `SmtOrders.Application.DTOs`, never Application services or interfaces (the compiler doesn't enforce this). Don't duplicate DTOs in Web, and don't split out a Contracts project unless asked. `Services/` holds typed API clients (`IOrdersApiClient`, `IBoardsApiClient`, `IComponentsApiClient` on top of `ApiClientBase`), registered by `AddApiClients()`. The API address is `ApiBaseUrl` in `wwwroot/appsettings.json`. Pages (`Pages/`) inherit `ApiComponentBase`, which wraps API calls in `RunAsync` and shows failures through `ErrorAlert`. Navigation is Orders → order details (boards) → board details (components). Forms use `InputTextOnInput`/`InputIntOnInput`, which update on every keystroke so a validation message disappearing on blur doesn't shift the Save button away from the click.

## Conventions
- Light Clean Architecture: no CQRS, MediatR or AutoMapper.
- Repository interfaces live in Application; implementations in Infrastructure.
- API returns DTOs (Application/DTOs), never entities; manual mapping via ToDto() extensions.
- DI registration via AddApplicationServices() / AddInfrastructureServices() extension methods.
- Logging with Serilog; unit tests with xUnit + Moq.
- Git: one feature branch per block, PR into main, Conventional Commits (feat:, fix:, chore:, test:, docs:).

## Skills Usage

- Check available project skills when processing a task.
- Automatically use relevant skills when applicable.
- Combine multiple skills when necessary.
- Follow the instructions in the relevant SKILL.md files.