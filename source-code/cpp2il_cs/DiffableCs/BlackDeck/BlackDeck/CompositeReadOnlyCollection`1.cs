namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class CompositeReadOnlyCollection : IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c<T> <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IReadOnlyCollection`1<T>, Int32> <>9__3_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <get_Count>b__3_0(IReadOnlyCollection<T> x) { }

	}

	[CompilerGenerated]
	private sealed class <GetEnumerator>d__4 : IEnumerator<T>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private T <>2__current; //Field offset: 0x0
		[Nullable(0)]
		public CompositeReadOnlyCollection<T> <>4__this; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private IReadOnlyCollection<T>[] <>7__wrap1; //Field offset: 0x0
		private int <>7__wrap2; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<T> <>7__wrap3; //Field offset: 0x0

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
		public <GetEnumerator>d__4(int <>1__state) { }

		private void <>m__Finally1() { }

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

	private readonly IReadOnlyCollection<T>[] _collections; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 336
	}

	public CompositeReadOnlyCollection`1(IReadOnlyCollection<T>[] collections) { }

	public override int get_Count() { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__4))]
	public override IEnumerator<T> GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

