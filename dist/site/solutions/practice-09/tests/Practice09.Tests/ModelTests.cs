using Microsoft.EntityFrameworkCore;
using Practice09.Data;
using Practice09.Models;

namespace Practice09.Tests;

public class ModelTests
{
    [Fact]
    public void Model_TitleIsRequiredAndLimited()
    {
        using TestDatabase db = new();
        using LibraryContext context = db.CreateContext();

        var title = context.Model
            .FindEntityType(typeof(Book))!
            .FindProperty(nameof(Book.Title))!;

        Assert.True(title.IsNullable is false);
        Assert.Equal(200, title.GetMaxLength());
    }

    [Fact]
    public void Model_HasIndexOnTitle()
    {
        using TestDatabase db = new();
        using LibraryContext context = db.CreateContext();

        var indexes = context.Model
            .FindEntityType(typeof(Book))!
            .GetIndexes()
            .Select(index => index.Properties.Single().Name)
            .ToArray();

        Assert.Contains(nameof(Book.Title), indexes);
        Assert.Contains(nameof(Book.AuthorId), indexes);
    }
}
