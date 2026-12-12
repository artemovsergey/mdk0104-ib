using Calculator;
using Xunit;

namespace Calculator.Tests;

public class OperationsTests
{
    [Theory]
    [InlineData(2, 3, 5)]
    [InlineData(-2, 3, 1)]
    [InlineData(0.5, 0.25, 0.75)]
    public void Add_SkladyvaetChisla(
        double left,
        double right,
        double expected)
    {
        Assert.Equal(expected, Operations.Add(left, right), 10);
    }

    [Fact]
    public void TryDivide_DelitNaNenulevoe()
    {
        Assert.True(Operations.TryDivide(7, 2, out double result));
        Assert.Equal(3.5, result, 10);
    }

    [Fact]
    public void TryDivide_OtkazyvaetPriNule()
    {
        Assert.False(Operations.TryDivide(7, 0, out _));
    }

    [Fact]
    public void TrySquareRoot_OtkazyvaetPriOtricatelnom()
    {
        Assert.False(Operations.TrySquareRoot(-1, out _));
    }
}
