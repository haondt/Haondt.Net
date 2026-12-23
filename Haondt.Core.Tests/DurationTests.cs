using FluentAssertions;
using Haondt.Core.Models;

namespace Haondt.Core.Tests
{
    public class DurationTests
    {
        [Theory]
        // single units
        [InlineData("1y", 365 * TimeSpan.TicksPerDay)]
        [InlineData("1w", 7 * TimeSpan.TicksPerDay)]
        [InlineData("1d", TimeSpan.TicksPerDay)]
        [InlineData("1h", TimeSpan.TicksPerHour)]
        [InlineData("1m", TimeSpan.TicksPerMinute)]
        [InlineData("1s", TimeSpan.TicksPerSecond)]
        [InlineData("1ms", TimeSpan.TicksPerMillisecond)]
        [InlineData("0s", 0)]
        [InlineData("90m", 90 * TimeSpan.TicksPerMinute)]

        // fractional units
        [InlineData("1.5s", 1500 * TimeSpan.TicksPerMillisecond)]
        [InlineData(".5s", 500 * TimeSpan.TicksPerMillisecond)]
        [InlineData("0.5h", 30 * TimeSpan.TicksPerMinute)]
        [InlineData("1.5d", 36 * TimeSpan.TicksPerHour)]
        [InlineData("2.5ms", 25000)]

        // multiple units
        [InlineData("1h 30m", 90 * TimeSpan.TicksPerMinute)]
        [InlineData("1h30m", 90 * TimeSpan.TicksPerMinute)]
        [InlineData("1h   30m", 90 * TimeSpan.TicksPerMinute)]
        [InlineData("1 h 30 m", 90 * TimeSpan.TicksPerMinute)]
        [InlineData("1m 5ms", TimeSpan.TicksPerMinute + 5 * TimeSpan.TicksPerMillisecond)]
        [InlineData("1m5s", TimeSpan.TicksPerMinute + 5 * TimeSpan.TicksPerSecond)]
        [InlineData("1y 1w 1d 1h 1m 1s 1ms", 365 * TimeSpan.TicksPerDay + 8 * TimeSpan.TicksPerDay + TimeSpan.TicksPerHour + TimeSpan.TicksPerMinute + TimeSpan.TicksPerSecond + TimeSpan.TicksPerMillisecond)]
        [InlineData("1.5h 30.5m", 120 * TimeSpan.TicksPerMinute + TimeSpan.TicksPerMinute / 2)]
        [InlineData("1d 1.5h", TimeSpan.TicksPerDay + 90 * TimeSpan.TicksPerMinute)]
        [InlineData("-1.5h 30.5m", -(120 * TimeSpan.TicksPerMinute + TimeSpan.TicksPerMinute / 2))]
        [InlineData("0.5d 0.5h 0.5m 0.5s 0.5ms", 12 * TimeSpan.TicksPerHour + 30 * TimeSpan.TicksPerMinute + 30 * TimeSpan.TicksPerSecond + 500 * TimeSpan.TicksPerMillisecond + 5000)]
        [InlineData("0.00000003s 0.00003ms", 1)]

        // negative units
        [InlineData("-1h", -TimeSpan.TicksPerHour)]
        [InlineData("- 1h", -TimeSpan.TicksPerHour)]
        [InlineData("-1h 30m", -90 * TimeSpan.TicksPerMinute)]
        [InlineData("-.5s", -500 * TimeSpan.TicksPerMillisecond)]
        public void WillParse(string input, long expectedTicks)
        {
            Duration.Parse(input).Value.Ticks.Should().Be(expectedTicks);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("\t\n")]
        public void WillParseEmptyAsZero(string input)
        {
            Duration.Parse(input).Should().Be(Duration.Zero);
        }

        [Theory]
        [InlineData("  1h  ")]
        [InlineData("\t1h\n")]
        public void WillIgnoreSurroundingWhitespace(string input)
        {
            Duration.Parse(input).Value.Should().Be(TimeSpan.FromHours(1));
        }

