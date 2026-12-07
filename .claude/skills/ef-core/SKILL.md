---
name: ef-core
description: Use when changing entities, AppDbContext, EF configuration, migrations, or database queries in SmtOrders.Infrastructure.
---

# Entity Framework Core (SmtOrders)

SQLite, EF Core 10. `AppDbContext` lives in `Infrastructure/DataAccess/`, migrations in `Infrastructure/Migrations/`.

## Rules

- All EF code stays in Infrastructure. Application and Domain must not reference EF packages.
- Configure the model in `OnModelCreating` (fluent API), not with attributes on entities. Entities stay plain.
- Every entity derives from `BaseEntity`. `UpdatedAt` is stamped in the `SaveChanges` / `SaveChangesAsync` overrides, so keep every save path going through them. Don't use `ExecuteUpdate` / `ExecuteDelete` on tracked entities without setting `UpdatedAt` yourself.
- Reads that don't modify data use `AsNoTracking()`. Load child collections explicitly with `Include`.
- Relationships `Order → Board → Component` cascade on delete. Think about that before adding any new delete endpoint.
- Never edit a generated migration or the model snapshot by hand. If a migration is wrong and unapplied, remove it and regenerate.
- Never commit the `.db` file (gitignored).

## Steps

Change the model, then add a migration. The startup project is the Api, because it holds the connection string:

```bash
dotnet ef migrations add <PascalCaseName> --project SmtOrders.Infrastructure --startup-project SmtOrders.Api
dotnet ef database update --project SmtOrders.Infrastructure --startup-project SmtOrders.Api
```

Remove the last unapplied migration:

```bash
dotnet ef migrations remove --project SmtOrders.Infrastructure --startup-project SmtOrders.Api
```

Review the generated migration before committing it. Commit the migration, its `.Designer.cs` and the snapshot together.
