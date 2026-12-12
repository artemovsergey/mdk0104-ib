using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Practice10.Data;

namespace Practice10.Tests;

public sealed class TestDatabase : IDisposable
{
    public TestDatabase()
    {
        Path = System.IO.Path.Combine(
            System.IO.Path.GetTempPath(),
            $"practice10-{Guid.NewGuid():N}.db");
    }

    public string Path { get; }

    public ShopContext CreateContext(bool ensureCreated = true)
    {
        var options = new DbContextOptionsBuilder<ShopContext>()
            .UseSqlite($"Data Source={Path}")
            .Options;
        var context = new ShopContext(options);
        if (ensureCreated)
        {
            context.Database.EnsureCreated();
        }

        return context;
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        if (File.Exists(Path))
        {
            File.Delete(Path);
        }
    }
}
