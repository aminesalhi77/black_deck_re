namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
internal abstract class DataHandlerBase : IDataRequestHandler
{
	[CompilerGenerated]
	private struct <HandleRequest>d__0 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		public IDataRequest request; //Field offset: 0x0
		[Nullable(0)]
		public DataHandlerBase<TRequest, TResult> <>4__this; //Field offset: 0x0
		[Nullable(0)]
		public IDataRequestContext context; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	protected DataHandlerBase`2() { }

	[AsyncStateMachine(typeof(<HandleRequest>d__0))]
	public override UniTask<Boolean> HandleRequest(IDataRequest request, IDataRequestContext context, CancellationToken token) { }

	protected abstract bool HandleRequest(TRequest request, IDataRequestContext context) { }

	private void PreProcess(TRequest request, IDataRequestContext context) { }

}

