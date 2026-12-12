using Microsoft.EntityFrameworkCore;
using Practice09.Data;
using Practice09.Models;
using Practice09.Services;

namespace Practice09.Tests;

public class LibraryServiceTests
{
    private static LibraryContext CreateMigrated(TestDatabase db)
    {
        LibraryContext context = db.CreateContext();
        context.Database.Migrate();
        return context;
    }

    [Fact]
    public void AddAuthorWithBooks_SavesAllRows()
    {
        using TestDatabase db = new();
        using LibraryContext context = CreateMigrated(db);
        LibraryService service = new(context);

        Author author = service.AddAuthor("Толстой");
        service.AddBook(author.Id, "Война и мир", 1869);
        service.AddBook(author.Id, "Анна Каренина", 1878);

        Assert.Equal(1, context.Authors.Count());
        Assert.Equal(2, context.Books.Count());
    }

    [Fact]
    public void GetBooksByAuthor_ReturnsOnlyItsBooks()
    {
        using TestDatabase db = new();
        using LibraryContext context = CreateMigrated(db);
        LibraryService service = new(context);

        Author tolstoy = service.AddAuthor("Толстой");
        Author pushkin = service.AddAuthor("Пушкин");
        service.AddBook(tolstoy.Id, "Война и мир", 1869);
        service.AddBook(tolstoy.Id, "Анна Каренина", 1878);
        service.AddBook(pushkin.Id, "Евгений Онегин", 1833);

        List<Book> books = service.GetBooksByAuthor(tolstoy.Id);

        Assert.Equal(
            new[] { "Война и мир", "Анна Каренина" },
            books.Select(book => book.Title).ToArray());
    }

    [Fact]
    public void UpdateBookTitle_ChangesStoredValue()
    {
        using TestDatabase db = new();
        using LibraryContext context = CreateMigrated(db);
        LibraryService service = new(context);
        Author author = service.AddAuthor("Толстой");
        Book book = service.AddBook(author.Id, "Война и мир", 1869);

        bool updated = service.UpdateBookTitle(book.Id, "Война и мир (т. 1)");

        Assert.True(updated);
        Assert.Equal(
            "Война и мир (т. 1)",
            context.Books.Single(item => item.Id == book.Id).Title);
    }

    [Fact]
    public void DeleteBook_RemovesRow()
    {
        using TestDatabase db = new();
        using LibraryContext context = CreateMigrated(db);
        LibraryService service = new(context);
        Author author = service.AddAuthor("Толстой");
        Book book = service.AddBook(author.Id, "Война и мир", 1869);

        bool deleted = service.DeleteBook(book.Id);

        Assert.True(deleted);
        Assert.Empty(context.Books);
        Assert.Single(context.Authors);
    }
}
