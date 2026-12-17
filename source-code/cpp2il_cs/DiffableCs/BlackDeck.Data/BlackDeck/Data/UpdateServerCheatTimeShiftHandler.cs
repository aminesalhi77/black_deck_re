namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class UpdateServerCheatTimeShiftHandler : DataHandlerAsyncBase<UpdateServerCheatTimeShiftRequest, UpdateServerCheatTimeShiftResult>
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
		public UpdateServerCheatTimeShiftRequest request; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public UpdateServerCheatTimeShiftHandler() { }

	[AsyncStateMachine(typeof(<HandleRequest>d__0))]
	protected virtual UniTask<Boolean> HandleRequest(UpdateServerCheatTimeShiftRequest request, IDataRequestContext context, CancellationToken token) { }

}

