using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

internal sealed class ThreadSafeLookup<TKey, TValue> where TKey : notnull where TValue : notnull
{
	private KeyValuePair<TKey, TValue>[] _array;

	private ConcurrentDictionary<TKey, TValue>? _dictionary;

	public TValue GetOrAdd(TKey key, Func<TKey, TValue> valueFactory)
	{
		return default;
	}

	private static bool TryGetValue(KeyValuePair<TKey, TValue>[] array, TKey key, out TValue value)
	{
		value = default;
		return false;
	}
}
