using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Practice09.Data;
using Practice09.Scaffolded;

namespace Practice09.Tests;

/// <summary>
/// Одна база SQLite в памяти на тест: соединение открыто, пока жив объект,
/// поэтому схема и данные не исчезают между командами.
/// </summary>
public sealed class TestDatabase : IDisposable
{
    public SqliteConnection Connection { get; }

    public TestDatabase()
    {
        Connection = new SqliteConnection("Data Source=:memory:");
        Connection.Open();
    }

    public LibraryContext CreateContext()
    {
        DbContextOptions<LibraryContext> options =
            new DbContextOptionsBuilder<LibraryContext>()
                .UseSqlite(Connection)
                .Options;
        return new LibraryContext(options);
    }

    public LegacyContext CreateLegacyContext()
    {
        DbContextOptions<LegacyContext> options =
            new DbContextOptionsBuilder<LegacyContext>()
                .UseSqlite(Connection)
                .Options;
        return new LegacyContext(options);
    }

    public void Execute(string sql)
    {
        using SqliteCommand command = Connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }

    public List<string> ColumnNames(string table)
    {
        using SqliteCommand command = Connection.CreateCommand();
        command.CommandText = $"PRAGMA table_info(\"{table}\");";
        using SqliteDataReader reader = command.ExecuteReader();
        List<string> names = new();
        while (reader.Read())
        {
            names.Add(reader.GetString(1));
        }

        return names;
    }

    public void Dispose()
    {
        Connection.Dispose();
    }
}
