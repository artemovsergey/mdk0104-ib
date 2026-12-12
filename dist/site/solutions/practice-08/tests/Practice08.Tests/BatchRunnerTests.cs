namespace Practice08.Tests;

public class BatchRunnerTests
{
    [Fact]
    public async Task WhenAllOrderedAsync_PorjadokVhoda_NeMenjaetsja()
    {
        TaskCompletionSource<int> slow = new();
        TaskCompletionSource<int> fast = new();

        Task<int[]> all = BatchRunner.WhenAllOrderedAsync(slow.Task, fast.Task);
        fast.SetResult(2);
        slow.SetResult(1);

        Assert.Equal(new[] { 1, 2 }, await all);
    }

    [Fact]
    public async Task FirstCompletedAsync_VozvrashhaetZavershennujuPervoj()
    {
        TaskCompletionSource<string> slow = new();
        TaskCompletionSource<string> fast = new();

        Task<string> winner =
            BatchRunner.FirstCompletedAsync(slow.Task, fast.Task);
        fast.SetResult("быстрый");

        Assert.Equal("быстрый", await winner);
        slow.SetResult("медленный");
    }

    [Fact]
    public async Task RunControlledAsync_VyigryvaetVtoraja_VseVPorjadke()
    {
        BatchReport report = await BatchRunner.RunControlledAsync();

        Assert.Equal(20, report.Winner);
        Assert.Equal(new[] { 10, 20, 30 }, report.All);
    }
}
