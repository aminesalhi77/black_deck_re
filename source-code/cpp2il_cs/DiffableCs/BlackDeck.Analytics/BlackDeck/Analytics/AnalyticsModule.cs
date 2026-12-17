namespace BlackDeck.Analytics;

[Nullable(0)]
[NullableContext(1)]
internal class AnalyticsModule : IAnalytics, IModuleInitialize, IModule, IModuleDestroy, IDataAnalytics
{
	[CompilerGenerated]
	private struct <<WaitLogsToWriteAndReportToCrashlytics>g__AsyncWaitAndThenSend|356_0>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string sendMessage; //Field offset: 0x10
		private Awaiter <>u__1; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <<WaitLogsToWriteAndReportToCrashlytics>g__AsyncWaitAndThenSend|357_0>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Exception sendException; //Field offset: 0x10
		private Awaiter <>u__1; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Predicate<IDataModelProgressDungeonStage> <>9__73_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<IDeckCard> <>9__88_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__89_0; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__94_0; //Field offset: 0x20
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__94_1; //Field offset: 0x28
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__111_0; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<BigNumber, IDeckCard, BigNumber> <>9__111_1; //Field offset: 0x38
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__111_2; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<BigNumber, IDeckCard, BigNumber> <>9__111_3; //Field offset: 0x48
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__121_0; //Field offset: 0x50
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<IDeckCard> <>9__121_1; //Field offset: 0x58
		[Nullable(0)]
		public static Func<IAnalyticService, Boolean> <>9__194_0; //Field offset: 0x60
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__200_0; //Field offset: 0x68
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__200_1; //Field offset: 0x70
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__200_2; //Field offset: 0x78
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__200_3; //Field offset: 0x80
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__200_4; //Field offset: 0x88
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__200_5; //Field offset: 0x90
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__200_6; //Field offset: 0x98
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__200_7; //Field offset: 0xA0
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__200_8; //Field offset: 0xA8
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__200_9; //Field offset: 0xB0
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__200_10; //Field offset: 0xB8
		[Nullable(0)]
		public static Func<IDataAnalyticsEventCustom, Boolean> <>9__201_0; //Field offset: 0xC0
		[Nullable(0)]
		public static Func<Int32, Int32> <>9__216_0; //Field offset: 0xC8
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__328_0; //Field offset: 0xD0
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__328_1; //Field offset: 0xD8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<IDataSegment, Boolean> <>9__333_0; //Field offset: 0xE0
		[Nullable(0)]
		public static Func<IDataSegment, String> <>9__333_1; //Field offset: 0xE8
		[Nullable(0)]
		public static Func<LogType, Object, Boolean> <>9__350_1; //Field offset: 0xF0
		[Nullable(0)]
		public static Func<String, Boolean> <>9__363_1; //Field offset: 0xF8
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, IDataModelDeck>, Boolean> <>9__363_0; //Field offset: 0x100
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, IDataModelDeck>, Boolean> <>9__365_1; //Field offset: 0x108
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, IDataModelDeck>, Boolean> <>9__365_2; //Field offset: 0x110
		[Nullable(0)]
		public static Func<String, Boolean> <>9__367_1; //Field offset: 0x118
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, IDataModelDeck>, Boolean> <>9__367_0; //Field offset: 0x120
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<IDataModelMission, Boolean> <>9__388_0; //Field offset: 0x128
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<IConfigMission, Boolean> <>9__388_1; //Field offset: 0x130
		[Nullable(0)]
		public static Func<String, Boolean> <>9__408_0; //Field offset: 0x138
		[Nullable(0)]
		public static Func<String, Boolean> <>9__408_1; //Field offset: 0x140

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <ArenaDefenseResult>b__111_0(IDeckCard cardInDeck) { }

		internal BigNumber <ArenaDefenseResult>b__111_1(BigNumber current, IDeckCard cardInDeck) { }

		[NullableContext(0)]
		internal bool <ArenaDefenseResult>b__111_2(IDeckCard card) { }

		internal BigNumber <ArenaDefenseResult>b__111_3(BigNumber current, IDeckCard card) { }

		[NullableContext(0)]
		internal bool <CheckDeckChanged>b__201_0(IDataAnalyticsEventCustom eventCustom) { }

		internal bool <ConsecutiveDays>b__88_0(IDeckCard x) { }

		[NullableContext(0)]
		internal bool <CreateDungeonEventExtra2Data>b__73_0(IDataModelProgressDungeonStage x) { }

		[NullableContext(0)]
		internal bool <DeckChange>b__89_0(IDeckCard cardInDeck) { }

		[NullableContext(0)]
		internal bool <ErrorModuleConstructor>b__350_1(LogType logType, object messageObject) { }

		[NullableContext(0)]
		internal bool <get_Initialized>b__194_0(IAnalyticService service) { }

		[NullableContext(0)]
		internal bool <GetDeckStats>b__121_0(IDeckCard c) { }

		internal bool <GetDeckStats>b__121_1(IDeckCard x) { }

		[NullableContext(0)]
		internal bool <GetGodCardStats>b__365_1(KeyValuePair<String, IDataModelDeck> deck) { }

		[NullableContext(0)]
		internal bool <GetGodCardStats>b__365_2(KeyValuePair<String, IDataModelDeck> deck) { }

		[NullableContext(0)]
		internal bool <GodsCollectionStats>b__363_0(KeyValuePair<String, IDataModelDeck> d) { }

		[NullableContext(0)]
		internal bool <GodsCollectionStats>b__363_1(string i) { }

		[NullableContext(0)]
		internal bool <GodsDeckCreate>b__367_0(KeyValuePair<String, IDataModelDeck> d) { }

		[NullableContext(0)]
		internal bool <GodsDeckCreate>b__367_1(string i) { }

		internal bool <GuildQuestCompleted>b__388_0(IDataModelMission m) { }

		internal bool <GuildQuestCompleted>b__388_1(IConfigMission m) { }

		[NullableContext(0)]
		internal bool <GuildWarsDeckChange>b__408_0(string id) { }

		[NullableContext(0)]
		internal bool <GuildWarsDeckChange>b__408_1(string id) { }

		[NullableContext(0)]
		internal bool <LogCardSlotPurchased>b__94_0(IDeckCard x) { }

