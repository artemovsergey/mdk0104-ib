namespace Practice08.Tests;

public class CancellableWorkTests
{
    [Fact]
    public async Task CountAsync_BezOtmeny_VseShagi()
    {
        Assert.Equal(
            5,
            await CancellableWork.CountAsync(5, CancellationToken.None));
    }

    [Fact]
    public async Task CountAsync_OtmenaDoStarta_BrosaetIskluchenieSTokenom()
    {
        using CancellationTokenSource cts = new();
        cts.Cancel();

        OperationCanceledException error =
            await Assert.ThrowsAnyAsync<OperationCanceledException>(
                () => CancellableWork.CountAsync(10, cts.Token));

        Assert.Equal(cts.Token, error.CancellationToken);
    }

    [Fact]
    public async Task CountAsync_OtmenaPosleTrehShagov_Ostanavlivaetsja()
    {
        using CancellationTokenSource cts = new();
        int last = 0;

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => CancellableWork.CountAsync(
                100,
                cts.Token,
                done =>
                {
                    last = done;
                    if (done == 3)
                    {
                        cts.Cancel();
                    }
                }));

        Assert.Equal(3, last);
    }

    [Fact]
    public async Task WaitForCancelAsync_Otmena_VozvrashhaetMinusOdin()
    {
        using CancellationTokenSource cts = new();
        Task<int> wait = CancellableWork.WaitForCancelAsync(cts.Token);
        cts.Cancel();

        Assert.Equal(-1, await wait);
    }
}
