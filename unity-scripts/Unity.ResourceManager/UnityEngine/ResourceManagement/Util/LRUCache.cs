using System;
using System.Collections.Generic;

namespace UnityEngine.ResourceManagement.Util;

internal struct LRUCache<TKey, TValue>(int limit) where TKey : notnull, IEquatable<TKey> where TValue : notnull
{
	public struct Entry : IEquatable<Entry>
	{
		public LinkedListNode<TKey> lruNode;

		public TValue Value;

		public bool Equals(Entry other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}
	}

	private int entryLimit = 0;

	private Dictionary<TKey, Entry> cache = null;

	private LinkedList<TKey> lru = null;

	public bool TryAdd(TKey id, TValue obj)
	{
		return false;
	}

	public bool TryGet(TKey offset, out TValue val)
	{
		val = default;
		return false;
	}
}