		[NullableContext(0)]
		internal bool <LogCardSlotPurchased>b__94_1(IDeckCard x) { }

		[NullableContext(0)]
		internal bool <LogSummon>b__200_0(IDeckCard card) { }

		[NullableContext(0)]
		internal bool <LogSummon>b__200_1(IDeckCard card) { }

		[NullableContext(0)]
		internal bool <LogSummon>b__200_10(IDeckCard card) { }

		[NullableContext(0)]
		internal bool <LogSummon>b__200_2(IDeckCard card) { }

		[NullableContext(0)]
		internal bool <LogSummon>b__200_3(IDeckCard card) { }

		[NullableContext(0)]
		internal bool <LogSummon>b__200_4(IDeckCard card) { }

		[NullableContext(0)]
		internal bool <LogSummon>b__200_5(IDeckCard card) { }

		[NullableContext(0)]
		internal bool <LogSummon>b__200_6(IDeckCard card) { }

		[NullableContext(0)]
		internal bool <LogSummon>b__200_7(IDeckCard card) { }

		[NullableContext(0)]
		internal bool <LogSummon>b__200_8(IDeckCard card) { }

		[NullableContext(0)]
		internal bool <LogSummon>b__200_9(IDeckCard card) { }

		internal bool <PurchaseTap>b__333_0(IDataSegment s) { }

		[NullableContext(0)]
		internal string <PurchaseTap>b__333_1(IDataSegment s) { }

		internal int <SkipBattleStart>b__216_0(int x) { }

		[NullableContext(0)]
		internal bool <UpgradeCardMaxLevel>b__328_0(IDeckCard c) { }

