using Microsoft.EntityFrameworkCore;

static class ContextDemo
{
    public static void Run()
    {
        using LibraryContext context = Db.Open();
        Console.WriteLine(
            $"сущностей в модели: {context.Model.GetEntityTypes().Count()}");
        Console.WriteLine(
            $"Books — это IQueryable: {context.Books is IQueryable<Book>}");
        Console.WriteLine($"в базе сначала: {context.Books.Count()} книг");

        context.Books.Add(new Book
        {
            Title = "Герой нашего времени",
            Year = 1840,
            Author = new Author { Name = "Лермонтов" },
        });
        int tracked = context.ChangeTracker.Entries().Count();
        Console.WriteLine($"после Add отслеживается записей: {tracked}");
        int beforeSave = context.Books.Count();
        Console.WriteLine($"в базе до SaveChanges: {beforeSave} книг");

        context.SaveChanges();
        int afterSave = context.Books.Count();
        Console.WriteLine($"в базе после SaveChanges: {afterSave} книг");
    }
}
