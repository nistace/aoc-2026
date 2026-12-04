namespace AOC2026;

public class Day03 : Day
{
    private const int DAY_NUMBER = 3;

    private string[] Input { get; }
    public override int DayNumber => DAY_NUMBER;

    public Day03() : base(DAY_NUMBER)
    {
        Input = [.. LoadLines()];
    }

    public override string Part1()
    {
        var coordinates = Input.SelectMany((t, y) => t.Select((c, x) => (c, x, y))).Where(t => t.c == '#').Select(t => (t.x, t.y)).ToList();

        var count = 0;

        for (var topLeftIndex = 0; topLeftIndex < coordinates.Count; topLeftIndex++)
        {
            var topLeft = coordinates[topLeftIndex];

            for (var topRightIndex = topLeftIndex + 1; topRightIndex < coordinates.Count; topRightIndex++)
            {
                var topRight = coordinates[topRightIndex];

                if (topRight.y != topLeft.y) continue;
                if (topRight.x <= topLeft.x) continue;

                var distance = topRight.x - topLeft.x;

                if (!coordinates.Contains((topLeft.x, topLeft.y + distance))) continue;
                if (!coordinates.Contains((topRight.x, topRight.y + distance))) continue;

                count++;
            }
        }

        return $"{count}";
    }

    public override string Part2()
    {
        var coordinates = Input.SelectMany((t, y) => t.Select((c, x) => (c, x, y))).Where(t => t.c == '#').Select(t => (t.x, t.y)).ToList();

        var count = 0;

        for (var firstCornerIndex = 0; firstCornerIndex < coordinates.Count; firstCornerIndex++)
        {
            var firstCorner = coordinates[firstCornerIndex];

            for (var nextCornerIndex = firstCornerIndex + 1; nextCornerIndex < coordinates.Count; nextCornerIndex++)
            {
                var nextCorner = coordinates[nextCornerIndex];

                if (nextCorner.y < firstCorner.y) continue;
                if (nextCorner.x <= firstCorner.x) continue;

                var deltaX = nextCorner.x - firstCorner.x;
                var deltaY = nextCorner.y - firstCorner.y;

                if (!coordinates.Contains((nextCorner.x - deltaY, nextCorner.y + deltaX))) continue;
                if (!coordinates.Contains((firstCorner.x - deltaY, firstCorner.y + deltaX))) continue;

                count++;
            }
        }

        return $"{count}";
    }
}