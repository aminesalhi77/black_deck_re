namespace BlackDeck.Network;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal abstract class NetworkPlayFabRequestNoContext : NetworkRequestBase2<TResult>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public CancellationToken token; //Field offset: 0x0

		public <>c__DisplayClass0_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_1
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public UniTaskCompletionSource<NetworkError> taskError; //Field offset: 0x0
		[Nullable(0)]
		public <>c__DisplayClass0_0<TResult> CS$<>8__locals1; //Field offset: 0x0

		public <>c__DisplayClass0_1() { }

		internal void <Send>b__0() { }

	}

	[CompilerGenerated]
	private struct <Send>d__0 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x0
		public CancellationToken token; //Field offset: 0x0
		[Nullable(0)]
		public NetworkPlayFabRequestNoContext<TResult> <>4__this; //Field offset: 0x0
		[Nullable(0)]
		private <>c__DisplayClass0_0<TResult> <>8__1; //Field offset: 0x0
		[Nullable(0)]
		private <>c__DisplayClass0_1<TResult> <>8__2; //Field offset: 0x0
		[Nullable(0)]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"winArgumentIndex", "result1", "result2"})]
		private Awaiter<ValueTuple<Int32, TResult, NetworkError>> <>u__1; //Field offset: 0x0
		private Awaiter <>u__2; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	protected NetworkPlayFabRequestNoContext`1() { }

	[AsyncStateMachine(typeof(<Send>d__0))]
	public virtual UniTask Send(CancellationToken token) { }

	protected abstract void SendInternal(UniTaskCompletionSource<TResult> taskSourceSuccess, UniTaskCompletionSource<NetworkError> taskSourceError) { }

}

