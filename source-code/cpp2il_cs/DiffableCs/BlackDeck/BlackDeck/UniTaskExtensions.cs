namespace BlackDeck;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class UniTaskExtensions
{
	[CompilerGenerated]
	private struct <TrackExecutionTime>d__0 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<T> <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		public string stepName; //Field offset: 0x0
		[Nullable(0)]
		public UniTask<T> task; //Field offset: 0x0
		public CancellationToken token; //Field offset: 0x0
		private float <startTime>5__2; //Field offset: 0x0
		[Nullable(0)]
		private ITransactionTracer <tracer>5__3; //Field offset: 0x0
		[Nullable(0)]
		private Awaiter<T> <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TrackExecutionTime>d__1 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string stepName; //Field offset: 0x18
		public UniTask task; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x30
		private float <startTime>5__2; //Field offset: 0x38
		[Nullable(0)]
		private ITransactionTracer <tracer>5__3; //Field offset: 0x40
		private Awaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	[AsyncStateMachine(typeof(<TrackExecutionTime>d__0`1))]
	[Extension]
	public static UniTask<T> TrackExecutionTime(UniTask<T> task, string stepName, CancellationToken token) { }

	[AsyncStateMachine(typeof(<TrackExecutionTime>d__1))]
	[Extension]
	public static UniTask TrackExecutionTime(UniTask task, string stepName, CancellationToken token) { }

}

