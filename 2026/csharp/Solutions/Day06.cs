namespace AoC.Solutions;

[Solution(6)]
public class Day06(string text)
{
    public int SolveA()
    {
        var data = Parse();
        var graph = ConstructGraph(data);

        var corners = graph
            .Where(x => x.Value.Count == 2)
            .Select(x => x.Key)
            .ToArray();

        var distances = corners
            .Select(corner => Bfs(graph, corner))
            .ToArray();

        return graph.Keys.MinBy(node => distances.Max(d => d[node]));
    }

    public int SolveB()
    {
        var data = Parse();
        var graph = ConstructGraph(data);

        var corners = graph
            .Where(x => x.Value.Count == 2)
            .Select(x => x.Key)
            .ToArray();

        var distances = corners
            .Select(corner => Bfs(graph, corner))
            .ToArray();

        throw new NotImplementedException();
    }

    private (int, int[])[] Parse()
    {
        return text
            .Trim()
            .Split(Environment.NewLine)
            .Select(line => line.Split('-', ',') switch
            {
                [var id, .. var rest] =>
                    (int.Parse(id), rest.Select(int.Parse).ToArray()),
                _ => throw new Exception(),
            })
            .ToArray();
    }

    private static Dictionary<int, HashSet<int>> ConstructGraph((int, int[])[] data)
    {
        var graph = new Dictionary<int, HashSet<int>>();

        foreach (var (id, others) in data)
        {
            graph.TryAdd(id, []);

            foreach (var other in others)
            {
                graph.TryAdd(other, []);

                graph[id].Add(other);
                graph[other].Add(id);
            }
        }

        return graph;
    }

    private static Dictionary<int, int> Bfs(Dictionary<int, HashSet<int>> graph, int start)
    {
        var queue = new Queue<int>([start]);
        var distances = new Dictionary<int, int>()
        {
            [start] = 0
        };

        while (queue.TryDequeue(out var current))
        {
            foreach (var neighbor in graph[current])
            {
                if (distances.ContainsKey(neighbor))
                    continue;

                distances[neighbor] = distances[current] + 1;
                queue.Enqueue(neighbor);
            }
        }

        return distances;
    }
}
