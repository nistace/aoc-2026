using System.Text;

namespace AOC2026;

public class Day08 : Day
{
    private const int DAY_NUMBER = 8;

    private string[] Input { get; }
    public override int DayNumber => DAY_NUMBER;

    public Day08() : base(DAY_NUMBER)
    {
        Input = LoadLines();
    }

    public override string Part1()
    {
        var seed = Input[0].Split(": ")[1];
        var start = int.Parse(Input[1].Split(": ")[1]);
        var length = int.Parse(Input[2].Split(": ")[1]);

        var seedExtendedBuilder = new StringBuilder(seed);

        for (var index = 0; seedExtendedBuilder.Length < start + length; index++)
        {
            var substr = seedExtendedBuilder.ToString().Substring(index, index + 1);

            for (var i = substr.Length - 1; i >= 0; i--)
            {
                seedExtendedBuilder.Append(substr[i]);
            }
        }

        return seedExtendedBuilder.ToString().Substring(start - 1, length);
    }

    public override string Part2()
    {
        var offset = 100000000000000L;
        var seed = Input[0].Split(": ")[1];
        var start = int.Parse(Input[1].Split(": ")[1]);
        var length = int.Parse(Input[2].Split(": ")[1]);

        var resultBuilder = new StringBuilder();

        for (var i = 0; i < length; ++i)
        {
            resultBuilder.Append(EvaluateCharacterAtPosition(seed, offset + start + i -1));
        }

        return resultBuilder.ToString();
    }

    private static char EvaluateCharacterAtPosition(string seed, long index)
    {
        if (index < seed.Length)
        {
            return seed[(int)index];
        }

        // Map the index to where it was copied from. For that I use the fact that with every new copy offset of the seed, we get a total added length of 1 + ... + n, which equals n * (n+1) / 2. By reverting the formula I calculate n based on that value. 
        var n = (Math.Sqrt(1 + 8 * (index - seed.Length)) - 1) / 2;
        // That's the integer part of the n above. The rest is how far we are from that n. For instance 3 gives the result 6 (1 + 2 + 3) ; 7 doesn't map to an integer n, but I will call 3 its "anchor", with a delta of 1.
        var nAnchor = (long)n;
        // Use the same formula forward to get the value for the anchor. Also don't forget the initial length of the seed.
        var nAnchorIndex = nAnchor * (nAnchor + 1) / 2 + seed.Length;
        // If index was nAnchor, it would be copied from nAnchor * 2
        var nAnchorOrigin = nAnchor * 2;
        // Difference between our index and its anchor (negative value)
        var nDelta = nAnchorIndex - index;
        // Remove the difference to get the origin for the actual index, since the string are copied in revered order
        var nOrigin = nAnchorOrigin + nDelta;

        return EvaluateCharacterAtPosition(seed, nOrigin);
    }
}