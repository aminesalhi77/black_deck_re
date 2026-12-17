//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
internal sealed class ThreadSafeLookup
{
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1})]
	private KeyValuePair<TKey, TValue>[] _array; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private ConcurrentDictionary<TKey, TValue> _dictionary; //Field offset: 0x0

	public ThreadSafeLookup`2() { }

	public TValue GetOrAdd(TKey key, Func<TKey, TValue> valueFactory) { }

	private static bool TryGetValue(KeyValuePair<TKey, TValue>[] array, TKey key, out TValue value) { }

}

