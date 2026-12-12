class LibraryItem
{
    public LibraryItem(string title, string shelf)
    {
        Title = title;
        Shelf = shelf;
    }

    public string Title { get; }
    public string Shelf { get; protected set; }

    public string Location() => $"«{Title}»: полка {Shelf}";
}

class PrintedBook : LibraryItem
{
    public PrintedBook(string title, string shelf, int pages)
        : base(title, shelf)
    {
        Pages = pages;
    }

    public int Pages { get; }

    public void MoveTo(string shelf) => Shelf = shelf;

    public string Description() => $"{Location()}, {Pages} с.";
}

static class InheritanceDemo
{
    public static void Run()
    {
        PrintedBook book = new PrintedBook("CLR via C#", "A-3", 896);
        book.MoveTo("B-1");
        Console.WriteLine(book.Description());

        LibraryItem item = book;
        Console.WriteLine(item.Location());
        Console.WriteLine($"item is PrintedBook: {item is PrintedBook}");
    }
}
