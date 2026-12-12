using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Practice10.Configuration;
using Practice10.Data;

var environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT")
    ?? "Development";
var configuration = AppConfiguration.Build(AppContext.BaseDirectory, environment);
var connectionString = AppConfiguration.GetConnectionString(configuration);

Console.WriteLine($"Среда: {environment}");
Console.WriteLine($"Строка подключения: {connectionString}");

if (args.Contains("--print-config"))
{
    return;
}

var options = new DbContextOptionsBuilder<ShopContext>()
    .UseSqlite(connectionString)
    .LogTo(Console.WriteLine, LogLevel.Information)
    .EnableDetailedErrors()
    .Options;

using var context = new ShopContext(options);
Console.WriteLine($"Контекст использует: {context.Database.GetConnectionString()}");

var sku = "KB-001";
var product = context.Products.FirstOrDefault(item => item.Sku == sku);
Console.WriteLine($"Найден товар: {product?.Title ?? "нет"}");
