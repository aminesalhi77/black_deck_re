namespace BlackDeck.Data;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
public sealed class DataListWrapper : IList<TTarget>, ICollection<TTarget>, IEnumerable<TTarget>, IEnumerable, IDataWrapper
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__17 : IEnumerator<TTarget>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private TTarget <>2__current; //Field offset: 0x0
		[Nullable(0)]
		public DataListWrapper<TSource, TTarget> <>4__this; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<TSource> <>7__wrap1; //Field offset: 0x0

		private override TTarget System.Collections.Generic.IEnumerator<TTarget>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 40
		}

		[DebuggerHidden]
		public <GetEnumerator>d__17(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override TTarget System.Collections.Generic.IEnumerator<TTarget>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private readonly IList<TSource> _sourceList; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 136
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 8
	}

	public override TTarget Item
	{
		 get { } //Length: 216
		 set { } //Length: 224
	}

	public DataListWrapper`2(IList<TSource> sourceList) { }

	public override void Add(TTarget item) { }

	public override void Clear() { }

	public override bool Contains(TTarget item) { }

	public override void CopyTo(TTarget[] array, int arrayIndex) { }

	public override int get_Count() { }

	public override bool get_IsReadOnly() { }

	public override TTarget get_Item(int index) { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__17))]
	public override IEnumerator<TTarget> GetEnumerator() { }

	public override int IndexOf(TTarget item) { }

	public override void Insert(int index, TTarget item) { }

	public override bool Remove(TTarget item) { }

	public override void RemoveAt(int index) { }

	public override void set_Item(int index, TTarget value) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

