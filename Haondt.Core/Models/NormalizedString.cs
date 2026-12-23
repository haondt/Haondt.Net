namespace Haondt.Core.Models
{
    public readonly record struct NormalizedString
    {
        public string Value
        {
            get => field ?? string.Empty;
            init => field = Normalize(value);
        }
        public NormalizedString(string? value) => Value = value ?? string.Empty;
        public static string Normalize(string? value)
        {
            return value?.Trim().ToUpperInvariant() ?? string.Empty;
        }

        public static implicit operator string(NormalizedString normalizedString)
        {
            return normalizedString.Value;
        }

        public static implicit operator NormalizedString(string value)
        {
            return new(value);
        }

        public bool Equals(NormalizedString other) => Value == other.Value;
        public override int GetHashCode() => Value.GetHashCode();
    }
}

