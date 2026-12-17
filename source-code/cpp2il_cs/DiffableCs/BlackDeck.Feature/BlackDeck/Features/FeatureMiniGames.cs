namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureMiniGames : FeatureBase, IFeatureMiniGames, IFeature
{
	[CompilerGenerated]
	private struct <CompleteMiniGame>d__26 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IMinigameLogs logs; //Field offset: 0x18
		[Nullable(0)]
		public FeatureMiniGames <>4__this; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyList<IDataModelItem> loot; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <DefeatMiniGame>d__27 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IMinigameLogs logs; //Field offset: 0x20
		[Nullable(0)]
		public IConfigMiniGame gameConfig; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(0)]
		public FeatureMiniGames <>4__this; //Field offset: 0x38
		[Nullable(0)]
		private WindowDataDefeatMiniGame <windowData>5__2; //Field offset: 0x40
		private Awaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private MiniGameMode <Mode>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsLoadingGame>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private Action<Boolean> OnComplete; //Field offset: 0x18
	private IFeatureCampaign _featureCampaign; //Field offset: 0x20

	public override event Action<Boolean> OnComplete
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override int AvailableBattlePuzzles
	{
		 get { } //Length: 1216
	}

	public override IReadOnlyList<IDataModelMission> BattlePuzzlesMissions
	{
		 get { } //Length: 1896
	}

	public override bool IsBattlePuzzlesActive
	{
		 get { } //Length: 24
	}

	public private override bool IsLoadingGame
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public override bool IsTutorialFingerBattlePuzzle
	{
		 get { } //Length: 448
	}

	public private override MiniGameMode Mode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override IConfigBattlePuzzle NextBattlePuzzles
	{
		 get { } //Length: 920
	}

	public FeatureMiniGames() { }

	[CompilerGenerated]
	public override void add_OnComplete(Action<Boolean> value) { }

	[AsyncStateMachine(typeof(<CompleteMiniGame>d__26))]
	public override UniTask CompleteMiniGame(IReadOnlyList<IDataModelItem> loot, IMinigameLogs logs, CancellationToken token) { }

	public override UniTask CompleteMiniGame(IConfigMiniGame gameConfig, IMinigameLogs logs, CancellationToken token) { }

	[AsyncStateMachine(typeof(<DefeatMiniGame>d__27))]
	public override UniTask<Boolean> DefeatMiniGame(IConfigMiniGame gameConfig, IMinigameLogs logs, CancellationToken token) { }

	public override int get_AvailableBattlePuzzles() { }

	public override IReadOnlyList<IDataModelMission> get_BattlePuzzlesMissions() { }

	public override bool get_IsBattlePuzzlesActive() { }

	[CompilerGenerated]
	public override bool get_IsLoadingGame() { }

	public override bool get_IsTutorialFingerBattlePuzzle() { }

	[CompilerGenerated]
	public override MiniGameMode get_Mode() { }

	public override IConfigBattlePuzzle get_NextBattlePuzzles() { }

	public override IReadOnlyList<IDataModelItem> GetReward(IConfigMiniGame configMiniGame) { }

	public override void LeaveMiniGame() { }

	public virtual void OnInitialized() { }

	public override void PlayMiniGame(MiniGameMode mode, bool isLoading, bool isTutorial) { }

	[CompilerGenerated]
	public override void remove_OnComplete(Action<Boolean> value) { }

	[CompilerGenerated]
	private void set_IsLoadingGame(bool value) { }

	[CompilerGenerated]
	private void set_Mode(MiniGameMode value) { }

}

