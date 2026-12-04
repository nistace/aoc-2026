namespace AOC2026;

public abstract class Day(int day)
{
    private string InputPath { get; } = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Files", $"day{day}.txt");
    public abstract int DayNumber { get; }

    protected string[] LoadLines() => File.ReadAllLines(InputPath);
    protected string LoadText() => File.ReadAllText(InputPath);

    public abstract string Part1();
    public abstract string Part2();
}