namespace System.Collections.Immutable;

[DebuggerDisplay("{_key} = {_value}")]
[Nullable(0)]
[NullableContext(1)]
internal sealed class SortedInt32KeyNode
{
	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	[NullableContext(0)]
	internal struct Enumerator : IEnumerator<KeyValuePair`2<Int32, TValue>>, IEnumerator, IDisposable, ISecurePooledObjectUser
	{
		private static readonly SecureObjectPool<Stack`1<RefAsValueType`1<SortedInt32KeyNode`1<TValue>>>, Enumerator<TValue>> s_enumeratingStacks; //Field offset: 0x0
		private readonly int _poolUserId; //Field offset: 0x0
		private SortedInt32KeyNode<TValue> _root; //Field offset: 0x0
		private SecurePooledObject<Stack`1<RefAsValueType`1<SortedInt32KeyNode`1<TValue>>>> _stack; //Field offset: 0x0
		private SortedInt32KeyNode<TValue> _current; //Field offset: 0x0

		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public override KeyValuePair<Int32, TValue> Current
		{
			 get { } //Length: 212
		}

		[Nullable(1)]
		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 168
		}

		private override int System.Collections.Immutable.ISecurePooledObjectUser.PoolUserId
		{
			private get { } //Length: 8
		}

		private static Enumerator() { }

		[NullableContext(1)]
		internal Enumerator(SortedInt32KeyNode<TValue> root) { }

		public override void Dispose() { }

		public override KeyValuePair<Int32, TValue> get_Current() { }

		public override bool MoveNext() { }

		private void PushLeft(SortedInt32KeyNode<TValue> node) { }

		public override void Reset() { }

		private override object System.Collections.IEnumerator.get_Current() { }

		private override int System.Collections.Immutable.ISecurePooledObjectUser.get_PoolUserId() { }

		internal void ThrowIfDisposed() { }

	}

	internal static readonly SortedInt32KeyNode<TValue> EmptyNode; //Field offset: 0x0
	private readonly int _key; //Field offset: 0x0
	private readonly TValue _value; //Field offset: 0x0
	private bool _frozen; //Field offset: 0x0
	private byte _height; //Field offset: 0x0
	private SortedInt32KeyNode<TValue> _left; //Field offset: 0x0
	private SortedInt32KeyNode<TValue> _right; //Field offset: 0x0

	public override int Height
	{
		 get { } //Length: 8
	}

	public override bool IsEmpty
	{
		 get { } //Length: 16
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public SortedInt32KeyNode<TValue> Left
	{
		 get { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public SortedInt32KeyNode<TValue> Right
	{
		 get { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public KeyValuePair<Int32, TValue> Value
	{
		 get { } //Length: 92
	}

	private static SortedInt32KeyNode`1() { }

	private SortedInt32KeyNode`1() { }

	public override int get_Height() { }

	public override bool get_IsEmpty() { }

	public SortedInt32KeyNode<TValue> get_Left() { }

	public SortedInt32KeyNode<TValue> get_Right() { }

	public KeyValuePair<Int32, TValue> get_Value() { }

	[NullableContext(0)]
	public Enumerator<TValue> GetEnumerator() { }

	internal bool TryGetValue(int key, out TValue value) { }

}

