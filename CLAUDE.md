# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

SMT (surface-mount) orders system on .NET 10: an ASP.NET Core Web API, a Blazor WebAssembly front end, and EF Core with SQLite. The solution file is `SmtOrders.slnx`. The backend is in place (Application layer, repositories, CRUD controllers for Orders/Boards/Components, xUnit service tests), and `SmtOrders.Web` is a MudBlazor UI that drills down Orders → Order's boards → Board's components. `docker-compose.yml` builds and runs the API and Web images.

## Commands

```bash
dotnet build SmtOrders.slnx
dotnet run --project SmtOrders.Api          # https://localhost:7055, http://localhost:5119
dotnet run --project SmtOrders.Web          # Blazor WASM dev server
dotnet test                                 # xUnit (SmtOrders.Tests)
dotnet test --filter "FullyQualifiedName~SomeTestName"   # single test
docker compose up --build                   # API on :8080, Web on :8081
```

The Api applies pending migrations on startup (`Database.Migrate()` in `Program.cs`), so a fresh database needs no manual `dotnet ef database update`. EF migrations live in the Infrastructure project, but the Api project is the startup project (it holds the connection string and `Microsoft.EntityFrameworkCore.Design`):

```bash
dotnet ef migrations add <Name> --project SmtOrders.Infrastructure --startup-project SmtOrders.Api
dotnet ef database update --project SmtOrders.Infrastructure --startup-project SmtOrders.Api
```

## Architecture

Clean-architecture layering. Project references run: `Api → Application, Infrastructure`; `Application → Domain`; `Infrastructure → Application`. `Domain` has no dependencies. `Web` references only `Application` (to share the DTOs and their validation attributes) and talks to the API over HTTP; it never references `Api` or `Infrastructure`.

- **Domain** (`Entities/`): `Order` 1─* `Board` 1─* `Component`, all deriving from `BaseEntity` (`Id`, `CreatedAt`, nullable `UpdatedAt`).
- **Application**: `DTOs/` (records with data-annotation validation), `Mappings/` (`ToDto()` / `ToEntity()` / `UpdateEntity()` extensions), `Interfaces/Repositories/` (generic `IRepository<T>`, `IOrderRepository`, `IBoardRepository`) and `Interfaces/Services/`, `IUnitOfWork`, and `Services/` (`OrderService`, `BoardService`, `ComponentService`, which log through `ILogger<T>` and return `null`/`false` for missing entities). `AddApplicationServices()` in `ServiceCollectionExtensions.cs` registers the services.
- **Infrastructure**: `AppDbContext` (`DataAccess/`) and `Migrations/`. The context configures the relationships with cascade delete and requires `Description` (max 500) on all three entities. It also overrides both `SaveChanges` and `SaveChangesAsync` to stamp `UpdatedAt` on modified `BaseEntity` entries, so keep any new save path going through those. Repository implementations go in `Repositories/` and are registered through `AddInfrastructureServices()`.
- **Api**: controllers go in `Controllers/`. `Program.cs` registers `AppDbContext` with SQLite using the `DefaultConnection` connection string (`Data Source=smtorders.db`, resolved relative to the working directory). OpenAPI is mapped only in Development. Serilog is configured only here (`AddSerilog` + `UseSerilogRequestLogging` in `Program.cs`, sinks and levels in the `Serilog` section of appsettings, files under `logs/`); the other layers log through `ILogger<T>` only. CORS is configured in `Program.cs` (policy `WebClient`) from `Cors:AllowedOrigins` in appsettings; add the Web app's origin there when its address changes. On startup `Program.cs` applies pending migrations (`Database.Migrate()`), so a fresh clone or container gets its database without `dotnet ef`. Use `SmtOrders.Api.http` for manual requests. `*.db` files are gitignored.
  - **Auth**: JWT bearer. `AuthController` (`POST /api/auth/login`, anonymous) returns a `TokenDto`; the Orders/Boards/Components controllers are `[Authorize]`. There is no users table: `AuthService` (Application) compares the login with the single admin account in `AuthOptions` (`Auth:Username` / `Auth:Password`) and issues the token through `ITokenGenerator` (`JwtTokenGenerator` in `Infrastructure/Auth/`). `Jwt:Issuer/Audience/ExpiryMinutes` are in appsettings; **`Jwt:Key` (32+ chars) is never committed**: set it with `dotnet user-secrets set "Jwt:Key" "..."` in `SmtOrders.Api` (or the `Jwt__Key` env var; compose reads `JWT_KEY`) or the API will not start. `Auth:Username` / `Auth:Password` are required the same way (user-secrets or `Auth__Username` / `Auth__Password`; compose reads `ADMIN_USERNAME` / `ADMIN_PASSWORD`). Login failures log a warning with the username, never the password.
- **Web** (Blazor WASM, MudBlazor): `Pages/` has `Login` (`/login`, `LoginLayout`), `Orders` (`/`), `OrderDetails` (`/orders/{id}`) and `BoardDetails` (`/boards/{id}`); `Components/` holds the add/edit dialogs (`OrderDialog`, `BoardDialog`, `ComponentDialog`) and `ApiComponentBase` (busy flag, error message, `RunAsync`); `Services/` holds `JwtAuthenticationStateProvider` (token in localStorage), `AuthTokenHandler` (adds the bearer header, signs out on 401), `AuthApiClient` (login) and one typed `HttpClient` wrapper per resource (`OrdersApiClient`, `BoardsApiClient`, `ComponentsApiClient`, no interfaces), registered by `AddApiClients()`. The API address comes from `ApiBaseUrl` in `wwwroot/appsettings.json` (in Docker, `docker/40-api-base-url.sh` writes `appsettings.Production.json` from the `API_BASE_URL` env var at container start).

## CI

`.github/workflows/ci.yml` runs on PRs and pushes to `main`: restore, build and test the solution in Release, and build the API and Web images with `docker compose build`. Keep it green; run `dotnet test` locally before pushing.

## Docker

Build context for both images is the repository root (`.dockerignore` is there too).

- **Api** (`SmtOrders.Api/Dockerfile`): multi-stage SDK → `aspnet:10.0`, runs as non-root on port 8080. The connection string is overridden to `/data/smtorders.db`; compose mounts the `smtorders-data` volume at `/data` and `smtorders-logs` at `/app/logs`. A new project referenced by the Api must also be added to the Dockerfile's `COPY` lines.
- **Web** (`SmtOrders.Web/Dockerfile`): the published `wwwroot` is served by nginx (`docker/nginx.conf`, SPA fallback to `index.html`). Blazor WASM runs in the browser, so `API_BASE_URL` must be an address the *browser* can reach, not the compose service name. At container start `docker/40-api-base-url.sh` writes it into `appsettings.Production.json`.
- **CORS**: compose sets `Cors__AllowedOrigins__0` on the Api to the Web origin (`http://localhost:8081`). Change it together with the Web port mapping.
- `wwwroot/appsettings.Production.json` in the repo is only a placeholder; the container overwrites it.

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
