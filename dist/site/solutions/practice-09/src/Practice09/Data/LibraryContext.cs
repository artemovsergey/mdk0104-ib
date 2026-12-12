using Microsoft.EntityFrameworkCore;
using Practice09.Models;

namespace Practice09.Data;

public class LibraryContext : DbContext
{
    public LibraryContext(DbContextOptions<LibraryContext> options)
        : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<Author> Authors => Set<Author>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Book>()
            .Property(book => book.Title)
            .HasMaxLength(200)
            .IsRequired();
        model.Entity<Book>()
            .HasIndex(book => book.Title);
    }
}
