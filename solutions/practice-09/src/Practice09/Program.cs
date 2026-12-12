using Microsoft.EntityFrameworkCore;
using Practice09.Data;
using Practice09.Models;
using Practice09.Services;

DbContextOptions<LibraryContext> options =
    new DbContextOptionsBuilder<LibraryContext>()
        .UseSqlite("Data Source=library.db")
        .Options;

using LibraryContext context = new(options);
context.Database.Migrate();

LibraryService service = new(context);
if (!context.Authors.Any())
{
    Author author = service.AddAuthor("Толстой");
    service.AddBook(author.Id, "Война и мир", 1869);
    service.AddBook(author.Id, "Анна Каренина", 1878);
}

Console.WriteLine("каталог:");
foreach (string line in service.GetCatalog())
{
    Console.WriteLine($"  {line}");
}

Console.WriteLine($"миграций в модели: {context.Database.GetMigrations().Count()}");
Console.WriteLine(
    $"применено к базе: {context.Database.GetAppliedMigrations().Count()}");
