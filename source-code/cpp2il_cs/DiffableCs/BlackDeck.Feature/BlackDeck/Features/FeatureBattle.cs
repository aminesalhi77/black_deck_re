namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureBattle : FeatureBase, IFeatureBattle, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IBattleCard, Boolean> <>9__40_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, IBattleCard>, String> <>9__58_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, IBattleCard>, Int32> <>9__58_2; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IBattleCard, IDeckCard> <>9__59_0; //Field offset: 0x20
		[Nullable(0)]
		public static Func<IBattleCard, Int32> <>9__59_1; //Field offset: 0x28
		[Nullable(0)]
		public static Func<IBattleCard, Int32> <>9__59_2; //Field offset: 0x30
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, IBattleCard>, IDeckCard> <>9__60_0; //Field offset: 0x38
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, IBattleCard>, IDeckCard> <>9__60_1; //Field offset: 0x40

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <GuildBossBattleVictory>b__58_1(KeyValuePair<String, IBattleCard> c) { }

		[NullableContext(0)]
		internal int <GuildBossBattleVictory>b__58_2(KeyValuePair<String, IBattleCard> c) { }

		[NullableContext(0)]
		internal IDeckCard <GuildWarBattleFinish>b__59_0(IBattleCard c) { }

		[NullableContext(0)]
		internal int <GuildWarBattleFinish>b__59_1(IBattleCard c) { }

		[NullableContext(0)]
		internal int <GuildWarBattleFinish>b__59_2(IBattleCard c) { }

		[NullableContext(0)]
		internal IDeckCard <GuildWarGodsBattleFinish>b__60_0(KeyValuePair<String, IBattleCard> c) { }

		[NullableContext(0)]
		internal IDeckCard <GuildWarGodsBattleFinish>b__60_1(KeyValuePair<String, IBattleCard> c) { }

		[NullableContext(0)]
		internal bool <StartBattle>b__40_0(IBattleCard card) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass56_0
	{
		[Nullable(0)]
		public TowerCheckPointWindow window; //Field offset: 0x10

		public <>c__DisplayClass56_0() { }

		internal bool <BattleVictoryTower>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass59_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public KeyValuePair<String, IBattleCard> enemyCardPair; //Field offset: 0x10

		public <>c__DisplayClass59_0() { }

		[NullableContext(0)]
		internal bool <GuildWarBattleFinish>b__5(IDataModelCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass94_0
	{
		public bool isHideLoadPanel; //Field offset: 0x10
		[Nullable(0)]
		public Action onClose; //Field offset: 0x18

		public <>c__DisplayClass94_0() { }

		internal IBaseWindow <CloseBattleWindow>g__Show|0() { }

	}

	[CompilerGenerated]
	private struct <BattleDefeat>d__45 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureBattle <>4__this; //Field offset: 0x18
		private CancellationToken <token>5__2; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <BattleDefeatTower>d__57 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureBattle <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private TowerFinishBattleRequest <request>5__2; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<TowerFinishBattleRequest> <>u__1; //Field offset: 0x30
		private Awaiter <>u__2; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <BattleVictory>d__44 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureBattle <>4__this; //Field offset: 0x18
		private CancellationToken <token>5__2; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <BattleVictoryTower>d__56 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureBattle <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private <>c__DisplayClass56_0 <>8__1; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private List<IDataModelItem> <rewards>5__2; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<TowerCheckpointClearedRequest> <>u__1; //Field offset: 0x38
		private Awaiter <>u__2; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CampaignBattleDefeat>d__53 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureBattle <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private bool <autoGrinding>5__2; //Field offset: 0x28
		[Nullable(0)]
		private CampaignFinishBattleRequest <request>5__3; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<CampaignFinishBattleRequest> <>u__1; //Field offset: 0x38
		private Awaiter <>u__2; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CampaignBattleVictory>d__52 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureBattle <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private IConfigCampaignStage <dungeonData>5__2; //Field offset: 0x28
		private int <aliveCards>5__3; //Field offset: 0x30
		private int <stars>5__4; //Field offset: 0x34
		private bool <autoGrinding>5__5; //Field offset: 0x38
		[Nullable(0)]
		private CampaignFinishBattleRequest <request>5__6; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IReadOnlyList<IDataModelItem> <loot>5__7; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<CampaignFinishBattleRequest> <>u__1; //Field offset: 0x50
		private Awaiter <>u__2; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <DungeonBattleDefeat>d__55 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureBattle <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private IConfigDungeonChapter <chapter>5__2; //Field offset: 0x28
		private bool <autoGrinding>5__3; //Field offset: 0x30
		[Nullable(0)]
		private DungeonsFinishBattleRequest <request>5__4; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DungeonsFinishBattleRequest> <>u__1; //Field offset: 0x40
		private Awaiter <>u__2; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <DungeonBattleVictory>d__54 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureBattle <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private IConfigDungeonChapter <chapter>5__2; //Field offset: 0x28
		private bool <autoGrinding>5__3; //Field offset: 0x30
		[Nullable(0)]
		private DungeonsFinishBattleRequest <request>5__4; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DungeonsFinishBattleRequest> <>u__1; //Field offset: 0x40
		private Awaiter <>u__2; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GuildBossBattleVictory>d__58 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public FeatureBattle <>4__this; //Field offset: 0x20
		[Nullable(0)]
		private DataRequestGuildBossSpendEnergy <spendEnergyRequest>5__2; //Field offset: 0x28
		private long <damage>5__3; //Field offset: 0x30
		private long <userDamage>5__4; //Field offset: 0x38
		[Nullable(0)]
		private DataRequestGuildBossFinishBattle <finishBattleRequest>5__5; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestGuildBossSpendEnergy> <>u__1; //Field offset: 0x48
		[Nullable(0)]
		private Awaiter<Int64> <>u__2; //Field offset: 0x60
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestGuildBossFinishBattle> <>u__3; //Field offset: 0x78
		private Awaiter <>u__4; //Field offset: 0x90

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GuildWarBattleFinish>d__59 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureBattle <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		public bool isVictory; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private IReadOnlyDictionary<String, IBattleCard> <startEnemyCards>5__2; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IReadOnlyList<IBattleCard> <remainingEnemyBattleCards>5__3; //Field offset: 0x38
		[Nullable(0)]
		private List<IDeckCard> <remainingEnemyCards>5__4; //Field offset: 0x40
		[Nullable(0)]
		private NetworkGuildWarChampion <defenderChampion>5__5; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private List<String> <allEnemyAliveCards>5__6; //Field offset: 0x50
		[Nullable(0)]
		private NetworkGuildWarAction <warAction>5__7; //Field offset: 0x58
		[Nullable(0)]
		private NetworkGuildWarAction <resultAction>5__8; //Field offset: 0x60
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private List<IDeckCard> <enemyCards>5__9; //Field offset: 0x68
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Dictionary<String, ICardLevelProgress> <cardsProgress>5__10; //Field offset: 0x70
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Awaiter<NetworkRequestBase2<NetworkResultGuildWarBattleResult>> <>u__1; //Field offset: 0x78
		private Awaiter <>u__2; //Field offset: 0x90

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GuildWarGodsBattleFinish>d__60 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureBattle <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		public bool isVictory; //Field offset: 0x28
		[Nullable(0)]
		private List<IDeckCard> <enemyCardsList>5__2; //Field offset: 0x30
		[Nullable(0)]
		private NetworkGuildWarChampion <defenderChampion>5__3; //Field offset: 0x38
		[Nullable(0)]
		private NetworkGuildWarAction <warAction>5__4; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private NetworkRequestBase2<NetworkResultGuildWarGodBattleResult> <battleCompleteResult>5__5; //Field offset: 0x48
		[Nullable(0)]
		private NetworkGuildWarAction <resultAction>5__6; //Field offset: 0x50
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IReadOnlyList<IDeckCard> <enemyCards>5__7; //Field offset: 0x58
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Awaiter<NetworkRequestBase2<NetworkResultGuildWarGodBattleResult>> <>u__1; //Field offset: 0x60
		private Awaiter <>u__2; //Field offset: 0x78

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const float DEFAULT_GAME_SPEED = 1; //Field offset: 0x0
	private const string CARD_PARTICLE_SQUARE_SUFFIX = "_Square"; //Field offset: 0x0
	[CompilerGenerated]
	private Action OnBattleSpeedChanged; //Field offset: 0x10
	private FeatureBattleCard _card; //Field offset: 0x18
	public IFeatureApplication FeatureApplication; //Field offset: 0x20
	public IFeatureCampaign FeatureCampaign; //Field offset: 0x28
	public IFeatureTutorial FeatureTutorial; //Field offset: 0x30
	private IFeaturePreBattleWindows _featurePreBattleWindows; //Field offset: 0x38
	private IFeatureAutoGrinding _featureAutoGrinding; //Field offset: 0x40
	private IFeatureArena _featureArena; //Field offset: 0x48
	private IFeatureTower _featureTower; //Field offset: 0x50
	private IFeatureAdInterstitial _featureAdInterstitial; //Field offset: 0x58
	private IFeatureGuildBoss _featureGuildBoss; //Field offset: 0x60
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x68
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x70
	private IFeatureDecks _featureDecks; //Field offset: 0x78
	private IFeatureRewards _featureRewards; //Field offset: 0x80
	public DataFeatureRank DataFeatureRank; //Field offset: 0x88
	private DataFeatureCardsStats _dataFeatureCardsStats; //Field offset: 0x90
	private bool _waitAdInterstitial; //Field offset: 0x98
	[CompilerGenerated]
	private IBattleLogics <BattleLogics>k__BackingField; //Field offset: 0xA0
	private bool _battleIsStarted; //Field offset: 0xA8
	[CompilerGenerated]
	private bool <IsRedealLastBattle>k__BackingField; //Field offset: 0xA9
	[CompilerGenerated]
	private IBattleWindow <BattleWindow>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private MonoBehaviour <WindowObject>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private bool <AnimationsEnable>k__BackingField; //Field offset: 0xC0
	private bool _saveStateAnimations; //Field offset: 0xC1
	private int _totalUnits; //Field offset: 0xC4
	private int _killUnitsCount; //Field offset: 0xC8
	[CompilerGenerated]
	private int <TowerStartFloor>k__BackingField; //Field offset: 0xCC
	[CompilerGenerated]
	private int <TowerFinishFloor>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private bool <NeedSetupTowerBar>k__BackingField; //Field offset: 0xD4
	private AltarBattleCard _enemyAltar; //Field offset: 0xD8
	private AltarBattleCard _allyAltar; //Field offset: 0xE0
	private bool _isGuildBossPause; //Field offset: 0xE8
	private float _guildBossTimeScale; //Field offset: 0xEC
	private GuildBossCard _guildBossCard; //Field offset: 0xF0

	public override event Action OnBattleSpeedChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override IReadOnlyList<IRectTransformArray> AlliesCardsPosition
	{
		 get { } //Length: 296
	}

	public override RectTransform AllyAltarRect
	{
		 get { } //Length: 296
	}

	public private override bool AnimationsEnable
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public override bool BattleIsStarted
	{
		 get { } //Length: 8
	}

	public override IBattleLogics BattleLogics
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public private override IBattleWindow BattleWindow
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override IFeatureBattleCard Card
	{
		 get { } //Length: 8
	}

	public float CardScaleDefault
	{
		 get { } //Length: 8
	}

	public override float CurrentBattleSpeed
	{
		 get { } //Length: 320
	}

	public override float CurrentDisplayableBattleSpeed
	{
		 get { } //Length: 320
	}

	public override IReadOnlyList<IRectTransformArray> EnemiesCardsPosition
	{
		 get { } //Length: 296
	}

	public override RectTransform EnemyAltarRect
	{
		 get { } //Length: 296
	}

	public override RectTransform GuildBossRect
	{
		 get { } //Length: 296
	}

	public private override bool IsRedealLastBattle
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public bool IsShowBalanceInfoDebug
	{
		 set { } //Length: 360
	}

	public bool IsShowMoveInfoDebug
	{
		 set { } //Length: 304
	}

	public bool IsShowPowersInfoDebug
	{
		 set { } //Length: 300
	}

	public bool IsTurnBasedDebug
	{
		 set { } //Length: 744
	}

	public override bool NeedSetupTowerBar
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public private override int TowerFinishFloor
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override float TowerProgress
	{
		 get { } //Length: 20
	}

	public private override int TowerStartFloor
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override bool UIConnected
	{
		 get { } //Length: 16
	}

	public private override MonoBehaviour WindowObject
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public FeatureBattle() { }

	[CompilerGenerated]
	private bool <BattleDefeatTower>b__57_0() { }

	[CompilerGenerated]
	private bool <CampaignBattleDefeat>b__53_0() { }

	[CompilerGenerated]
	private bool <CampaignBattleVictory>b__52_0() { }

	[CompilerGenerated]
	private bool <DungeonBattleDefeat>b__55_0() { }

	[CompilerGenerated]
	private bool <DungeonBattleVictory>b__54_0() { }

	[CompilerGenerated]
	private bool <GuildBossBattleVictory>b__58_0() { }

	[CompilerGenerated]
	private bool <GuildWarBattleFinish>b__59_4() { }

	[CompilerGenerated]
	internal static void <GuildWarBattleFinish>g__Action|59_3() { }

	[CompilerGenerated]
	private bool <GuildWarGodsBattleFinish>b__60_3() { }

	[CompilerGenerated]
	internal static void <GuildWarGodsBattleFinish>g__Action|60_2() { }

	[CompilerGenerated]
	private void <OnLeaveButtonClick>b__49_0() { }

	[CompilerGenerated]
	public override void add_OnBattleSpeedChanged(Action value) { }

	public override void AddCardAltar(IBattleCard battleCard, bool isAlly) { }

	public override void AddCardGuildBoss(IBattleCard battleCard) { }

	public override void AddCards(IReadOnlyList<IDeckCard> cards, BattleTeamType team, bool shuffle = true) { }

	public override void BaseAttack(IBattleCard attackCard, IBattleCard targetCard, Action onCompleteHit, Action onCompleteFull) { }

	[AsyncStateMachine(typeof(<BattleDefeat>d__45))]
	public override UniTask BattleDefeat() { }

	[AsyncStateMachine(typeof(<BattleDefeatTower>d__57))]
	private UniTask BattleDefeatTower(CancellationToken token) { }

	[AsyncStateMachine(typeof(<BattleVictory>d__44))]
	public override UniTask BattleVictory() { }

	[AsyncStateMachine(typeof(<BattleVictoryTower>d__56))]
	private UniTask BattleVictoryTower(CancellationToken token) { }

	[AsyncStateMachine(typeof(<CampaignBattleDefeat>d__53))]
	private UniTask CampaignBattleDefeat(CancellationToken token) { }

	[AsyncStateMachine(typeof(<CampaignBattleVictory>d__52))]
	private UniTask CampaignBattleVictory(CancellationToken token) { }

	private void CloseBattleWindow(Action onClose, bool isHideLoadPanel = true) { }

	public override RectTransform DeckPosition(BattleTeamType teamType) { }

	private BigNumber DeckPowerEnemyCards(IReadOnlyList<IBattleCard> cards) { }

	public override void DisableBackgroundFade() { }

	[AsyncStateMachine(typeof(<DungeonBattleDefeat>d__55))]
	private UniTask DungeonBattleDefeat(CancellationToken token) { }

	[AsyncStateMachine(typeof(<DungeonBattleVictory>d__54))]
	private UniTask DungeonBattleVictory(CancellationToken token) { }

	public override void EffectArrow(RectTransform start, RectTransform finish, ParticleArrowType type, Action onCompleteHit, bool overhead = false) { }

	public override void EffectArrow(Vector3 start, Vector3 finish, ParticleArrowType type, Action onCompleteHit, bool overhead = false) { }

	public override IReadOnlyList<IRectTransformArray> get_AlliesCardsPosition() { }

	public override RectTransform get_AllyAltarRect() { }

	[CompilerGenerated]
	public override bool get_AnimationsEnable() { }

	public override bool get_BattleIsStarted() { }

	[CompilerGenerated]
	public override IBattleLogics get_BattleLogics() { }

	[CompilerGenerated]
	public override IBattleWindow get_BattleWindow() { }

	public override IFeatureBattleCard get_Card() { }

	public float get_CardScaleDefault() { }

	public override float get_CurrentBattleSpeed() { }

	public override float get_CurrentDisplayableBattleSpeed() { }

	public override IReadOnlyList<IRectTransformArray> get_EnemiesCardsPosition() { }

	public override RectTransform get_EnemyAltarRect() { }

	public override RectTransform get_GuildBossRect() { }

	[CompilerGenerated]
	public override bool get_IsRedealLastBattle() { }

	[CompilerGenerated]
	public override bool get_NeedSetupTowerBar() { }

	[CompilerGenerated]
	public override int get_TowerFinishFloor() { }

	public override float get_TowerProgress() { }

	[CompilerGenerated]
	public override int get_TowerStartFloor() { }

	public override bool get_UIConnected() { }

	[CompilerGenerated]
	public override MonoBehaviour get_WindowObject() { }

	private string GetBattleWindowTag() { }

	private CardAnimationEffectsType GetCardFXSquareType(CardAnimationEffectsType inType) { }

	private CardCanvasEffectsType GetCardFXSquareType(CardCanvasEffectsType inType) { }

	private CardParticleEffectsType GetCardFXSquareType(CardParticleEffectsType inType) { }

	public override ITowerBattleCheckpointUI GetTowerBattleCheckpointUI() { }

	public override void GiveCard(IBattleCard card, Action onStart = null, Action onFinish = null) { }

	public override void GiveCardGuildBoss(IBattleCard battleCard, Action onStart = null, Action onFinish = null) { }

	public override void GiveStealthCard(IBattleCard card) { }

	private void GodsTestFightBattleFinish(bool isVictory) { }

	[AsyncStateMachine(typeof(<GuildBossBattleVictory>d__58))]
	private UniTask GuildBossBattleVictory(CancellationToken token) { }

	public override void GuildBossEndAnimation() { }

	public override void GuildBossStartAnimation() { }

	[AsyncStateMachine(typeof(<GuildWarBattleFinish>d__59))]
	private UniTask GuildWarBattleFinish(bool isVictory, CancellationToken token) { }

	[AsyncStateMachine(typeof(<GuildWarGodsBattleFinish>d__60))]
	private UniTask GuildWarGodsBattleFinish(bool isVictory, CancellationToken token) { }

	public override void HideAutoplay(bool animation) { }

	public override void HideCardsPosition(BattleTeamType team, Action action) { }

	public override void HideDamageBubble(IBattleCard card) { }

	private void OnAfterInterstitial() { }

	public override void OnAllyTurnStart() { }

	private void OnAutoPlayBattleSpeedChanged() { }

	public override void OnAutoplayButtonClick(Action whenBlocked) { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	public override ValueTuple<GameMode, Action> OnLeaveButtonClick() { }

	public override void OnXSpeedButtonClick() { }

	private void OpenBattleWindow() { }

	public override void PlayFX(IBattleCard card, CardCanvasEffectsType type) { }

	public override void PlayFX(IBattleCard card, CardParticleEffectsType type, Action callback = null) { }

	[NullableContext(2)]
	public override void PlayFX(IBattleCard card, CardAnimationEffectsType type, Action callback = null, Action animationCallback = null) { }

	public override void RangedAttack(IBattleCard attackCard, IBattleCard targetCard, ParticleArrowType type, Action onCompleteHit, Action onCompleteFull) { }

	[CompilerGenerated]
	public override void remove_OnBattleSpeedChanged(Action value) { }

	public override void ResetBattle() { }

	private void ResetBattleWindow() { }

	public override void ScaleShakeAnimation(IBattleCard card) { }

	[CompilerGenerated]
	private void set_AnimationsEnable(bool value) { }

	[CompilerGenerated]
	public override void set_BattleLogics(IBattleLogics value) { }

	[CompilerGenerated]
	private void set_BattleWindow(IBattleWindow value) { }

	[CompilerGenerated]
	private void set_IsRedealLastBattle(bool value) { }

	public void set_IsShowBalanceInfoDebug(bool value) { }

	public void set_IsShowMoveInfoDebug(bool value) { }

	public void set_IsShowPowersInfoDebug(bool value) { }

	public void set_IsTurnBasedDebug(bool value) { }

	[CompilerGenerated]
	public override void set_NeedSetupTowerBar(bool value) { }

	[CompilerGenerated]
	private void set_TowerFinishFloor(int value) { }

	[CompilerGenerated]
	private void set_TowerStartFloor(int value) { }

	[CompilerGenerated]
	private void set_WindowObject(MonoBehaviour value) { }

	public override void SetBarText(string text, bool localize = false) { }

	public override void SetBattleSpeed(int battleSpeed) { }

	public override void SetCardActive() { }

	public override void SetCardInactive() { }

	public override void SetDefaultGameSpeed() { }

	public override void SetGuildBoss(IConfigGuildBoss guildBoss, IConfigGuildBossDifficulty guildBossDifficulty) { }

	public override void SetGuildBossBackFxState(bool isActive) { }

	public override void SetGuildBossPauseBattle(bool isPause) { }

	public override void SetStateLeaveButtonCanvas(bool state) { }

	public override void SetupAutoplayBlock() { }

	public override void SetupAutoplayDefault() { }

	public override void SetupBotConfig(IDataAI enemyBotAI) { }

	public override void SetupGodsHp() { }

	public override void SetupPlayerConfig(IDataAI playerBotAI) { }

	public override void SetupTowerBar(int towerFloor, int unitsCount) { }

	public override void ShakeUI(bool full = true) { }

	public override void ShakeUIGuildBossAttack() { }

	public override void ShowAutoplay(bool animation) { }

	public override void ShowCardsPosition(BattleTeamType team, Action action) { }

	public override void ShowDamageBubble(IBattleCard card, BigNumber damage, BattleCardUIDamageEffectType type) { }

	public override void ShowEnemyArenaUser(IDataModelArenaPlayer arenaPlayer) { }

	public override void StartBattle(IDataAI botAI, IDataAI playerAI, bool withUI = false, bool animationsEnable = false, bool randomTeamFirst = false, bool isRedeal = false) { }

	public override void StopBattle(Action onClose = null, bool isHideLoadPanel = true, bool force = false) { }

	public override void StopFX(IBattleCard card, CardCanvasEffectsType type) { }

	public override void TowerCardDestroyed() { }

	public override void TowerShowCheckpoint(IReadOnlyList<IDeckCard> cards) { }

	private void UpdateAutoplayButton() { }

	private void UpdateBackground() { }

	public override void UpdateDebug() { }

	public override void UpdateDeckCardCount(int count, BattleTeamType teamType) { }

	public override void UpdateGodsAbility(BattleTeamType teamType) { }

	public override void UpdateGodsHp() { }

	public override void UpdateGuildBossAbilityStep() { }

	public override void UpdateGuildBossHp() { }

	private void UpdateMainButton() { }

	public override void UpdateTextBarByTurn(BattleTeamType currentTeamTurnFirst, BattleTeamType currentTeamTurnSecond) { }

}

