using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Practice10.Data;

namespace Practice10.Tests;

public class LoggingTests
{
    [Fact]
    public void Query_IsLogged_WithoutSensitiveValues()
    {
        using var database = new TestDatabase();
        using (var setup = database.CreateContext())
        {
        }

        using var writer = new StringWriter();
        var options = new DbContextOptionsBuilder<ShopContext>()
            .UseSqlite($"Data Source={database.Path}")
            .LogTo(writer.WriteLine, LogLevel.Information)
            .EnableDetailedErrors()
            .Options;
        using var context = new ShopContext(options);
        var sku = "KB-001";

        _ = context.Products.FirstOrDefault(item => item.Sku == sku);

        var log = writer.ToString();
        Assert.Contains("Executed DbCommand", log);
        Assert.Contains("@sku='?'", log);
        Assert.DoesNotContain("KB-001", log);
    }
}
