using Microsoft.Data.Sqlite;

static class RawDemo
{
    public static void Run()
    {
        Console.WriteLine("SQL вручную:");
        using SqliteConnection connection = new("Data Source=:memory:");
        connection.Open();

        using (SqliteCommand create = connection.CreateCommand())
        {
            create.CommandText =
                "CREATE TABLE Books (Id INTEGER PRIMARY KEY, Title TEXT)";
            create.ExecuteNonQuery();
        }

        using (SqliteCommand insert = connection.CreateCommand())
        {
            insert.CommandText =
                "INSERT INTO Books (Title) VALUES" +
                " ('Евгений Онегин'), ('Война и мир')," +
                " ('Анна Каренина')";
            insert.ExecuteNonQuery();
        }

        using (SqliteCommand select = connection.CreateCommand())
        {
            select.CommandText = "SELECT Id, Title FROM Books ORDER BY Id";
            using SqliteDataReader reader = select.ExecuteReader();
            while (reader.Read())
            {
                int id = reader.GetInt32(0);
                string title = reader.GetString(1);
                Console.WriteLine($"{id}: {title}");
            }
        }

        Console.WriteLine("EF Core:");
        using LibraryContext context = Db.Open();
        Db.Seed(context);
        foreach (Book book in context.Books.OrderBy(book => book.Id))
        {
            Console.WriteLine($"{book.Id}: {book.Title}");
        }
    }
}
