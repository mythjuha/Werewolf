using Werewolf.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

public sealed class DesignTimeFactory : IDesignTimeDbContextFactory<WWCoreContext>
{
    public WWCoreContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<WWCoreContext>();
        DatabaseConfiguration.Configure(options, DatabaseEngine.MySql, "Server=localhost;Database=werewolf;User=root;Password=design-time;");
        return new WWCoreContext(options.Options);
    }
}
