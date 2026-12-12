using Microsoft.EntityFrameworkCore;
using Practice10.Models;

namespace Practice10.Tests;

public class ConversionTests
{
    [Fact]
    public void OrderStatus_IsStoredAsText()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();
        var status = context.Model.FindEntityType(typeof(Order))!
            .FindProperty(nameof(Order.Status))!;

        Assert.Equal(typeof(string), status.GetProviderClrType());
        Assert.Equal(20, status.GetMaxLength());
    }

    [Fact]
    public void UnitPrice_IsOwnedType_WithColumnNames()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();
        var navigation = context.Model.FindEntityType(typeof(OrderItem))!
            .FindNavigation(nameof(OrderItem.UnitPrice))!;
        var owned = navigation.TargetEntityType;

        Assert.Equal(
            "UnitPrice",
            owned.FindProperty(nameof(Money.Amount))!.GetColumnName());
        Assert.Equal(
            "Currency",
            owned.FindProperty(nameof(Money.Currency))!.GetColumnName());
    }

    [Fact]
    public void Address_IsOwnedType_WithColumnNames()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();
        var navigation = context.Model.FindEntityType(typeof(Customer))!
            .FindNavigation(nameof(Customer.Address))!;
        var owned = navigation.TargetEntityType;

        Assert.Equal(
            "City",
            owned.FindProperty(nameof(Address.City))!.GetColumnName());
        Assert.Equal(
            "PostalCode",
            owned.FindProperty(nameof(Address.PostalCode))!.GetColumnName());
    }
}
