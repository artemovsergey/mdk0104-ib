using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

static class ModelDemo
{
    public static void Run()
    {
        using LibraryContext context = Db.Open();
        foreach (IEntityType entity in context.Model.GetEntityTypes())
        {
            Console.WriteLine($"таблица {entity.GetTableName()}");
            foreach (IProperty property in entity.GetProperties())
            {
                string key = property.IsPrimaryKey() ? "ключ" : "не ключ";
                string required = property.IsNullable ? "нет" : "да";
                Console.WriteLine(
                    $"  {property.Name}: {property.ClrType.Name}, " +
                    $"обязательное: {required}, {key}");
            }
        }

        IEntityType bookType = context.Model.FindEntityType(typeof(Book))!;
        IProperty title = bookType.FindProperty(nameof(Book.Title))!;
        Console.WriteLine($"Title: максимум {title.GetMaxLength()} символов");
        Console.WriteLine($"индексов у Books: {bookType.GetIndexes().Count()}");
    }
}
