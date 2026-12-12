namespace Practice09.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int Year { get; set; }
    public string? Isbn { get; set; }
    public int AuthorId { get; set; }
    public Author Author { get; set; } = null!;
}
