namespace BlackDeck.Data;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
public sealed class DataUnionList : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c<T> <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IList`1<T>, Int32> <>9__9_0; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IList`1<T>, Boolean> <>9__11_0; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IList`1<T>, Int32> <>9__12_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <Add>b__12_0(IList<T> list) { }

		[NullableContext(0)]
		internal int <get_Count>b__9_0(IList<T> list) { }

		[NullableContext(0)]
		internal bool <get_IsReadOnly>b__11_0(IList<T> list) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		[Nullable(0)]
		public T item; //Field offset: 0x0

		public <>c__DisplayClass14_0() { }

		[NullableContext(0)]
		internal bool <Contains>b__0(IList<T> list) { }

	}

	[CompilerGenerated]
	private sealed class <GetEnumerator>d__16 : IEnumerator<T>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private T <>2__current; //Field offset: 0x0
		[Nullable(0)]
		public DataUnionList<T> <>4__this; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Enumerator<IList<T>> <>7__wrap1; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<T> <>7__wrap2; //Field offset: 0x0

		private override T System.Collections.Generic.IEnumerator<T>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		[DebuggerHidden]
		public <GetEnumerator>d__16(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override T System.Collections.Generic.IEnumerator<T>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private readonly List<IList`1<T>> _sourceList; //Field offset: 0x0
	private readonly Dictionary<IList`1<T>, Boolean> _changed; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 336
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 336
	}

	public override T Item
	{
		 get { } //Length: 744
		 set { } //Length: 784
	}

	public DataUnionList`1(IEnumerable<IList`1<T>> sources) { }

	public override void Add(T item) { }

	public void ChangeReset() { }

	public override void Clear() { }

	public override bool Contains(T item) { }

	public override void CopyTo(T[] array, int arrayIndex) { }

	public override int get_Count() { }

	public override bool get_IsReadOnly() { }

	public override T get_Item(int index) { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__16))]
	public override IEnumerator<T> GetEnumerator() { }

	public bool HasChanges(IList<T> list) { }

	public override int IndexOf(T item) { }

	public override void Insert(int index, T item) { }

	public override bool Remove(T item) { }

	public override void RemoveAt(int index) { }

	public override void set_Item(int index, T value) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