        [Theory]
        [InlineData("0.00004ms", 0)]
        [InlineData("0.00005ms", 1)]
        [InlineData("0.00015ms", 2)]
        [InlineData("-0.00005ms", -1)]
        public void WillRoundSubTickValuesAwayFromZero(string input, long expectedTicks)
        {
            Duration.Parse(input).Value.Ticks.Should().Be(expectedTicks);
        }

        [Theory]
        [InlineData("abc")]
        [InlineData("1")]
        [InlineData("h")]
        [InlineData("-")]
        [InlineData("1x")]
        [InlineData("1H")]
        [InlineData("1h1d")]
        [InlineData("1h 1h")]
        [InlineData("1.2.3s")]
        [InlineData("1h,30m")]
        [InlineData("--1h")]
        [InlineData("1h -30m")]
        [InlineData("+1h")]
        public void WillRejectInvalidInput(string input)
        {
            var parse = () => Duration.Parse(input);

            parse.Should().Throw<FormatException>();
            Duration.TryParse(input, out _).Should().BeFalse();
        }

        [Theory]
        [InlineData("999999999999y")]
        [InlineData("-999999999999y")]
        [InlineData("106751992d")]
        public void WillRejectValuesOutsideTimeSpanRange(string input)
        {
            var parse = () => Duration.Parse(input);

            parse.Should().Throw<FormatException>().WithMessage("*too large*");
            Duration.TryParse(input, out _).Should().BeFalse();
        }

        [Fact]
        public void WillRejectNull()
        {
            var parse = () => Duration.Parse(null!);

            parse.Should().Throw<ArgumentNullException>();
            Duration.TryParse(null!, out _).Should().BeFalse();
        }

        [Fact]
        public void TryParseWillReturnParsedValue()
        {
            Duration.TryParse("1h 30m", out var duration).Should().BeTrue();

            duration.Value.Should().Be(TimeSpan.FromMinutes(90));
        }

        [Theory]
        [InlineData(0, "0s")]
        [InlineData(TimeSpan.TicksPerMillisecond, "1ms")]
        [InlineData(TimeSpan.TicksPerSecond, "1s")]
        [InlineData(1500 * TimeSpan.TicksPerMillisecond, "1s500ms")]
        [InlineData(TimeSpan.TicksPerMinute, "1m")]
        [InlineData(90 * TimeSpan.TicksPerMinute, "1h30m")]
        [InlineData(TimeSpan.TicksPerDay, "1d")]
        [InlineData(8 * TimeSpan.TicksPerDay, "1w1d")]
        [InlineData(365 * TimeSpan.TicksPerDay, "1y")]
        [InlineData(1, "0.0001ms")]
        [InlineData(25000, "2.5ms")]
        [InlineData(-TimeSpan.TicksPerHour, "-1h")]
        [InlineData(-90 * TimeSpan.TicksPerMinute, "-1h30m")]
        public void WillFormatToString(long ticks, string expected)
        {
            new Duration(new TimeSpan(ticks)).ToString().Should().Be(expected);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(-1)]
        [InlineData(TimeSpan.TicksPerMillisecond)]
        [InlineData(123456789012345)]
        [InlineData(-123456789012345)]
        [InlineData(long.MaxValue)]
        [InlineData(long.MinValue)]
        public void WillRoundTripThroughToString(long ticks)
        {
            var duration = new Duration(new TimeSpan(ticks));

            Duration.Parse(duration.ToString()).Should().Be(duration);
        }

        [Fact]
        public void WillConvertImplicitlyFromString()
        {
            Duration duration = "1h 30m";

            duration.Value.Should().Be(TimeSpan.FromMinutes(90));
        }

        [Fact]
        public void WillConvertImplicitlyToTimeSpan()
        {
            TimeSpan timeSpan = new Duration(TimeSpan.FromSeconds(5));

            timeSpan.Should().Be(TimeSpan.FromSeconds(5));
        }

        [Fact]
        public void WillBeEqualWhenValuesMatch()
        {
            Duration.Parse("60m").Should().Be(Duration.Parse("1h"));
            Duration.Parse("1h").Should().NotBe(Duration.Parse("2h"));
        }
    }
}
