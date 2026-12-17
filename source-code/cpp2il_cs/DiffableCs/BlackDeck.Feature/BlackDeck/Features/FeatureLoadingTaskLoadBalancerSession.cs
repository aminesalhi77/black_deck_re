namespace BlackDeck.Features;

public sealed class FeatureLoadingTaskLoadBalancerSession : FeatureLoadingTask
{
	[CompilerGenerated]
	private struct <Execute>d__1 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x18
		public FeatureLoading loading; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<LoadBalancerSession> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public FeatureLoadingTaskLoadBalancerSession() { }

	[AsyncStateMachine(typeof(<Execute>d__1))]
	[NullableContext(1)]
	protected virtual UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken) { }

}

