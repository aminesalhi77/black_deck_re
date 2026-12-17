namespace BlackDeck.Data;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
public sealed class DataListWrapperReadOnly : IReadOnlyList<TTarget>, IEnumerable<TTarget>, IEnumerable, IReadOnlyCollection<TTarget>, IDataWrapper
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__6 : IEnumerator<TTarget>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private TTarget <>2__current; //Field offset: 0x0
		[Nullable(0)]
		public DataListWrapperReadOnly<TSource, TTarget> <>4__this; //Field offset: 0x0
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
			private get { } //Length: 8
		}

		[DebuggerHidden]
		public <GetEnumerator>d__6(int <>1__state) { }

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

	private readonly IReadOnlyList<TSource> _sourceList; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 136
	}

	public override TTarget Item
	{
		 get { } //Length: 216
	}

	public DataListWrapperReadOnly`2(IReadOnlyList<TSource> sourceList) { }

	public override int get_Count() { }

	public override TTarget get_Item(int index) { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__6))]
	public override IEnumerator<TTarget> GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

