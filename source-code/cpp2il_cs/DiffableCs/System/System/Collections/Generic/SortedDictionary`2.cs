namespace System.Collections.Generic;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(IDictionaryDebugView`2))]
[DefaultMember("Item")]
public class SortedDictionary : IDictionary<TKey, TValue>, ICollection<KeyValuePair`2<TKey, TValue>>, IEnumerable<KeyValuePair`2<TKey, TValue>>, IEnumerable, IDictionary, ICollection, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair`2<TKey, TValue>>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_0
	{
		public bool found; //Field offset: 0x0
		public TValue value; //Field offset: 0x0

		public <>c__DisplayClass34_0() { }

		internal bool <ContainsValue>b__0(Node<KeyValuePair<TKey, TValue>> node) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_1
	{
		public EqualityComparer<TValue> valueComparer; //Field offset: 0x0
		public <>c__DisplayClass34_0<TKey, TValue> CS$<>8__locals1; //Field offset: 0x0

		public <>c__DisplayClass34_1() { }

		internal bool <ContainsValue>b__1(Node<KeyValuePair<TKey, TValue>> node) { }

	}

	internal struct Enumerator : IEnumerator<KeyValuePair`2<TKey, TValue>>, IDisposable, IEnumerator, IDictionaryEnumerator
	{
		private Enumerator<KeyValuePair<TKey, TValue>> _treeEnum; //Field offset: 0x0
		private int _getEnumeratorRetType; //Field offset: 0x0

		public override KeyValuePair<TKey, TValue> Current
		{
			 get { } //Length: 112
		}

		internal bool NotStartedOrEnded
		{
			internal get { } //Length: 112
		}

		private override DictionaryEntry System.Collections.IDictionaryEnumerator.Entry
		{
			private get { } //Length: 340
		}

		private override object System.Collections.IDictionaryEnumerator.Key
		{
			private get { } //Length: 240
		}

		private override object System.Collections.IDictionaryEnumerator.Value
		{
			private get { } //Length: 188
		}

		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 532
		}

		internal Enumerator(SortedDictionary<TKey, TValue> dictionary, int getEnumeratorRetType) { }

		public override void Dispose() { }

		public override KeyValuePair<TKey, TValue> get_Current() { }

		internal bool get_NotStartedOrEnded() { }

		public override bool MoveNext() { }

		internal void Reset() { }

		private override DictionaryEntry System.Collections.IDictionaryEnumerator.get_Entry() { }

		private override object System.Collections.IDictionaryEnumerator.get_Key() { }

		private override object System.Collections.IDictionaryEnumerator.get_Value() { }

		private override object System.Collections.IEnumerator.get_Current() { }

		private override void System.Collections.IEnumerator.Reset() { }

	}

	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(DictionaryKeyCollectionDebugView`2))]
	internal sealed class KeyCollection : ICollection<TKey>, IEnumerable<TKey>, IEnumerable, ICollection, IReadOnlyCollection<TKey>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass5_0
		{
			public TKey[] array; //Field offset: 0x0
			public int index; //Field offset: 0x0

			public <>c__DisplayClass5_0() { }

			internal bool <CopyTo>b__0(Node<KeyValuePair<TKey, TValue>> node) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass6_0
		{
			public int index; //Field offset: 0x0
			public Object[] objects; //Field offset: 0x0

			public <>c__DisplayClass6_0() { }

			internal bool <System.Collections.ICollection.CopyTo>b__0(Node<KeyValuePair<TKey, TValue>> node) { }

		}

		internal struct Enumerator : IEnumerator<TKey>, IDisposable, IEnumerator
		{
			private Enumerator<TKey, TValue> _dictEnum; //Field offset: 0x0

			public override TKey Current
			{
				 get { } //Length: 96
			}

			private override object System.Collections.IEnumerator.Current
			{
				private get { } //Length: 200
			}

			internal Enumerator(SortedDictionary<TKey, TValue> dictionary) { }

			public override void Dispose() { }

			public override TKey get_Current() { }

			public override bool MoveNext() { }

			private override object System.Collections.IEnumerator.get_Current() { }

			private override void System.Collections.IEnumerator.Reset() { }

		}

		private SortedDictionary<TKey, TValue> _dictionary; //Field offset: 0x0

		public override int Count
		{
			 get { } //Length: 36
		}

		private override bool System.Collections.Generic.ICollection<TKey>.IsReadOnly
		{
			private get { } //Length: 8
		}

		private override bool System.Collections.ICollection.IsSynchronized
		{
			private get { } //Length: 8
		}

		private override object System.Collections.ICollection.SyncRoot
		{
			private get { } //Length: 164
		}

		public KeyCollection(SortedDictionary<TKey, TValue> dictionary) { }

		public override void CopyTo(TKey[] array, int index) { }

		public override int get_Count() { }

		public Enumerator<TKey, TValue> GetEnumerator() { }

		private override void System.Collections.Generic.ICollection<TKey>.Add(TKey item) { }

		private override void System.Collections.Generic.ICollection<TKey>.Clear() { }

		private override bool System.Collections.Generic.ICollection<TKey>.Contains(TKey item) { }

		private override bool System.Collections.Generic.ICollection<TKey>.get_IsReadOnly() { }

		private override bool System.Collections.Generic.ICollection<TKey>.Remove(TKey item) { }

		private override IEnumerator<TKey> System.Collections.Generic.IEnumerable<TKey>.GetEnumerator() { }

		private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

		private override bool System.Collections.ICollection.get_IsSynchronized() { }

		private override object System.Collections.ICollection.get_SyncRoot() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	public sealed class KeyValuePairComparer : Comparer<KeyValuePair`2<TKey, TValue>>
	{
		internal IComparer<TKey> keyComparer; //Field offset: 0x0

		public KeyValuePairComparer(IComparer<TKey> keyComparer) { }

		public virtual int Compare(KeyValuePair<TKey, TValue> x, KeyValuePair<TKey, TValue> y) { }

	}

	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(DictionaryValueCollectionDebugView`2))]
	internal sealed class ValueCollection : ICollection<TValue>, IEnumerable<TValue>, IEnumerable, ICollection, IReadOnlyCollection<TValue>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass5_0
		{
			public TValue[] array; //Field offset: 0x0
			public int index; //Field offset: 0x0

			public <>c__DisplayClass5_0() { }

			internal bool <CopyTo>b__0(Node<KeyValuePair<TKey, TValue>> node) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass6_0
		{
			public int index; //Field offset: 0x0
			public Object[] objects; //Field offset: 0x0

			public <>c__DisplayClass6_0() { }

			internal bool <System.Collections.ICollection.CopyTo>b__0(Node<KeyValuePair<TKey, TValue>> node) { }

		}

		internal struct Enumerator : IEnumerator<TValue>, IDisposable, IEnumerator
		{
			private Enumerator<TKey, TValue> _dictEnum; //Field offset: 0x0

			public override TValue Current
			{
				 get { } //Length: 92
			}

			private override object System.Collections.IEnumerator.Current
			{
				private get { } //Length: 160
			}

			internal Enumerator(SortedDictionary<TKey, TValue> dictionary) { }

			public override void Dispose() { }

			public override TValue get_Current() { }

			public override bool MoveNext() { }

			private override object System.Collections.IEnumerator.get_Current() { }

			private override void System.Collections.IEnumerator.Reset() { }

		}

		private SortedDictionary<TKey, TValue> _dictionary; //Field offset: 0x0

		public override int Count
		{
			 get { } //Length: 36
		}

		private override bool System.Collections.Generic.ICollection<TValue>.IsReadOnly
		{
			private get { } //Length: 8
		}

		private override bool System.Collections.ICollection.IsSynchronized
		{
			private get { } //Length: 8
		}

		private override object System.Collections.ICollection.SyncRoot
		{
			private get { } //Length: 164
		}

		public ValueCollection(SortedDictionary<TKey, TValue> dictionary) { }

		public override void CopyTo(TValue[] array, int index) { }

		public override int get_Count() { }

		private override void System.Collections.Generic.ICollection<TValue>.Add(TValue item) { }

		private override void System.Collections.Generic.ICollection<TValue>.Clear() { }

		private override bool System.Collections.Generic.ICollection<TValue>.Contains(TValue item) { }

		private override bool System.Collections.Generic.ICollection<TValue>.get_IsReadOnly() { }

		private override bool System.Collections.Generic.ICollection<TValue>.Remove(TValue item) { }

		private override IEnumerator<TValue> System.Collections.Generic.IEnumerable<TValue>.GetEnumerator() { }

		private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

		private override bool System.Collections.ICollection.get_IsSynchronized() { }

		private override object System.Collections.ICollection.get_SyncRoot() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private KeyCollection<TKey, TValue> _keys; //Field offset: 0x0
	private ValueCollection<TKey, TValue> _values; //Field offset: 0x0
	private TreeSet<KeyValuePair`2<TKey, TValue>> _set; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 48
	}

	public override TValue Item
	{
		 get { } //Length: 204
		 set { } //Length: 268
	}

	public KeyCollection<TKey, TValue> Keys
	{
		 get { } //Length: 112
	}

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IsReadOnly
	{
		private get { } //Length: 8
	}

	private override ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.Keys
	{
		private get { } //Length: 16
	}

	private override ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.Values
	{
		private get { } //Length: 16
	}

	private override IEnumerable<TKey> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Keys
	{
		private get { } //Length: 16
	}

	private override IEnumerable<TValue> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Values
	{
		private get { } //Length: 16
	}

	private override bool System.Collections.ICollection.IsSynchronized
	{
		private get { } //Length: 8
	}

	private override object System.Collections.ICollection.SyncRoot
	{
		private get { } //Length: 164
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
		private get { } //Length: 188
		private set { } //Length: 820
	}

	private override ICollection System.Collections.IDictionary.Keys
	{
		private get { } //Length: 16
	}

	private override ICollection System.Collections.IDictionary.Values
	{
		private get { } //Length: 16
	}

	public ValueCollection<TKey, TValue> Values
	{
		 get { } //Length: 112
	}

	public SortedDictionary`2() { }

	public SortedDictionary`2(IDictionary<TKey, TValue> dictionary, IComparer<TKey> comparer) { }

	public SortedDictionary`2(IComparer<TKey> comparer) { }

	public override void Add(TKey key, TValue value) { }

	public override void Clear() { }

	public override bool ContainsKey(TKey key) { }

	public bool ContainsValue(TValue value) { }

	public override void CopyTo(KeyValuePair<TKey, TValue>[] array, int index) { }

	public override int get_Count() { }

	public override TValue get_Item(TKey key) { }

	public KeyCollection<TKey, TValue> get_Keys() { }

	public ValueCollection<TKey, TValue> get_Values() { }

	public Enumerator<TKey, TValue> GetEnumerator() { }

	private static bool IsCompatibleKey(object key) { }

	public override bool Remove(TKey key) { }

	public override void set_Item(TKey key, TValue value) { }

	private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add(KeyValuePair<TKey, TValue> keyValuePair) { }

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains(KeyValuePair<TKey, TValue> keyValuePair) { }

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly() { }

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove(KeyValuePair<TKey, TValue> keyValuePair) { }

	private override ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys() { }

	private override ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.get_Values() { }

	private override IEnumerator<KeyValuePair`2<TKey, TValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator() { }

	private override IEnumerable<TKey> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys() { }

	private override IEnumerable<TValue> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values() { }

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

	public override bool TryGetValue(TKey key, out TValue value) { }

}

