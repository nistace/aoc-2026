using System.Text.RegularExpressions;

namespace AOC2026;

public partial class Day05 : Day
{
    private const int DAY_NUMBER = 5;

    private string Input { get; }
    public override int DayNumber => DAY_NUMBER;

    public Day05() : base(DAY_NUMBER)
    {
        Input = LoadText().Trim();
    }

    public override string Part1()
    {
        HashSet<long> possibleValues = [0];

        AddAllPossibilitiesPart1(0, Button.Parse(Input), possibleValues, 3);

        return possibleValues.Sum().ToString();
    }

    private static void AddAllPossibilitiesPart1(long value, IReadOnlyList<Button> buttons, HashSet<long> possibleValues, int moreButtonsToPress)
    {
        foreach (var button in buttons)
        {
            var afterPressValue = button.Apply(value);

            possibleValues.Add(afterPressValue);

            if (moreButtonsToPress > 1)
            {
                AddAllPossibilitiesPart1(afterPressValue, buttons, possibleValues, moreButtonsToPress - 1);
            }
        }
    }

    public override string Part2()
    {
        HashSet<long> possibleValues = [0];

        AddAllPossibilitiesPart2(0, Button.Parse(Input), possibleValues);

        return possibleValues.Sum().ToString();
    }

    private static void AddAllPossibilitiesPart2(long value, IReadOnlyList<Button> buttons, HashSet<long> possibleValues)
    {
        foreach (var button in buttons)
        {
            var afterPressValue = button.Apply(value);

            if (afterPressValue < 10000 && possibleValues.Add(afterPressValue))
            {
                AddAllPossibilitiesPart2(afterPressValue, buttons, possibleValues);
            }
        }
    }

    private abstract class Button
    {
        public abstract long Apply(long input);
        public abstract string Display();

        public static Button[] Parse(string input) => input.Trim()
            .Split(' ')
            .Select<string, Button>(t =>
            {
                if (BackspaceButton.TryParse(t, out var backspaceButton)) return backspaceButton;
                if (OctalButton.TryParse(t, out var octalButton)) return octalButton;
                if (AppendDigitButton.TryParse(t, out var appendDigitButton)) return appendDigitButton;
                if (ReplaceButton.TryParse(t, out var replaceButton)) return replaceButton;
                if (MultiplyButton.TryParse(t, out var multiplyButton)) return multiplyButton;
                if (DivideButton.TryParse(t, out var divideButton)) return divideButton;

                throw new ArgumentException($"Failed to parse {t}");
            })
            .ToArray();
    }

    private class BackspaceButton : Button
    {
        private static BackspaceButton Instance { get; } = new();

        public override long Apply(long input) => input / 10;
        public override string Display() => "[bksp]";

        public static bool TryParse(string input, out BackspaceButton button)
        {
            button = Instance;
            return input == "[bksp]";
        }
    }

    private class OctalButton : Button
    {
        private static OctalButton Instance { get; } = new();

        public override long Apply(long input) => long.Parse(Convert.ToString(input, 8));
        public override string Display() => "[oct]";

        public static bool TryParse(string input, out OctalButton button)
        {
            button = Instance;
            return input == "[oct]";
        }
    }

    private class AppendDigitButton : Button
    {
        private readonly byte _value;

        private AppendDigitButton(byte value)
        {
            _value = value;
        }

        public override long Apply(long input) => input * 10 + _value;
        public override string Display() => $"[{_value}]";

        public static bool TryParse(string input, out AppendDigitButton button)
        {
            if (byte.TryParse(input.AsSpan(1, input.Length - 2), out var value))
            {
                button = new AppendDigitButton(value);
                return true;
            }

            button = default!;
            return false;
        }
    }

    private partial class ReplaceButton : Button
    {
        [GeneratedRegex(@"\[(\d+)\->(\d+)\]")]
        private static partial Regex Regex();

        private readonly string _from;
        private readonly string _to;

        private ReplaceButton(string from, string to)
        {
            _from = from;
            _to = to;
        }

        public override long Apply(long input) => long.Parse($"{input}".Replace(_from, _to));
        public override string Display() => $"[{_from}->{_to}]";

        public static bool TryParse(string input, out ReplaceButton button)
        {
            var match = Regex().Match(input);
            if (match.Success)
            {
                button = new ReplaceButton(match.Groups[1].Value, match.Groups[2].Value);
                return true;
            }

            button = default!;
            return false;
        }
    }

    private partial class MultiplyButton : Button
    {
        [GeneratedRegex(@"\[\*(\d+)\]")]
        private static partial Regex Regex();

        private readonly byte _value;

        private MultiplyButton(byte value)
        {
            _value = value;
        }

        public override long Apply(long input) => input * _value;
        public override string Display() => $"[*{_value}]";

        public static bool TryParse(string input, out MultiplyButton button)
        {
            var match = Regex().Match(input);
            if (match.Success && byte.TryParse(match.Groups[1].Value, out var value))
            {
                button = new MultiplyButton(value);
                return true;
            }

            button = default!;
            return false;
        }
    }

    private partial class DivideButton : Button
    {
        [GeneratedRegex(@"\[/(\d+)\]")]
        private static partial Regex Regex();

        private readonly byte _value;

        private DivideButton(byte value)
        {
            _value = value;
        }

        public override long Apply(long input) => input / _value;
        public override string Display() => $"[/{_value}]";

        public static bool TryParse(string input, out DivideButton button)
        {
            var match = Regex().Match(input);
            if (match.Success && byte.TryParse(match.Groups[1].Value, out var value))
            {
                button = new DivideButton(value);
                return true;
            }

            button = default!;
            return false;
        }
    }
}