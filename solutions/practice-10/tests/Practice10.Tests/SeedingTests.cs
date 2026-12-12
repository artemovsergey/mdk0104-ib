using Microsoft.EntityFrameworkCore;
using Practice10.Models;

namespace Practice10.Tests;

public class SeedingTests
{
    [Fact]
    public void SeededCatalog_IsCreated()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();

        Assert.Equal(2, context.Customers.Count());
        Assert.Equal(3, context.Products.Count());

        var customer = context.Customers
            .Single(item => item.Email == "ivanov@example.ru");
        Assert.Equal("Ставрополь", customer.Address.City);
    }

    [Fact]
    public void SeededOrder_KeepsEnumAndOwnedValues()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();
        var order = new Order
        {
            Number = "ORD-001",
            CreatedAt = new DateTimeOffset(2026, 9, 1, 10, 0, 0, TimeSpan.Zero),
            Status = OrderStatus.Paid,
            CustomerId = 1,
            Items =
            {
                new OrderItem
                {
                    ProductId = 1,
                    Quantity = 2,
                    UnitPrice = new Money { Amount = 2500m, Currency = "RUB" }
                }
            }
        };
        context.Orders.Add(order);
        context.SaveChanges();
        context.ChangeTracker.Clear();

        var saved = context.Orders
            .Include(item => item.Items)
            .Single(item => item.Number == "ORD-001");

        Assert.Equal(OrderStatus.Paid, saved.Status);
        Assert.Equal(2500m, saved.Items[0].UnitPrice.Amount);
        Assert.Equal("RUB", saved.Items[0].UnitPrice.Currency);
    }
}
