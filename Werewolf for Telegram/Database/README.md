# EF Core database providers and migrations

`WWCoreContext` supports SQL Server, MySQL, and SQLite. SQL Server remains the default so existing deployments keep their current behavior. Select another provider with the top-level `DatabaseProvider` setting (`SqlServer`, `MySql`, or `Sqlite`) and set `ConnectionStrings:BotConnectionString` to that provider's connection string. Environment variables can use `DatabaseProvider` and `ConnectionStrings__BotConnectionString`.

Examples:

```json
{
  "DatabaseProvider": "Sqlite",
  "ConnectionStrings": {
	"BotConnectionString": "Data Source=werewolf.db"
  }
}
```

```json
{
  "DatabaseProvider": "MySql",
  "ConnectionStrings": {
	"BotConnectionString": "Server=localhost;Database=werewolf;User=werewolf;Password=change-me"
  }
}
```

Migrations are kept in separate projects because EF Core migrations are provider-specific:

- `Database.Migrations.SqlServer`
- `Database.Migrations.MySql`
- `Database.Migrations.Sqlite`

The `InitialCreate` migration in each project creates a new database schema from the current EF model. The subsequent `SeedKillMethods` migration adds the default KillMethod rows (IDs 1–23). Running `database update` applies both migrations. To apply them, use the matching provider project and pass that database's connection string explicitly:

```powershell
dotnet ef database update --project "Werewolf for Telegram/Database.Migrations.SqlServer/Database.Migrations.SqlServer.csproj" --startup-project "Werewolf for Telegram/Database.Migrations.SqlServer/Database.Migrations.SqlServer.csproj" --context WWCoreContext --connection "<SQL Server connection string>"
dotnet ef database update --project "Werewolf for Telegram/Database.Migrations.MySql/Database.Migrations.MySql.csproj" --startup-project "Werewolf for Telegram/Database.Migrations.MySql/Database.Migrations.MySql.csproj" --context WWCoreContext --connection "<MySQL connection string>"
dotnet ef database update --project "Werewolf for Telegram/Database.Migrations.Sqlite/Database.Migrations.Sqlite.csproj" --startup-project "Werewolf for Telegram/Database.Migrations.Sqlite/Database.Migrations.Sqlite.csproj" --context WWCoreContext --connection "Data Source=<path to database file>"
```

To add a migration, replace `database update` with `migrations add <MigrationName>` and remove `--connection`; run it against the matching provider project. Apply it only to databases using that provider. Do not apply these initial migrations to the existing SQL Server deployment: that database is created and maintained by the legacy `werewolf.sql` script, and no baseline migration for it has been created.

WerewolfControl checks for pending EF Core migrations during startup and applies them before starting the bot. This is intended for new databases and databases already managed by these EF Core migrations. If the database contains tables but has no EF Core migration history, startup refuses to apply the initial migration; create and verify a baseline migration before enabling automatic migration for that existing schema.

The initial migrations create EF entity tables only; they do not install views or stored procedures from `werewolf.sql`. The EF Core model and migrations cover relational entity CRUD. Existing stored-procedure methods in `WWCoreContext` remain SQL Server-specific; their statistics/admin features are not available with MySQL or SQLite yet.
