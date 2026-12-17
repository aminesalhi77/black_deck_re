namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeaturePreBattleWindows : FeatureBase, IFeaturePreBattleWindows, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDeckCard, BigNumber> <>9__49_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDeckCard, CardTypes> <>9__49_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IDataModelItem, Boolean> <>9__56_1; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IDeckCard, BigNumber> <>9__69_0; //Field offset: 0x20
		[Nullable(0)]
		public static Func<IDeckCard, CardTypes> <>9__69_1; //Field offset: 0x28
		[Nullable(0)]
		public static Func<IDeckCard, String> <>9__98_0; //Field offset: 0x30
		[Nullable(0)]
		public static Func<IDeckCard, IDataModelCard> <>9__100_0; //Field offset: 0x38
		[Nullable(0)]
		public static Func<IDeckCard, IDataModelCard> <>9__101_2; //Field offset: 0x40

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal BigNumber <GetCampaignEnemies>b__49_0(IDeckCard x) { }

		[NullableContext(0)]
		internal CardTypes <GetCampaignEnemies>b__49_1(IDeckCard x) { }

		[NullableContext(0)]
		internal BigNumber <GetDungeonEnemies>b__69_0(IDeckCard x) { }

		[NullableContext(0)]
		internal CardTypes <GetDungeonEnemies>b__69_1(IDeckCard x) { }

		[NullableContext(0)]
		internal bool <SortLoot>b__56_1(IDataModelItem i) { }

		[NullableContext(0)]
		internal string <StartBattleGuildBoss>b__98_0(IDeckCard c) { }

		[NullableContext(0)]
		internal IDataModelCard <StartTestBattleGods>b__100_0(IDeckCard c) { }

		[NullableContext(0)]
		internal IDataModelCard <StartTestFightBattleGods>b__101_2(IDeckCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass100_0
	{
		public int i; //Field offset: 0x10

		public <>c__DisplayClass100_0() { }

		[NullableContext(0)]
		internal bool <StartTestBattleGods>b__1(IStageCardsConfig c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass101_0
	{
		public DateTime currentTime; //Field offset: 0x10

		public <>c__DisplayClass101_0() { }

		[NullableContext(0)]
		internal bool <StartTestFightBattleGods>b__0(IConfigCard c) { }

		[NullableContext(0)]
		internal bool <StartTestFightBattleGods>b__1(IConfigCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass104_0
	{
		[Nullable(0)]
		public FeaturePreBattleWindows <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public NetworkUserInfo userInfo; //Field offset: 0x18

		public <>c__DisplayClass104_0() { }

		[NullableContext(0)]
		internal IDeckCard <AddEnemyCards>b__1(IDataModelCard card) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass104_1
	{
		[Nullable(0)]
		public IDataModelCard card; //Field offset: 0x10

		public <>c__DisplayClass104_1() { }

		[NullableContext(0)]
		internal bool <AddEnemyCards>b__0(string deadCard) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass56_0
	{
		public bool isExcludeEquipments; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public HashSet<String> ids; //Field offset: 0x18
		[Nullable(0)]
		public FeaturePreBattleWindows <>4__this; //Field offset: 0x20

		public <>c__DisplayClass56_0() { }

		[NullableContext(0)]
		internal bool <SortLoot>b__0(IDataModelItem i) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass79_0
	{
		[Nullable(0)]
		public string id; //Field offset: 0x10

		public <>c__DisplayClass79_0() { }

		[NullableContext(0)]
		internal bool <GetDungeonConfig>b__0(IDungeonConfig dungeon) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass86_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public HashSet<String> ids; //Field offset: 0x10
		[Nullable(0)]
		public FeaturePreBattleWindows <>4__this; //Field offset: 0x18

		public <>c__DisplayClass86_0() { }

		[NullableContext(0)]
		internal bool <GetDungeonAllLoot>b__0(IDataModelItem i) { }

	}

	[CompilerGenerated]
	private struct <AddEnemyCards>d__104 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<IDataAI> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeaturePreBattleWindows <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public IFeatureTutorialStage tutorialStage; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StartBattle>d__97 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeaturePreBattleWindows <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		public bool isUI; //Field offset: 0x28
		public bool isRedeal; //Field offset: 0x29
		[Nullable(0)]
		private Awaiter<IDataAI> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StartBattleGods>d__99 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeaturePreBattleWindows <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<IDataAI> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StartBattleGuildBoss>d__98 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeaturePreBattleWindows <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public IConfigGuildBoss guildBoss; //Field offset: 0x20
		[Nullable(0)]
		public IConfigGuildBossDifficulty guildBossDifficulty; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(0)]
		private DataRequestGuildBossStartBattle <request>5__2; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestGuildBossStartBattle> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TryStartCampaignBattle>d__50 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeaturePreBattleWindows <>4__this; //Field offset: 0x18
		public int currentEpisode; //Field offset: 0x20
		public int currentLevel; //Field offset: 0x24
		public int campaignDifficulty; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<CampaignStartBattleRequest> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TryStartDungeonBattle>d__85 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string id; //Field offset: 0x18
		public int level; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DungeonsStartBattleRequest> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private IFeatureApplication _featureApplication; //Field offset: 0x10
	private IFeatureBattle _featureBattle; //Field offset: 0x18
	private IFeatureCampaign _featureCampaign; //Field offset: 0x20
	private IFeatureDungeons _featureDungeons; //Field offset: 0x28
	private IFeatureTower _featureTower; //Field offset: 0x30
	private IFeatureArena _featureArena; //Field offset: 0x38
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x40
	private IFeatureDecks _featureDecks; //Field offset: 0x48
	private IFeatureGodsDecks _featureGodsDecks; //Field offset: 0x50
	private IFeaturePossibleLoot _featurePossibleLoot; //Field offset: 0x58
	private IFeatureRewards _featureRewards; //Field offset: 0x60
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x68
	private IFeatureTutorial _featureTutorial; //Field offset: 0x70
	private IFeatureTimer _featureTimer; //Field offset: 0x78
	private IFeatureAdInterstitial _featureAdInterstitial; //Field offset: 0x80
	private DataFeatureRank _dataFeatureRank; //Field offset: 0x88
	private DataFeatureCardsStats _dataFeatureCardsStats; //Field offset: 0x90
	[CompilerGenerated]
	private Action<Int32> OnChangeCampaignDifficulty; //Field offset: 0x98
	private int _lastCampaignEpisodeEntered; //Field offset: 0xA0
	private int _lastCampaignLevelEntered; //Field offset: 0xA4
	private int _lastDungeonsEpisodeEntered; //Field offset: 0xA8
	private int _lastDungeonsLevelEntered; //Field offset: 0xAC

	public override event Action<Int32> OnChangeCampaignDifficulty
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override IConfigCampaign ConfigCampaign
	{
		 get { } //Length: 156
	}

	public override IConfigDungeons ConfigDungeons
	{
		 get { } //Length: 156
	}

	public override int GetCurrentEpisode
	{
		 get { } //Length: 164
	}

	public override int GetCurrentLevel
	{
		 get { } //Length: 164
	}

	public override int GetSkipTicketCount
	{
		 get { } //Length: 372
	}

	public override Color GetSkipTicketTextColor
	{
		 get { } //Length: 392
	}

	public override int LastEpisodeCampaignEntered
	{
		 get { } //Length: 180
		 set { } //Length: 968
	}

	public override int LastEpisodeDungeonsEntered
	{
		 get { } //Length: 304
		 set { } //Length: 620
	}

	public override int LastLevelCampaignEntered
	{
		 get { } //Length: 184
		 set { } //Length: 292
	}

	public override int LastLevelDungeonsEntered
	{
		 get { } //Length: 308
		 set { } //Length: 624
	}

	public override int LastOpenEpisodeCampaign
	{
		 get { } //Length: 2560
	}

	public FeaturePreBattleWindows() { }

	[CompilerGenerated]
	public override void add_OnChangeCampaignDifficulty(Action<Int32> value) { }

	private ValueTuple<List`1<IDeckCard>, IFeatureTutorialStage> AddAllyCards() { }

	[AsyncStateMachine(typeof(<AddEnemyCards>d__104))]
	private UniTask<IDataAI> AddEnemyCards(IFeatureTutorialStage tutorialStage, CancellationToken token) { }

	public override void BuyOpenDungeon(string dungeonId) { }

	public override bool CampaignNewEpisodeUnlocked() { }

	public override IConfigCampaign get_ConfigCampaign() { }

	public override IConfigDungeons get_ConfigDungeons() { }

	public override int get_GetCurrentEpisode() { }

	public override int get_GetCurrentLevel() { }

	public override int get_GetSkipTicketCount() { }

	public override Color get_GetSkipTicketTextColor() { }

	public override int get_LastEpisodeCampaignEntered() { }

	public override int get_LastEpisodeDungeonsEntered() { }

	public override int get_LastLevelCampaignEntered() { }

	public override int get_LastLevelDungeonsEntered() { }

	public override int get_LastOpenEpisodeCampaign() { }

	public override int GetCampaignChapterStars(int index, Difficult difficult) { }

	public override List<IDeckCard> GetCampaignEnemies(out double enemyDeckPower, int currentEpisode = -1, int currentLevel = -1, int campaignDifficulty = -1) { }

	public override int GetCampaignLevelStaminaCost(int currentEpisode = -1, int currentLevel = -1, int campaignDifficulty = -1) { }

	public override int GetCampaignLevelStars(int index, Difficult difficult) { }

	public override int GetCampaignLevelStarts(int currentEpisode = -1, int currentLevel = -1, int campaignDifficulty = -1) { }

	public override int GetCampaignLevelStatus(int index) { }

	public override int GetCampaignLevelWins(int currentEpisode = -1, int currentLevel = -1, int campaignDifficulty = -1) { }

	public override IConfigCampaignStage GetCampaignStageData(int currentEpisode = -1, int currentLevel = -1) { }

	public override IReadOnlyList<IDataModelItem> GetCampaingPossibleLimitedLoot() { }

	public override IReadOnlyList<IDataModelItem> GetCampaingPossibleUnlimitedLoot(ref bool excludeEquipments) { }

	public override IReadOnlyList<IDataModelItem> GetDungeonAllLoot() { }

	public override ValueTuple<IConfigDungeonChapter, Int32> GetDungeonChapterById(string id) { }

	private IDungeonConfig GetDungeonConfig(string id) { }

	public override DateTime GetDungeonEndTime(string id) { }

	public override List<IDeckCard> GetDungeonEnemies(string dungeonId, int level, out double enemyDeckPower, out double clientPowerShift) { }

	public override List<IDeckCard> GetDungeonEnemies(string dungeonId, int level) { }

	public override int GetDungeonLevelStaminaCost(string dungeonId, int level) { }

	public override int GetDungeonLevelStarts(string dungeonId, int level) { }

	public override int GetDungeonLevelStatus(string dungeonId, int level) { }

	public override int GetDungeonLevelWins(string dungeonId, int level) { }

	public override DateTime GetDungeonStartTime(string id) { }

	public override string GetDungeonTimer(string id) { }

	public override bool GetFreeHeroSlots() { }

	public override bool GetFreeUnitsSlots() { }

	public override int GetHourPeriodOpenBuy(string dungeonId) { }

	public override int GetLastLevelInChapter(int index) { }

	public override int GetLastLevelInChapterGlobal(int index) { }

	public override string GetLootId(IDataModelItem item) { }

	public override int GetPriceBuyOpenDungeon(string dungeonId) { }

	public override IConfigCampaignStage GetTargetDungeonStageData() { }

	public override bool IsCampaignChapterActive(int index, Difficult difficult) { }

	public override bool IsCampaignChapterAvailable(int index, Difficult difficult) { }

	public override bool IsCampaignChapterComplete(int index, Difficult difficult) { }

	public override bool IsCampaignLevelAvailable(int index, Difficult difficult) { }

	public override bool IsDungeonEnable(string id) { }

	public override bool IsDungeonLevelAvailable(string dungeonId, int level) { }

	public override bool IsDungeonLevelSkipAvailable(string dungeonId, int level) { }

	public override bool IsEnoughStamina(int cost) { }

	public override bool IsLevelSkipAvailable(int currentEpisode = -1, int currentLevel = -1, int campaignDifficulty = -1) { }

	private void NormalizeParams(ref int currentEpisode, ref int currentLevel) { }

	private void NormalizeParams(ref int currentEpisode, ref int currentLevel, ref int campaignDifficulty) { }

	public virtual void OnInitialized() { }

	[CompilerGenerated]
	public override void remove_OnChangeCampaignDifficulty(Action<Int32> value) { }

	private void SendAnalytics() { }

	public override void set_LastEpisodeCampaignEntered(int value) { }

	public override void set_LastEpisodeDungeonsEntered(int value) { }

	public override void set_LastLevelCampaignEntered(int value) { }

	public override void set_LastLevelDungeonsEntered(int value) { }

	public override bool SetUserCardsByMode(GameMode modeType) { }

	private bool SortLoot(ref List<IDataModelItem>& loot) { }

	[AsyncStateMachine(typeof(<StartBattle>d__97))]
	public override UniTask StartBattle(CancellationToken token, bool isRedeal = false, bool isUI = true) { }

	[AsyncStateMachine(typeof(<StartBattleGods>d__99))]
	public override UniTask StartBattleGods(CancellationToken token) { }

	[AsyncStateMachine(typeof(<StartBattleGuildBoss>d__98))]
	public override UniTask StartBattleGuildBoss(IConfigGuildBoss guildBoss, IConfigGuildBossDifficulty guildBossDifficulty, CancellationToken token) { }

	public override void StartTestBattle(IReadOnlyList<IDeckCard> allyCards, IReadOnlyList<IDeckCard> enemiesCards, GameMode mode) { }

	public override void StartTestBattleGods() { }

	public override void StartTestFightBattleGods() { }

	[AsyncStateMachine(typeof(<TryStartCampaignBattle>d__50))]
	public override UniTask TryStartCampaignBattle(int currentEpisode, int currentLevel, int campaignDifficulty, CancellationToken token) { }

	[AsyncStateMachine(typeof(<TryStartDungeonBattle>d__85))]
	public override UniTask TryStartDungeonBattle(string id, int level, CancellationToken token) { }

}

