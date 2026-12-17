namespace System.Collections.Immutable;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(ImmutableEnumerableDebuggerProxy`1))]
[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
internal sealed class ImmutableList : IImmutableList<T>, IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>, IList<T>, ICollection<T>, IList, ICollection, IOrderedCollection<T>
{
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(ImmutableListBuilderDebuggerProxy`1))]
	[DefaultMember("Item")]
	[Nullable(0)]
	internal sealed class Builder
	{
		private int _version; //Field offset: 0x0

		internal int Version
		{
			internal get { } //Length: 8
		}

		internal int get_Version() { }

	}

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	[NullableContext(0)]
	internal struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable, ISecurePooledObjectUser
	{
		private static readonly SecureObjectPool<Stack`1<RefAsValueType`1<Node<T>>>, Enumerator<T>> s_EnumeratingStacks; //Field offset: 0x0
		private readonly Builder<T> _builder; //Field offset: 0x0
		private readonly int _poolUserId; //Field offset: 0x0
		private readonly int _startIndex; //Field offset: 0x0
		private readonly int _count; //Field offset: 0x0
		private int _remainingCount; //Field offset: 0x0
		private readonly bool _reversed; //Field offset: 0x0
		private Node<T> _root; //Field offset: 0x0
		private SecurePooledObject<Stack`1<RefAsValueType`1<Node<T>>>> _stack; //Field offset: 0x0
		private Node<T> _current; //Field offset: 0x0
		private int _enumeratingBuilderVersion; //Field offset: 0x0

		[Nullable(1)]
		public override T Current
		{
			[NullableContext(1)]
			 get { } //Length: 184
		}

		[Nullable(2)]
		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 160
		}

		private override int System.Collections.Immutable.ISecurePooledObjectUser.PoolUserId
		{
			private get { } //Length: 8
		}

		private static Enumerator() { }

		internal Enumerator(Node<T> root, Builder<T> builder = null, int startIndex = -1, int count = -1, bool reversed = false) { }

		public override void Dispose() { }

		[NullableContext(1)]
		public override T get_Current() { }

		public override bool MoveNext() { }

		private Node<T> NextBranch(Node<T> node) { }

		private Node<T> PreviousBranch(Node<T> node) { }

		private void PushNext(Node<T> node) { }

		public override void Reset() { }

		private void ResetStack() { }

		private override object System.Collections.IEnumerator.get_Current() { }

		private override int System.Collections.Immutable.ISecurePooledObjectUser.get_PoolUserId() { }

		private void ThrowIfChanged() { }

		private void ThrowIfDisposed() { }

	}

	[DebuggerDisplay("{_key}")]
	[DefaultMember("Item")]
	[Nullable(0)]
	public sealed class Node : IEnumerable<T>, IEnumerable
	{
		[Nullable(new IL2CPP_TYPE_U1[] {1, 0})]
		internal static readonly Node<T> EmptyNode; //Field offset: 0x0
		private T _key; //Field offset: 0x0
		private bool _frozen; //Field offset: 0x0
		private byte _height; //Field offset: 0x0
		private int _count; //Field offset: 0x0
		private Node<T> _left; //Field offset: 0x0
		private Node<T> _right; //Field offset: 0x0

		public override int Count
		{
			 get { } //Length: 8
		}

		public override int Height
		{
			 get { } //Length: 8
		}

		public override bool IsEmpty
		{
			 get { } //Length: 16
		}

		[Nullable(new IL2CPP_TYPE_U1[] {2, 0})]
		public Node<T> Left
		{
			 get { } //Length: 8
		}

		[Nullable(new IL2CPP_TYPE_U1[] {2, 0})]
		public Node<T> Right
		{
			 get { } //Length: 8
		}

		public override T Value
		{
			 get { } //Length: 12
		}

		private static Node() { }

		private Node() { }

		private static bool Contains(Node<T> node, T value, IEqualityComparer<T> equalityComparer) { }

		internal bool Contains(T item, IEqualityComparer<T> equalityComparer) { }

		internal void CopyTo(T[] array, int arrayIndex) { }

		internal void CopyTo(Array array, int arrayIndex) { }

		internal void Freeze() { }

		public override int get_Count() { }

		public override int get_Height() { }

		public override bool get_IsEmpty() { }

		public Node<T> get_Left() { }

		public Node<T> get_Right() { }

		public override T get_Value() { }

		[NullableContext(0)]
		public Enumerator<T> GetEnumerator() { }

		internal int IndexOf(T item, IEqualityComparer<T> equalityComparer) { }

		internal int IndexOf(T item, int index, int count, IEqualityComparer<T> equalityComparer) { }

		internal T ItemRef(int index) { }

		[ExcludeFromCodeCoverage]
		private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		[ExcludeFromCodeCoverage]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	public static readonly ImmutableList<T> Empty; //Field offset: 0x0
	private readonly Node<T> _root; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 28
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	public bool IsEmpty
	{
		 get { } //Length: 36
	}

	public override T Item
	{
		 get { } //Length: 44
	}

	private override bool System.Collections.Generic.ICollection<T>.IsReadOnly
	{
		private get { } //Length: 8
	}

	private override T System.Collections.Generic.IList<T>.Item
	{
		private get { } //Length: 16
		private set { } //Length: 52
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

	private override bool System.Collections.IList.IsFixedSize
	{
		private get { } //Length: 8
	}

	private override bool System.Collections.IList.IsReadOnly
	{
		private get { } //Length: 8
	}

	[Nullable(2)]
	private override object System.Collections.IList.Item
	{
		private get { } //Length: 16
		private set { } //Length: 52
	}

	private override T System.Collections.Immutable.IOrderedCollection<T>.Item
	{
		private get { } //Length: 16
	}

	private static ImmutableList`1() { }

	internal ImmutableList`1() { }

	public override bool Contains(T value) { }

	public override void CopyTo(T[] array, int arrayIndex) { }

	public override int get_Count() { }

	public bool get_IsEmpty() { }

	public override T get_Item(int index) { }

	[NullableContext(0)]
	public override Enumerator<T> GetEnumerator() { }

	public override int IndexOf(T item, int index, int count, IEqualityComparer<T> equalityComparer) { }

	public override int IndexOf(T value) { }

	private static bool IsCompatibleObject(object value) { }

	private override void System.Collections.Generic.ICollection<T>.Add(T item) { }

	private override void System.Collections.Generic.ICollection<T>.Clear() { }

	private override bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

	private override bool System.Collections.Generic.ICollection<T>.Remove(T item) { }

	private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private override T System.Collections.Generic.IList<T>.get_Item(int index) { }

	private override void System.Collections.Generic.IList<T>.Insert(int index, T item) { }

	private override void System.Collections.Generic.IList<T>.RemoveAt(int index) { }

	private override void System.Collections.Generic.IList<T>.set_Item(int index, T value) { }

	private override void System.Collections.ICollection.CopyTo(Array array, int arrayIndex) { }

	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	private override object System.Collections.ICollection.get_SyncRoot() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private override int System.Collections.IList.Add(object value) { }

	private override void System.Collections.IList.Clear() { }

	private override bool System.Collections.IList.Contains(object value) { }

	private override bool System.Collections.IList.get_IsFixedSize() { }

	private override bool System.Collections.IList.get_IsReadOnly() { }

	private override object System.Collections.IList.get_Item(int index) { }

	private override int System.Collections.IList.IndexOf(object value) { }

	private override void System.Collections.IList.Insert(int index, object value) { }

	private override void System.Collections.IList.Remove(object value) { }

	private override void System.Collections.IList.RemoveAt(int index) { }

	private override void System.Collections.IList.set_Item(int index, object value) { }

	private override T System.Collections.Immutable.IOrderedCollection<T>.get_Item(int index) { }

}

