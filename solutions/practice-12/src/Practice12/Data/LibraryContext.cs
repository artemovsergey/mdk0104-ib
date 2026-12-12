using Microsoft.EntityFrameworkCore;
using Practice12.Models;

namespace Practice12.Data;

public class LibraryContext(DbContextOptions<LibraryContext> options)
    : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var book = modelBuilder.Entity<Book>();
        book.Property(b => b.Title).IsRequired().HasMaxLength(200);
        book.Property(b => b.Author).IsRequired().HasMaxLength(120);
        book.Property(b => b.Isbn).HasMaxLength(20);
        book.HasData(
            new Book
            {
                Id = 1,
                Title = "CLR via C#",
                Author = "Jeffrey Richter",
                Year = 2012,
                Isbn = "978-0735667457",
                AddedAt = new DateTime(2026, 1, 15)
            },
            new Book
            {
                Id = 2,
                Title = "Entity Framework Core in Action",
                Author = "Jon P Smith",
                Year = 2021,
                Isbn = "978-1617298363",
                AddedAt = new DateTime(2026, 1, 16)
            },
            new Book
            {
                Id = 3,
                Title = "ASP.NET Core in Action",
                Author = "Andrew Lock",
                Year = 2023,
                Isbn = "978-1633438620",
                AddedAt = new DateTime(2026, 1, 17)
            },
            new Book
            {
                Id = 4,
                Title = "C# in Depth",
                Author = "Jon Skeet",
                Year = 2019,
                Isbn = "978-1617294532",
                AddedAt = new DateTime(2026, 1, 18)
            },
            new Book
            {
                Id = 5,
                Title = "Pro .NET Memory Management",
                Author = "Konrad Kokosa",
                Year = 2018,
                Isbn = "978-1484240267",
                AddedAt = new DateTime(2026, 1, 19)
            },
            new Book
            {
                Id = 6,
                Title =
                    "Dependency Injection Principles, Practices, and Patterns",
                Author = "Mark Seemann",
                Year = 2019,
                Isbn = "978-1617294730",
                AddedAt = new DateTime(2026, 1, 20)
            },
            new Book
            {
                Id = 7,
                Title = "The C# Programming Language",
                Author = "Anders Hejlsberg",
                Year = 2010,
                Isbn = "978-0321741765",
                AddedAt = new DateTime(2026, 1, 21)
            },
            new Book
            {
                Id = 8,
                Title = "SQL Server Query Performance Tuning",
                Author = "Grant Fritchey",
                Year = 2014,
                Isbn = "978-1430248637",
                AddedAt = new DateTime(2026, 1, 22)
            },
            new Book
            {
                Id = 9,
                Title = "Designing Data-Intensive Applications",
                Author = "Martin Kleppmann",
                Year = 2017,
                Isbn = "978-1449373320",
                AddedAt = new DateTime(2026, 1, 23)
            },
            new Book
            {
                Id = 10,
                Title = "Refactoring",
                Author = "Martin Fowler",
                Year = 2018,
                Isbn = "978-0134757599",
                AddedAt = new DateTime(2026, 1, 24)
            });
    }
}
