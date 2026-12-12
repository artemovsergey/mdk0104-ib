namespace Practice08.Tests;

public class ToolCompareTests
{
    [Fact]
    public async Task RunAsync_ItogovajaSvodka_Sohoditsja()
    {
        ToolReport report = await ToolCompare.RunAsync();

        Assert.Equal(1, report.ThreadValue);
        Assert.Equal(2, report.TaskRunValue);
        Assert.Equal(3, report.AsyncValue);
        Assert.Equal(6, report.OrderedTotal);
        Assert.True(report.Canceled);
        Assert.Equal("InvalidOperationException", report.FailureType);
    }
}
