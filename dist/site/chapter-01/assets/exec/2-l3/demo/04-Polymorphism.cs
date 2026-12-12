class MediaItem
{
    public MediaItem(string title)
    {
        Title = title;
    }

    public string Title { get; }

    public virtual string Describe() => $"«{Title}»";
}

class EBook : MediaItem
{
    public EBook(string title, int pages) : base(title)
    {
        Pages = pages;
    }

    public int Pages { get; }

    public override string Describe() => $"{base.Describe()}, {Pages} с.";
}

class AudioBook : MediaItem
{
    public AudioBook(string title, TimeSpan duration) : base(title)
    {
        Duration = duration;
    }

    public TimeSpan Duration { get; }

    public override string Describe()
        => $"{base.Describe()}, {Duration.TotalMinutes:F0} мин.";
}

static class PolymorphismDemo
{
    public static void Run()
    {
        List<MediaItem> items = new List<MediaItem>
        {
            new EBook("CLR via C#", 896),
            new AudioBook("C# in Depth", TimeSpan.FromMinutes(310)),
            new MediaItem("Каталог"),
        };

        foreach (MediaItem item in items)
        {
            Console.WriteLine(item.Describe());
        }
    }
}
