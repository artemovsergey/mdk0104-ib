using Microsoft.EntityFrameworkCore;
using Practice10.Models;

namespace Practice10.Tests;

public class MigrationTests
{
    [Fact]
    public void Migrations_Apply_AndKeepSeedData()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext(ensureCreated: false);

        context.Database.Migrate();

        Assert.Equal(2, context.Customers.Count());
        Assert.Equal(3, context.Products.Count());

        var product = context.Products.Single(item => item.Sku == "KB-001");
        Assert.Equal("Клавиатура", product.Title);
        Assert.Null(product.Description);
    }
}
