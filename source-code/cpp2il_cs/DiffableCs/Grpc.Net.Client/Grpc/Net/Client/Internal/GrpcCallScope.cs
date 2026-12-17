namespace Grpc.Net.Client.Internal;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
internal sealed class GrpcCallScope : IReadOnlyList<KeyValuePair`2<String, Object>>, IEnumerable<KeyValuePair`2<String, Object>>, IEnumerable, IReadOnlyCollection<KeyValuePair`2<String, Object>>
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__10 : IEnumerator<KeyValuePair`2<String, Object>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private KeyValuePair<String, Object> <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public GrpcCallScope <>4__this; //Field offset: 0x28
		private int <i>5__2; //Field offset: 0x30

		private override KeyValuePair<String, Object> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 12
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 92
		}

		[DebuggerHidden]
		public <GetEnumerator>d__10(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override KeyValuePair<String, Object> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private readonly MethodType _methodType; //Field offset: 0x10
	private readonly Uri _uri; //Field offset: 0x18
	[Nullable(2)]
	private string _cachedToString; //Field offset: 0x20

	public override int Count
	{
		 get { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
	public override KeyValuePair<String, Object> Item
	{
		 get { } //Length: 276
	}

	public GrpcCallScope(MethodType methodType, Uri uri) { }

	public override int get_Count() { }

	public override KeyValuePair<String, Object> get_Item(int index) { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__10))]
	public override IEnumerator<KeyValuePair`2<String, Object>> GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public virtual string ToString() { }

}

