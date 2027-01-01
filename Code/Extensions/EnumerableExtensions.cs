using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using TssUtils.Code.Classes;
using TssUtils.Code.Classes.Results;
using TssUtils.LocalizedResources;

namespace TssUtils.Code.Extensions;

[SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
[SuppressMessage("ReSharper", "UnusedMember.Global")]
public static partial class EnumerableExtensions
{
    private static NotSupportedException CollectionReadOnlyEx => new(
        LocalizedMisc.CollectionReadOnly
    );

    private static InvalidOperationException SequenceNoElementsEx => new(
        LocalizedMisc.SequenceContainsNoElements
    );

    public static IEnumerable<T> Flatten<T>(this IEnumerable<IEnumerable<T>> source)
    {
        return source.SelectMany(static x => x);
    }

    public static string JoinStrings(this IEnumerable<string> enumerable, string separator = ", ") =>
        string.Join(separator, enumerable);

    extension<T>(IEnumerable<T> enumerable)
    {
        public IEnumerable<IGrouping<T, T>> Group()
        {
            return enumerable.GroupBy(static x => x);
        }

        public bool ContainsAnyFrom(ICollection<T> other) => enumerable.Any(other.Contains);

        public TryGet<T> FirstShared(ICollection<T> other)
        {
            foreach (var item in enumerable)
                if (other.Contains(item))
                    return item;

            return LocalizedMisc.NoMatchFound;
        }

        public void ForEach(Action<T> action)
        {
            foreach (var item in enumerable)
                action(item);
        }

        public IEnumerable<T> Tap(Action<T> action)
        {
            using var enumerator = enumerable.GetEnumerator();

            while (enumerator.MoveNext())
            {
                var current = enumerator.Current;
                action(current);
                yield return current;
            }
        }

        public IEnumerable<T> AppendIfAll(T item, Func<T, bool> predicate)
        {
            using var enumerator = enumerable.GetEnumerator();

            var shouldAdd = true;
            while (enumerator.MoveNext())
            {
                var current = enumerator.Current;
                if (shouldAdd && !predicate(current))
                    shouldAdd = false;
                yield return current;
            }

            if (shouldAdd)
                yield return item;
        }

        public IEnumerable<T> AppendIfAny(T item, Func<T, bool> predicate)
        {
            using var enumerator = enumerable.GetEnumerator();

            var shouldAdd = false;
            while (enumerator.MoveNext())
            {
                var current = enumerator.Current;
                if (!shouldAdd && predicate(current))
                    shouldAdd = true;
                yield return current;
            }

            if (shouldAdd)
                yield return item;
        }
    }

    extension<T>(ICollection<T> collection)
    {
        public int IndexOf(T other)
        {
            var idx = 0;

            foreach (var item in collection)
            {
                if (EqualityComparer<T>.Default.Equals(item, other))
                    return idx;

                idx++;
            }

            return -1;
        }

        public void AddRange(IEnumerable<T> enumerable)
        {
            if (collection.IsReadOnly)
                throw CollectionReadOnlyEx;

            foreach (var item in enumerable)
                collection.Add(item);
        }

        /// <summary>
        ///     Replaces <paramref name="collection" />'s contents with <paramref name="enumerable" />'s items
        /// </summary>
        /// <param name="enumerable">
        ///     the enumerable to replace the contents of <paramref name="collection" /> with
        /// </param>
        /// <remarks>
        ///     if <paramref name="collection" /> is an <see cref="Array" />, there are 2 edge cases worth noting:
        ///     <list type="bullet">
        ///         <item>
        ///             <description>
        ///                 <paramref name="collection" /> is larger than <paramref name="enumerable" />:
        ///                 the rest gets filled with <c>default(T)</c>
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <description>
        ///                 <paramref name="collection" /> is smaller than <paramref name="enumerable" />:
        ///                 enumeration of <paramref name="enumerable" /> stops after reading <c>array.Length</c>
        ///                 elements and the rest isn't enumerated
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        /// <exception cref="NotSupportedException">
        ///     if <paramref name="collection" /> is read-only
        /// </exception>
        public void ReplaceWith(IEnumerable<T> enumerable)
        {
            if (collection is T[] array)
            {
                using var enumerator = enumerable.GetEnumerator();
                for (var i = 0; i < array.Length; i++)
                    array[i] = enumerator.MoveNext()
                        ? enumerator.Current
                        : default!;

                return;
            }

            if (collection.IsReadOnly)
                throw CollectionReadOnlyEx;

            var items = enumerable.ToArray();

            collection.Clear();
            foreach (var item in items)
                collection.Add(item);
        }
    }

    extension<T>(IList<T> collection)
    {
        public ReadOnlyCollection<T> AsReadOnly() => new(collection);

        public void ModifyAll(Func<T, T> selector)
        {
            for (var i = 0; i < collection.Count; i++)
                collection[i] = selector(collection[i]);
        }
    }

    public static IEnumerable<T> RemoveNulls<T>(this IEnumerable<T?> enumerable)
        where T : class
    {
        return enumerable
            .Where(static x => x is not null)
            .Select(static x => x!);
    }

    public static IEnumerable<T> RemoveNulls<T>(this IEnumerable<T?> enumerable)
        where T : struct
    {
        return enumerable
            .Where(static x => x.HasValue)
            .Select(static x => x.GetValueOrDefault());
    }

    extension<T>(List<T> list)
    {
        public SortedList<T> ToSortedList(IComparer<T>? comparer = null) =>
            new(list, comparer);

        public IEnumerable<T> AsReversed() => ((IEnumerable<T>)list).Reverse();
    }

    public static Dictionary<TKey, TValue> ToDictionary<TKey, TValue>(
        this IEnumerable<KeyValuePair<TKey, TValue>> enumerable)
    {
        return enumerable
            .ToDictionary(
                static pair => pair.Key,
                static pair => pair.Value
            );
    }

    public static TValue GetOrCreate<TKey, TValue>(this IDictionary<TKey, TValue> dict, TKey key)
        where TValue : new() =>
        dict.TryGetValue(key, out var value)
            ? value
            : dict[key] = new TValue();

    extension<TKey, TValue>(IDictionary<TKey, TValue> dict)
    {
        public ReadOnlyDictionary<TKey, TValue> AsReadOnly() => new(dict);

        public void ReplaceWith(IDictionary<TKey, TValue> newDict)
        {
            // materialize to prevent dict and newDict being the same or sharing the same collection
            var items = newDict.ToArray();

            dict.Clear();
            foreach (var kvp in items)
                dict.Add(kvp.Key, kvp.Value);
        }

        public SortedDictionary<TKey, TValue> ToSortedDictionary(IComparer<TKey>? comparer) =>
            new(dict, comparer);
    }

    extension<T>(IEnumerable<T> enumerable)
        where T : struct
    {
        public T? FirstOrNullable()
        {
            if (enumerable is IList<T> { Count: > 0 } list)
                return list[0];

            using var enumerator = enumerable.GetEnumerator();

            return enumerator.MoveNext()
                ? enumerator.Current
                : null;
        }

        public T? FirstOrNullable(Func<T, bool> predicate)
        {
            foreach (var item in enumerable)
                if (predicate(item))
                    return item;

            return null;
        }

        public T? LastOrNullable()
        {
            if (enumerable is IList<T> { Count: > 0 and var count } list)
                return list[count - 1];

            T? result = null;
            foreach (var item in enumerable)
                result = item;

            return result;
        }

        public T? LastOrNullable(Func<T, bool> predicate)
        {
            T? result = null;
            foreach (var item in enumerable)
                if (predicate(item))
                    result = item;

            return result;
        }

        public T? SingleOrNullable()
        {
            if (enumerable is IList<T> list)
            {
                switch (list.Count)
                {
                    case 0: return null;
                    case 1: return list[0];
                }
            }
            else
            {
                using var enumerator = enumerable.GetEnumerator();
                if (!enumerator.MoveNext())
                    return null;
                var current = enumerator.Current;
                if (!enumerator.MoveNext())
                    return current;
            }

            throw new InvalidOperationException(
                LocalizedMisc.SequenceContainsMoreThanOneElement
            );
        }

        public T? SingleOrNullable(Func<T, bool> predicate)
        {
            T? result = null;

            foreach (var item in enumerable)
            {
                if (!predicate(item))
                    continue;

                if (result.HasValue)
                    throw new InvalidOperationException(
                        LocalizedMisc.SequenceContainsMoreThanOneMatchingElement
                    );

                result = item;
            }

            return result;
        }
    }
}
