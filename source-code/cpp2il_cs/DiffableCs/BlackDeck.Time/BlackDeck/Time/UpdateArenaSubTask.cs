namespace BlackDeck.Time;

public class UpdateArenaSubTask : IUpdateEverySecondSubTask
{
	[CompilerGenerated]
	private struct <Execute>d__1 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public UpdateEverySecondContext context; //Field offset: 0x18
		private DateTime <timeRanking>5__2; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestArenaSeasonStart> <>u__1; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestArenaSeasonComplete> <>u__2; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public UpdateArenaSubTask() { }

	public override bool Check(UpdateEverySecondContext context) { }

	[AsyncStateMachine(typeof(<Execute>d__1))]
	public override UniTask Execute(UpdateEverySecondContext context) { }

}

