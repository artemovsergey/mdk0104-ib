namespace Practice06.Tests;

public class TaskBatchTests
{
    [Fact]
    public void RunSums_VozvrashchaetSummyVPoryadke()
    {
        Assert.Equal(
            new[] { 55, 155, 255 },
            TaskBatch.RunSums());
    }

    [Fact]
    public void RunsInPool_VypolnyaetsyaNaPotokePula()
    {
        Assert.True(TaskBatch.RunsInPool());
    }
}
