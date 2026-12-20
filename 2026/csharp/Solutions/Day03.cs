namespace AoC.Solutions;

readonly record struct Point(int Row, int Col)
{
    public bool FormsSquare(int length, HashSet<Point> set)
    {
        var right = new Point(this.Row, this.Col + length);
        if (!set.Contains(right))
            return false;

        var bottom = new Point(this.Row + length, this.Col);
        if (!set.Contains(bottom))
            return false;

        var across = new Point(this.Row + length, this.Col + length);
        return set.Contains(across);
    }

    public int FormsSquareRotated(Point other, HashSet<Point> set)
    {
        var dr = other.Row - Row;
        var dc = other.Col - Col;
        var count = 0;

        // Clockwise
        var a = new Point(Row - dc, Col + dr);
        var b = new Point(other.Row - dc, other.Col + dr);

        if (set.Contains(a) && set.Contains(b))
            count++;

        // Counterclockwise
        a = new Point(Row + dc, Col - dr);
        b = new Point(other.Row + dc, other.Col - dr);

        if (set.Contains(a) && set.Contains(b))
            count++;

        return count;
    }
}

[Solution(3)]
class Day03(string text)
{
    public int SolveA()
    {
        var positions = GatherPoints();
        var max = CalcMaxSize(positions);

        return positions
            .SelectMany(p => Enumerable.Range(1, max)
                .Where(size => p.FormsSquare(size, positions))
                .Select(size => (Size: size, Point: p))
            )
            .Count();
    }

    public int SolveB()
    {
        var positions = GatherPoints();
        var points = positions.ToArray();
        var hits = 0;

        for (var i = 0; i < points.Length; i++)
        {
            for (var j = i + 1; j < points.Length; j++)
            {
                var a = points[i];
                var b = points[j];
                hits += a.FormsSquareRotated(b, positions);
            }
        }

        return hits / 4;
    }

    private HashSet<Point> GatherPoints()
    {
        return text
            .Trim()
            .Split(Environment.NewLine)
            .Index()
            .SelectMany(line =>
                line.Item
                    .Index()
                    .Select(c =>
                        (Position: new Point(line.Index, c.Index), Char: c.Item)
                    )
            )
            .Where(e => e.Char == '#')
            .Select(e => e.Position)
            .ToHashSet();
    }

    private static int CalcMaxSize(in HashSet<Point> positions)
    {
        var maxRow = positions.Max(p => p.Row);
        var maxCol = positions.Max(p => p.Col);
        return maxRow > maxCol ? maxRow : maxCol;
    }
}
