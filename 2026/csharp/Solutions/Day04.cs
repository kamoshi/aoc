using System.Numerics;

namespace AoC.Solutions;

[Solution(4)]
class Day04(string text)
{
    [Flags]
    enum Color : ushort
    {
        Unknown = 0,
        Red = 1 << 0,
        Orange = 1 << 1,
        Yellow = 1 << 2,
        Green = 1 << 3,
        Blue = 1 << 4,
        Violet = 1 << 5,
    }

    static Color CharToColor(char character)
    {
        return character switch
        {
            '?' => Color.Unknown,
            'r' => Color.Red,
            'o' => Color.Orange,
            'y' => Color.Yellow,
            'g' => Color.Green,
            'b' => Color.Blue,
            'v' => Color.Violet,
            _ => throw new Exception($"Bad char {character}"),
        };
    }

    static int FindMinRepetition(Color[] colors)
    {
        for (int size = 1; size < colors.Length; size++)
        {
            var valid = true;

            for (int i = 0; i < size; i++)
            {
                var combined = colors
                    .Where((_, index) => index % size == i)
                    .Aggregate(Color.Unknown, (a, b) => a | b);

                if (BitOperations.PopCount((uint)combined) > 1)
                {
                    valid = false;
                    break;
                }
            }

            if (valid)
                return size;
        }

        return colors.Length;
    }

    public int SolveA()
    {
        var barcodes = text
            .Trim()
            .Split(Environment.NewLine)
            .Select(x => x.ToCharArray().Select(CharToColor).ToArray())
            .ToArray();

        return barcodes.Sum(FindMinRepetition);
    }

    public int SolveB()
    {
        var barcode = text
            .Trim()
            .Replace(Environment.NewLine, "")
            .Select(CharToColor)
            .ToArray();


        return FindMinRepetition(barcode);
    }
}
