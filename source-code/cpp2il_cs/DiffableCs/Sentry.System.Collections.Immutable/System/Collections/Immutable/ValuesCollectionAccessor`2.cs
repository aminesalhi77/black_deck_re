namespace System.Collections.Immutable;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
[NullableContext(1)]
internal sealed class ValuesCollectionAccessor : KeysOrValuesCollectionAccessor<TKey, TValue, TValue>
{

	internal ValuesCollectionAccessor`2(IImmutableDictionary<TKey, TValue> dictionary) { }

	public virtual bool Contains(TValue item) { }

}

