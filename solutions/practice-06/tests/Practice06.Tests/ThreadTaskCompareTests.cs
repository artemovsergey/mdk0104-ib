namespace Practice06.Tests;

public class ThreadTaskCompareTests
{
    [Fact]
    public void Run_ItogiSovpadayut()
    {
        ThreadTaskReport report = ThreadTaskCompare.Run();

        Assert.Equal(100_000, report.ThreadTotal);
        Assert.Equal(100_000, report.TaskTotal);
    }

    [Fact]
    public void Run_VsePotokiIZadachiZaversheny()
    {
        ThreadTaskReport report = ThreadTaskCompare.Run();

        Assert.True(report.AllThreadsFinished);
        Assert.True(report.AllTasksFinished);
    }
}
