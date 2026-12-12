using Microsoft.EntityFrameworkCore;

static class SchemaDemo
{
    public static void Run()
    {
        using LibraryContext context = Db.Open();
        Console.WriteLine("SQL, который EF Core строит по модели:");
        Console.WriteLine(context.Database.GenerateCreateScript());

        bool createdAgain = context.Database.EnsureCreated();
        Console.WriteLine($"создавать заново: {createdAgain}");
    }
}
