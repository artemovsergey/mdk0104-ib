using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Practice10.Configuration;

namespace Practice10.Data;

public class ShopContextFactory : IDesignTimeDbContextFactory<ShopContext>
{
    public ShopContext CreateDbContext(string[] args)
    {
        var environment =
            Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT")
            ?? "Development";
        var configuration = AppConfiguration.Build(AppContext.BaseDirectory, environment);
        var connectionString = AppConfiguration.GetConnectionString(configuration);
        var options = new DbContextOptionsBuilder<ShopContext>()
            .UseSqlite(connectionString)
            .Options;

        return new ShopContext(options);
    }
}
