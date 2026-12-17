namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureLoadingTaskPossibleLootInitialize : FeatureLoadingTask
{
	[CompilerGenerated]
	private struct <Execute>d__2 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public FeatureLoadingTaskPossibleLootInitialize() { }

	protected virtual bool CanExecute(FeatureLoading loading) { }

	[AsyncStateMachine(typeof(<Execute>d__2))]
	protected virtual UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken) { }

}

