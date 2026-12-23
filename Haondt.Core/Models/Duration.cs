using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Haondt.Core.Models
{
    public readonly partial record struct Duration(TimeSpan Value)
    {
        private const string NumberRegex = @"[0-9]*\.?[0-9]+";
        [GeneratedRegex(
            @"\A\s*" +
            @"(?:(?<neg>-)\s*(?=[0-9.]))?" +
            @"(?:(?<y>" + NumberRegex + @")\s*y\s*)?" +
            @"(?:(?<w>" + NumberRegex + @")\s*w\s*)?" +
            @"(?:(?<d>" + NumberRegex + @")\s*d\s*)?" +
            @"(?:(?<h>" + NumberRegex + @")\s*h\s*)?" +
            @"(?:(?<m>" + NumberRegex + @")\s*m(?!s)\s*)?" +
            @"(?:(?<s>" + NumberRegex + @")\s*s\s*)?" +
            @"(?:(?<ms>" + NumberRegex + @")\s*ms\s*)?" +
            @"\z")]
        private static partial Regex DurationRegex();

        private static readonly (string Unit, long Ticks)[] Units =
        [
            ("y", 365 * TimeSpan.TicksPerDay),
            ("w", 7 * TimeSpan.TicksPerDay),
            ("d", TimeSpan.TicksPerDay),
            ("h", TimeSpan.TicksPerHour),
            ("m", TimeSpan.TicksPerMinute),
            ("s", TimeSpan.TicksPerSecond),
            ("ms", TimeSpan.TicksPerMillisecond),
        ];

        public static Duration Zero => new(TimeSpan.Zero);
        public static Duration MinValue => new(TimeSpan.MinValue);
        public static Duration MaxValue => new(TimeSpan.MaxValue);

        private static DetailedResult<Duration, Exception> TryParseInternal(string value)
        {
            if (value is null)
                return new(new ArgumentNullException(nameof(value)));
            value = value.Trim();
            if (value == "")
                return new(Zero);

            var match = DurationRegex().Match(value);
            if (!match.Success)
                return new(Invalid(value, "is not a valid duration"));

            try
            {
                decimal ticks = 0;
                foreach (var (unit, ticksPerUnit) in Units)
                {
                    var group = match.Groups[unit];
                    if (group.Success)
                        ticks += decimal.Parse(group.ValueSpan, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture) * ticksPerUnit;
                }
                if (match.Groups["neg"].Success)
                    ticks = -ticks;
                return new(new Duration(new TimeSpan((long)decimal.Round(ticks, MidpointRounding.AwayFromZero))));
            }
            catch (OverflowException)
            {
                return new(Invalid(value, "is too large"));
            }
        }

        public static Duration Parse(string value)
        {
            var result = TryParseInternal(value);
            if (result.IsSuccessful)
                return result.Value;
            throw result.Reason;
        }

        public static bool TryParse(string value, out Duration duration)
        {
            var result = TryParseInternal(value);
            if (result.IsSuccessful)
            {
                duration = result.Value;
                return true;
            }
            duration = Zero;
            return false;
        }

        public static implicit operator Duration(string s) => Parse(s);
        public static implicit operator TimeSpan(Duration d) => d.Value;

        public override string ToString()
        {
            var ticks = Value.Ticks;
            if (ticks == 0)
                return "0s";

            var rest = ticks < 0 ? (ulong)(-(ticks + 1)) + 1 : (ulong)ticks;
            var result = new StringBuilder(ticks < 0 ? "-" : "");
            foreach (var (unit, ticksPerUnit) in Units)
            {
                if (unit == "ms")
                    break;
                var size = (ulong)ticksPerUnit;
                var count = rest / size;
                if (count > 0)
                {
                    result.Append(count.ToString(CultureInfo.InvariantCulture)).Append(unit);
                    rest -= count * size;
                }
            }
            if (rest > 0)
                result.Append((rest / (decimal)TimeSpan.TicksPerMillisecond).ToString(CultureInfo.InvariantCulture)).Append("ms");
            return result.ToString();
        }

        private static FormatException Invalid(string s, string reason) =>
            new($"'{s}' {reason}. Expected a format like '1d 2h 30m' or '1.5s'.");
    }
}
