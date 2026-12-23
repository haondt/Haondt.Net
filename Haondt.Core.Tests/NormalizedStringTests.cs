using FluentAssertions;
using Haondt.Core.Models;

namespace Haondt.Core.Tests
{
    public class NormalizedStringTests
    {
        [Theory]
        [InlineData("abc", "ABC")]
        [InlineData("ABC", "ABC")]
        [InlineData("  abc  ", "ABC")]
        [InlineData("\tabc\n", "ABC")]
        [InlineData("a b", "A B")]
        [InlineData("", "")]
        [InlineData("   ", "")]
        [InlineData(null, "")]
        public void WillNormalizeValue(string? input, string expected)
        {
            new NormalizedString(input).Value.Should().Be(new NormalizedString(expected).Value);
            NormalizedString.Normalize(input).Should().Be(NormalizedString.Normalize(expected));
        }

        [Fact]
        public void WillNormalizeValueSetThroughInit()
        {
            var normalized = new NormalizedString { Value = "  abc " };
            var normalized2 = new NormalizedString { Value = "ABC" };

            normalized.Value.Should().Be(normalized2.Value);
        }

        [Fact]
        public void DefaultValueWillBeEmpty()
        {
            default(NormalizedString).Value.Should().BeEmpty();
        }

        [Fact]
        public void WillNotBeEqualWhenNormalizedValuesDiffer()
        {
            var a = new NormalizedString("abc");
            var b = new NormalizedString("abd");

            a.Equals(b).Should().BeFalse();
            (a == b).Should().BeFalse();
            (a != b).Should().BeTrue();
        }

        [Fact]
        public void DefaultWillBeEqualToEmpty()
        {
            default(NormalizedString).Should().Be(new NormalizedString(""));
            default(NormalizedString).GetHashCode().Should().Be(new NormalizedString("").GetHashCode());
        }

        [Fact]
        public void WillConvertImplicitlyToAndFromString()
        {
            string value = " abc ";
            string normalizedValue = NormalizedString.Normalize(value);
            NormalizedString normalized = value;
            string stringed = normalized;

            normalized.Value.Should().Be(normalizedValue);
            stringed.Should().Be(normalizedValue);
        }

        [Fact]
        public void WillWorkAsDictionaryKey()
        {
            var dictionary = new Dictionary<NormalizedString, int> { ["abc"] = 1 };

            dictionary[" ABC "].Should().Be(1);
        }
    }
}
