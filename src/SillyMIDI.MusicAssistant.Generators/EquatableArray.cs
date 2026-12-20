using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;

namespace SillyMIDI.MusicAssistant.Generators;

/// <summary>
/// Value-equatable wrapper around <see cref="ImmutableArray{T}"/> for Roslyn incremental generator pipelines.
/// </summary>
internal readonly struct EquatableArray<T> : IEquatable<EquatableArray<T>>, IEnumerable<T>
    where T : IEquatable<T>
{
    private readonly ImmutableArray<T> _array;

    public EquatableArray(ImmutableArray<T> array)
    {
        _array = array;
    }

    public int Length => _array.IsDefault ? 0 : _array.Length;

    public T this[int index] => _array[index];

    public bool Equals(EquatableArray<T> other)
    {
        var a = _array;
        var b = other._array;

        if (a.IsDefaultOrEmpty && b.IsDefaultOrEmpty)
            return true;

        if (a.IsDefault || b.IsDefault || a.Length != b.Length)
            return false;

        for (var i = 0; i < a.Length; i++)
        {
            if (!a[i].Equals(b[i]))
                return false;
        }

        return true;
    }

    public override bool Equals(object? obj) => obj is EquatableArray<T> other && Equals(other);

    public override int GetHashCode()
    {
        if (_array.IsDefaultOrEmpty)
            return 0;

        unchecked
        {
            var hash = 17;
            for (var i = 0; i < _array.Length; i++)
            {
                hash = (hash * 31) + _array[i].GetHashCode();
            }
            return hash;
        }
    }

    public ImmutableArray<T>.Enumerator GetEnumerator()
        => (_array.IsDefault ? ImmutableArray<T>.Empty : _array).GetEnumerator();

    IEnumerator<T> IEnumerable<T>.GetEnumerator() => ((IEnumerable<T>)(_array.IsDefault ? ImmutableArray<T>.Empty : _array)).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => ((IEnumerable)(_array.IsDefault ? ImmutableArray<T>.Empty : _array)).GetEnumerator();
}
