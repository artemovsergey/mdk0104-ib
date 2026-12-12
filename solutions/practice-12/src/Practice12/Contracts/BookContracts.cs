namespace Practice12.Contracts;

public record BookDto(
    int Id, string Title, string Author, int Year, string? Isbn);

public record CreateBookRequest(
    string Title, string Author, int Year, string? Isbn);

public record UpdateBookRequest(
    string Title, string Author, int Year, string? Isbn);
