namespace Practice08.Tests;

public class ReportBuilderTests
{
    [Fact]
    public async Task BuildAsync_ObresaetProbely_IPropyskaetPustye()
    {
        string report =
            await ReportBuilder.BuildAsync([" первая ", "", "вторая"]);

        Assert.Equal("первая; вторая", report);
    }

    [Fact]
    public async Task CountAsync_PustojVhod_Nol()
    {
        Assert.Equal(0, await ReportBuilder.CountAsync([]));
    }
}
