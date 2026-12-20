namespace AoC.Solutions;

enum Color : ushort
{
    Red = 0,
    Orange = 1,
    Yellow = 2,
    Green = 3,
    Blue = 4,
    Violet = 5
}

static class ColorExt
{
    public static int DistanceTo(this Color curr, Color next)
    {
        return ((int)next - (int)curr + 5) % 6 + 1;
    }
}

static class CharExt
{
    public static Color ToColor(this char text) {
        return text switch
        {
            'r' => Color.Red,
            'o' => Color.Orange,
            'y' => Color.Yellow,
            'g' => Color.Green,
            'b' => Color.Blue,
            'v' => Color.Violet,
            _ => throw new Exception($"Unknown color: {text}")
        };
    }
}

[Solution(2)]
class Day02(string Text)
{
    public int SolveA()
    {
        var colors = Text
            .Trim()
            .Select(x => x.ToColor());

        return FindDistance(colors);
    }

    public int SolveB()
    {
        var colors = Text
            .Trim()
            .Select(x => x.ToColor())
            .OrderByDescending(x => Color.Red.DistanceTo(x));

        return FindDistance(colors);
    }

    private static int FindDistance(IEnumerable<Color> colors)
    {
        return colors
            .Aggregate(
                (Color: Color.Red, Distance: 0),
                (acc, next) => (next, acc.Distance + acc.Color.DistanceTo(next)))
            .Distance;
    }
}
