using Microsoft.EntityFrameworkCore;
using Practice10.Models;

namespace Practice10.Data;

public class ShopContext : DbContext
{
    public ShopContext(DbContextOptions<ShopContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("Customers");
            entity.Property(customer => customer.FullName)
                .IsRequired()
                .HasMaxLength(120);
            entity.Property(customer => customer.Email)
                .IsRequired()
                .HasMaxLength(200);
            entity.HasIndex(customer => customer.Email).IsUnique();

            entity.OwnsOne(customer => customer.Address, address =>
            {
                address.Property(item => item.City)
                    .HasColumnName("City")
                    .IsRequired()
                    .HasMaxLength(80);
                address.Property(item => item.Street)
                    .HasColumnName("Street")
                    .IsRequired()
                    .HasMaxLength(160);
                address.Property(item => item.PostalCode)
                    .HasColumnName("PostalCode")
                    .IsRequired()
                    .HasMaxLength(6);
            });
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Products");
            entity.Property(product => product.Sku)
                .IsRequired()
                .HasMaxLength(16);
            entity.HasIndex(product => product.Sku).IsUnique();
            entity.Property(product => product.Title)
                .IsRequired()
                .HasMaxLength(160);
            entity.Property(product => product.Description)
                .HasMaxLength(400);
            entity.Property(product => product.Price)
                .HasPrecision(10, 2);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("Orders");
            entity.Property(order => order.Number)
                .IsRequired()
                .HasMaxLength(20);
            entity.HasIndex(order => order.Number).IsUnique();
            entity.Property(order => order.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();
            entity.Property(order => order.CreatedAt).IsRequired();

            entity.HasOne(order => order.Customer)
                .WithMany(customer => customer.Orders)
                .HasForeignKey(order => order.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.ToTable("OrderItems");
            entity.HasIndex(item => new { item.OrderId, item.ProductId })
                .IsUnique();
            entity.Property(item => item.Quantity).IsRequired();

            entity.HasOne(item => item.Order)
                .WithMany(order => order.Items)
                .HasForeignKey(item => item.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(item => item.Product)
                .WithMany(product => product.OrderItems)
                .HasForeignKey(item => item.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.OwnsOne(item => item.UnitPrice, money =>
            {
                money.Property(value => value.Amount)
                    .HasColumnName("UnitPrice")
                    .HasPrecision(10, 2)
                    .IsRequired();
                money.Property(value => value.Currency)
                    .HasColumnName("Currency")
                    .HasMaxLength(3)
                    .IsRequired();
            });
        });

        Seed(modelBuilder);
    }

    private static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>().HasData(
            new
            {
                Id = 1,
                FullName = "Иванов Иван",
                Email = "ivanov@example.ru"
            },
            new
            {
                Id = 2,
                FullName = "Петрова Анна",
                Email = "petrova@example.ru"
            });

        modelBuilder.Entity<Customer>()
            .OwnsOne(customer => customer.Address)
            .HasData(
                new
                {
                    CustomerId = 1,
                    City = "Ставрополь",
                    Street = "Мира, 10",
                    PostalCode = "355000"
                },
                new
                {
                    CustomerId = 2,
                    City = "Ставрополь",
                    Street = "Ленина, 25",
                    PostalCode = "355017"
                });

        modelBuilder.Entity<Product>().HasData(
            new Product
            {
                Id = 1,
                Sku = "KB-001",
                Title = "Клавиатура",
                Price = 2500m
            },
            new Product
            {
                Id = 2,
                Sku = "MS-002",
                Title = "Мышь",
                Price = 1200m
            },
            new Product
            {
                Id = 3,
                Sku = "MN-003",
                Title = "Монитор",
                Price = 14990m
            });
    }
}
