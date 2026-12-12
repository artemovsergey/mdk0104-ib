namespace Practice07.Tests;

public class OtherPrimitivesTests
{
    [Fact]
    public void LimitHolds_DvaZahvata_RazreshenyTretijNet()
    {
        Assert.True(SemaphoreDemo.LimitHolds());
    }

    [Fact]
    public void Run_VosemRabot_LimitNeNarushen()
    {
        SemaphoreReport report = SemaphoreDemo.Run(limit: 2, workers: 8);

        Assert.Equal(8, report.Total);
        Assert.InRange(report.MaxParallel, 1, 2);
    }

    [Fact]
    public void ReaderWriter_DvaChitateljaVmeste_PisatelZhdet()
    {
        ReaderWriterReport report = ReaderWriterDemo.Run();

        Assert.True(report.ReadersTogether);
        Assert.True(report.WriterBlocked);
        Assert.True(report.WriterAfterRelease);
    }
}
