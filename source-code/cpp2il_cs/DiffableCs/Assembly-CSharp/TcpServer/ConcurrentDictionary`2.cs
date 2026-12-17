namespace TcpServer;

[ComVisible(False)]
[DebuggerDisplay("Count = {Count}")]
[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
public class ConcurrentDictionary : IDictionary<TKey, TValue>, ICollection<KeyValuePair`2<TKey, TValue>>, IEnumerable<KeyValuePair`2<TKey, TValue>>, IEnumerable, IDictionary, ICollection
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__29 : IEnumerator<KeyValuePair`2<TKey, TValue>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private KeyValuePair<TKey, TValue> <>2__current; //Field offset: 0x0
		[Nullable(0)]
		public ConcurrentDictionary<TKey, TValue> <>4__this; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 0, 0})]
		private Node<TKey, TValue>[] <buckets>5__2; //Field offset: 0x0
		private int <i>5__3; //Field offset: 0x0
		[Nullable(0)]
		private Node<TKey, TValue> <current>5__4; //Field offset: 0x0

		private override KeyValuePair<TKey, TValue> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 12
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 48
		}

		[DebuggerHidden]
		public <GetEnumerator>d__29(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override KeyValuePair<TKey, TValue> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[Nullable(0)]
	private class DictionaryEnumerator : IDictionaryEnumerator, IEnumerator
	{
		[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1})]
		private IEnumerator<KeyValuePair`2<TKey, TValue>> m_enumerator; //Field offset: 0x0

		public override object Current
		{
			 get { } //Length: 124
		}

		public override DictionaryEntry Entry
		{
			 get { } //Length: 320
		}

		public override object Key
		{
			 get { } //Length: 136
		}

		public override object Value
		{
			 get { } //Length: 144
		}

		internal DictionaryEnumerator(ConcurrentDictionary<TKey, TValue> dictionary) { }

		public override object get_Current() { }

		public override DictionaryEntry get_Entry() { }

		public override object get_Key() { }

		public override object get_Value() { }

		public override bool MoveNext() { }

		public override void Reset() { }

	}

	[Nullable(0)]
	private class Node
	{
		internal TKey m_key; //Field offset: 0x0
		internal TValue m_value; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 0})]
		internal Node<TKey, TValue> m_next; //Field offset: 0x0
		internal int m_hashcode; //Field offset: 0x0

		internal Node(TKey key, TValue value, int hashcode) { }

		internal Node(TKey key, TValue value, int hashcode, Node<TKey, TValue> next) { }

	}

	private const int DEFAULT_CONCURRENCY_MULTIPLIER = 4; //Field offset: 0x0
	private const int DEFAULT_CAPACITY = 31; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 0, 0})]
	private Node<TKey, TValue>[] m_buckets; //Field offset: 0x0
	private Object[] m_locks; //Field offset: 0x0
	private Int32[] m_countPerLock; //Field offset: 0x0
	private IEqualityComparer<TKey> m_comparer; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1})]
	private KeyValuePair<TKey, TValue>[] m_serializationArray; //Field offset: 0x0
	private int m_serializationConcurrencyLevel; //Field offset: 0x0
	private int m_serializationCapacity; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 308
	}

	private static int DefaultConcurrencyLevel
	{
		private get { } //Length: 24
	}

	public bool IsEmpty
	{
		 get { } //Length: 304
	}

	public override TValue Item
	{
		 get { } //Length: 96
		 set { } //Length: 120
	}

	public override ICollection<TKey> Keys
	{
		 get { } //Length: 16
	}

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IsReadOnly
	{
		private get { } //Length: 8
	}

	private override bool System.Collections.ICollection.IsSynchronized
	{
		private get { } //Length: 8
	}

	private override object System.Collections.ICollection.SyncRoot
	{
		private get { } //Length: 52
	}

	private override bool System.Collections.IDictionary.IsFixedSize
	{
		private get { } //Length: 8
	}

	private override bool System.Collections.IDictionary.IsReadOnly
	{
		private get { } //Length: 8
	}

	private override object System.Collections.IDictionary.Item
	{
		private get { } //Length: 252
		private set { } //Length: 428
	}

	private override ICollection System.Collections.IDictionary.Keys
	{
		private get { } //Length: 16
	}

	private override ICollection System.Collections.IDictionary.Values
	{
		private get { } //Length: 16
	}

	public override ICollection<TValue> Values
	{
		 get { } //Length: 16
	}

	public ConcurrentDictionary`2() { }

	public ConcurrentDictionary`2(int concurrencyLevel, int capacity) { }

	public ConcurrentDictionary`2(IEnumerable<KeyValuePair`2<TKey, TValue>> collection) { }

	public ConcurrentDictionary`2(IEqualityComparer<TKey> comparer) { }

	public ConcurrentDictionary`2(IEnumerable<KeyValuePair`2<TKey, TValue>> collection, IEqualityComparer<TKey> comparer) { }

	public ConcurrentDictionary`2(int concurrencyLevel, IEnumerable<KeyValuePair`2<TKey, TValue>> collection, IEqualityComparer<TKey> comparer) { }

	public ConcurrentDictionary`2(int concurrencyLevel, int capacity, IEqualityComparer<TKey> comparer) { }

	private void AcquireAllLocks(ref int locksAcquired) { }

	private void AcquireLocks(int fromInclusive, int toExclusive, ref int locksAcquired) { }

	public TValue AddOrUpdate(TKey key, TValue addValue, Func<TKey, TValue, TValue> updateValueFactory) { }

	public TValue AddOrUpdate(TKey key, Func<TKey, TValue> addValueFactory, Func<TKey, TValue, TValue> updateValueFactory) { }

	[Conditional("DEBUG")]
	private void Assert(bool condition) { }

	public override void Clear() { }

	public override bool ContainsKey(TKey key) { }

	private void CopyToEntries(DictionaryEntry[] array, int index) { }

	private void CopyToObjects(Object[] array, int index) { }

	private void CopyToPairs(KeyValuePair<TKey, TValue>[] array, int index) { }

	public override int get_Count() { }

	private static int get_DefaultConcurrencyLevel() { }

	public bool get_IsEmpty() { }

	public override TValue get_Item(TKey key) { }

	public override ICollection<TKey> get_Keys() { }

	public override ICollection<TValue> get_Values() { }

	private void GetBucketAndLockNo(int hashcode, out int bucketNo, out int lockNo, int bucketCount) { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__29))]
	public override IEnumerator<KeyValuePair`2<TKey, TValue>> GetEnumerator() { }

	private ReadOnlyCollection<TKey> GetKeys() { }

	public TValue GetOrAdd(TKey key, Func<TKey, TValue> valueFactory) { }

	public TValue GetOrAdd(TKey key, TValue value) { }

	private string GetResource(string key) { }

	private ReadOnlyCollection<TValue> GetValues() { }

	private void GrowTable(Node<TKey, TValue>[] buckets) { }

	private void InitializeFromCollection(IEnumerable<KeyValuePair`2<TKey, TValue>> collection) { }

	[OnDeserialized]
	private void OnDeserialized(StreamingContext context) { }

	[OnSerializing]
	private void OnSerializing(StreamingContext context) { }

	private void ReleaseLocks(int fromInclusive, int toExclusive) { }

	public override void set_Item(TKey key, TValue value) { }

	private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add(KeyValuePair<TKey, TValue> keyValuePair) { }

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains(KeyValuePair<TKey, TValue> keyValuePair) { }

	private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int index) { }

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly() { }

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove(KeyValuePair<TKey, TValue> keyValuePair) { }

	private override void System.Collections.Generic.IDictionary<TKey,TValue>.Add(TKey key, TValue value) { }

	private override bool System.Collections.Generic.IDictionary<TKey,TValue>.Remove(TKey key) { }

	private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	private override object System.Collections.ICollection.get_SyncRoot() { }

	private override void System.Collections.IDictionary.Add(object key, object value) { }

	private override bool System.Collections.IDictionary.Contains(object key) { }

	private override bool System.Collections.IDictionary.get_IsFixedSize() { }

	private override bool System.Collections.IDictionary.get_IsReadOnly() { }

	private override object System.Collections.IDictionary.get_Item(object key) { }

	private override ICollection System.Collections.IDictionary.get_Keys() { }

	private override ICollection System.Collections.IDictionary.get_Values() { }

	private override IDictionaryEnumerator System.Collections.IDictionary.GetEnumerator() { }

	private override void System.Collections.IDictionary.Remove(object key) { }

	private override void System.Collections.IDictionary.set_Item(object key, object value) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public KeyValuePair<TKey, TValue>[] ToArray() { }

	public bool TryAdd(TKey key, TValue value) { }

	private bool TryAddInternal(TKey key, TValue value, bool updateIfExists, bool acquireLock, out TValue resultingValue) { }

	public override bool TryGetValue(TKey key, out TValue value) { }

	public bool TryRemove(TKey key, out TValue value) { }

	private bool TryRemoveInternal(TKey key, out TValue value, bool matchValue, TValue oldValue) { }

	public bool TryUpdate(TKey key, TValue newValue, TValue comparisonValue) { }

}

