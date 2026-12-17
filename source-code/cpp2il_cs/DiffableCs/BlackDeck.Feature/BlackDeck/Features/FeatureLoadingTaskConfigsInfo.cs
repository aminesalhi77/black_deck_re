namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public sealed class FeatureLoadingTaskConfigsInfo : FeatureLoadingTask
{
	[CompilerGenerated]
	private struct <Execute>d__3 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureLoading loading; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		[Nullable(0)]
		public FeatureLoadingTaskConfigsInfo <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private NetworkRequestBase2<NetworkResultConfigsGetStartup> <syncRequest>5__2; //Field offset: 0x30
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultConfigsGetStartup>> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public FeatureLoadingTaskConfigsInfo() { }

	protected virtual bool CanExecute(FeatureLoading loading) { }

	[AsyncStateMachine(typeof(<Execute>d__3))]
	protected virtual UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken) { }

	private static bool HasCurrentVersion(Version version, IReadOnlyList<VersionConfig> versions) { }

}

