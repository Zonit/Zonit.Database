# Zonit.Database 11.0.0-preview.5

**Zonit.Extensions.Databases is now Zonit.Database.** This preview renames the packages, namespaces and telemetry.
The API is the same as in 11.0.0-preview.4. It targets `net11.0` and EF Core 11 and needs Zonit.Extensions
11.0.0-preview.1 or later.

| Package | Was |
|---|---|
| `Zonit.Database.Abstractions` | `Zonit.Extensions.Databases.Abstractions` |
| `Zonit.Database` | `Zonit.Extensions.Databases` |
| `Zonit.Database.SqlServer` | `Zonit.Extensions.Databases.SqlServer` |
| `Zonit.Database.PostgreSql` | `Zonit.Extensions.Databases.PostgreSql` |
| `Zonit.Database.Testing` | `Zonit.Extensions.Databases.Testing` |

The old packages end with 11.0.0-preview.4 and the 1.1.x line. The repository is now
[Zonit/Zonit.Database](https://github.com/Zonit/Zonit.Database); the old address redirects.

## What changes for you

- **Namespaces** follow the package names, for example `Zonit.Database.SqlServer`. These stay where they were:
  - the registration methods and their options (`AddDbSqlServer`, `AddDbPostgreSql`, `MigrationMode`, …), in
    `Zonit.Extensions`;
  - the model-builder methods (`SetPrefix`, …), in `Microsoft.EntityFrameworkCore`.
- **Telemetry:**
  - the meter and the `ActivitySource` are `Zonit.Database`;
  - the instruments are `zonit.database.migration.duration` and `zonit.database.applied_migrations` (were
    `zonit.databases.*`);
  - log categories start with `Zonit.Database`.

  Update `AddMeter`/`AddSource`, and any dashboard, alert or logging filter that names the old scope, instruments or
  categories. The span name and the log event ids are unchanged.
- **AI-assistant docs** install to `.zonit/database/`, as the `zonit-database` skill, `zonit-database*` Cursor rules
  and Copilot instructions, and `ZONIT:database` blocks. A local build removes what the old packages installed and
  puts the new block where the old one was. The `ZonitDb*` MSBuild properties are unchanged.

## How to upgrade

From preview.4, apply
[From Zonit.Extensions.Databases to Zonit.Database](https://github.com/Zonit/Zonit.Database/blob/v11.0.0-preview.5/Instruction/core/upgrading.md#from-zonitextensionsdatabases-to-zonitdatabase).
Two commands rename the package references, then the names in code and configuration. From an earlier preview or
from 1.1.x, apply the sections that section names first.

What each preview changed is in
[`changelog.md`](https://github.com/Zonit/Zonit.Database/blob/v11.0.0-preview.5/Instruction/core/changelog.md).
