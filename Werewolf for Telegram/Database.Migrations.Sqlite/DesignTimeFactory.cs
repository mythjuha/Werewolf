using Werewolf.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

public sealed class DesignTimeFactory : IDesignTimeDbContextFactory<WWCoreContext>
{
    public WWCoreContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<WWCoreContext>();
        DatabaseConfiguration.Configure(options, DatabaseEngine.Sqlite, "Data Source=werewolf.db;");
        return new WWCoreContext(options.Options);
    }
}
