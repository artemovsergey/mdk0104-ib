using Microsoft.EntityFrameworkCore;

partial class LibraryContext
{
    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Book>()
            .Property(book => book.Title)
            .HasMaxLength(200)
            .IsRequired();
        model.Entity<Book>()
            .HasIndex(book => book.Title)
            .IsUnique();
    }
}
