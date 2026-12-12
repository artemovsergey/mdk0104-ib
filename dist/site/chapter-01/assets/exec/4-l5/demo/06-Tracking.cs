using Microsoft.EntityFrameworkCore;

static class TrackingDemo
{
    public static void Run()
    {
        using LibraryContext context = Db.Open();
        Db.Seed(context);

        Book book = context.Books.OrderBy(item => item.Id).First();
        Console.WriteLine($"после чтения: {context.Entry(book).State}");

        book.Title = "Евгений Онегин (изд. 2)";
        Console.WriteLine($"после правки: {context.Entry(book).State}");

        Book fromDb = context.Books.AsNoTracking()
            .OrderBy(item => item.Id).First();
        Console.WriteLine($"в базе до SaveChanges: {fromDb.Title}");

        context.SaveChanges();
        Console.WriteLine($"после SaveChanges: {context.Entry(book).State}");

        fromDb = context.Books.AsNoTracking()
            .OrderBy(item => item.Id).First();
        Console.WriteLine($"в базе после SaveChanges: {fromDb.Title}");

        Book detached = context.Books.AsNoTracking()
            .OrderBy(item => item.Id).Skip(1).First();
        Console.WriteLine($"AsNoTracking: {context.Entry(detached).State}");

        using LibraryContext second = Db.Open();
        Db.Seed(second);
        second.Books.Add(new Book { Title = "Новая книга", Year = 2026 });
        Book removed = second.Books.OrderBy(item => item.Id).Last();
        second.Books.Remove(removed);
        foreach (var entry in second.ChangeTracker.Entries<Book>()
            .Where(item => item.State != EntityState.Unchanged))
        {
            Console.WriteLine($"{entry.Entity.Title}: {entry.State}");
        }
    }
}
