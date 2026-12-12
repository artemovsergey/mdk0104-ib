using Microsoft.EntityFrameworkCore;
using Practice10.Models;

namespace Practice10.Tests;

public class RelationshipTests
{
    [Fact]
    public void OrderItem_CascadesFromOrder_AndRestrictsProduct()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();
        var entity = context.Model.FindEntityType(typeof(OrderItem))!;
        var orderFk = entity.GetForeignKeys()
            .Single(key => key.PrincipalEntityType.ClrType == typeof(Order));
        var productFk = entity.GetForeignKeys()
            .Single(key => key.PrincipalEntityType.ClrType == typeof(Product));

        Assert.Equal(DeleteBehavior.Cascade, orderFk.DeleteBehavior);
        Assert.Equal(DeleteBehavior.Restrict, productFk.DeleteBehavior);
    }

    [Fact]
    public void Order_RestrictsCustomerDeletion()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();
        var entity = context.Model.FindEntityType(typeof(Order))!;
        var customerFk = entity.GetForeignKeys()
            .Single(key => key.PrincipalEntityType.ClrType == typeof(Customer));

        Assert.Equal(DeleteBehavior.Restrict, customerFk.DeleteBehavior);
    }
}
