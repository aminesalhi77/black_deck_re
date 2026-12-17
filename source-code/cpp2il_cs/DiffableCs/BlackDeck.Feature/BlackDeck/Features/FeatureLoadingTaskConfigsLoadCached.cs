namespace BlackDeck.Features;

public sealed class FeatureLoadingTaskConfigsLoadCached : FeatureLoadingTask
{
	[CompilerGenerated]
	private struct <Execute>d__1 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public FeatureLoadingTaskConfigsLoadCached() { }

	[AsyncStateMachine(typeof(<Execute>d__1))]
	[NullableContext(1)]
	protected virtual UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken) { }

}

