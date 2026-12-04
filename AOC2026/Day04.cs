namespace AOC2026;

public class Day04 : Day
{
    private const int DAY_NUMBER = 4;

    private string[] Input { get; }
    public override int DayNumber => DAY_NUMBER;
    private readonly Dictionary<int, char> cache = new();

    public Day04() : base(DAY_NUMBER)
    {
        Input = LoadLines();
    }

    public override string Part1()
    {
        Dictionary<string, int> costPerString = new();

        var totalCost = 0;

        foreach (var input in Input)
        {
            var cost = GetStringCost(input, costPerString);

            costPerString[input] = cost;

            totalCost += cost;
        }

        return $"{totalCost}";
    }

    public override string Part2()
    {
        var totalCost = GetStringCost(string.Concat(Input), new Dictionary<string, int>());

        return $"{totalCost}";
    }

    private int GetStringCost(string line, Dictionary<string, int> knownCosts)
    {
        if (knownCosts.TryGetValue(line, out var cost)) return cost;
        if (line.Length < 2) return 1;

        var distinctCharacters = line.Distinct().Count(t => t != '?');

        if (distinctCharacters < 2) return 1;

        for (var sequenceLength = distinctCharacters; sequenceLength < line.Length; sequenceLength++)
        {
            if (CheckInputForSequenceLength(line, sequenceLength))
            {
                return sequenceLength;
            }
        }

        return line.Length;
    }

    private bool CheckInputForSequenceLength(string line, int sequenceLength)
    {
        cache.Clear();

        for (var i = 0; i < line.Length; ++i)
        {
            if (line[i] == '?') continue;
            if (cache.TryAdd(i % sequenceLength, line[i])) continue;
            if (cache[i % sequenceLength] == line[i]) continue;

            return false;
        }

        return true;
    }
}