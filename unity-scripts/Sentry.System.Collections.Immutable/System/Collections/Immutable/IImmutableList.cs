using System.Collections.Generic;

namespace System.Collections.Immutable;

internal interface IImmutableList<T> : IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T> where T : notnull
{
	int IndexOf(T item, int index, int count, IEqualityComparer<T>? equalityComparer);
}
