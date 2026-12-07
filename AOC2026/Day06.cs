namespace AOC2026;

public class Day06 : Day
{
    private const int DAY_NUMBER = 6;

    private string[] Input { get; }
    public override int DayNumber => DAY_NUMBER;

    public Day06() : base(DAY_NUMBER)
    {
        Input = LoadLines();
    }

    public override string Part1()
    {
        var connections = ParseInput();

        while (connections.Count > 1)
        {
            var edgesAndCorners = connections.Where(t => t.Value.Count < 4).Select(t => t.Key).ToHashSet();

            foreach (var edgeOrCorner in edgesAndCorners)
            {
                connections.Remove(edgeOrCorner);

                foreach (var nodeConnections in connections.Values)
                {
                    nodeConnections.Remove(edgeOrCorner);
                }
            }
        }

        return connections.First().Key;
    }

    public override string Part2()
    {
        const string origin = "2026";

        (int x, int y) coord1 = (47, 30);
        (int x, int y) coord2 = (29, 59);
        (int x, int y) coord3 = (56, 35);

        var connections = ParseInput();

        var distancesFrom2026 = EvaluateDistances(connections, origin);

        var distanceFrom1 = distancesFrom2026["1"];
        var distanceFrom2 = distancesFrom2026["2"];
        var distanceFrom3 = distancesFrom2026["3"];

        for (var d1dx = -distanceFrom1; d1dx <= distanceFrom1; d1dx++)
        {
            var d1dy = distanceFrom1 + d1dx;

            var candidates = new (int x, int y)[] { (coord1.x - d1dx, coord1.y - d1dy), (coord1.x + d1dx, coord1.y - d1dy), (coord1.x - d1dx, coord1.y + d1dy), (coord1.x + d1dx, coord1.y + d1dy) };

            foreach (var candidate in candidates)
            {
                if (distanceFrom1 != Math.Abs(coord1.x - candidate.x) + Math.Abs(coord1.y - candidate.y)) continue;
                if (distanceFrom2 != Math.Abs(coord2.x - candidate.x) + Math.Abs(coord2.y - candidate.y)) continue;
                if (distanceFrom3 != Math.Abs(coord3.x - candidate.x) + Math.Abs(coord3.y - candidate.y)) continue;

                Console.WriteLine($"Valid candidate: {candidate.x},{candidate.y}");
            }
        }

        return "Not found...";
    }

    private Dictionary<string, int> EvaluateDistances(IReadOnlyDictionary<string, HashSet<string>> map, string origin)
    {
        var distances = new Dictionary<string, int> { { origin, 0 } };
        var nodesToPropagate = new List<string> { origin };
        var visitedNodes = new HashSet<string>();

        while (nodesToPropagate.Count > 0)
        {
            var node = nodesToPropagate[0];
            nodesToPropagate.RemoveAt(0);
            visitedNodes.Add(node);

            foreach (var nodeNeighbour in map[node])
            {
                if (visitedNodes.Contains(nodeNeighbour)) continue;
                if (nodesToPropagate.Contains(nodeNeighbour)) continue;

                distances[nodeNeighbour] = distances[node] + 1;
                nodesToPropagate.Add(nodeNeighbour);
            }
        }

        return distances;
    }

    private Dictionary<string, HashSet<string>> ParseInput()
    {
        Dictionary<string, HashSet<string>> Connections = new();

        foreach (var input in Input)
        {
            var first = input.Trim().Split('-')[0].Trim();

            if (!Connections.TryGetValue(first, out var firstConnections))
            {
                firstConnections = [];
                Connections.Add(first, firstConnections);
            }

            foreach (var second in input.Trim().Split('-')[1].Split(','))
            {
                if (!Connections.TryGetValue(second, out var secondConnections))
                {
                    secondConnections = [];
                    Connections.Add(second, secondConnections);
                }

                firstConnections.Add(second);
                secondConnections.Add(first);
            }
        }

        return Connections;
    }
}