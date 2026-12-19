namespace AoC.Solutions;

class Day01(string Text)
{
    public int SolveA()
    {
        return Solve(Comparer<int>.Create((a, b) => b.CompareTo(a)));
    }

    public int SolveB()
    {
        return Solve(Comparer<int>.Create((a, b) => a.CompareTo(b)));
    }

    private int Solve(Comparer<int> comparer)
    {
        return Text
            .Trim()
            .Split(Environment.NewLine)
            .GroupBy(x => x)
            .ToDictionary(g => g.Key, g => g.Count())
            .ToList()
            .OrderBy(x => x.Value, comparer)
            .Take(3)
            .Select(g => int.Parse(g.Key))
            .Aggregate(1, (acc, key) => acc * key);
    }
}
