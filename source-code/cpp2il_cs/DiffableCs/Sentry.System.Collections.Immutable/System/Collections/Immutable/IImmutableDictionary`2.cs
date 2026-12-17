namespace System.Collections.Immutable;

[NullableContext(1)]
internal interface IImmutableDictionary : IReadOnlyDictionary<TKey, TValue>, IEnumerable<KeyValuePair`2<TKey, TValue>>, IEnumerable, IReadOnlyCollection<KeyValuePair`2<TKey, TValue>>
{

}

