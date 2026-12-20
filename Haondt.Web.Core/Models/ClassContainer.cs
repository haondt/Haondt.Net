using System.Collections;
using System.Runtime.CompilerServices;

namespace Haondt.Web.Core.Models
{
    [CollectionBuilder(typeof(SingleOrMultipleClassContainerBuilder), nameof(SingleOrMultipleClassContainerBuilder.Create))]
    public class ClassContainer : ISet<string>
    {
        public static implicit operator ClassContainer(string value)
        {
            var container = new ClassContainer();
            container.Add(value);
            return container;
        }

        public static implicit operator ClassContainer(List<string> values) => SingleOrMultipleClassContainerBuilder.Create(values);

        private HashSet<string> _classes = [];

        public int Count => _classes.Count;

        public bool IsReadOnly => false;

        private IEnumerable<string> ParseItem(string item) =>
            item.Trim().ToLower().Split().Select(q => q.Trim()).Where(q => q.Length > 0);

        private IEnumerable<string> ParseItems(IEnumerable<string> items) => items.SelectMany(ParseItem);

        public override string ToString()
        {
            return string.Join(' ', _classes);
        }

        public bool Add(IEnumerable<string> items)
        {
            var result = false;
            foreach (var cls in items)
                result |= _classes.Add(cls);
            return result;
        }

        public bool Add(string item)
        {
            return Add(ParseItem(item));
        }

        public void Clear() => _classes.Clear();

        public bool Contains(string item) => ParseItem(item).All(_classes.Contains);

        public void CopyTo(string[] array, int arrayIndex) => _classes.CopyTo(array, arrayIndex);

        public void ExceptWith(IEnumerable<string> other) => _classes.ExceptWith(ParseItems(other));

        public IEnumerator<string> GetEnumerator() => _classes.GetEnumerator();

        public void IntersectWith(IEnumerable<string> other) => _classes.IntersectWith(ParseItems(other));

        public bool IsProperSubsetOf(IEnumerable<string> other) => _classes.IsProperSubsetOf(ParseItems(other));

        public bool IsProperSupersetOf(IEnumerable<string> other) => _classes.IsProperSupersetOf(ParseItems(other));

        public bool IsSubsetOf(IEnumerable<string> other) => _classes.IsSubsetOf(ParseItems(other));

        public bool IsSupersetOf(IEnumerable<string> other) => _classes.IsSupersetOf(ParseItems(other));

        public bool Overlaps(IEnumerable<string> other) => _classes.Overlaps(ParseItems(other));

        public bool Remove(string item)
        {
            var parsed = ParseItem(item).ToList();
            var result = parsed.Count > 0 && parsed.All(_classes.Contains);
            foreach (var cls in parsed)
                _classes.Remove(cls);
            return result;
        }

        public bool SetEquals(IEnumerable<string> other) => _classes.SetEquals(ParseItems(other));

        public void SymmetricExceptWith(IEnumerable<string> other) => _classes.SymmetricExceptWith(ParseItems(other));

        public void UnionWith(IEnumerable<string> other) => _classes.UnionWith(ParseItems(other));

        void ICollection<string>.Add(string item) => Add(item);

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    public static class SingleOrMultipleClassContainerBuilder
    {
        public static ClassContainer Create(ReadOnlySpan<string> values)
        {
            var container = new ClassContainer();
            container.Add(values.ToArray());
            return container;
        }

        public static ClassContainer Create(IEnumerable<string> values)
        {
            var container = new ClassContainer();
            container.Add(values.ToArray());
            return container;
        }
    }
}
