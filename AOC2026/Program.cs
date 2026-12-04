using System.Diagnostics;
using System.Reflection;
using AOC2026;

var totalMs = 0L;
var stopwatch = new Stopwatch();

for (var i = 1; i <= 12; ++i)
{
    var type = Assembly.GetExecutingAssembly().GetTypes().SingleOrDefault(t => t.Name == $"Day{i:00}");

    if (type == null) continue;
    if (Activator.CreateInstance(type) is not Day day) continue;

    stopwatch.Restart();
    Console.WriteLine($"Day {day.DayNumber} Part 1: {day.Part1()}");
    stopwatch.Stop();
    totalMs += stopwatch.ElapsedMilliseconds;
    Console.WriteLine($"{stopwatch.ElapsedMilliseconds}ms");

    stopwatch.Restart();
    Console.WriteLine($"Day {day.DayNumber} Part 2: {day.Part2()}");
    stopwatch.Stop();
    totalMs += stopwatch.ElapsedMilliseconds;
    Console.WriteLine($"{stopwatch.ElapsedMilliseconds}ms");
}

Console.WriteLine($"Total time: {totalMs}ms");