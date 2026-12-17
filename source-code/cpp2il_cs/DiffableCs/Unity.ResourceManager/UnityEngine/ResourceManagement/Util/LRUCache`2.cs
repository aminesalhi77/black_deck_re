namespace UnityEngine.ResourceManagement.Util;

[Nullable(0)]
[NullableContext(1)]
internal struct LRUCache
{
	[NullableContext(0)]
	internal struct Entry : IEquatable<Entry<TKey, TValue>>
	{
		[Nullable(1)]
		public LinkedListNode<TKey> lruNode; //Field offset: 0x0
		[Nullable(1)]
		public TValue Value; //Field offset: 0x0

		public override bool Equals(Entry<TKey, TValue> other) { }

		public virtual int GetHashCode() { }

	}

	private int entryLimit; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 0, 0, 0})]
	private Dictionary<TKey, Entry<TKey, TValue>> cache; //Field offset: 0x0
	private LinkedList<TKey> lru; //Field offset: 0x0

	public LRUCache`2(int limit) { }

	public bool TryAdd(TKey id, TValue obj) { }

	public bool TryGet(TKey offset, out TValue val) { }

}

