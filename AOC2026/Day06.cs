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

        while (Connections.Count > 1)
        {
            var edgesAndCorners = Connections.Where(t => t.Value.Count < 4).Select(t => t.Key).ToHashSet();

            foreach (var edgeOrCorner in edgesAndCorners)
            {
                Connections.Remove(edgeOrCorner);

                foreach (var nodeConnections in Connections.Values)
                {
                    nodeConnections.Remove(edgeOrCorner);
                }
            }
        }

        return Connections.First().Key;
    }

    public override string Part2()
    {
        return "";
    }
}