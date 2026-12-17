namespace System.Collections.Immutable;

[Nullable(0)]
[NullableContext(1)]
internal abstract class KeysOrValuesCollectionAccessor : ICollection<T>, IEnumerable<T>, IEnumerable, ICollection
{
	private readonly IImmutableDictionary<TKey, TValue> _dictionary; //Field offset: 0x0
	private readonly IEnumerable<T> _keysOrValues; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 136
	}

	protected IImmutableDictionary<TKey, TValue> Dictionary
	{
		 get { } //Length: 8
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 8
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private override bool System.Collections.ICollection.IsSynchronized
	{
		private get { } //Length: 8
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private override object System.Collections.ICollection.SyncRoot
	{
		private get { } //Length: 4
	}

	protected KeysOrValuesCollectionAccessor`3(IImmutableDictionary<TKey, TValue> dictionary, IEnumerable<T> keysOrValues) { }

	public override void Add(T item) { }

	public override void Clear() { }

	public abstract bool Contains(T item) { }

	public override void CopyTo(T[] array, int arrayIndex) { }

	public override int get_Count() { }

	protected IImmutableDictionary<TKey, TValue> get_Dictionary() { }

	public override bool get_IsReadOnly() { }

	public override IEnumerator<T> GetEnumerator() { }

	public override bool Remove(T item) { }

	private override void System.Collections.ICollection.CopyTo(Array array, int arrayIndex) { }

	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	private override object System.Collections.ICollection.get_SyncRoot() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

