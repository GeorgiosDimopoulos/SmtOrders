---
description: Scaffold a new entity end to end (Domain → EF → Application → Api → tests)
argument-hint: <EntityName> [parent entity and properties, e.g. "Supplier: Name string, Email string"]
---

Add a new entity: $ARGUMENTS

Read the `clean-architecture`, `ef-core`, `dotnet-development` and `unit-testing` skills first, then use `Board` (entity, DTOs, mappings, repository, service, controller, tests) as the reference implementation. Keep the same style and folder layout.

1. **Domain**: add `Entities/<Name>.cs` deriving from `BaseEntity`, with navigation properties for any parent or child.
2. **Infrastructure**: add a `DbSet` and fluent configuration in `AppDbContext` (required `Description`-style fields get `IsRequired()` and `HasMaxLength`; decide the delete behavior explicitly). Add a repository only if the entity needs queries beyond `IRepository<T>`; register it in `AddInfrastructureServices()`.
3. **Migration**: `dotnet ef migrations add Add<Name>` (see `ef-core` for the project flags). Review the generated file but never hand-edit it.
4. **Application**: DTOs in `DTOs/<Name>Dtos.cs` (response, create and update records with data-annotation validation), `Mappings/<Name>Mappings.cs` (`ToDto`, `ToEntity`, `UpdateEntity`), `I<Name>Service`, `<Name>Service` (log via `ILogger<T>`, return `null`/`false` for missing), and register it in `AddApplicationServices()`.
5. **Api**: `<Name>sController` with GetAll, GetById, Create, Update and Delete, matching `BoardsController`. Add sample requests to `SmtOrders.Api.http`.
6. **Tests**: `SmtOrders.Tests/Services/<Name>ServiceTests.cs` covering the happy path and the not-found paths.
7. Run `dotnet build SmtOrders.slnx` and `dotnet test`, and fix failures.

Do not touch `SmtOrders.Web` unless asked. Do not commit. Finish with a short list of files created or changed and any decisions you made (e.g. delete behavior).
