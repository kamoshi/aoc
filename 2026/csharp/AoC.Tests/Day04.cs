using AoC.Solutions;

namespace AoC.Tests;

public class Day04Tests
{
    [Fact]
    public void Part1_Example()
    {
        const string input = """
            rgbrgbrgbr
            ?rv
            o??v???y
            ??bg?v??
            ??b?????
            ???
            """;

        var solution = new Day04(input);

        Assert.Equal(16, solution.SolveA());
    }

    [Fact]
    public void Part2_Example()
    {
        const string input = """
            rro??
            ?g
            ?g???
            ??r?????
            ??g?
            ??
            yy?v?o
            ???v
            b?g??
            ?y??v?or
            ????r?o
            ??
            ?????
            ?r??v?r
            """;

        var solution = new Day04(input);

        Assert.Equal(16, solution.SolveB());
    }
}
