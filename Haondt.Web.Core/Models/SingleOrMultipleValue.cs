using System.Collections;
using System.Runtime.CompilerServices;
using Haondt.Core.Models;
namespace Haondt.Web.Core.Models
{
    [CollectionBuilder(typeof(SingleOrMultipleValueBuilder), nameof(SingleOrMultipleValueBuilder.Create))]
    public record SingleOrMultipleValue<T> : IEnumerable<T> where T : notnull
    {
        private readonly Union<T, IEnumerable<T>> _value;

        public SingleOrMultipleValue(T value) => _value = value;
        public SingleOrMultipleValue(IEnumerable<T> values) => _value = new(values);

        public static implicit operator SingleOrMultipleValue<T>(T value) => new(value);
        public static implicit operator SingleOrMultipleValue<T>(List<T> values) => new(values.AsEnumerable());

        public IEnumerable<T> Values =>
            _value.Is<IEnumerable<T>>(out var values) ? values : [_value.Cast<T>()];

        public IEnumerator<T> GetEnumerator() => Values.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public static class SingleOrMultipleValueBuilder
    {
        public static SingleOrMultipleValue<T> Create<T>(ReadOnlySpan<T> values) where T : notnull
            => new(values.ToArray());
    }
}

