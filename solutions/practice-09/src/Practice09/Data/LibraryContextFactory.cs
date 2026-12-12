using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Practice09.Data;

public sealed class LibraryContextFactory
    : IDesignTimeDbContextFactory<LibraryContext>
{
    public LibraryContext CreateDbContext(string[] args)
    {
        DbContextOptionsBuilder<LibraryContext> builder = new();
        builder.UseSqlite("Data Source=library.db");
        return new LibraryContext(builder.Options);
    }
}
