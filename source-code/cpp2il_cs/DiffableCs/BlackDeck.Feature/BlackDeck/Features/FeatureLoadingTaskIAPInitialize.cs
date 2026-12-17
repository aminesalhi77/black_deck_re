namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public sealed class FeatureLoadingTaskIAPInitialize : FeatureLoadingTask
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		[Nullable(0)]
		public IFeatureIAP featureIAP; //Field offset: 0x10

		public <>c__DisplayClass2_0() { }

		internal bool <Execute>b__0() { }

	}

	[CompilerGenerated]
	private struct <Execute>d__2 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureLoading loading; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public FeatureLoadingTaskIAPInitialize() { }

	protected virtual bool CanExecute(FeatureLoading loading) { }

	[AsyncStateMachine(typeof(<Execute>d__2))]
	protected virtual UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken) { }

}

