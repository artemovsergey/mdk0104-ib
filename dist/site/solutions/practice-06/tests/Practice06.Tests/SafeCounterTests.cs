namespace Practice06.Tests;

public class SafeCounterTests
{
    [Fact]
    public void RunLocked_ChetyrePotoka_BezPoter()
    {
        Assert.Equal(100_000, SafeCounter.RunLocked(4, 25_000));
    }

    [Fact]
    public void Take_ZhdetPokaNePolozhat()
    {
        OneSlotQueue queue = new();
        string taken = string.Empty;
        Thread consumer = new(() => taken = queue.Take());
        consumer.Start();
        while ((consumer.ThreadState & ThreadState.WaitSleepJoin) == 0)
        {
            Thread.Sleep(1);
        }

        queue.Put("заказ");

        Assert.True(consumer.Join(TimeSpan.FromSeconds(5)));
        Assert.Equal("заказ", taken);
    }

    [Fact]
    public void Take_VozvrashchaetVPoradkeOcheredi()
    {
        OneSlotQueue queue = new();
        List<string> taken = [];
        Thread consumer = new(() =>
        {
            for (int i = 0; i < 3; i++)
            {
                taken.Add(queue.Take());
            }
        });
        consumer.Start();
        for (int i = 1; i <= 3; i++)
        {
            queue.Put($"заказ {i}");
        }

        Assert.True(consumer.Join(TimeSpan.FromSeconds(5)));
        Assert.Equal(
            new[] { "заказ 1", "заказ 2", "заказ 3" },
            taken);
    }
}
