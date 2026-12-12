using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Practice09.Data;
using Practice09.Models;

namespace Practice09.Tests;

public class MigrationTests
{
    [Fact]
    public void Migrate_AppliesBothMigrations()
    {
        using TestDatabase db = new();
        using LibraryContext context = db.CreateContext();

        context.Database.Migrate();

        List<string> applied = context.Database
            .GetAppliedMigrations()
            .ToList();
        Assert.Equal(2, applied.Count);
        Assert.Contains(applied, id => id.EndsWith("_InitialCreate"));
        Assert.Contains(applied, id => id.EndsWith("_AddIsbn"));
    }

    [Fact]
    public void Migrate_AddsIsbnColumn()
    {
        using TestDatabase db = new();
        using LibraryContext context = db.CreateContext();

        context.Database.Migrate();

        List<string> columns = db.ColumnNames("Books");
        Assert.Contains("Id", columns);
        Assert.Contains("Title", columns);
        Assert.Contains("Year", columns);
        Assert.Contains("Isbn", columns);
    }

    [Fact]
    public void AddIsbn_KeepsExistingRows()
    {
        using TestDatabase db = new();
        using LibraryContext context = db.CreateContext();
        string first = context.Database.GetMigrations().First();
        context.GetService<IMigrator>().Migrate(first);
        db.Execute(
            "INSERT INTO Authors (Name) VALUES ('Толстой');");
        db.Execute(
            "INSERT INTO Books (Title, Year, AuthorId) " +
            "VALUES ('Война и мир', 1869, 1);");

        context.Database.Migrate();

        using LibraryContext after = db.CreateContext();
        Book book = Assert.Single(after.Books);
        Assert.Equal("Война и мир", book.Title);
        Assert.Null(book.Isbn);
    }
}
