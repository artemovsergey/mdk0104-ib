namespace Practice06.Tests;

public class ThreadBasicsTests
{
    [Fact]
    public void RunOnce_VozvrashchaetZnacheniePosleJoin()
    {
        Assert.Equal(42, ThreadBasics.RunOnce());
    }

    [Fact]
    public void ObserveStates_DoStart_Unstarted()
    {
        ThreadStates states = ThreadBasics.ObserveStates();

        Assert.True((states.Before & ThreadState.Unstarted) != 0);
    }

    [Fact]
    public void ObserveStates_VOzhidanii_WaitSleepJoin()
    {
        ThreadStates states = ThreadBasics.ObserveStates();

        Assert.True((states.Waiting & ThreadState.WaitSleepJoin) != 0);
    }

    [Fact]
    public void ObserveStates_PosleJoin_StoppedINeZhivoy()
    {
        ThreadStates states = ThreadBasics.ObserveStates();

        Assert.Equal(ThreadState.Stopped, states.After);
        Assert.False(states.AliveAfter);
    }

    [Fact]
    public void RunBackground_ThreadFonovyy()
    {
        ThreadBasics.RunBackground(out bool isBackground, out _);

        Assert.True(isBackground);
    }

    [Fact]
    public void RunBackground_PrioritetNizheNormalnogo()
    {
        ThreadBasics.RunBackground(out _, out ThreadPriority priority);

        Assert.Equal(ThreadPriority.BelowNormal, priority);
    }
}
