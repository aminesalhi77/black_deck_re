namespace System.Collections.Immutable;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(ImmutableDictionaryDebuggerProxy`2))]
[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
internal sealed class ImmutableSortedDictionary : IImmutableDictionary<TKey, TValue>, IReadOnlyDictionary<TKey, TValue>, IEnumerable<KeyValuePair`2<TKey, TValue>>, IEnumerable, IReadOnlyCollection<KeyValuePair`2<TKey, TValue>>, IDictionary<TKey, TValue>, ICollection<KeyValuePair`2<TKey, TValue>>, IDictionary, ICollection
{
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(ImmutableSortedDictionaryBuilderDebuggerProxy`2))]
	[DefaultMember("Item")]
	[Nullable(0)]
	internal sealed class Builder : IEnumerable<KeyValuePair`2<TKey, TValue>>, IEnumerable
	{
		private Node<TKey, TValue> _root; //Field offset: 0x0
		private IComparer<TKey> _keyComparer; //Field offset: 0x0
		private IEqualityComparer<TValue> _valueComparer; //Field offset: 0x0
		private int _count; //Field offset: 0x0
		private ImmutableSortedDictionary<TKey, TValue> _immutable; //Field offset: 0x0
		private int _version; //Field offset: 0x0

		[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 0})]
		private Node<TKey, TValue> Root
		{
			private get { } //Length: 8
		}

		internal int Version
		{
			internal get { } //Length: 8
		}

		private Node<TKey, TValue> get_Root() { }

		internal int get_Version() { }

		public Enumerator<TKey, TValue> GetEnumerator() { }

		private override IEnumerator<KeyValuePair`2<TKey, TValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		public ImmutableSortedDictionary<TKey, TValue> ToImmutable() { }

	}

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	[NullableContext(0)]
	internal struct Enumerator : IEnumerator<KeyValuePair`2<TKey, TValue>>, IEnumerator, IDisposable, ISecurePooledObjectUser
	{
		private static readonly SecureObjectPool<Stack`1<RefAsValueType`1<Node<TKey, TValue>>>, Enumerator<TKey, TValue>> s_enumeratingStacks; //Field offset: 0x0
		private readonly Builder<TKey, TValue> _builder; //Field offset: 0x0
		private readonly int _poolUserId; //Field offset: 0x0
		private Node<TKey, TValue> _root; //Field offset: 0x0
		private SecurePooledObject<Stack`1<RefAsValueType`1<Node<TKey, TValue>>>> _stack; //Field offset: 0x0
		private Node<TKey, TValue> _current; //Field offset: 0x0
		private int _enumeratingBuilderVersion; //Field offset: 0x0

		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public override KeyValuePair<TKey, TValue> Current
		{
			 get { } //Length: 192
		}

		[Nullable(1)]
		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 160
		}

		private override int System.Collections.Immutable.ISecurePooledObjectUser.PoolUserId
		{
			private get { } //Length: 8
		}

		private static Enumerator() { }

		internal Enumerator(Node<TKey, TValue> root, Builder<TKey, TValue> builder = null) { }

		public override void Dispose() { }

		public override KeyValuePair<TKey, TValue> get_Current() { }

		public override bool MoveNext() { }

		private void PushLeft(Node<TKey, TValue> node) { }

		public override void Reset() { }

		private override object System.Collections.IEnumerator.get_Current() { }

		private override int System.Collections.Immutable.ISecurePooledObjectUser.get_PoolUserId() { }

		private void ThrowIfChanged() { }

		internal void ThrowIfDisposed() { }

	}

	[DebuggerDisplay("{_key} = {_value}")]
	[Nullable(0)]
	public sealed class Node : IEnumerable<KeyValuePair`2<TKey, TValue>>, IEnumerable
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c<TKey, TValue> <>9; //Field offset: 0x0
			public static Func<KeyValuePair`2<TKey, TValue>, TKey> <>9__30_0; //Field offset: 0x0
			public static Func<KeyValuePair`2<TKey, TValue>, TValue> <>9__32_0; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			internal TKey <get_Keys>b__30_0(KeyValuePair<TKey, TValue> p) { }

			internal TValue <get_Values>b__32_0(KeyValuePair<TKey, TValue> p) { }

		}

		[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 0})]
		internal static readonly Node<TKey, TValue> EmptyNode; //Field offset: 0x0
		private readonly TKey _key; //Field offset: 0x0
		private readonly TValue _value; //Field offset: 0x0
		private bool _frozen; //Field offset: 0x0
		private byte _height; //Field offset: 0x0
		private Node<TKey, TValue> _left; //Field offset: 0x0
		private Node<TKey, TValue> _right; //Field offset: 0x0

		public override int Height
		{
			 get { } //Length: 8
		}

		public override bool IsEmpty
		{
			 get { } //Length: 16
		}

		internal IEnumerable<TKey> Keys
		{
			internal get { } //Length: 344
		}

		[Nullable(new IL2CPP_TYPE_U1[] {2, 0, 0})]
		public Node<TKey, TValue> Left
		{
			 get { } //Length: 8
		}

		[Nullable(new IL2CPP_TYPE_U1[] {2, 0, 0})]
		public Node<TKey, TValue> Right
		{
			 get { } //Length: 8
		}

		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public override KeyValuePair<TKey, TValue> Value
		{
			 get { } //Length: 56
		}

		internal IEnumerable<TValue> Values
		{
			internal get { } //Length: 344
		}

		private static Node() { }

		private Node() { }

		private Node(TKey key, TValue value, Node<TKey, TValue> left, Node<TKey, TValue> right, bool frozen = false) { }

		internal Node<TKey, TValue> Add(TKey key, TValue value, IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer, out bool mutated) { }

		private static int Balance(Node<TKey, TValue> tree) { }

		internal bool Contains(KeyValuePair<TKey, TValue> pair, IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer) { }

		internal bool ContainsKey(TKey key, IComparer<TKey> keyComparer) { }

		internal bool ContainsValue(TValue value, IEqualityComparer<TValue> valueComparer) { }

		internal void CopyTo(Array array, int arrayIndex, int dictionarySize) { }

		private static Node<TKey, TValue> DoubleLeft(Node<TKey, TValue> tree) { }

		private static Node<TKey, TValue> DoubleRight(Node<TKey, TValue> tree) { }

		internal void Freeze() { }

		public override int get_Height() { }

		public override bool get_IsEmpty() { }

		internal IEnumerable<TKey> get_Keys() { }

		public Node<TKey, TValue> get_Left() { }

		public Node<TKey, TValue> get_Right() { }

		public override KeyValuePair<TKey, TValue> get_Value() { }

		internal IEnumerable<TValue> get_Values() { }

		[NullableContext(0)]
		public Enumerator<TKey, TValue> GetEnumerator() { }

		[NullableContext(0)]
		internal Enumerator<TKey, TValue> GetEnumerator(Builder<TKey, TValue> builder) { }

		private static bool IsLeftHeavy(Node<TKey, TValue> tree) { }

		private static bool IsRightHeavy(Node<TKey, TValue> tree) { }

		private static Node<TKey, TValue> MakeBalanced(Node<TKey, TValue> tree) { }

		private Node<TKey, TValue> Mutate(Node<TKey, TValue> left = null, Node<TKey, TValue> right = null) { }

		private static Node<TKey, TValue> NodeTreeFromList(IOrderedCollection<KeyValuePair`2<TKey, TValue>> items, int start, int length) { }

		internal static Node<TKey, TValue> NodeTreeFromSortedDictionary(SortedDictionary<TKey, TValue> dictionary) { }

		private static Node<TKey, TValue> RotateLeft(Node<TKey, TValue> tree) { }

		private static Node<TKey, TValue> RotateRight(Node<TKey, TValue> tree) { }

		private Node<TKey, TValue> Search(TKey key, IComparer<TKey> keyComparer) { }

		internal Node<TKey, TValue> SetItem(TKey key, TValue value, IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer, out bool replacedExistingValue, out bool mutated) { }

		private Node<TKey, TValue> SetOrAdd(TKey key, TValue value, IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer, bool overwriteExistingValue, out bool replacedExistingValue, out bool mutated) { }

		private override IEnumerator<KeyValuePair`2<TKey, TValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		internal bool TryGetValue(TKey key, IComparer<TKey> keyComparer, out TValue value) { }

	}

	public static readonly ImmutableSortedDictionary<TKey, TValue> Empty; //Field offset: 0x0
	private readonly Node<TKey, TValue> _root; //Field offset: 0x0
	private readonly int _count; //Field offset: 0x0
	private readonly IComparer<TKey> _keyComparer; //Field offset: 0x0
	private readonly IEqualityComparer<TValue> _valueComparer; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 8
	}

	public bool IsEmpty
	{
		 get { } //Length: 36
	}

	public override TValue Item
	{
		 get { } //Length: 268
	}

	public override IComparer<TKey> KeyComparer
	{
		 get { } //Length: 8
	}

	public override IEnumerable<TKey> Keys
	{
		 get { } //Length: 36
	}

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IsReadOnly
	{
		private get { } //Length: 8
	}

	private override TValue System.Collections.Generic.IDictionary<TKey,TValue>.Item
	{
		private get { } //Length: 16
		private set { } //Length: 52
	}

	private override ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.Keys
	{
		private get { } //Length: 96
	}

	private override ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.Values
	{
		private get { } //Length: 96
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

	private override bool System.Collections.IDictionary.IsFixedSize
	{
		private get { } //Length: 8
	}

	private override bool System.Collections.IDictionary.IsReadOnly
	{
		private get { } //Length: 8
	}

	[Nullable(2)]
	private override object System.Collections.IDictionary.Item
	{
		private get { } //Length: 128
		private set { } //Length: 52
	}

	private override ICollection System.Collections.IDictionary.Keys
	{
		private get { } //Length: 96
	}

	private override ICollection System.Collections.IDictionary.Values
	{
		private get { } //Length: 96
	}

	public IEqualityComparer<TValue> ValueComparer
	{
		 get { } //Length: 8
	}

	public override IEnumerable<TValue> Values
	{
		 get { } //Length: 36
	}

	private static ImmutableSortedDictionary`2() { }

	internal ImmutableSortedDictionary`2(IComparer<TKey> keyComparer = null, IEqualityComparer<TValue> valueComparer = null) { }

	private ImmutableSortedDictionary`2(Node<TKey, TValue> root, int count, IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer) { }

	public ImmutableSortedDictionary<TKey, TValue> AddRange(IEnumerable<KeyValuePair`2<TKey, TValue>> items) { }

	private ImmutableSortedDictionary<TKey, TValue> AddRange(IEnumerable<KeyValuePair`2<TKey, TValue>> items, bool overwriteOnCollision, bool avoidToSortedMap) { }

	public ImmutableSortedDictionary<TKey, TValue> Clear() { }

	public override bool Contains(KeyValuePair<TKey, TValue> pair) { }

	public override bool ContainsKey(TKey key) { }

	public bool ContainsValue(TValue value) { }

	private ImmutableSortedDictionary<TKey, TValue> FillFromEmpty(IEnumerable<KeyValuePair`2<TKey, TValue>> items, bool overwriteOnCollision) { }

	public override int get_Count() { }

	public bool get_IsEmpty() { }

	public override TValue get_Item(TKey key) { }

	public override IComparer<TKey> get_KeyComparer() { }

	public override IEnumerable<TKey> get_Keys() { }

	public IEqualityComparer<TValue> get_ValueComparer() { }

	public override IEnumerable<TValue> get_Values() { }

	[NullableContext(0)]
	public Enumerator<TKey, TValue> GetEnumerator() { }

	private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add(KeyValuePair<TKey, TValue> item) { }

	private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Clear() { }

	private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex) { }

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly() { }

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove(KeyValuePair<TKey, TValue> item) { }

	private override void System.Collections.Generic.IDictionary<TKey,TValue>.Add(TKey key, TValue value) { }

	private override TValue System.Collections.Generic.IDictionary<TKey,TValue>.get_Item(TKey key) { }

	private override ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys() { }

	private override ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.get_Values() { }

	private override bool System.Collections.Generic.IDictionary<TKey,TValue>.Remove(TKey key) { }

	private override void System.Collections.Generic.IDictionary<TKey,TValue>.set_Item(TKey key, TValue value) { }

	private override IEnumerator<KeyValuePair`2<TKey, TValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator() { }

	private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	private override object System.Collections.ICollection.get_SyncRoot() { }

	private override void System.Collections.IDictionary.Add(object key, object value) { }

	private override void System.Collections.IDictionary.Clear() { }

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

	private static bool TryCastToImmutableMap(IEnumerable<KeyValuePair`2<TKey, TValue>> sequence, out ImmutableSortedDictionary<TKey, TValue>& other) { }

	public override bool TryGetValue(TKey key, out TValue value) { }

	public ImmutableSortedDictionary<TKey, TValue> WithComparers(IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer) { }

	private static ImmutableSortedDictionary<TKey, TValue> Wrap(Node<TKey, TValue> root, int count, IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer) { }

	private ImmutableSortedDictionary<TKey, TValue> Wrap(Node<TKey, TValue> root, int adjustedCountIfDifferentRoot) { }

}

