using Practice10.Configuration;

namespace Practice10.Tests;

public class ConfigurationTests : IDisposable
{
    private readonly string _directory = Path.Combine(
        Path.GetTempPath(),
        $"practice10-config-{Guid.NewGuid():N}");

    public ConfigurationTests()
    {
        Directory.CreateDirectory(_directory);
    }

    [Fact]
    public void EnvironmentFile_OverridesBaseSettings()
    {
        WriteConnectionString("appsettings.json", "Data Source=shop.db");
        WriteConnectionString(
            "appsettings.Development.json",
            "Data Source=shop-dev.db");

        var configuration = AppConfiguration.Build(
            _directory,
            "Development",
            new Dictionary<string, string?>());

        Assert.Equal(
            "Data Source=shop-dev.db",
            AppConfiguration.GetConnectionString(configuration));
    }

    [Fact]
    public void EnvironmentVariable_OverridesJson()
    {
        WriteConnectionString("appsettings.json", "Data Source=shop.db");
        var variables = new Dictionary<string, string?>
        {
            ["ConnectionStrings:DefaultConnection"] = "Data Source=override.db"
        };

        var configuration = AppConfiguration.Build(
            _directory,
            "Production",
            variables);

        Assert.Equal(
            "Data Source=override.db",
            AppConfiguration.GetConnectionString(configuration));
    }

    [Fact]
    public void MissingConnectionString_Throws()
    {
        File.WriteAllText(
            Path.Combine(_directory, "appsettings.json"),
            """{ "Logging": { "LogLevel": "Information" } }""");

        var configuration = AppConfiguration.Build(
            _directory,
            "Production",
            new Dictionary<string, string?>());

        Assert.Throws<InvalidOperationException>(
            () => AppConfiguration.GetConnectionString(configuration));
    }

    public void Dispose()
    {
        Directory.Delete(_directory, recursive: true);
    }

    private void WriteConnectionString(string fileName, string value)
    {
        var json = "{ \"ConnectionStrings\": { \"DefaultConnection\": \""
            + value + "\" } }";
        File.WriteAllText(Path.Combine(_directory, fileName), json);
    }
}
