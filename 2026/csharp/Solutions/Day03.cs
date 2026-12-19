namespace AoC.Solutions;

readonly record struct Point(int Row, int Col)
{
    public bool FormsSquare(int length, in HashSet<Point> set)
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
}

class Day03(string text)
{
    public int SolveA()
    {
        var positions = text
            .Trim()
            .Split("\n")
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

        var maxRow = positions.Max(p => p.Row);
        var maxCol = positions.Max(p => p.Col);
        var max = maxRow > maxCol ? maxRow : maxCol;

        return positions
            .SelectMany(p => Enumerable.Range(1, max)
                .Where(size => p.FormsSquare(size, positions))
                .Select(size => (Size: size, Point: p))
            )
            .Count();
    }
}
