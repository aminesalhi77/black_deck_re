namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class CheatAddTimeShiftRequestHandler : DataHandlerAsyncBase<CheatAddTimeShiftRequest, CheatAddTimeShiftResult>
{
	[CompilerGenerated]
	private struct <HandleRequest>d__0 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IDataRequestContext context; //Field offset: 0x20
		[Nullable(0)]
		public CheatAddTimeShiftRequest request; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public CheatAddTimeShiftRequestHandler() { }

	[AsyncStateMachine(typeof(<HandleRequest>d__0))]
	protected virtual UniTask<Boolean> HandleRequest(CheatAddTimeShiftRequest request, IDataRequestContext context, CancellationToken token) { }

}

