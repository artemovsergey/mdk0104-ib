using Practice10.Models;

namespace Practice10.Tests;

public class ModelTests
{
    [Fact]
    public void Customer_Email_IsRequired_AndUnique()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();
        var entity = context.Model.FindEntityType(typeof(Customer))!;
        var email = entity.FindProperty(nameof(Customer.Email))!;

        Assert.False(email.IsNullable);
        Assert.Equal(200, email.GetMaxLength());
        Assert.Contains(
            entity.GetIndexes(),
            index => index.IsUnique
                && index.Properties.Count == 1
                && index.Properties[0].Name == nameof(Customer.Email));
    }

    [Fact]
    public void Product_Sku_IsUnique()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();
        var entity = context.Model.FindEntityType(typeof(Product))!;
        var sku = entity.FindProperty(nameof(Product.Sku))!;

        Assert.False(sku.IsNullable);
        Assert.Equal(16, sku.GetMaxLength());
        Assert.Contains(
            entity.GetIndexes(),
            index => index.IsUnique
                && index.Properties[0].Name == nameof(Product.Sku));
    }

    [Fact]
    public void Order_Number_IsUnique()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();
        var entity = context.Model.FindEntityType(typeof(Order))!;

        Assert.Contains(
            entity.GetIndexes(),
            index => index.IsUnique
                && index.Properties[0].Name == nameof(Order.Number));
    }
}
