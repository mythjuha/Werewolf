using Werewolf.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

public sealed class DesignTimeFactory : IDesignTimeDbContextFactory<WWCoreContext>
{
    public WWCoreContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<WWCoreContext>();
        DatabaseConfiguration.Configure(options, DatabaseEngine.SqlServer, "Server=localhost;Database=Werewolf;Integrated Security=True;TrustServerCertificate=True;");
        return new WWCoreContext(options.Options);
    }
}
