namespace AOC2026;

public class Day01 : Day
{
    private const int DAY_NUMBER = 1;

    private int[] Input { get; }
    public override int DayNumber => DAY_NUMBER;

    public Day01() : base(DAY_NUMBER)
    {
        Input = [.. LoadLines().Select(int.Parse)];
    }

    public override string Part1()
    {
        return $"{Input.Distinct().Select(t => (value: t, amount: Input.Count(s => s == t))).OrderByDescending(t => t.amount).Take(3).Aggregate(1, (t, s) => t * s.value)}";
    }

    public override string Part2()
    {
        return $"{Input.Distinct().Select(t => (value: t, amount: Input.Count(s => s == t))).OrderBy(t => t.amount).Take(3).Aggregate(1, (t, s) => t * s.value)}";
    }
}