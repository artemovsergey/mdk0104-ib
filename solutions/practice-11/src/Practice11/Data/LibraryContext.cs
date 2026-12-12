using Microsoft.EntityFrameworkCore;
using Practice11.Models;

namespace Practice11.Data;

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
            });
    }
}
