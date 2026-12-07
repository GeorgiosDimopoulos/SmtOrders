---
name: unit-testing
description: Write or update xUnit unit tests for services in SmtOrders.Application. Use when adding a service method, fixing a bug, or when asked for tests.
---

# Unit testing (SmtOrders)

xUnit + Moq, in `SmtOrders.Tests/` (`Services/` for service tests, `Repositories/` for repository tests).

## Rules

- Unit-test **services** by mocking the repository interface (`Mock<IOrderRepository>`). Don't touch a real database in service tests.
- Test repositories separately, using SQLite in-memory (`Data Source=:memory:`, keep the connection open) rather than the EF InMemory provider, which behaves differently from SQLite.
- Name tests `Method_Scenario_ExpectedResult`, e.g. `GetByIdAsync_OrderMissing_ReturnsNull`.
- Arrange / Act / Assert, with one behavior per test.
- Cover the not-found and invalid-input paths, not only the happy path.
- Don't test EF Core, controllers' plumbing, or trivial property getters.
- A bug fix starts with a failing test that reproduces it.

## Steps

1. Create `<ServiceName>Tests.cs` in `SmtOrders.Tests/Services/`.
2. Build the service with a mocked repository in the constructor.
3. Write the tests for the new or changed behavior.
4. Run them:

```bash
dotnet test
dotnet test --filter "FullyQualifiedName~OrderServiceTests"
```

Moq isn't referenced in `SmtOrders.Tests.csproj` yet. Add it with `dotnet add SmtOrders.Tests package Moq` when the first service test is written.
