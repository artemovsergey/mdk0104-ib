namespace Practice08.Tests;

public class FailureLabTests
{
    [Fact]
    public async Task FailAsync_Await_BrosaetIskhodnoe()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => FailureLab.FailAsync());
    }

    [Fact]
    public async Task CatchWithAwaitAsync_LovitIskhodnoe()
    {
        Assert.Equal("сбой загрузки", await FailureLab.CatchWithAwaitAsync());
    }

    [Fact]
    public void CatchWithWait_PoluchaetAggregateException()
    {
        Assert.Equal(
            "InvalidOperationException: сбой загрузки",
            FailureLab.CatchWithWait());
    }
}
