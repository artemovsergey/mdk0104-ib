namespace Practice07.Tests;

public class SlotQueueTests
{
    [Fact]
    public void Run_DvaProizvoditelja_VseElementyPolucheny()
    {
        int[] taken = SlotQueue<int>.Run(
            producers: 2,
            perProducer: 50,
            capacity: 2);

        Assert.Equal(100, taken.Length);
        Assert.Equal(
            Enumerable.Range(0, 100),
            taken.OrderBy(item => item));
    }

    [Fact]
    public void Put_NaPolnojOcheredi_Zhdet()
    {
        SlotQueue<string> queue = new(capacity: 1);
        queue.Put("первый");
        Thread producer = new(() => queue.Put("второй"));
        producer.Start();
        while ((producer.ThreadState & ThreadState.WaitSleepJoin) == 0)
        {
            Thread.Sleep(1);
        }

        Assert.Equal("первый", queue.Take());
        Assert.True(producer.Join(TimeSpan.FromSeconds(5)));
        Assert.Equal("второй", queue.Take());
    }
}
