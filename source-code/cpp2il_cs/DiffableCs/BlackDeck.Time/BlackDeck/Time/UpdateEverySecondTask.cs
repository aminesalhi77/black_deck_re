namespace BlackDeck.Time;

internal class UpdateEverySecondTask : ITimeModuleTask, ITimeModuleSubTask
{
	[CompilerGenerated]
	private struct <Execute>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public DateTime timeUtc; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		public UpdateEverySecondTask <>4__this; //Field offset: 0x28
		private UpdateEverySecondContext <context>5__2; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(1)]
	private readonly List<IUpdateEverySecondSubTask> _subTasks; //Field offset: 0x10
	[CompilerGenerated]
	private DateTime <Time>k__BackingField; //Field offset: 0x18
	[Nullable(1)]
	private readonly List<UniTask> _tasks; //Field offset: 0x20

	public private override DateTime Time
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public UpdateEverySecondTask(DateTime startTime = null) { }

	[AsyncStateMachine(typeof(<Execute>d__7))]
	public override UniTask Execute(DateTime timeUtc, CancellationToken cancellationToken) { }

	[CompilerGenerated]
	public override DateTime get_Time() { }

	[CompilerGenerated]
	private void set_Time(DateTime value) { }

}

