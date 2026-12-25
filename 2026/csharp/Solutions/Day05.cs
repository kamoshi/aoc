using System.Globalization;

namespace AoC.Solutions;

[Solution(5)]
class Day05(string text)
{
    abstract record Node
    {
        public sealed record Append(int Value) : Node;
        public sealed record Mul(int Value) : Node;
        public sealed record Div(int Value) : Node;
        public sealed record Replace(char From, char To) : Node;
        public sealed record Oct : Node;
        public sealed record Bksp : Node;

        public int Apply(int value)
        {
            return this switch
            {
                Append(var digit) =>
                    value == 0
                        ? digit
                        : int.Parse($"{value}{digit}", CultureInfo.InvariantCulture),

                Mul(var factor) =>
                    checked(value * factor),

                Div(var divisor) =>
                    value / divisor,

                Replace(var a, var b) =>
                    int.Parse(value.ToString(CultureInfo.InvariantCulture).Replace(a, b), CultureInfo.InvariantCulture),

                Oct =>
                    int.Parse(Convert.ToString(value, 8), CultureInfo.InvariantCulture),

                Bksp =>
                    value / 10,

                _ => throw new ArgumentException(),
            };
        }
    }

    class Parser
    {
        private static bool Number(string s, out int num) => int.TryParse(s, CultureInfo.InvariantCulture, out num);

        public static Node Parse(string input)
        {
            input = input.Trim();

            if (input == "oct")
                return new Node.Oct();

            if (input == "bksp")
                return new Node.Bksp();

            if (input.StartsWith('*') && Number(input[1..], out var mul))
                return new Node.Mul(mul);

            if (input.StartsWith('/') && Number(input[1..], out var div))
                return new Node.Div(div);

            var arrow = input.IndexOf("->");
            if (arrow >= 0)
            {
                var a = input[..arrow];
                var b = input[(arrow + 2)..];

                if (char.TryParse(a, out var aChar) && char.TryParse(b, out var bChar))
                    return new Node.Replace(aChar, bChar);
            }

            if (Number(input, out var res))
            {
                return new Node.Append(res);
            }

            throw new FormatException($"Invalid node: {input}");
        }
    }

    public int SolveA()
    {
        var nodes = text
            .Trim()
            .Split(' ')
            .Select(item => Parser.Parse(item[1..^1]))
            .ToList();

        var set = new HashSet<int> { 0 };

        void Search(int value, int depth)
        {
            if (depth == 3)
                return;

            foreach (var node in nodes)
            {
                var next = node.Apply(value);

                set.Add(next);

                Search(next, depth + 1);
            }
        }

        Search(0, 0);

        return set.Sum();
    }

    public int SolveB()
    {
        var nodes = text
            .Trim()
            .Split(' ')
            .Select(item => Parser.Parse(item[1..^1]))
            .ToList();

        var visited = new HashSet<int>();

        void Search(int value, int depth)
        {
            if (!visited.Add(value))
                return;

            foreach (var node in nodes)
            {
                var next = node.Apply(value);
                if (next > 9999)
                    continue;

                Search(next, depth + 1);
            }
        }

        Search(0, 0);

        return visited.Sum();
    }
}
