namespace AoC;

[AttributeUsage(AttributeTargets.Class)]
public sealed class SolutionAttribute(int day) : Attribute
{
    public int Day { get; } = day;
}

public interface ISolution
{
    int Day { get; }

    string SolveA();

    string SolveB();
}

public interface ISolutionFactory
{
    ISolution Create(int day);
}
