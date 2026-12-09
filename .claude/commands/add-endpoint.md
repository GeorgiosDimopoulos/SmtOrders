---
description: Add one endpoint to an existing controller (service method, DTOs, action, test, .http sample)
argument-hint: <Controller> <HTTP verb> <route> <what it does>
---

Add this endpoint to an existing controller: $ARGUMENTS

If the user is asking for a whole new entity, stop and suggest `/new-entity` instead.

Read the `clean-architecture` and `dotnet-development` skills first, then follow the existing pattern in the target controller and its service.

1. **Application**: add the method to the service interface and implementation. Put business logic here, log through `ILogger<T>`, and return `null`/`false` for a missing entity. Add DTOs (with data-annotation validation) and mapping extensions only if the existing ones don't fit. If it needs a new query, add it to the repository interface in Application and implement it in Infrastructure with `AsNoTracking()` for reads.
2. **Api**: add a thin action. Take a `CancellationToken`, return DTOs and never entities, and use `NotFound()` / `BadRequest()` / `CreatedAtAction` as in the neighbouring actions.
3. **Tests**: add tests to the matching file in `SmtOrders.Tests/Services/`: the happy path and the not-found or invalid path.
4. **Docs**: add a sample request to `SmtOrders.Api/SmtOrders.Api.http`.
5. Run `dotnet build SmtOrders.slnx` and `dotnet test`, and fix failures.

Do not change the database model. If the endpoint needs it, stop and say so. Do not commit. Finish with the list of files changed.
