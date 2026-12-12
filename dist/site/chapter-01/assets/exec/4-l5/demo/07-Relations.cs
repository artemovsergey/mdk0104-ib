using Microsoft.EntityFrameworkCore;

static class RelationsDemo
{
    public static void Run()
    {
        using LibraryContext context = Db.Open();
        Db.Seed(context);

        Console.WriteLine("авторы и книги:");
        foreach (Author author in context.Authors
            .Include(item => item.Books)
            .OrderBy(item => item.Id))
        {
            Console.WriteLine($"{author.Name}: {author.Books.Count} книг");
        }

        Book book = context.Books.AsNoTracking()
            .OrderBy(item => item.Id).First();
        Console.WriteLine("книга без Include:");
        Console.WriteLine($"{book.Title}, AuthorId = {book.AuthorId}, " +
            $"автор загружен: {book.Author is not null}");

        Author tolstoy = context.Authors
            .Include(item => item.Books)
            .First(item => item.Name == "Толстой");
        Console.WriteLine($"у Толстого книг: {tolstoy.Books.Count}");
        context.Authors.Remove(tolstoy);
        context.SaveChanges();
        Console.WriteLine(
            $"книг в базе после удаления автора: {context.Books.Count()}");
    }
}
