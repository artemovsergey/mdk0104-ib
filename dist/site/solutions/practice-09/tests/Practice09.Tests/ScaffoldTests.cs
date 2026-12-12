using Microsoft.EntityFrameworkCore;
using Practice09.Data;
using Practice09.Scaffolded;
using LegacyBook = Practice09.Scaffolded.Book;

namespace Practice09.Tests;

public class ScaffoldTests
{
    private static void CreateLegacySchema(TestDatabase db)
    {
        db.Execute(
            """
            CREATE TABLE Authors (
                AuthorId INTEGER PRIMARY KEY AUTOINCREMENT,
                FullName TEXT NOT NULL
            );
            CREATE TABLE Books (
                BookId INTEGER PRIMARY KEY AUTOINCREMENT,
                AuthorId INTEGER NOT NULL REFERENCES Authors (AuthorId),
                Title TEXT NOT NULL,
                PublishedYear INTEGER NOT NULL
            );
            INSERT INTO Authors (FullName) VALUES ('Толстой');
            INSERT INTO Books (AuthorId, Title, PublishedYear)
            VALUES (1, 'Война и мир', 1869);
            """);
    }

    [Fact]
    public void LegacyContext_ReadsScaffoldedTables()
    {
        using TestDatabase db = new();
        CreateLegacySchema(db);
        using LegacyContext context = db.CreateLegacyContext();

        Assert.Equal("Толстой", Assert.Single(context.Authors).FullName);
        Assert.Equal(1869, Assert.Single(context.Books).PublishedYear);
    }

    [Fact]
    public void LegacyContext_LoadsNavigationProperty()
    {
        using TestDatabase db = new();
        CreateLegacySchema(db);
        using LegacyContext context = db.CreateLegacyContext();

        LegacyBook book = context.Books
            .Include(item => item.Author)
            .Single();

        Assert.Equal("Толстой", book.Author.FullName);
    }

    [Fact]
    public void Models_UseDifferentNamesForSameData()
    {
        using TestDatabase db = new();
        using LibraryContext manual = db.CreateContext();
        using LegacyContext scaffolded = db.CreateLegacyContext();

        string[] manualNames = manual.Model
            .FindEntityType(typeof(Practice09.Models.Book))!
            .GetProperties()
            .Select(property => property.Name)
            .ToArray();
        string[] scaffoldedNames = scaffolded.Model
            .FindEntityType(typeof(LegacyBook))!
            .GetProperties()
            .Select(property => property.Name)
            .ToArray();

        Assert.Contains("Id", manualNames);
        Assert.Contains("Year", manualNames);
        Assert.Contains("BookId", scaffoldedNames);
        Assert.Contains("PublishedYear", scaffoldedNames);
        Assert.DoesNotContain("PublishedYear", manualNames);
    }
}
