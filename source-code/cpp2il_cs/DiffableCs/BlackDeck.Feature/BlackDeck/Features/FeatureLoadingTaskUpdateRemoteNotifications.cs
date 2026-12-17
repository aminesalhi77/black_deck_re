namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public sealed class FeatureLoadingTaskUpdateRemoteNotifications : FeatureLoadingTask
{
	[CompilerGenerated]
	private struct <Execute>d__2 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public FeatureLoadingTaskUpdateRemoteNotifications() { }

	protected virtual bool CanExecute(FeatureLoading loading) { }

	[AsyncStateMachine(typeof(<Execute>d__2))]
	protected virtual UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken) { }

}

