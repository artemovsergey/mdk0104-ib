using Microsoft.EntityFrameworkCore;
using Practice09.Data;
using Practice09.Models;

namespace Practice09.Services;

public sealed class LibraryService
{
    private readonly LibraryContext context;

    public LibraryService(LibraryContext context)
    {
        this.context = context;
    }

    public Author AddAuthor(string name)
    {
        Author author = new() { Name = name };
        context.Authors.Add(author);
        context.SaveChanges();
        return author;
    }

    public Book AddBook(
        int authorId, string title, int year, string? isbn = null)
    {
        Book book = new()
        {
            AuthorId = authorId,
            Title = title,
            Year = year,
            Isbn = isbn,
        };
        context.Books.Add(book);
        context.SaveChanges();
        return book;
    }

    public List<Book> GetBooksByAuthor(int authorId)
    {
        return context.Books
            .Where(book => book.AuthorId == authorId)
            .OrderBy(book => book.Year)
            .ToList();
    }

    public bool UpdateBookTitle(int bookId, string title)
    {
        Book? book = context.Books.Find(bookId);
        if (book is null)
        {
            return false;
        }

        book.Title = title;
        context.SaveChanges();
        return true;
    }

    public bool DeleteBook(int bookId)
    {
        Book? book = context.Books.Find(bookId);
        if (book is null)
        {
            return false;
        }

        context.Books.Remove(book);
        context.SaveChanges();
        return true;
    }

    public List<string> GetCatalog()
    {
        return context.Books
            .Include(book => book.Author)
            .OrderBy(book => book.Year)
            .Select(book => $"{book.Year}: {book.Title} — {book.Author.Name}")
            .ToList();
    }
}
