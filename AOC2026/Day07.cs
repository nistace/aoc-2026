using System.Text.RegularExpressions;

namespace AOC2026;

public partial class Day07 : Day
{
    private const int DAY_NUMBER = 7;

    private string[] Input { get; }
    public override int DayNumber => DAY_NUMBER;

    public Day07() : base(DAY_NUMBER)
    {
        Input = LoadLines();
    }

    public override string Part1()
    {
        var instructions = Input.Select(Instruction.Parse).ToList();
        var position = Instruction.Process(instructions, "SHOVEL");
        return $"{position.x},{position.y}";
    }

    public override string Part2()
    {
        var instructions = Input.Select(Instruction.Parse).ToList();
        var position = Instruction.Process(instructions, "X");
        return $"{position.x},{position.y}";
    }

    public abstract class Instruction(string id)
    {
        protected string Id => id;

        public static Instruction Parse(string input)
        {
            if (ExactInstruction.TryParse(input, out var exactInstruction)) return exactInstruction;
            if (DiffInstruction.TryParse(input, out var diffInstruction)) return diffInstruction;
            if (BetweenInstruction.TryParse(input, out var betweenInstruction)) return betweenInstruction;

            throw new ArgumentException($"Invalid instruction: {input}");
        }

        public override string ToString() => id;

        public static (int x, int y) Process(List<Instruction> instructions, string target)
        {
            Dictionary<string, (int x, int y)> positions = new();

            while (!positions.ContainsKey(target))
            {
                var processed = 0;
                for (var index = 0; index < instructions.Count; index++)
                {
                    var instruction = instructions[index];

                    if (!instruction.ProcessInto(positions)) continue;
                    instructions.RemoveAt(index);
                    index--;
                    processed++;
                }

                if (processed == 0)
                {
                    throw new ArgumentException($"Cannot process further. Left with {instructions.Count} instructions:\n - {string.Join("\n - ", instructions)}");
                }
            }

            return positions[target];
        }

        protected abstract bool ProcessInto(Dictionary<string, (int x, int y)> positions);
    }

    public partial class ExactInstruction(string id, (int x, int y) position) : Instruction(id)
    {
        public (int x, int y) Position => position;

        [GeneratedRegex(@"(\w+) is at (\d+),(\d+)")]
        private static partial Regex Regex();

        public static bool TryParse(string strInstruction, out ExactInstruction instruction)
        {
            var match = Regex().Match(strInstruction);

            if (match.Success)
            {
                instruction = new ExactInstruction(match.Groups[1].Value, (int.Parse(match.Groups[2].Value), int.Parse(match.Groups[3].Value)));
                return true;
            }

            instruction = default!;
            return false;
        }

        protected override bool ProcessInto(Dictionary<string, (int x, int y)> positions)
        {
            positions[Id] = position;
            return true;
        }

        public override string ToString() => $"{base.ToString()} is at {position.x},{position.y}";
    }

    public partial class DiffInstruction(string id, string reference, (int x, int y) delta) : Instruction(id)
    {
        [GeneratedRegex(@"(\w+) is \+?(\-?\d+),\+?(\-?\d+) from (\w+)")]
        private static partial Regex Regex();

        public static bool TryParse(string strInstruction, out DiffInstruction instruction)
        {
            var match = Regex().Match(strInstruction);

            if (match.Success)
            {
                instruction = new DiffInstruction(match.Groups[1].Value, match.Groups[4].Value, (int.Parse(match.Groups[2].Value), int.Parse(match.Groups[3].Value)));
                return true;
            }

            instruction = default!;
            return false;
        }

        public override string ToString() => $"{base.ToString()} is {delta.x},{delta.y} from {reference}";

        protected override bool ProcessInto(Dictionary<string, (int x, int y)> positions)
        {
            if (positions.TryGetValue(reference, out var referencePosition))
            {
                positions[Id] = (referencePosition.x + delta.x, referencePosition.y + delta.y);
                return true;
            }

            if (positions.TryGetValue(Id, out var idPosition))
            {
                positions[reference] = (idPosition.x - delta.x, idPosition.y - delta.y);
                return true;
            }

            return false;
        }
    }

    public partial class BetweenInstruction(string id, string firstReference, string secondReference) : Instruction(id)
    {
        [GeneratedRegex(@"(\w+) is between (\w+) and (\w+)")]
        private static partial Regex Regex();

        public static bool TryParse(string strInstruction, out BetweenInstruction instruction)
        {
            var match = Regex().Match(strInstruction);

            if (match.Success)
            {
                instruction = new BetweenInstruction(match.Groups[1].Value, match.Groups[2].Value, match.Groups[3].Value);
                return true;
            }

            instruction = default!;
            return false;
        }

        protected override bool ProcessInto(Dictionary<string, (int x, int y)> positions)
        {
            var hasFirstPosition = positions.TryGetValue(firstReference, out var firstPosition);
            var hasSecondPosition = positions.TryGetValue(secondReference, out var secondPosition);
            var hasIdPosition = positions.TryGetValue(Id, out var idPosition);

            if (hasFirstPosition && hasSecondPosition)
            {
                positions[Id] = ((firstPosition.x + secondPosition.x) / 2, (firstPosition.y + secondPosition.y) / 2);
                return true;
            }

            if (hasIdPosition && hasFirstPosition)
            {
                positions[secondReference] = (2 * idPosition.x - firstPosition.x, 2 * idPosition.y - firstPosition.y);
                return true;
            }

            if (hasIdPosition && hasSecondPosition)
            {
                positions[firstReference] = (2 * idPosition.x - secondPosition.x, 2 * idPosition.y - secondPosition.y);
                return true;
            }

            return false;
        }

        public override string ToString() => $"{base.ToString()} is between {firstReference} and {secondReference}";
    }
}