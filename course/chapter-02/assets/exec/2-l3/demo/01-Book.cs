class Book
{
    public static int Created;
    public string Title = "";
    public int Pages;

    public Book(string title, int pages)
    {
        Title = title;
        Pages = pages;
        Created++;
    }

    public string Describe() => $"{Title}: {Pages} с.";
}

static class BookDemo
{
    public static void Run()
    {
        Book first = new Book("CLR via C#", 896);
        Book second = new Book("C# in Depth", 528);
        second.Pages = 550;

        Console.WriteLine(first.Describe());
        Console.WriteLine(second.Describe());
        Console.WriteLine($"создано книг: {Book.Created}");

        Book alias = first;
        alias.Pages = 900;
        Console.WriteLine($"first.Pages = {first.Pages}");
    }
}
