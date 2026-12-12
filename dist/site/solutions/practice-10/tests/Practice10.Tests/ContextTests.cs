using Microsoft.EntityFrameworkCore;
using Practice10.Data;

namespace Practice10.Tests;

public class ContextTests
{
    [Fact]
    public void Context_IsBuiltFromOptions()
    {
        var options = new DbContextOptionsBuilder<ShopContext>()
            .UseSqlite("Data Source=:memory:")
            .Options;

        using var context = new ShopContext(options);

        Assert.True(context.Database.IsSqlite());
        Assert.Equal("Data Source=:memory:", context.Database.GetConnectionString());
    }
}
