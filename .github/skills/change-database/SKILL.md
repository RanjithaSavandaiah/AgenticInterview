---
name: change-database
description: Change the database schema safely for SQLite and PostgreSQL. Use when entities, value objects or EF Core configurations change.
---

# Change the database

SQLite is used for development, PostgreSQL in production. Each has its own migrations.

1. Change the entity and `EntityConfigurations.cs`. Add an index for every new filter or sort order.
2. Create both migrations from the repository root (PowerShell):

   ```powershell
   $env:AI__Mode = "Offline"
   dotnet ef migrations add <Name> --context ApplicationDbContext --project src/AgenticInterview.Infrastructure --startup-project src/AgenticInterview.Api -o Persistence/Migrations

   $env:Database__Provider = "Postgres"; $env:ConnectionStrings__DefaultConnection = "Host=localhost"
   dotnet ef migrations add <Name> --context PostgresDbContext --project src/AgenticInterview.Infrastructure --startup-project src/AgenticInterview.Api -o Persistence/Migrations/Postgres
   ```

3. **Read the generated code.** EF Core fills new required columns of existing rows with `""` or `0`. An enum stored as text
   cannot be read from `""`, so replace `defaultValue` with a valid name in both files.
4. Never edit a migration that has been deployed. Add another one.
5. Extend `PersistenceTests.cs`. The same tests run on both databases.
