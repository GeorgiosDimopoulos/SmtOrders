---
name: clean-architecture
description: Use when adding or moving code across layers in SmtOrders (entities, DTOs, services, repository interfaces/implementations, controllers, DI registration), or when unsure which project a type belongs in.
---

# Clean Architecture (SmtOrders)

We use a **light** Clean Architecture: the dependency rule and layer separation, without the ceremony (no CQRS, MediatR or AutoMapper).

## Dependency rule

Dependencies point inward only:

```
Api ──► Application ──► Domain
 │           ▲
 └─► Infrastructure
```

| Layer | Contains | May reference |
|---|---|---|
| **Domain** | Entities (`Order`, `Board`, `Component`, `BaseEntity`) | nothing |
| **Application** | Repository/service interfaces, services, DTOs, mapping extensions, `AddApplicationServices()` | Domain |
| **Infrastructure** | `AppDbContext`, migrations, repository implementations, `AddInfrastructureServices()` | Application (Domain comes transitively) |
| **Api** | Controllers, `Program.cs` (composition root) | Application, Infrastructure (only to call `AddInfrastructureServices()`) |
| **Web** (Blazor WASM) | Pages, components, typed API clients | Application, **for the DTOs only** (shared request/response shapes and validation attributes). Never use Application services or interfaces; talk to the Api over HTTP. |

Never add a reference that points outward (e.g. Application → Infrastructure, Domain → anything).

## Where things go

- **Repository and service interfaces** → `Application/Interfaces/`. Service implementations → `Application/Services/`.
- **Repository implementations** → `Infrastructure/Repositories/`. `AppDbContext` stays in `Infrastructure/DataAccess/`.
- **DTOs** → `Application/DTOs/` (records). Controllers return and accept DTOs, never entities.
- **Mapping** → manual `ToDto()` / `ToEntity()` extension methods next to the DTOs.
- **Business logic** → Application services (`OrderService`), not controllers and not repositories.
- **EF-specific code** (`DbContext`, `Include`, `AsNoTracking`, migrations) → Infrastructure only. Application must not reference EF Core packages.
- **Aggregate root**: `Order` owns `Board`s, which own `Component`s. Expose one `IOrderRepository`, not one per entity, until a real need appears.

## Steps for a new feature

1. Domain: add or change the entity (and its EF configuration in Infrastructure if needed).
2. Application: define the DTOs, the repository interface method, and the service method with its mapping.
3. Infrastructure: implement the repository method; add a migration if the model changed.
4. Api: add a thin controller action that calls the service and maps results to status codes (404 for missing, 400 for invalid input).
5. Register new services in `AddApplicationServices()` / `AddInfrastructureServices()`, never directly in `Program.cs`.
6. Add unit tests for the service (see the `unit-testing` skill).

## Don'ts

- Don't return entities from controllers (causes `Order ↔ Board` serialization cycles and leaks the schema).
- Don't inject `AppDbContext` into controllers or Application services.
- Don't put business rules in controllers.
- Don't introduce MediatR, AutoMapper or CQRS without asking first.
