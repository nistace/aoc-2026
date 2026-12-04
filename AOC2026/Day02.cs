namespace AOC2026;

public class Day02 : Day
{
    private const int DAY_NUMBER = 2;

    private string Input { get; }
    public override int DayNumber => DAY_NUMBER;

    public Day02() : base(DAY_NUMBER)
    {
        Input = LoadText().Trim();
    }

    public override string Part1()
    {
        var indexes = new Dictionary<char, int> { { 'r', 0 }, { 'o', 1 }, { 'y', 2 }, { 'g', 3 }, { 'b', 4 }, { 'v', 5 } };

        var distance = Input.Aggregate((position: 'r', distance: 0),
                (state, next) =>
                {
                    var position = indexes[state.position];
                    var nextPosition = indexes[next];

                    var distance = nextPosition - position;

                    if (distance <= 0) distance += 6;

                    return (next, state.distance + distance);
                })
            .distance;

        return $"{distance}";
    }

    public override string Part2()
    {
        var indexes = new Dictionary<char, int> { { 'r', 0 }, { 'o', 1 }, { 'y', 2 }, { 'g', 3 }, { 'b', 4 }, { 'v', 5 } };

        var bestDistance = 1
                           + indexes.OrderByDescending(t => t.Value == 0 ? 6 : t.Value)
                               .Select(t => t.Key)
                               .Aggregate((distance: 0, seenNodes: 0),
                                   (current, position) =>
                                   {
                                       if (Input.Length == current.seenNodes) return current;

                                       var positions_count = Input.Count(c => c == position);

                                       if (positions_count == 0) return (current.distance - 1, current.seenNodes);

                                       return (current.distance + positions_count * 6 - 1, current.seenNodes + positions_count);
                                   })
                               .distance;

        return $"{bestDistance}";
    }
}