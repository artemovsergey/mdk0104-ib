using Microsoft.EntityFrameworkCore;

static class AsyncDemo
{
    public static async Task Run()
    {
        await using LibraryContext context = Db.Open();
        Db.Seed(context);

        int count = await context.Books.CountAsync();
        Console.WriteLine($"книг: {count}");

        List<Book> old = await context.Books
            .Where(book => book.Year < 1850)
            .OrderBy(book => book.Year)
            .ToListAsync();
        string titles = string.Join(", ", old.Select(book => book.Title));
        Console.WriteLine($"до 1850 года: {titles}");

        context.Books.Add(new Book
        {
            Title = "Отцы и дети",
            Year = 1862,
            Author = new Author { Name = "Тургенев" },
        });
        int saved = await context.SaveChangesAsync();
        Console.WriteLine($"сохранено строк: {saved}");

        Book? found = await context.Books
            .FirstOrDefaultAsync(book => book.Title == "Отцы и дети");
        Console.WriteLine($"нашли: {found?.Title} ({found?.Year})");
    }
}
