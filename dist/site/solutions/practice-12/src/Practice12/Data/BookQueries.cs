using Microsoft.EntityFrameworkCore;
using Practice12.Contracts;
using Practice12.Models;

namespace Practice12.Data;

public static class BookQueries
{
    public static IQueryable<Book> ApplyFilters(
        this IQueryable<Book> query, BookQuery filter)
    {
        if (!string.IsNullOrWhiteSpace(filter.Author))
        {
            var author = filter.Author.Trim().ToLower();
            query = query.Where(book => book.Author.ToLower() == author);
        }
        if (filter.Year is int year)
            query = query.Where(book => book.Year == year);
        if (filter.YearFrom is int from)
            query = query.Where(book => book.Year >= from);
        if (filter.YearTo is int to)
            query = query.Where(book => book.Year <= to);
        if (!string.IsNullOrWhiteSpace(filter.Q))
        {
            var pattern = $"%{filter.Q.Trim()}%";
            query = query.Where(book =>
                EF.Functions.Like(book.Title, pattern)
                || EF.Functions.Like(book.Author, pattern));
        }
        return query;
    }

    public static IQueryable<Book> ApplySort(
        this IQueryable<Book> query, string field, bool desc) =>
        (field, desc) switch
        {
            ("title", false) => query.OrderBy(b => b.Title).ThenBy(b => b.Id),
            ("title", true) => query.OrderByDescending(b => b.Title)
                .ThenBy(b => b.Id),
            ("author", false) => query.OrderBy(b => b.Author)
                .ThenBy(b => b.Title),
            ("author", true) => query.OrderByDescending(b => b.Author)
                .ThenBy(b => b.Title),
            ("year", false) => query.OrderBy(b => b.Year).ThenBy(b => b.Id),
            ("year", true) => query.OrderByDescending(b => b.Year)
                .ThenBy(b => b.Id),
            ("id", true) => query.OrderByDescending(b => b.Id),
            _ => query.OrderBy(b => b.Id),
        };
}
