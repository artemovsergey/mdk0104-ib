using Microsoft.EntityFrameworkCore;
using Practice11.Contracts;
using Practice11.Data;
using Practice11.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDbContext<LibraryContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("Library")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

var books = app.MapGroup("/api/books").WithTags("Books");

books.MapGet("/", async (LibraryContext db) =>
    await db.Books
        .OrderBy(book => book.Id)
        .Select(book => new BookDto(
            book.Id, book.Title, book.Author, book.Year, book.Isbn))
        .ToListAsync());

books.MapGet("/{id:int}", async (int id, LibraryContext db) =>
{
    var book = await db.Books.FindAsync(id);
    return book is null
        ? Results.NotFound()
        : Results.Ok(ToDto(book));
});

books.MapPost("/", async (CreateBookRequest request, LibraryContext db) =>
{
    var errors = BookValidator.Validate(
        request.Title, request.Author, request.Year, request.Isbn);
    if (errors.Count > 0)
        return Results.ValidationProblem(errors);

    var book = new Book
    {
        Title = request.Title.Trim(),
        Author = request.Author.Trim(),
        Year = request.Year,
        Isbn = request.Isbn?.Trim(),
        AddedAt = DateTime.UtcNow
    };
    db.Books.Add(book);
    await db.SaveChangesAsync();
    return Results.Created($"/api/books/{book.Id}", ToDto(book));
});

books.MapPut("/{id:int}", async (
    int id, UpdateBookRequest request, LibraryContext db) =>
{
    var book = await db.Books.FindAsync(id);
    if (book is null)
        return Results.NotFound();

    var errors = BookValidator.Validate(
        request.Title, request.Author, request.Year, request.Isbn);
    if (errors.Count > 0)
        return Results.ValidationProblem(errors);

    book.Title = request.Title.Trim();
    book.Author = request.Author.Trim();
    book.Year = request.Year;
    book.Isbn = request.Isbn?.Trim();
    await db.SaveChangesAsync();
    return Results.NoContent();
});

books.MapDelete("/{id:int}", async (int id, LibraryContext db) =>
{
    var book = await db.Books.FindAsync(id);
    if (book is null)
        return Results.NotFound();

    db.Books.Remove(book);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();

static BookDto ToDto(Book book) =>
    new(book.Id, book.Title, book.Author, book.Year, book.Isbn);

public partial class Program { }
