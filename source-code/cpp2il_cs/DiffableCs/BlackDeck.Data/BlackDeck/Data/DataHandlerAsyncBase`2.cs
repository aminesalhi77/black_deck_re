namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
internal abstract class DataHandlerAsyncBase : IDataRequestHandler
{
	[CompilerGenerated]
	private struct <HandleRequest>d__1 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		public IDataRequest request; //Field offset: 0x0
		[Nullable(0)]
		public DataHandlerAsyncBase<TRequest, TResult> <>4__this; //Field offset: 0x0
		[Nullable(0)]
		public IDataRequestContext context; //Field offset: 0x0
		public CancellationToken token; //Field offset: 0x0
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	protected static readonly ILogger Logger; //Field offset: 0x0

	private static DataHandlerAsyncBase`2() { }

	protected DataHandlerAsyncBase`2() { }

	[AsyncStateMachine(typeof(<HandleRequest>d__1))]
	public override UniTask<Boolean> HandleRequest(IDataRequest request, IDataRequestContext context, CancellationToken token) { }

	protected abstract UniTask<Boolean> HandleRequest(TRequest request, IDataRequestContext context, CancellationToken token) { }

	private void PreProcess(TRequest request, IDataRequestContext context) { }

}

