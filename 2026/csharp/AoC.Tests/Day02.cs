using AoC.Solutions;

namespace AoC.Tests;

public class Day02Tests
{
    [Theory]
    [InlineData("obbvb", 16)]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    public void SolveA_ReturnsExpectedDistance(string input, int expected)
    {
        var solution = new Day02(input);

        Assert.Equal(expected, solution.SolveA());
    }

    [Theory]
    [InlineData("rybryb", 32)]
    [InlineData("vrvbvg", 33)]
    [InlineData("groovyyoyo", 55)]
    [InlineData("roygbvroygbvroygbv", 103)]
    public void SolveB_ReturnsExpectedDistance(string input, int expected)
    {
        var solution = new Day02(input);

        Assert.Equal(expected, solution.SolveB());
    }
}
