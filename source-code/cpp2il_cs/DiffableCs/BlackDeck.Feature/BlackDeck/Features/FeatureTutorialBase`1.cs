namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public abstract class FeatureTutorialBase
{
	[CompilerGenerated]
	private struct <Wait>d__25 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		public FeatureTutorialBase<TConfig> <>4__this; //Field offset: 0x0
		public CancellationToken token; //Field offset: 0x0
		private Awaiter <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private readonly TConfig <Config>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private bool <IsRunning>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private bool <IsComplete>k__BackingField; //Field offset: 0x0
	protected readonly IFeatureApplication FeatureApplication; //Field offset: 0x0
	protected readonly IFeatureCardAbilityUpgrade FeatureCardAbilityUpgrade; //Field offset: 0x0
	protected readonly IFeatureGuilds FeatureGuilds; //Field offset: 0x0
	protected readonly IFeatureGuildWar FeatureGuildWar; //Field offset: 0x0
	protected readonly IFeatureDecks FeatureDecks; //Field offset: 0x0
	protected readonly IFeatureAutoEquipDeck FeatureAutoEquipDeck; //Field offset: 0x0
	protected readonly IFeatureCardCollection FeatureCardCollection; //Field offset: 0x0
	protected readonly IFeatureTutorialCustom FeatureTutorialCustom; //Field offset: 0x0
	protected readonly DataFeatureRank DataFeatureRank; //Field offset: 0x0

	public override TConfig Config
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public private override bool IsComplete
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public private override bool IsRunning
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	protected FeatureTutorialBase`1(TConfig config, bool isComplete) { }

	[CompilerGenerated]
	private bool <Wait>b__25_0() { }

	public override void Began() { }

	public override void Cancel() { }

	public override bool CanRun(TutorialPlace place, TutorialPhase phase, int turn, int battleStag, int rank, int lastStage, string claimedMission, bool isBanned, IEnumerable<IDataModelMission> notClaimedMissions, IEnumerable<IDataModelMission> notCompleteMissions, IReadOnlyList<IDeckCard> playerCards) { }

	public override void Complete() { }

	[CompilerGenerated]
	public override TConfig get_Config() { }

	[CompilerGenerated]
	public override bool get_IsComplete() { }

	[CompilerGenerated]
	public override bool get_IsRunning() { }

	[CompilerGenerated]
	private void set_IsComplete(bool value) { }

	[CompilerGenerated]
	private void set_IsRunning(bool value) { }

	[AsyncStateMachine(typeof(<Wait>d__25))]
	public override UniTask Wait(CancellationToken token) { }

}

