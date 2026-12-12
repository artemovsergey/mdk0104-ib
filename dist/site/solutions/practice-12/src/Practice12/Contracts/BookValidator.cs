namespace Practice12.Contracts;

public static class BookValidator
{
    public static Dictionary<string, string[]> Validate(
        string title, string author, int year, string? isbn)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(title))
            errors["title"] = ["Название обязательно."];
        else if (title.Length > 200)
            errors["title"] = ["Название не длиннее 200 символов."];

        if (string.IsNullOrWhiteSpace(author))
            errors["author"] = ["Автор обязателен."];
        else if (author.Length > 120)
            errors["author"] = ["Автор не длиннее 120 символов."];

        if (year is < 1000 or > 2100)
            errors["year"] = ["Год должен быть от 1000 до 2100."];

        if (isbn is { Length: > 20 })
            errors["isbn"] = ["ISBN не длиннее 20 символов."];

        return errors;
    }
}
