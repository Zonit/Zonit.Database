# Zonit.Database 11.0.0

The first stable release of the 11.0 line, and the first under the name **Zonit.Database**. Upgrading from
**Zonit.Extensions.Databases 1.1.x** or from an **11.0 preview**. It ships with the other Zonit 11.0 libraries, so
upgrade them together.

11.0 targets `net11.0` and EF Core 11 only. The 1.1.x line stays on `net8.0`–`net10.0` under the old package names.
Read [Breaking changes](#breaking-changes) first: some of them still compile and only change what the code does.

---

## Packages

| Package | Up to 11.0.0-preview.4 and in 1.1.x | What it is |
|---|---|---|
| `Zonit.Database.Abstractions` | `Zonit.Extensions.Databases.Abstractions` | Repository and query interfaces for your Domain projects |
| `Zonit.Database` | `Zonit.Extensions.Databases` | The EF Core layer both providers share |
| `Zonit.Database.SqlServer` | `Zonit.Extensions.Databases.SqlServer` | SQL Server |
| `Zonit.Database.PostgreSql` | `Zonit.Extensions.Databases.PostgreSql` (11.0 previews only) | PostgreSQL, new in 11.0 |
| `Zonit.Database.Testing` | `Zonit.Extensions.Databases.Testing` (11.0 previews only) | `TestDatabase<TContext>` for your own tests, new in 11.0 |

The repository is now [Zonit/Zonit.Database](https://github.com/Zonit/Zonit.Database). The old address redirects there.

---

## Highlights since 1.1.x

- **PostgreSQL.** `AddDbPostgreSql` uses the same repositories, queries and startup migrations as SQL Server.
- **Pages.** `ToPageAsync(number, size)` and `ToLastPageAsync(size)` on an ordered query return `Page<T>`: the rows
  and the counts. A page that skips rows first reads only the primary keys, then loads those rows. In one
  measurement (500,000 filtered rows, SQL Server LocalDB, a covering index) the middle page went from about 450 ms to
  70 ms, count included.
- **Testing helper.** `Zonit.Database.Testing` runs your own `DbContext` and repositories on SQLite in memory or on a
  real server.
- **Explicit soft delete.** `DeleteAsync` always removes the row. `SoftDeleteAsync`/`SoftDeleteRangeAsync` mark an
  `ISoftDeletable` row as deleted, and they do not compile for other entities. A named EF Core query filter hides
  soft-deleted rows; use `WithDeleted()` or `OnlyDeleted()` per query.
- **Lists are never `null`.** `ToListAsync` (with entity, DTO and selector forms) returns an empty list when nothing
  matches.
- **Extension properties on related entities.** `.Extension(navigation, property)` also fills included entities, and
  each provider is called once per read with the distinct ids (`InitializeManyAsync`).
- **Split queries only when needed.** Only queries that load a collection are split. `AsSingleQuery()` and
  `AsSplitQuery()` override this per query.
- **Smaller writes.** Edits write only the columns that changed, and `UpdateAsync(entity)`/`DeleteAsync(entity)` no
  longer attach the graph you loaded.
- **Connections and migrations.** `Database:Contexts:{Name}` gives a context its own connection. Startup migrations
  of different databases run in parallel (`Gated`, `Blocking` or `Background` mode), and they emit a meter, a trace
  per context and log event ids.
- **Value objects.** Columns are mapped by convention in `ConfigureConventions`, now including `Percent`, `Slug` and
  `UserAgent`. Stored values read through `FromStorage`, so data written by 1.1.x reads back unchanged.
- **Trimming annotations.** The library's own code has no unannotated trimming or AOT warning. The entry points that
  need EF Core's dynamic features say so.
- **AI-assistant docs.** A build installs guides for Claude, Cursor and Copilot into your repository (in
  `.zonit/database/` and the `zonit-database` skill). It replaces anything the old packages installed under the old
  names. The `ZonitDb*` MSBuild properties turn it off or move it.

---

## Breaking changes

### The name

- Package ids and namespaces: `Zonit.Extensions.Databases…` is `Zonit.Database…`. The registration methods and their
  options (`AddDbSqlServer`, `AddDbPostgreSql`, `AddDbMigration`, `MigrationMode`, …) stay in `Zonit.Extensions`.
  `SetPrefix` and the other model-builder methods stay in `Microsoft.EntityFrameworkCore`.
- Telemetry: the meter and the `ActivitySource` are `Zonit.Database`, and the instruments are
  `zonit.database.migration.duration` and `zonit.database.applied_migrations`. If you followed an 11.0 preview, change
  `AddMeter`/`AddSource` and any dashboard that filters on the scope or instrument names; in those previews they were
  `Zonit.Extensions.Databases` (`Zonit.Extensions.Databases.SqlServer` in preview.1) and `zonit.databases.*`. The
  span name and log event ids are unchanged. 1.1.x had no meter.

### From 1.1.x: compile errors

The new name of a renamed method is in its `CS0619` error message. Removed types and parameters simply do not compile.

| 1.1.x | 11.0 |
|---|---|
| `GetListAsync()`, `GetListAsync<TDto>()`, `SelectAsync(x => …)` | `ToListAsync()`, `ToListAsync<TDto>()`, `ToListAsync(x => …)` |
| `GetAsync()`, `GetFirstAsync()` | `FirstOrDefaultAsync()` |
| `DeleteAsync(x, forceDelete: true)` | `DeleteAsync(x)` |
| `UpdateRangeAsync(…)` returning `int?` | returns `int`, 0 when nothing changed |
| `modelBuilder.UseZonitValueObjects()` | nothing on `DatabaseContextBase`, or `configurationBuilder.UseZonitValueObjectConventions()` |
| `MigrationOptions.UseBackgroundMigration` | `Mode = MigrationMode.Background` / `Blocking` |
| `AddDbMigrationSqlServer<T>(bool)` | `AddDbMigration<T>(MigrationMode)` |
| `Context<TContext>`, `IContext<TContext>`, `ContextBase`, `RepositoryAttribute` | removed: use the repository |

### From 1.1.x: compiles, behaves differently

| Change | What to do |
|---|---|
| `DeleteAsync(x)` removes the row, also of an `ISoftDeletable` entity | `SoftDeleteAsync(x)` where the row must stay |
| Soft-deleted rows are hidden from reads and `GetByIdAsync` | `WithDeleted()` where they are needed |
| `UpdateAsync(entity)`/`DeleteAsync(entity)` write only the given row | save children through their own repository |
| `.Extension(…)` throws when no `IDatabaseExtension<T>` or `{Property}Id` exists | register the provider or fix the property |
| An `X` + `XId` pair whose `X` the app maps is a navigation | add the migration, or `[NotMapped]` |
| Your `HasMaxLength`/`HasPrecision` on a value-object property applies | check the next migration |
| Startup migrations are `Gated` by default (since 1.1.4) | `Mode = MigrationMode.Background` for the old behaviour |
| EF Core 11 defaults to SQL Server compatibility level 160 | set `Database:CompatibilityLevel` on SQL Server 2019 |
| Bulk operations honour `OrderBy`/`Skip`/`Take` (since 1.1.5) | check bulk updates and deletes on ordered or paged queries |

### From an 11.0 preview

preview.4 renamed or removed several preview APIs. Examples: `MigrationOptions` became `ContextMigrationOptions`,
`RestoreAsync` became an extension for `ISoftDeletable`, and `AddDbMigrationSqlServer` was removed. preview.5 renamed
the packages. Nothing else changed in the API.

---

## How to upgrade

The steps are in [`upgrading.md`](https://github.com/Zonit/Zonit.Database/blob/v11.0.0/Instruction/core/upgrading.md).
Each change there comes with its compiler error and a search or replace command:

- **From 1.1.x:** apply
  [From 1.1.x](https://github.com/Zonit/Zonit.Database/blob/v11.0.0/Instruction/core/upgrading.md#from-11x) together
  with
  [From Zonit.Extensions.Databases to Zonit.Database](https://github.com/Zonit/Zonit.Database/blob/v11.0.0/Instruction/core/upgrading.md#from-zonitextensionsdatabases-to-zonitdatabase).
  Then read the EF Core 11
  [breaking changes](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-11.0/breaking-changes) for your own
  code.
- **From preview.1 to preview.3:** apply
  [From 11.0.0-preview.1 to preview.4](https://github.com/Zonit/Zonit.Database/blob/v11.0.0/Instruction/core/upgrading.md#from-1100-preview1-to-preview4),
  then the rename section.
- **From preview.4:** apply only the rename section. It changes the package references, then the names in code and
  configuration, with two commands.

Then build once locally: the build moves the AI-assistant docs to their new names.

What each preview added is in
[`changelog.md`](https://github.com/Zonit/Zonit.Database/blob/v11.0.0/Instruction/core/changelog.md).
