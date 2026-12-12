namespace Practice12.Contracts;

public class BookQuery
{
    public const int MaxPageSize = 50;
    public const int DefaultPageSize = 10;

    private static readonly string[] SortFields =
        ["id", "title", "author", "year"];

    public string? OrderBy { get; set; }
    public bool? Desc { get; set; }
    public string? Author { get; set; }
    public int? Year { get; set; }
    public int? YearFrom { get; set; }
    public int? YearTo { get; set; }
    public string? Q { get; set; }
    public int? Page { get; set; }
    public int? PageSize { get; set; }

    public bool Descending => Desc ?? false;
    public int PageNumber => Page ?? 1;
    public int Size => PageSize ?? DefaultPageSize;

    public string SortField => string.IsNullOrWhiteSpace(OrderBy)
        ? "id"
        : OrderBy.Trim().ToLowerInvariant();

    public Dictionary<string, string[]> Validate()
    {
        var errors = new Dictionary<string, string[]>();

        if (!SortFields.Contains(SortField))
            errors["orderBy"] =
                [$"Допустимые поля: {string.Join(", ", SortFields)}."];
        if (PageNumber < 1)
            errors["page"] = ["Номер страницы начинается с 1."];
        if (Size is < 1 or > MaxPageSize)
            errors["pageSize"] =
                [$"Размер страницы от 1 до {MaxPageSize}."];
        if (YearFrom is int from && YearTo is int to && from > to)
            errors["yearTo"] = ["Год окончания не меньше года начала."];

        return errors;
    }
}
