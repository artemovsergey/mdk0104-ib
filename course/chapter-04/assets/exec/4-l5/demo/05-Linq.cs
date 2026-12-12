using Microsoft.EntityFrameworkCore;

static class LinqDemo
{
    public static void Run()
    {
        using LibraryContext context = Db.Open();
        Db.Seed(context);

        IQueryable<Book> query = context.Books
            .Where(book => book.Year > 1850)
            .OrderBy(book => book.Year);

        Console.WriteLine("запрос построен, в базу ещё не ходили");
        Console.WriteLine("SQL:");
        Console.WriteLine(query.ToQueryString());
        Console.WriteLine("результат:");
        foreach (Book book in query)
        {
            Console.WriteLine($"{book.Year}: {book.Title}");
        }

        int count = context.Books.Count(book => book.Year < 1850);
        Console.WriteLine($"книг до 1850 года: {count}");
    }
}
