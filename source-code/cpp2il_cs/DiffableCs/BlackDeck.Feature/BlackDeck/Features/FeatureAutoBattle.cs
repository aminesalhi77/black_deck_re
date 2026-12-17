namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureAutoBattle : FeatureBase, IFeatureAutoBattle, IFeature
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		[Nullable(0)]
		public FeatureAutoBattle <>4__this; //Field offset: 0x10
		public BattleTeamType teamType; //Field offset: 0x18

		public <>c__DisplayClass9_0() { }

		[NullableContext(0)]
		internal IDeckCard <CreateDeckCard>b__0(IDataModelCard x) { }

	}

	[CompilerGenerated]
	private struct <StartBattle>d__8 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<ILogAutoBattle> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureAutoBattle <>4__this; //Field offset: 0x20
		public bool isUi; //Field offset: 0x28
		[Nullable(0)]
		private LogAutoBattle <log>5__2; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38
		private Awaiter <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private IFeatureBattle _battle; //Field offset: 0x10
	private IFeatureApplication _featureApplication; //Field offset: 0x18
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x20

	public FeatureAutoBattle() { }

	[CompilerGenerated]
	private bool <StartBattle>b__8_0() { }

	private IReadOnlyList<IDeckCard> CreateDeckCard(IEnumerable<IDataModelCard> modelCards, BattleTeamType teamType) { }

	public virtual void OnInitialized() { }

	public override UniTask<ILogAutoBattle> StartBattle(bool isUi, IEnumerable<IDataModelCard> playerCards, IConfigGuildBoss guildBoss, IConfigGuildBossDifficulty guildBossDifficulty) { }

	public override UniTask<ILogAutoBattle> StartBattle(bool isUi, GameMode gameMode, IEnumerable<IDataModelCard> playerCards, IEnumerable<IDataModelCard> enemyCards) { }

	public override UniTask<ILogAutoBattle> StartBattle(bool isUi, GameMode gameMode, IEnumerable<IDataModelCard> playerCards, IReadOnlyList<IDeckCard> enemyCards) { }

	public override UniTask<ILogAutoBattle> StartBattle(bool isUi, GameMode gameMode, IReadOnlyList<IDeckCard> playerCards, IReadOnlyList<IDeckCard> enemyCards) { }

	[AsyncStateMachine(typeof(<StartBattle>d__8))]
	public UniTask<ILogAutoBattle> StartBattle(bool isUi = false) { }

}

