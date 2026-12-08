---
name: dotnet-development
description: Use when writing or modifying C# code in SmtOrders (services, controllers, DTOs, DI registration, logging, error handling), or when asked about code style and conventions.
---

# .NET development (SmtOrders)

Targets .NET 10. For which project a type belongs in, see the `clean-architecture` skill.

## Rules

- File-scoped namespaces; nullable reference types stay enabled. Don't suppress warnings with `!` unless EF requires it (navigation properties).
- Async all the way: methods that hit the database are `async Task<T>`, named `...Async`, and accept a `CancellationToken ct = default`. Never use `.Result` or `.Wait()`.
- DTOs are `record`s. Entities are classes.
- Constructor injection only. Register services through `AddApplicationServices()` / `AddInfrastructureServices()`, not in `Program.cs`.
- Controllers: `[ApiController]`, thin, return `ActionResult<TDto>`. Missing resource → `NotFound()`, invalid input → `BadRequest()` / validation problem, create → `CreatedAtAction`.
- Validate request DTOs with data annotations. Don't add FluentValidation without asking.
- Logging uses Serilog through `ILogger<T>` with structured templates (`"Order {OrderId} created"`), never string interpolation. Don't log whole entities.
- Don't swallow exceptions. Let unexpected ones reach the global handler instead of try/catch in controllers.
- Prefer built-in .NET features over new NuGet packages. Ask before adding a package.

## Steps

1. Build with `dotnet build SmtOrders.slnx` and make sure there are no new warnings.
2. Run `dotnet test`.
3. Commit with Conventional Commits (`feat:`, `fix:`, `chore:`, `test:`, `docs:`), on a feature branch, never directly on `main`.
