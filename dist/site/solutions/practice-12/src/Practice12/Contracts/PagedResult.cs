namespace Practice12.Contracts;

public record PagedResult<T>(
    IReadOnlyList<T> Items,
    int Total,
    int Page,
    int PageSize,
    int TotalPages)
{
    public static PagedResult<T> Create(
        IReadOnlyList<T> items, int total, int page, int pageSize) =>
        new(items, total, page, pageSize,
            total == 0 ? 0 : (total + pageSize - 1) / pageSize);
}
