using Microsoft.Extensions.Configuration;

namespace Practice10.Configuration;

public static class AppConfiguration
{
    public const string ConnectionStringName = "DefaultConnection";

    public static IConfigurationRoot Build(
        string basePath,
        string environment,
        IDictionary<string, string?>? variables = null)
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile($"appsettings.{environment}.json", optional: true);

        if (variables is null)
        {
            builder.AddEnvironmentVariables();
        }
        else
        {
            builder.AddInMemoryCollection(variables);
        }

        return builder.Build();
    }

    public static string GetConnectionString(IConfiguration configuration)
    {
        return configuration.GetConnectionString(ConnectionStringName)
            ?? throw new InvalidOperationException(
                $"Не задана строка подключения {ConnectionStringName}.");
    }
}
