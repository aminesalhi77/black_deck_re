namespace BlackDeck.Features;

[UsedImplicitly]
public sealed class FeatureMigration : IFeatureMigration, IFeature
{
	[CompilerGenerated]
	private struct <Migration>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private readonly bool <IsNeedMigrate>k__BackingField; //Field offset: 0x10

	public override bool IsNeedMigrate
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public FeatureMigration() { }

	[CompilerGenerated]
	public override bool get_IsNeedMigrate() { }

	[NullableContext(1)]
	public override T GetFeatureConfigProvider() { }

	[AsyncStateMachine(typeof(<Migration>d__5))]
	[NullableContext(1)]
	public override UniTask Migration(NetworkContext contextFrom, NetworkContext contextTo, CancellationToken token) { }

	public override void OnDispose() { }

	public override void OnInitialized() { }

}

