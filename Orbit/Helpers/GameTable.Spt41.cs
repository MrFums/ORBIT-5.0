using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Orbit.Helpers;

// State kept beside a game object. On 4.1 that's a ConditionalWeakTable, gone when the object is.
internal sealed class GameTable<TKey, TValue>
    where TKey : class
    where TValue : class
{
    private ConditionalWeakTable<TKey, TValue> _entries = new();

    internal bool TryGetValue(TKey key, out TValue value) => _entries.TryGetValue(key, out value);

    internal void Add(TKey key, TValue value) => _entries.Add(key, value);

    internal bool Remove(TKey key) => _entries.Remove(key);

    internal void Clear() => _entries = new();

    internal TValue GetValue(TKey key, Func<TKey, TValue> create)
    {
        if (!_entries.TryGetValue(key, out var value))
        {
            value = create(key);
            _entries.Add(key, value);
        }
        return value;
    }

    internal TValue GetOrCreateValue(TKey key) => _entries.GetOrCreateValue(key);
}

internal sealed class GameKeyComparer : IEqualityComparer<object>
{
    internal static readonly GameKeyComparer Instance = new();

    public new bool Equals(object a, object b) => ReferenceEquals(a, b);

    public int GetHashCode(object o) => RuntimeHelpers.GetHashCode(o);
}
