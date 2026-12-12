namespace Practice08.Tests;

public class FireAndForgetTests
{
    [Fact]
    public void StartBroken_AsyncVoid_IskluchenieNeVidnoVyzyvajushhemu()
    {
        CapturingContext context = new();
        SynchronizationContext? old = SynchronizationContext.Current;
        SynchronizationContext.SetSynchronizationContext(context);
        try
        {
            FireAndForget.StartBroken();

            InvalidOperationException error =
                Assert.IsType<InvalidOperationException>(context.Error);
            Assert.Equal("ошибка в async void", error.Message);
        }
        finally
        {
            SynchronizationContext.SetSynchronizationContext(old);
        }
    }

    [Fact]
    public async Task RunGuardedAsync_AsyncTask_LovitOshibku()
    {
        Assert.Equal(
            "ошибка в async Task",
            await FireAndForget.RunGuardedAsync());
    }
}
