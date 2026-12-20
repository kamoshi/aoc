using AoC.Solutions;

namespace AoC.Tests;

public class Day03Tests
{
    [Theory]
    [InlineData("""
        #...#
        .....
        .....
        .....
        #...#
        """, 1)]
    [InlineData("""
        .#..#
        .....
        .....
        .#..#
        .....
        """, 1)]
    [InlineData("""
        .....
        .....
        .##..
        .##..
        .....
        """, 1)]
    [InlineData("""
        #.###
        .##.#
        ##.##
        .#.#.
        .##.#
        """, 1)]
    [InlineData("""
        #..#
        .##.
        .##.
        #..#
        """, 2)]
    [InlineData("""
        #...#
        .....
        ..#.#
        .....
        #.#.#
        """, 2)]
    [InlineData("""
        #...#..
        .......
        ..#...#
        .......
        #...#..
        .......
        ..#...#
        """, 2)]
    [InlineData("""
        .##..
        .##.#
        .....
        #.##.
        ..##.
        """, 2)]
    [InlineData("""
        #.#.#
        .....
        #.#.#
        .....
        #.#.#
        """, 5)]
    [InlineData("""
        #####
        #####
        #####
        #####
        #####
        """, 30)]
    public void SolveA_ReturnsExpectedSquareCount(string input, int expected)
    {
        var solution = new Day03(input);

        Assert.Equal(expected, solution.SolveA());
    }

    [Theory]
    [InlineData("""
        #...#
        .....
        .....
        .....
        #...#
        """, 1)]
    [InlineData("""
        .#...
        ....#
        .....
        #....
        ...#.
        """, 1)]
    [InlineData("""
        ..#..
        .....
        #...#
        .....
        ..#..
        """, 1)]
    [InlineData("""
        ....#..
        .......
        #......
        .......
        ......#
        .......
        ..#....
        """, 1)]
    [InlineData("""
        #..#..#
        .......
        .......
        #..#..#
        .......
        .......
        #..#..#
        """, 6)]
    [InlineData("""
        ..#....
        ....#..
        .#....#
        ...#...
        #....#.
        ..#....
        ....#..
        """, 6)]
    [InlineData("""
        #.###
        .##.#
        ##.##
        .#.#.
        .##.#
        """, 5)]
    [InlineData("""
        #######
        #######
        #######
        #######
        #######
        #######
        #######
        """, 196)]
    public void SolveB_ReturnsExpectedSquareCount(string input, int expected)
    {
        var solution = new Day03(input);

        Assert.Equal(expected, solution.SolveB());
    }
}
