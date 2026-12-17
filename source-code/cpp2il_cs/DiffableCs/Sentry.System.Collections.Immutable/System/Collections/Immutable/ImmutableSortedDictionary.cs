namespace System.Collections.Immutable;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class ImmutableSortedDictionary
{

	[Extension]
	public static ImmutableSortedDictionary<TKey, TValue> ToImmutableSortedDictionary(IEnumerable<KeyValuePair`2<TKey, TValue>> source, IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer) { }

	[Extension]
	public static ImmutableSortedDictionary<TKey, TValue> ToImmutableSortedDictionary(IEnumerable<KeyValuePair`2<TKey, TValue>> source) { }

}

