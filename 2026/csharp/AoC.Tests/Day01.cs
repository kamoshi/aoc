using AoC.Solutions;

namespace AoC.Tests;

public class Day01
{
    private const string SampleInput = """
        57
        57
        55
        57
        76
        78
        57
        45
        43
        78
        43
        76
        43
        78
        57
        45
        57
        76
        43
        43
        76
        """;

    [Fact]
    public void SolveA_WithSampleInput_ReturnsExpectedProduct()
    {
        var solver = new Solutions.Day01(SampleInput);

        var result = solver.SolveA();

        Assert.Equal(186276, result);
    }

    [Fact]
    public void SolveB_WithSampleInput_ReturnsExpectedProduct()
    {
        var solver = new Solutions.Day01(SampleInput);

        var result = solver.SolveB();

        Assert.Equal(193050, result);
    }
}