		[NullableContext(0)]
		internal bool <UpgradeCardMaxLevel>b__328_1(IDeckCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass119_0
	{
		[Nullable(0)]
		public IDataModelEquipment equipment; //Field offset: 0x10

		public <>c__DisplayClass119_0() { }

		[NullableContext(0)]
		internal bool <EquipmentStats>b__0(IDataModelEquipment e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass119_1
	{
		[Nullable(0)]
		public IDataModelEquipment equipment; //Field offset: 0x10

		public <>c__DisplayClass119_1() { }

		[NullableContext(0)]
		internal bool <EquipmentStats>b__1(IDataModelEquipment e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass184_0
	{
		public EquipmentSlot slot; //Field offset: 0x10

		public <>c__DisplayClass184_0() { }

		[NullableContext(0)]
		internal bool <GetEquipmentsObject>b__0(IDataModelEquipment eq) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass263_0
	{
		public int milestoneTire; //Field offset: 0x10

		public <>c__DisplayClass263_0() { }

		[NullableContext(0)]
		internal bool <ClaimArenaDailyMilestoneReward>b__0(IDataModelMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass315_0
	{
		[Nullable(0)]
		public IConfigMission configMission; //Field offset: 0x10

		public <>c__DisplayClass315_0() { }

		[NullableContext(0)]
		internal bool <GrowthFundRewardUnlock>b__0(IDataOfferActive x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass324_0
	{
		[Nullable(0)]
		public IOfferConfig config; //Field offset: 0x10

		public <>c__DisplayClass324_0() { }

		[NullableContext(0)]
		internal bool <TriggerOffer>b__0(IInAppPrices prices) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass365_0
	{
		[Nullable(0)]
		public IDeckCard card; //Field offset: 0x10
		[Nullable(0)]
		public Func<String, Boolean> <>9__3; //Field offset: 0x18

		public <>c__DisplayClass365_0() { }

		[NullableContext(0)]
		internal bool <GetGodCardStats>b__0(KeyValuePair<String, IDataModelDeck> d) { }

		[NullableContext(0)]
		internal bool <GetGodCardStats>b__3(string i) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass368_0
	{
		[Nullable(0)]
		public IDataEventGodsCardCollected data; //Field offset: 0x10

		public <>c__DisplayClass368_0() { }

		[NullableContext(0)]
		internal bool <GodCardCollect>b__0(IDeckCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass369_0
	{
		[Nullable(0)]
		public string cardName; //Field offset: 0x10

		public <>c__DisplayClass369_0() { }

		[NullableContext(0)]
		internal bool <GodCardLevelUp>b__0(IDeckCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass370_0
	{
		[Nullable(0)]
		public string cardName; //Field offset: 0x10

		public <>c__DisplayClass370_0() { }

		[NullableContext(0)]
		internal bool <GodCardPromotion>b__0(IDeckCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass391_0
	{
		[Nullable(0)]
		public IDataEventGuildShopItemPurchased dataEvent; //Field offset: 0x10

		public <>c__DisplayClass391_0() { }

		[NullableContext(0)]
		internal bool <GuildShopPurchase>b__0(IConfigGuildShopSlot s) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass62_0
	{
		[Nullable(0)]
		public IDataAnalyticsEventCustom eventCustom; //Field offset: 0x10
		[Nullable(0)]
		public Func<IDataAnalyticsEventCustom, Boolean> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass62_0() { }

		[NullableContext(0)]
		internal bool <GetAnalyticsDate>b__0(IDataAnalyticsEventCustom v) { }

	}

	[NullableContext(0)]
	private enum LoginType
	{
		None = 0,
		GC = 1,
		GPG = 2,
		FB = 3,
		DeviceID = 4,
	}

	private static readonly Dictionary<String, Object> EventData; //Field offset: 0x0
	private static readonly Dictionary<String, Object> ExtraEventData; //Field offset: 0x8
	private static readonly List<IAnalyticService> AnalyticServices; //Field offset: 0x10
	private static LoginType _oldLogin; //Field offset: 0x18
	private static LoginType _currentLogin; //Field offset: 0x1C
	private static readonly ILogger ErrorLogger; //Field offset: 0x20
	private IFeatureBattle _featureBattle; //Field offset: 0x10
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x18
	private IFeatureDecks _featureDecks; //Field offset: 0x20
	private IFeatureEquipmentCollection _featureEquipmentCollection; //Field offset: 0x28
	private IFeatureFoil _featureFoil; //Field offset: 0x30
	private IFeatureLevelUpEquipment _featureLevelUpEquipment; //Field offset: 0x38
	private IFeatureCampaign _featureCampaign; //Field offset: 0x40
	private IFeatureDungeons _featureDungeons; //Field offset: 0x48
	private IFeatureMiniGames _featureMiniGames; //Field offset: 0x50
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0x58
	private IFeatureAdRewards _featureAdRewards; //Field offset: 0x60
	private IFeatureApplication _featureApplication; //Field offset: 0x68
	private IFeaturePreBattleWindows _featurePreBattleWindows; //Field offset: 0x70
	private IFeatureArena _featureArena; //Field offset: 0x78
	private IFeatureTimer _featureTimer; //Field offset: 0x80
	private IFeatureGuilds _featureGuilds; //Field offset: 0x88
	private IXPBoostFeature _xpBoostFeature; //Field offset: 0x90
	private IFeatureSubscribe _featureSubscribe; //Field offset: 0x98
	private IFeatureCardLevelUp _featureCardLevelUp; //Field offset: 0xA0
	private IFeatureMoneyBox _featureMoneyBox; //Field offset: 0xA8
	private IFeatureGuildBoss _featureGuildBoss; //Field offset: 0xB0
	private IFeatureBattlePass _featureBattlePass; //Field offset: 0xB8
	private IFeatureOffers _featureOffers; //Field offset: 0xC0
	private IFeatureIAP _featureIAP; //Field offset: 0xC8
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0xD0
	private IFeatureTower _featureTower; //Field offset: 0xD8
	private IFeatureGods _featureGods; //Field offset: 0xE0
	private IFeatureGodsDecks _featureGodsDecks; //Field offset: 0xE8
	private IFeatureFastSacrifice _featureFastSacrifice; //Field offset: 0xF0
	private IFeatureSentry _featureSentry; //Field offset: 0xF8
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0x100
	private IFeatureSettings _featureSettings; //Field offset: 0x108
	private IFeatureResources _featureResources; //Field offset: 0x110
	private IFeatureCardsStats _featureCardsStats; //Field offset: 0x118
	[CompilerGenerated]
	private string <GameHash>k__BackingField; //Field offset: 0x120
	private readonly Dictionary<RarityType, String> _rarityTypeCache; //Field offset: 0x128
	private readonly Dictionary<AbilityStatsType, String> _abilityStatsTypeCache; //Field offset: 0x130

	public override int CountStepsAutoPlay
	{
		 get { } //Length: 284
	}

	public override int CountUsualSteps
	{
		 get { } //Length: 284
	}

	public private string GameHash
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	private static string GetLeagueInfo
	{
		private get { } //Length: 1000
	}

	public override bool Initialized
	{
		 get { } //Length: 296
	}

	public override int Order
	{
		 get { } //Length: 8
	}

	private static AnalyticsModule() { }

	public AnalyticsModule() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private void <ErrorModuleConstructor>b__350_0(string message, string trace, LogType type) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <GuildMessage>b__384_0(NetworkUserInfo u) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <GuildUpdateAnnouncement>b__385_0(NetworkUserInfo u) { }

	[AsyncStateMachine(typeof(<<WaitLogsToWriteAndReportToCrashlytics>g__AsyncWaitAndThenSend|356_0>d))]
	[CompilerGenerated]
	internal static UniTaskVoid <WaitLogsToWriteAndReportToCrashlytics>g__AsyncWaitAndThenSend|356_0(string sendMessage) { }

	[AsyncStateMachine(typeof(<<WaitLogsToWriteAndReportToCrashlytics>g__AsyncWaitAndThenSend|357_0>d))]
	[CompilerGenerated]
	internal static UniTaskVoid <WaitLogsToWriteAndReportToCrashlytics>g__AsyncWaitAndThenSend|357_0(Exception sendException) { }

	private void AddGrowthFundExtraData(IConfigMission configMission, Dictionary<String, Object> data) { }

	public override void ApplyPaymentItems(string paymentId, decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, Nullable<IapTransaction> transaction, string storeId = null) { }

	public override void ArenaChestClaim(Leagues league, IReadOnlyList<IDataModelItem> loot, bool isAutoClaim, int crystalLeagueRewardPosition) { }

	public override void ArenaDefenseResult(IDataModelArenaLog data, string listId) { }

	public override void ArenaExit(string exitReason, string listId, bool isEnemyTurn = false, int cupsDelta = 0) { }

	public override void ArenaRefresh(int isAutoRefresh, int league, IReadOnlyList<IDataModelArenaPlayer> enemies, string listId, string refreshType) { }

	public override void ArenaSeasonComplete(Leagues oldLeague, Leagues newLeague, int oldCups, int newCups, bool isChest, string leagueSeasonChestId, int position) { }

	public override void ArenaSeasonStarted(Leagues league, int cups, string leagueSeasonChestId) { }

	public override void ArenaStart(string listId, bool isEnemyTurn = false) { }

	public override void ArenaWin(string listId, bool isEnemyTurn = false, int cupsDelta = 0) { }

	public override void AutoEquipCard(IDeckCard card, double powerBefore, EquipUnEquipEquipmentEventSource eventSource) { }

	public override void AutoEquipDeck(string deckId, DeckType deckType, IReadOnlyList<IDeckCard> cardsBefore, IReadOnlyList<IDeckCard> cardsAfter) { }

	public override void AutoPlayMode(int speed) { }

	public override void AutoPlayPower(bool autoPlayEnable) { }

	public override void AvailableMails() { }

	public override void AvatarChangeTap(int oldAvatarIndex, int newAvatarIndex) { }

	public override void BattleChangedXpCard(IDeckCard card, string source, int gainedCardExp, bool isBattleWin) { }

	public override void BattleLogGuildBoss(BattleResult battleResult, Dictionary<String, Object> battleLog, IConfigGuildBossDifficulty configGuildBossDifficulty) { }

	public override void BattlePassChestClaim(int level, IReadOnlyList<IDataModelItem> reward) { }

	public override void BattlePassChestUnlock(IGameRandom random) { }

	public override void BattlePassExpIncome(string battlePassId, int expCount, SourceData source) { }

	public override void BattlePassLevelUp() { }

	public override void BattlePassStats() { }

	public override void BattlePassTournamentWindowOpen(IDataModelLiveOps tournamentData, IConfigLiveOpsEvent tournamentConfig) { }

	public override void BrewChangedXpCard(IDeckCard card, int gainedCardExp, IReadOnlyDictionary<ResourceType, ValueTuple`2<Int32, Int32>> resourceSpendDict) { }

	public override void BundlesDownloaded(int group, string bundle) { }

	public override void BundlesRequested() { }

	private void CardAscention(string cardNew, IDeckCard oldCard) { }

	public override void CardChangedXpCard(IDeckCard card, int gainedCardExp, IReadOnlyDictionary<IDeckCard, Int32> cardSpendDict) { }

	private void CardCollect(IDeckCard card, string source) { }

	public override void CardFoil(IDataModelCard cardModel, bool isMigration, string source, int foilCardsCount) { }

	public override void CardFoilUndo(IDataEventCardFoilReset data) { }

	public override void CardMissed(List<IDataModelItem> lostCards) { }

	public override void CheatDetected(AntiCheatState antiCheatState, string reason) { }

	private void CheckAddedCards(List<IDataAnalyticsEventCustom> events) { }

	private void CheckAnalyticEvent(string eventName, int param1 = 0, int param2 = 0, int param3 = 0, Dictionary<String, Object> extra1 = null, Dictionary<String, Object> extra2 = null) { }

	private void CheckDeckChanged(List<IDataAnalyticsEventCustom> events) { }

	private void CheckDropEquipment(List<IDataAnalyticsEventCustom> events) { }

	private void CheckIsFragmentSummon(List<IDataAnalyticsEventCustom> events) { }

	private void CheckStaminaIsFinished() { }

	public override void ClaimActivityReward(int index) { }

	public override void ClaimArenaDailyMilestoneReward(int lostBattles, int milestoneTire, bool isAutoCollect) { }

	public override void ClaimCodexReward(IDataAnalyticsEventCustom value, string source, string source_class) { }

	public override void ClaimGuildBossReward(IDataEventGuildBossChestClaimed dataEvent) { }

	public override void ClaimGuildQuestReward(string questId, IReadOnlyList<IDataModelItem> rewards) { }

	public override void ClaimGuildWarsReward(IDataEventGuildWarRewardClaimed eventData) { }

	public override void ClaimMissionReward(IConfigMission configMission, IReadOnlyList<IDataModelItem> loot, bool isRewardFromAd) { }

	public override void ClaimReward(int id, string type) { }

	public override void ClaimRewardedVideoLoot(IReadOnlyList<IDataModelItem> rewards, string lootTag) { }

	public override void ClaimRewardedVideoStamina(int refillAmount) { }

	public override void ClaimTournamentReward(string eventId, IReadOnlyList<IDataModelItem> loot) { }

	public override void Click(string name) { }

	private void CollectionEquipmentStats(IReadOnlyList<IDeckCard> collectionCards, string eventName) { }

	public override void CollectionLimitReached(bool isOverflowUnitsSlots, bool isOverflowHeroSlots) { }

	public override void CollectionsFetch(Dictionary<String, UInt64> remote, Dictionary<String, UInt64> local) { }

	public override void CollectionsSync(Dictionary<String, UInt64> collection, bool isOk) { }

	public override void ConsecutiveDays() { }

	public override void ConsumePayment(string paymentId, decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, Nullable<IapTransaction> transaction, string storeId = null) { }

	private void CraftSoulstone(ResourceType resourceType, int amount) { }

	private Dictionary<String, Object> CreateArenaEventExtra2Data(string listId, bool isEnemyTurn) { }

	private JObject CreateBrewChangedCardXpInfo(IReadOnlyDictionary<ResourceType, ValueTuple`2<Int32, Int32>> resourceSpendDict) { }

	private JObject CreateCardChangedCardXpInfo(IReadOnlyDictionary<IDeckCard, Int32> cardSpendDict) { }

	private Dictionary<String, Object> CreateDungeonEventExtra2Data(string eventName, float aiLevel, BattleEventType battleEventType, out int battle) { }

	private JObject CreateEventsInfo() { }

	private JObject CreateGuildShopListStatsInfo(int guildLevel) { }

	private JArray CreateGuildUsersDeckPowerInfo(IReadOnlyList<NetworkUserInfo> users) { }

	private JObject CreateRewardedVideoLootInfo(IReadOnlyList<IDataModelItem> rewards) { }

	private JObject CreateRewardListInfo(IReadOnlyList<IDataModelItem> rewards) { }

	private Dictionary<String, Object> CreateStageEventExtra2Data(float aiLevel, out int level, out int stage, out int episode, out int difficulty, out int fullLevelNum) { }

	public void CurrencyMovement(IDataAnalyticsEventCustom value, string id) { }

	public override void CurrentSegment(string current) { }

	public override void DailyRewardClaimed(int day) { }

	private void DeckChange(string deckId, bool isActive, DeckCardEquipUnEquip state, string cardId, string prevDeckPower) { }

	private void DecksStats() { }

	public override void DeepLink(ICleanNameProvider baseWindow) { }

	public override void DeviceIdSwap(string deviceIdInUse, string realDeviceId) { }

	private void EquipCard(IDataModelEquipment equipEquipment, IDeckCard card, EquipUnEquipEquipmentEventSource eventSource) { }

	public override void EquipmentDrop(IDataModelEquipment equipEquipment, SourceData source) { }

	private void EquipmentLevelUp(IDataLevelUpEquipmentChanged dataLevelUpEquipment, EUpgradeOption type) { }

	public override void EquipmentOfferPick(FractionType fractionType, EquipmentAttributeType attributeType) { }

	public override void EquipmentSold(int amoutCoins, List<IDataModelEquipment> dataEquipments) { }

	private void EquipmentStats(IReadOnlyCollection<IDataModelEquipment> equipments, string eventName) { }

	private void ErrorModuleConstructor() { }

	public override void EventExit(string eventName, float aiLevel, double levelShift, string exitReason) { }

	private void EventLoose() { }

	public override void EventParticipationWarning(string eventId, LiveOpsLockStatus lockStatus) { }

	public override void EventPointsIncome(string eventId, int pointsCount, SourceData source) { }

	public override void EventsStatusInfo(string eventId) { }

	public override void EventsTap() { }

	public override void EventStart(string eventName, float aiLevel, double levelShift) { }

	public override void EventWin(string eventName, float aiLevel, double levelShift) { }

	public override void EventWindowOpen(string eventId, LiveOpsEventType eventType) { }

	public override void FailedPayment(string paymentId, decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, string error, string message = null, string storeId = null) { }

	private int FindCardsInLettersByType(GameItemType cardType) { }

	public override void FoilLevelPurchase(IDataEventCardFoilLevelPurchased data) { }

	public override void Fusion(IDataFuseEvent dataFuseEvent) { }

	public override void GemMineUpgrade(int level) { }

	public override void GemsPurchase(int priceInGems, string packId) { }

	public override void GenerageGameHash() { }

	private string GerenateCurrencyMoveHash(string source) { }

	private string GerenateGameHash() { }

	public override int get_CountStepsAutoPlay() { }

	public override int get_CountUsualSteps() { }

	[CompilerGenerated]
	public string get_GameHash() { }

	private static string get_GetLeagueInfo() { }

	public override bool get_Initialized() { }

	public override int get_Order() { }

	private string GetAbilityStatsTypeString(AbilityStatsType type) { }

	private List<IDataAnalyticsEventCustom> GetAnalyticsDate(ref List<IDataAnalyticsEventCustom>& events) { }

	private JObject GetArenaPlayerData(IDataModelArenaPlayer arenaPlayer) { }

	private Dictionary<String, Object> GetAutoEquipDeckExtra1(IReadOnlyList<IDeckCard> cards) { }

	private Dictionary<String, Object> GetAutoEquipDeckExtra2(string deckId, DeckType deckType, IReadOnlyList<IDeckCard> cardsBefore, IReadOnlyList<IDeckCard> cardsAfter) { }

	private Dictionary<String, Object> GetAutoEquipExtra2(IDeckCard card, double powerBefore, EquipUnEquipEquipmentEventSource eventSource) { }

	private static string GetBundleName() { }

	private JObject GetCardsCollectionParameters(IReadOnlyList<IDeckCard> collection, bool isAddSkills = false, bool isAddEquipment = false) { }

	private JObject GetCardsCollectionParameters(IReadOnlyList<IDataModelArenaPlayer> enemies) { }

	private int GetCardSetCount(IDeckCard card) { }

	private JObject GetCardSkillsObject(IDeckCard card) { }

	private JObject GetCardSkinsObject(IDeckCard card) { }

	public override JObject GetCardStats(IDeckCard card, bool isAddSkills = false, bool isAddEquipment = false) { }

	private JObject GetCurrenciesObject(IReadOnlyDictionary<ResourceType, Int32> currencies) { }

	private static string GetDataInformation() { }

	private int GetDayNum() { }

	private string GetDeckCategory(bool isGods) { }

	private Dictionary<String, Object> GetDeckStats(List<String> deckIds, ref int notEmptyDecksCount) { }

	private string GetDeckType(DeckType deckType) { }

	private JObject GetEmptyEquipmentSlot(IDeckCard card, EquipmentSlot slot) { }

	private JObject GetEquipmentObject(IDataModelEquipment equipment) { }

	private JObject GetEquipmentsObject(IDeckCard card) { }

	private JObject GetEquipmentStats(IDataModelEquipment equipEquipment) { }

	private JObject GetEquipmentStats(IReadOnlyList<IDeckCard> collectionCards, ref int cardsWithEquipmentCount) { }

	private JObject GetEquipmentStatsObject(IReadOnlyList<IDataModelEquipmentAttribute> equipmentAttributes) { }

	private JArray GetFoundGuildsList(IReadOnlyList<NetworkGuildInfo> guilds) { }

	private JObject GetGodCardsCollectionParameters(IReadOnlyList<IDeckCard> collection) { }

	private JObject GetGodCardStats(IDeckCard card) { }

	private JObject GetGodsDecksCollectionParameters() { }

	private JObject GetGuildBannerTypeObject(string avatarUrl) { }

	private JObject GetGuildBannerTypeObject(NetworkGuildInfo guildInfo) { }

	private Dictionary<String, Object> GetGuildBattleExtra1() { }

	private Dictionary<String, Object> GetGuildBossBattleExtra2(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty configGuildBossDifficulty, NetworkGuildInfo guildInfo, int currentBossDamage) { }

	private string GetGuildBossChestsInfo(GuildBossType bossType, GuildBossDifficulty bossDifficulty) { }

	private int GetGuildWarBattleTryNumber() { }

	private int GetGuildWarDeckNumber(bool isDefense) { }

	private JArray GetGuildWarDecksPower(bool isDefense) { }

	private ValueTuple<JObject, Double> GetGuildWarDeckStats(bool isDefense, bool isGods) { }

	private JArray GetGuildWarDefenceDecksPower(int deckIndex, bool isRemove) { }

	private JArray GetGuildWarDefenceDecksPower() { }

	private string GetGuildWarId() { }

	private JObject GetLootCollectionsParams(IReadOnlyList<IDataModelItem> loots) { }

	private Dictionary<String, Object> GetMailExtraData(IDataModelLetter mail, SourceData source) { }

	private string GetMailId(IDataModelLetter mail) { }

	private JObject GetMarketSlotCollection(IReadOnlyList<IDataModelMarketSlot> slots) { }

	private static string GetMaxStage(int lvl) { }

	private int GetMigigamePuzzleStars() { }

	private JObject GetOpenedWindowParams(IReadOnlyList<ICleanNameProvider> openedWindows) { }

	private static string GetOpenedWindows() { }

	private static string GetOrderId(string receipt) { }

	private double GetPlayerSelectedDeckPowerDouble() { }

	private int GetPlayerSelectedDeckPowerInt() { }

	private int GetPlayerStatisticValue(string statisticKey) { }

	private string GetRarityTypeString(RarityType type) { }

	private double GetSelectedDeckPower(DeckType deckType) { }

	private static string GetServerVersion() { }

	public override void GodCardCollect(IDataEventGodsCardCollected data) { }

	public override void GodCardLevelUp(string cardName) { }

	public override void GodCardPromotion(string cardName) { }

	private void GodCardStarCompleted(IDeckCard card) { }

	public override void GodsCollectionStats() { }

	public override void GodsDeckCreate(string deckId) { }

	public override void GoldenPassActivation() { }

	public override void GoldenPassCheck(bool isSubscribed, bool isExpired, bool isCancelled, bool isFreeTrial, bool isAutoRenewing) { }

	private void GrowthFundRewardClaim(IConfigMission configMission) { }

	private void GrowthFundRewardUnlock(IConfigMission configMission) { }

	public override void GuildBossChestUnlocked(IDataEventGuildBossChestUnlocked dataEvent) { }

	public override void GuildBossDifficultyUnlocked(IDataEventGuildBossDifficultyUnlocked dataEvent) { }

	public override void GuildBossExit(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty configGuildBossDifficulty, long damage) { }

	public override void GuildBossStart(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty configGuildBossDifficulty) { }

	public override void GuildBossWin(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty configGuildBossDifficulty, long damage) { }

	private int GuildChampions() { }

	public override void GuildChange(NetworkGuildInfo guildInfo, string name, string description, string avatarUrl, bool isOpen, int minRank, string language, bool isDescriptionChanged, bool isIconChanged, bool isIntroTypeChanged, bool isLanguageChanged, bool isMinRankChanged, bool isNameChanged) { }

	public override void GuildChangeChampionStatus(bool isActiveChampion, int championsCount, NetworkGuildWarChampion selectedChampion) { }

	public override void GuildChangeRoleType(NetworkGuildInfo guildInfo, string userId, GuildRole roleOld, GuildRole roleNew) { }

	public override void GuildCreate(NetworkGuildInfo guildInfo) { }

	public override void GuildFragmentsHelpRequest(NetworkGuildInfo guildInfo, int requestCount, string messageId, string cardId) { }

	public override void GuildFragmentsHelpRequestDonate(NetworkGuildInfo guildInfo, int sendCount, int leftCount, string messageId, string cardId) { }

	public override void GuildJoin(NetworkGuildInfo guildInfo, GuildJoinType guildJoinType) { }

	public override void GuildKick(NetworkGuildInfo guildInfo, string userId) { }

	public override void GuildLeave(NetworkGuildInfo guildInfo, GuildRole role) { }

	public override void GuildLevelUp(NetworkGuildInfo guildInfo) { }

	public override void GuildLoseChampionStatus(NetworkGuildInfo guildInfo, GuildRole role, GuildLoseChampionStatusType reason) { }

	public override void GuildMessage(NetworkGuildInfo guildInfo, int sentMessagesCount) { }

	public void GuildQuestCompleted(IConfigMission configMission) { }

	public override void GuildRequestJoin(NetworkGuildInfo guildInfo) { }

	public override void GuildRequestJoinReply(NetworkGuildInfo guildInfo, bool isReject) { }

	public override void GuildSearch(string inputText, int introType, string language, bool isUseFilters, IReadOnlyList<NetworkGuildInfo> guilds) { }

	public override void GuildShopPurchase(IDataEventGuildShopItemPurchased dataEvent) { }

	public override void GuildShopRefresh(GuildShopChangedType guildShopChangedType) { }

	public override void GuildStats(NetworkGuildInfo guildInfo, GuildChangeStatsType guildChangeType, string exceptUser = null) { }

	public override void GuildUpdateAnnouncement(NetworkGuildInfo guildInfo) { }

	private void GuildWarsDeckChange(string cardId, string deckId, string balance, string prevDeckPower) { }

	private void GuildWarsDecksStats(bool isDefense) { }

	public override void GuildWarsDefenseDeck(GuildWarPosition warPosition, int slotIndex, int deckIndex, bool isRemove, bool isGods) { }

	public override void GuildWarsFightEmptySlot(List<NetworkGuildWarAction> actions) { }

	public override void GuildWarsFightExit(NetworkGuildWarAction action, int cardsCount, int aliveCardsCount, double vsDeckpower, bool isLeave, bool isGods) { }

	public override void GuildWarsFightStart(NetworkGuildWarChampion vsChampion, int rawPosition, double vsDeckpower, int aliveCards, bool isGods) { }

	public override void GuildWarsFightWin(NetworkGuildWarAction action, int cardsCount, double vsDeckpower, bool isGods) { }

	public override void GuildWarsOffenseDeck(string vsGuildId, GuildWarPosition warPosition, int slotIndex, bool isGods) { }

	private void GuildWarsPointsIncome(int addPoints, string source, string warId) { }

	public override void GuildWarsSeasonComplete() { }

	public override void GuildXpIncome(NetworkGuildInfo guildInfo, int addExp, SourceData source) { }

	private static void HardIncome(ref IDataAnalyticsEventCustom analyticsEvent) { }

	private static void HardOutcome(ref IDataAnalyticsEventCustom analyticsEvent) { }

	public override void HeroSuicide(int playerTurns, int autoPlayTurns, BigNumber deckPower, BigNumber deckPowerEnemy, int duration) { }

	public override void InitiatePayment(decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, string placement, string storeId = null) { }

	public override void InterstitialOffer(string place) { }

	private int IsActiveWar() { }

	private static bool IsBattleItemAnalyticsResource(AnalyticsCurrency inCurrency) { }

	public override void LanguageChanged(string oldLanguage, string newLanguage) { }

	public override void LeaderboardRefresh(string eventId, int position) { }

	public override void LeagueChanged() { }

	public override void LinkDeviceId(string userId, string authToken, string deviceId, bool linkResult) { }

	public override void LiveopsEnd(List<ISummonLiveOpsAnalytics> analyticsList) { }

	public override void LiveOpsGetLoot(string id, int tier, List<IDataModelItem> loot) { }

	public override void LiveOpsGetPoints(int count, string id) { }

	public override void LiveOpsNewTier(int tier, string id) { }

	public override void LogAbTest(int abTest) { }

	public override void LogCardEvolved(IDeckCard card) { }

	public override void LogCardLevelUp(IDeckCard card, string source) { }

	public override void LogCardSacrificed(IDeckCard card, string target) { }

	public override void LogCardSlotPurchased(int amount) { }

	private void LogCollectionLimitReached(CardTypes cardType, int totalCardsCount, int poolCardsCount) { }

	public override void LogConfigUpdate(bool isReady, int configIDFrom, int configIDTo) { }

	public override void LogErrorSayKitValidate(InAppError error) { }

	public override void LogErrorWithDescription(string message, string description, Exception exception, String[] tags) { }

	public override void LogMissinSkip(string missionName, int difficulty) { }

	public override void LogNetworkErrorWithDescription(string message, string description, Exception exception, String[] tags) { }

	public override void LogOperation(string operationId, IReadOnlyDictionary<String, Int64> operationValues) { }

	public override void LogPushNotificationOpen(string data) { }

	public override void LogPushNotificationReceived(string data) { }

	public override void LogPushNotificationSend(string data) { }

	public override void LogRemoteConfigUpdate(int updateTime, int variation) { }

	public override void LogServerScriptError(string message, string description, Exception exception, String[] tags) { }

	public override void LogStageExit(int revivesCount, float aiLevel, string exitReason) { }

	public override void LogStageStart(float aiLevel) { }

	public override void LogStageWin(int revivesCount, float aiLevel, int stars) { }

	public void LogStaminaFinished() { }

	public override void LogSubscriptionsInfo(string activeSubscription, String[] subscriptionsNetwork, string networkError) { }

	private void LogSummon(List<IDeckCard> cards, string source) { }

	private string LogToAnalytics(string eventName, string eventMessage, string eventDescription, Exception e, String[] eventTags) { }

	public override void LogUITap(string ui) { }

	public override void LogWaringWithDescription(string message, string description, Exception exception, String[] tags) { }

	public override void LuckyBoardShow(string luckyBoardGuid, string luckyBoardId) { }

	public override void LuckyBoardSpin(string luckyBoardGuid, string luckyBoardId, IReadOnlyList<IGameItemWeight> items, int rewardId, bool isFreeSpin, int counter) { }

	public override void MailClaim(IDataModelLetter mail, SourceData source) { }

	public override void MailNew(IDataModelLetter mail, SourceData source) { }

	public override void MailRead(IDataModelLetter mail, SourceData source) { }

	public override void MarketPurchase(ResourceType spendResource, int spendAmount, IDataModelItem buyItems) { }

	public override void MarketRefresh(int secTimer, bool isBuy) { }

	public override void MarketSlotUnlock(int number) { }

	public override void MinigameExit(IMinigameLogs minigameLogs) { }

	public override void MinigameFail(IMinigameLogs minigameLogs) { }

	public override void MinigameFailTap(bool isReplay) { }

	public override void MinigameStart(MiniGameMode mode) { }

	public override void MinigameUnlocked() { }

	public override void MinigameWin(IMinigameLogs minigameLogs) { }

	public override void MissionCompleted(IConfigMission configMission) { }

	private void ModulesInitialized() { }

	public override void OfferwallAction(string actionName) { }

	public override void OfferwallRevenue(int cents, string offerwallId) { }

	private void OnAddActiveOffer(IEventBase eventBase) { }

	private void OnCardAbilityUpgraded(IDataEventCardAbilityUpgraded dataEventCardAbilityUpgraded) { }

	private void OnCardAscension(IDataEventCardAscension dataEventCardAscension) { }

	private void OnCardConvert(IDataEventCardConvert eventCardConvert) { }

	private void OnCardEvolve(IDataEventCardEvolve eventCardEvolve) { }

	private void OnCardFuse(IEventBase eventBase) { }

	private void OnCardLevelUp(IDataEventCardLevelUp dataEventCardLevelUp) { }

	public override void OnDestroy() { }

	private void OnEquipUnEquipEquipmentChanged(IReadOnlyList<IDataModelEquipment> equipEquipment, IReadOnlyList<IDataModelEquipment> unEquipEquipment, string cardId, bool isDestroy, EquipUnEquipEquipmentEventSource source) { }

	public override void OnInitialize() { }

	private void OnLevelUpEquipmentChanged(IDataLevelUpEquipmentChanged dataLevelUpEquipment) { }

	public override void OnLogin(LoginSourceType source, IAuthProvider provider, bool created) { }

	public override void OnLogout(LoginSourceType source, IAuthProvider provider) { }

	private void OnMixSouls(ResourceType resourceType, int amount) { }

	public override void OnScreenClosed(IReadOnlyList<ICleanNameProvider> openedWindows) { }

	public override void PaymentScreenOpen(string productId, string source) { }

	public override void PaymentTypeSelected(string productId, string paymentType, string source) { }

	public override void PiggyBankCompleted() { }

	public override void PitCardEquipUnequip(IDeckCard card, int slotIndex, int slotLevel, int timeToLevelUp, bool isEquip, int timeFromPrevious) { }

	public override void PitChangedXpCard(IDeckCard card, int gainedCardExp, int slotIndex, int slotLevel, int timeToLevelUp, int timeFromPrevious, bool isLevelUp) { }

	public override void PitLevelUpAvailable(IDeckCard card, int expDiff, int currentExp, int slotIndex, int slotLevel, int timeToLevelUp) { }

	public override void PitSlotUpgrade(int slotId, int level) { }

	public override void PlayerNameChanged(string oldName, string newName) { }

	public override void PopUpAction(string windowName, string popUpAction) { }

	public override void PopUpAction(string windowName, KeyValuePair<String, String> arg) { }

	public override void PopUpAction(ICleanNameProvider window, string popUpAction) { }

	public override void PopupAttackTypes(bool isBattle) { }

	public override void PopupChapter() { }

	public override void PopupSacrificeUnequip() { }

	public override void PopupUnequip(bool isSolo) { }

	public override bool ProcessDataLogicAnalytics(List<IDataAnalyticsEventCustom> events) { }

	public override void ProgressionOfferStats(IReadOnlyList<IDataOfferActive> offers) { }

	public override void PurchaseTap(string productId, string offerId = null) { }

	public override void RankUp(int level) { }

	public override void RateUsShow() { }

	public override void RealPayment(string paymentId, decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, Nullable<IapTransaction> transaction, string storeId = null) { }

	public override void RequestComplete(string requestId, long time, bool isSuccess) { }

	public override void RequestSend(string requestId, long time) { }

	private void RewardedOffer(string place) { }

	public override void RewardedVideoAvailable(string placement) { }

	public override void RewardedVideoAvailableBattleFinished(string placement, string lootTag) { }

	public override void RewardedVideoAvailablePreBattle() { }

	public override void RewardedVideoAvailableRedeal() { }

	public override void RewardedVideoAvailableSummon(bool isResultSummon) { }

	public override void RewardedVideoAvailebleClaimQuestLoot() { }

	public override void RewardedVideoSkip(string placement) { }

	public override void ScreenClose(ICleanNameProvider window, int windowLiveTimeSeconds) { }

	public override void SendBattleInfo(Dictionary<String, Object> battleInfo) { }

	public override void SendBattleLog(GameMode mode, string placeId, string levelId, BattleResult battleResult, Dictionary<String, Object> battleLog) { }

	public override void SendBuildNumberChanged(int buildNumber, int platform) { }

	public override void SendEnvironmentChanged(int environmentIndex, string environment, int platform) { }

	[CompilerGenerated]
	private void set_GameHash(string value) { }

	public override void SetCustomValue(string key, string value) { }

	public override void SetOverrideAnalytics(int abGroup) { }

	public override void SetPlayerId(string playerId) { }

	public override void SettingsHapticCustomEvent(bool isEnable) { }

	public override void SettingsMusicCustomEvent(bool isEnable) { }

	public override void SettingsNotificationCustomEvent(bool isEnable) { }

	public override void SettingsSoundsCustomEvent(bool isEnable) { }

	public override void SettingsTapCustomEvent() { }

	public override void ShardsIncome(IFragmentSummonLoot loot, SourceData source) { }

	public void ShardsOutcome(IFragmentSummonLoot loot, SourceData source) { }

	public override void ShopPackPurchase(IDataEventShopPackPurchase dataEvent) { }

	public override void ShowAdReward(string place, bool isSuccess, float time) { }

	public override void ShowPopup(string type, Dictionary<String, Object> data) { }

	public override void ShowScreen(ICleanNameProvider window, IReadOnlyList<ICleanNameProvider> openedWindows) { }

	private void SkillsUpgrade(IDataEventCardAbilityUpgraded dataEventCardAbilityUpgraded) { }

	public override void SkinAssign(IDataEventCardSkinAssigned data) { }

	public override void SkinObtain(IDataEventCardSkinAdded data) { }

	public override void SkinReset(IDataEventCardSkinReset data) { }

	public override void SkinUpgrade(IDataEventCardSkinUpgraded data) { }

	public override void SkinViewChange(IDataEventCardSkinSelected data) { }

	public override void SkipBattle(int count) { }

	public override void SkipBattleEnd(int countFights, int factFights, int staminaUsed) { }

	public override void SkipBattleStart(int countFights, bool continueMaxLvl, bool continueLose, bool useGems, IReadOnlyList<Int32> ranks) { }

	private static void SoftIncome(ref IDataAnalyticsEventCustom analyticsEvent) { }

	private static void SoftOutcome(ref IDataAnalyticsEventCustom analyticsEvent) { }

	public override ITransactionTracer StartTrackingExecutionTime(string stepName) { }

	public override void Summon(string summonType, int summonCounter, IReadOnlyDictionary<String, Int32> summonIndexHistory, IReadOnlyList<ISummonItem> summonedItems, string error) { }

	public override void SummonmenuTap(string summonId) { }

	public override void SummonSkipTap(int shown, int skipped) { }

	public override void TapOnButton(string screenId, string buttonName) { }

	public override void TapOnButton(ICleanNameProvider window, string buttonName) { }

	public override void TapOnMinigame() { }

	public void TapUI(string name, Dictionary<String, Object> data) { }

	public override void TapUI(string name) { }

	public override void TempleRaidingUpdate(IDataEventTempleRaiding data) { }

	public override void TimerAcceleration(IDataEventTimeReduced data) { }

	public override void TournamentFinished(string eventId, int position, int points) { }

	public override void TrackExecutionTime(string stepName, float stepDuration) { }

	public override void TrackLoaded() { }

	public override void TriggerOffer(IOfferConfig config) { }

	public override void TrophyRoadRewardStatusChanged(string trophyRoadId, IDataModelMission modelMission) { }

	public override void TutorialCompleteMain() { }

	public override void TutorialCompleteStage(int stage, string tutorialId) { }

	public override void TutorialCompleteStep(int stage, int step, string tutorialId) { }

	public override void TutorialStart() { }

	public override void TutorialStartStage(int stage, string tutorialId) { }

	public override void TutorialStartStep(int stage, int step, string tutorialId) { }

	[Obsolete("This method is obsolete. Use the TutorialStartStep/TutorialCompleteStep instead.")]
	public override void TutorialStep(int stage, string tutorialId) { }

	public override void UndoAutoEquip(IDeckCard card, double powerBefore, EquipUnEquipEquipmentEventSource eventSource) { }

	public override void UndoAutoEquipDeck(string deckId, DeckType deckType, IReadOnlyList<IDeckCard> cardsBefore, IReadOnlyList<IDeckCard> cardsAfter) { }

	private void UnEquipCard(IDataModelEquipment equipEquipment, IDeckCard card, bool isDestroy, EquipUnEquipEquipmentEventSource eventSource) { }

	private List<IDataModelItem> UnpackLootPackage(IReadOnlyList<IDataModelItem> loot) { }

	private void UpdatePlayerProgressTracking() { }

	public override void UpgradeCardClassLevel(IDataEventCardTraitify data) { }

	public override void UpgradeCardMaxLevel() { }

	public override void UpgradeClassStrength(IDataEventTownHallCardClassUpgraded dataEvent) { }

	public override void UpgradeFactionStrength(int level, FractionType fractionType) { }

	public override void UserSegmentChange(IReadOnlyList<String> segments) { }

	public override void ValidatePayment(string paymentId, decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, Nullable<IapTransaction> transaction, string storeId = null) { }

	private static void WaitLogsToWriteAndReportToCrashlytics(string message) { }

	private void WaitLogsToWriteAndReportToCrashlytics(Exception exception) { }

	public override void WheelOfFortuneSpin(IDataEventWheelOfFortuneSpin data, AnalyticsCurrency currency) { }

	public override void XpBoostTurn(bool isEnable) { }

}

