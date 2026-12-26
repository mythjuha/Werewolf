using System;
using Microsoft.EntityFrameworkCore;

namespace Werewolf.Database;

public enum DatabaseEngine
{
    SqlServer,
    MySql,
    Sqlite
}

public static class DatabaseConfiguration
{
    public static DatabaseEngine ParseEngine(string? providerName) => providerName?.Trim().ToLowerInvariant() switch
    {
        null or "" or "sqlserver" or "mssql" => DatabaseEngine.SqlServer,
        "mysql" => DatabaseEngine.MySql,
        "sqlite" => DatabaseEngine.Sqlite,
        _ => throw new ArgumentException($"Unsupported database provider '{providerName}'. Use SqlServer, MySql, or Sqlite.", nameof(providerName))
    };

    public static void Configure(DbContextOptionsBuilder optionsBuilder, DatabaseEngine engine, string connectionString, string? migrationsAssembly = null)
    {
        ArgumentNullException.ThrowIfNull(optionsBuilder);
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        var assemblyName = migrationsAssembly ?? MigrationsAssembly(engine);

        switch (engine)
        {
            case DatabaseEngine.SqlServer:
                optionsBuilder.UseSqlServer(connectionString, options => options.MigrationsAssembly(assemblyName));
                break;
            case DatabaseEngine.MySql:
                optionsBuilder.UseMySQL(connectionString, options => options.MigrationsAssembly(assemblyName));
                break;
            case DatabaseEngine.Sqlite:
                optionsBuilder.UseSqlite(connectionString, options => options.MigrationsAssembly(assemblyName));
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(engine), engine, "Unsupported database provider.");
        }
    }

    public static string MigrationsAssembly(DatabaseEngine engine) => engine switch
    {
        DatabaseEngine.SqlServer => "Database.Migrations.SqlServer",
        DatabaseEngine.MySql => "Database.Migrations.MySql",
        DatabaseEngine.Sqlite => "Database.Migrations.Sqlite",
        _ => throw new ArgumentOutOfRangeException(nameof(engine), engine, "Unsupported database provider.")
    };
}
