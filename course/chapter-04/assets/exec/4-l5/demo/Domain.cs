using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

class Author
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<Book> Books { get; set; } = new();
}

class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int Year { get; set; }
    public int AuthorId { get; set; }
    public Author Author { get; set; } = null!;
}

partial class LibraryContext : DbContext
{
    public LibraryContext(DbContextOptions<LibraryContext> options)
        : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<Author> Authors => Set<Author>();
}

static class Db
{
    public static LibraryContext Open()
    {
        SqliteConnection connection = new("Data Source=:memory:");
        connection.Open();
        DbContextOptions<LibraryContext> options =
            new DbContextOptionsBuilder<LibraryContext>()
                .UseSqlite(connection)
                .Options;
        LibraryContext context = new(options);
        context.Database.EnsureCreated();
        return context;
    }

    public static void Seed(LibraryContext context)
    {
        Author pushkin = new() { Name = "Пушкин" };
        Author tolstoy = new() { Name = "Толстой" };
        context.Authors.AddRange(pushkin, tolstoy);
        context.Books.AddRange(
            new Book
            {
                Title = "Евгений Онегин",
                Year = 1833,
                Author = pushkin,
            },
            new Book
            {
                Title = "Война и мир",
                Year = 1869,
                Author = tolstoy,
            },
            new Book
            {
                Title = "Анна Каренина",
                Year = 1878,
                Author = tolstoy,
            });
        context.SaveChanges();
    }
}
