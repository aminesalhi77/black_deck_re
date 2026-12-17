namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
internal static class DataMissionsUtils
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<IConfigMission, Boolean> <>9__0_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDataModelEquipment, Int32> <>9__27_2; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IDataModelEquipment, Int32> <>9__27_3; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IDataModelEquipment, Int32> <>9__27_5; //Field offset: 0x20
		[Nullable(0)]
		public static Func<IDataModelEquipment, EquipmentRarity> <>9__27_7; //Field offset: 0x28
		[Nullable(0)]
		public static Func<IDataModelEquipment, EquipmentRarity> <>9__27_8; //Field offset: 0x30
		[Nullable(0)]
		public static Func<DataModelCardSkin, Int32> <>9__52_0; //Field offset: 0x38
		[Nullable(0)]
		public static Func<DataModelCardSkin, Int32> <>9__53_0; //Field offset: 0x40
		[Nullable(0)]
		public static Func<DataModelCardSkin, Int32> <>9__54_0; //Field offset: 0x48
		[Nullable(0)]
		public static Func<DataModelCardSkin, Int32> <>9__55_0; //Field offset: 0x50

		private static <>c() { }

		public <>c() { }

		internal bool <GenerateMissions>b__0_0(IConfigMission mission) { }

		[NullableContext(0)]
		internal int <TriggerCardInArena>b__52_0(DataModelCardSkin s) { }

		[NullableContext(0)]
		internal int <TriggerCardInCampaign>b__53_0(DataModelCardSkin s) { }

		[NullableContext(0)]
		internal int <TriggerCardInDungeon>b__54_0(DataModelCardSkin s) { }

		[NullableContext(0)]
		internal int <TriggerCardInTower>b__55_0(DataModelCardSkin s) { }

		[NullableContext(0)]
		internal int <TriggerEquipCard>b__27_2(IDataModelEquipment x) { }

		[NullableContext(0)]
		internal int <TriggerEquipCard>b__27_3(IDataModelEquipment x) { }

		[NullableContext(0)]
		internal int <TriggerEquipCard>b__27_5(IDataModelEquipment x) { }

		[NullableContext(0)]
		internal EquipmentRarity <TriggerEquipCard>b__27_7(IDataModelEquipment x) { }

		[NullableContext(0)]
		internal EquipmentRarity <TriggerEquipCard>b__27_8(IDataModelEquipment x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(0)]
		public IConfigMission missionConfig; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		[NullableContext(0)]
		internal bool <GenerateMissions>b__1(DataModelMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		[Nullable(0)]
		public IDataModelEquipment artifact; //Field offset: 0x10

		public <>c__DisplayClass27_0() { }

		[NullableContext(0)]
		internal bool <TriggerEquipCard>b__0(IDataModelEquipment e) { }

		[NullableContext(0)]
		internal bool <TriggerEquipCard>b__1(IDataModelEquipment e) { }

		[NullableContext(0)]
		internal bool <TriggerEquipCard>b__4(IDataModelEquipment e) { }

		[NullableContext(0)]
		internal bool <TriggerEquipCard>b__6(IDataModelEquipment e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_1
	{
		public int i; //Field offset: 0x10

		public <>c__DisplayClass27_1() { }

		[NullableContext(0)]
		internal bool <TriggerEquipCard>b__9(IDataModelEquipment x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass33_0
	{
		[Nullable(0)]
		public IDeckCard card; //Field offset: 0x10

		public <>c__DisplayClass33_0() { }

		[NullableContext(0)]
		internal bool <TriggerCardToDeck>b__0(IDeckCard x) { }

		[NullableContext(0)]
		internal bool <TriggerCardToDeck>b__1(IDeckCard x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass33_1
	{
		public int i; //Field offset: 0x10

		public <>c__DisplayClass33_1() { }

		[NullableContext(0)]
		internal bool <TriggerCardToDeck>b__2(IDeckCard x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_0
	{
		[Nullable(0)]
		public IDataModelCard card; //Field offset: 0x10

		public <>c__DisplayClass34_0() { }

		[NullableContext(0)]
		internal bool <TriggerCardToDefence>b__0(IDeckCard x) { }

		[NullableContext(0)]
		internal bool <TriggerCardToDefence>b__1(IDeckCard x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_1
	{
		public int i; //Field offset: 0x10

		public <>c__DisplayClass34_1() { }

		[NullableContext(0)]
		internal bool <TriggerCardToDefence>b__2(IDeckCard x) { }

	}


	internal static void CheckIsAvailableAll(IDataRootModelMissions missions) { }

	private static bool CheckLiveOpsMission(IDataPlayer dataPlayer, DataFeatureLiveOps featureLiveOps, IConfigMission mission, out string eventId) { }

	public static bool GainMedal(IDataRequestContext context, List<IDataEventBase> events, int count, ResourceType resource, IGameRandom random, IGameTime time) { }

	internal static DataRootModelLiveOps GenerateLiveOps(IConfig contextConfig, IGameRandom random) { }

	internal static DataModelMission GenerateMission(IConfigMission configMission) { }

	internal static DataRootModelMissions GenerateMissions(IConfig contextConfig) { }

	[NullableContext(0)]
	private static ValueTuple<SoulStoneType, Int32> GetSoulstoneInfo(ResourceType resourceType) { }

	public static bool IsKillUnitsMission(IDataRequestContext context, List<IDataEventBase> events, GameMode gameMode, IReadOnlyList<IBattleDataDeadResult> deadEnemyCards, bool isWin, IGameRandom random, IGameTime time) { }

	internal static bool IsLiveOpsMission(MissionTrigger trigger) { }

	public static bool TriggerApplyEffectArena(IDataRequestContext context, List<IDataEventBase> events, int count, IReadOnlyList<IBattleDataCardEffect> appliedEffects, IGameRandom random, IGameTime time) { }

	public static bool TriggerApplyEffectCampaign(IDataRequestContext context, List<IDataEventBase> events, int count, int stage, int chapter, int difficulty, IReadOnlyList<IBattleDataCardEffect> appliedEffects, IGameRandom random, IGameTime time) { }

	public static bool TriggerApplyEffectDungeon(IDataRequestContext context, List<IDataEventBase> events, int count, string dungeonId, int stage, IReadOnlyList<IBattleDataCardEffect> appliedEffects, IGameRandom random, IGameTime time) { }

	public static bool TriggerApplyEffectTower(IDataRequestContext context, List<IDataEventBase> events, int count, IReadOnlyList<IBattleDataCardEffect> appliedEffects, int stage, IGameRandom random, IGameTime time) { }

	public static bool TriggerBuyGreatHall(IDataRequestContext context, List<IDataEventBase> events, FractionType fractionType, int level, IGameRandom random, IGameTime time) { }

	public static bool TriggerBuyGuildShop(IDataRequestContext context, List<IDataEventBase> events, int count, IGameRandom random, IGameTime time) { }

	public static bool TriggerBuyMarket(IDataRequestContext context, List<IDataEventBase> events, int count, GameItemType gameItemType, IGameRandom random, IGameTime time) { }

	public static bool TriggerCardAscend(IDataRequestContext context, List<IDataEventBase> events, int count, IConfigCard configCard, int upgradeCardAscension, IGameRandom random, IGameTime time) { }

	public static bool TriggerCardGainExp(IDataRequestContext context, List<IDataEventBase> events, int count, RarityType upgradeCardRarityType, int upgradeCardLevel, AttackTypes attackType, bool inFight, CardTypes cardType, bool isCardSacrifice, bool isBottleSacrifice, bool isSparringPit, int rank, IGameRandom random, IGameTime time) { }

	public static bool TriggerCardInArena(IDataRequestContext context, List<IDataEventBase> events, int count, Leagues league, bool win, List<IDataModelCard> cards, IGameRandom random, IGameTime time) { }

	public static bool TriggerCardInCampaign(IDataRequestContext context, List<IDataEventBase> events, int count, List<IDataModelCard> cards, int stage, int chapter, int difficulty, int stars, bool win, IGameRandom random, IGameTime time) { }

	public static bool TriggerCardInDungeon(IDataRequestContext context, List<IDataEventBase> events, int count, string dungeonId, int stage, bool win, List<IDataModelCard> cards, IGameRandom random, IGameTime time) { }

	public static bool TriggerCardInTower(IDataRequestContext context, List<IDataEventBase> events, int count, int stage, int result, List<IDataModelCard> cards, IGameRandom random, IGameTime time) { }

	public static bool TriggerCardLevelUp(IDataRequestContext context, List<IDataEventBase> events, int count, int upgradeCardLevel, bool inFight, bool isCardSacrifice, bool isBottleSacrifice, bool isSparringPit, int rank, IConfigCard configCard, IGameRandom random, IGameTime time) { }

	public static bool TriggerCardToDeck(IDataRequestContext context, List<IDataEventBase> events, IDeckCard card, IGameRandom random, IGameTime time) { }

	public static bool TriggerCardToDefence(IDataRequestContext context, List<IDataEventBase> events, IDataModelCard card, IGameRandom random, IGameTime time) { }

	internal static bool TriggerChangeAvatar(IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, IGameTime time) { }

	internal static bool TriggerChangeNickName(IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, IGameTime time) { }

	internal static bool TriggerConnectToSocial(IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, IGameTime time) { }

	public static bool TriggerDealDamageBoss(IDataRequestContext context, List<IDataEventBase> events, int damageCout, int bossNumber, int attackType, IGameRandom random, IGameTime time) { }

	public static bool TriggerDefendArena(IDataRequestContext context, List<IDataEventBase> events, int count, Leagues league, bool isWin, IGameRandom random, IGameTime time) { }

	public static bool TriggerEquipCard(IDataRequestContext context, List<IDataEventBase> events, int count, IDataModelEquipment artifact, IDataModelCard card, IGameRandom random, IGameTime time) { }

	public static bool TriggerEventScore(IDataRequestContext context, List<IDataEventBase> events, int count, string eventId, IGameRandom random, IGameTime time) { }

	public static bool TriggerEvolveCard(IDataRequestContext context, List<IDataEventBase> events, int count, int upgradeCardRank, IConfigCard configCard, IGameRandom random, IGameTime time) { }

	public static bool TriggerFightGuildBoss(IDataRequestContext context, List<IDataEventBase> events, int count, string bossId, int stage, IGameRandom random, IGameTime time) { }

	public static bool TriggerFoilCard(IDataRequestContext context, List<IDataEventBase> events, int count, IDataModelCard card, IGameRandom random, IGameTime time) { }

	public static bool TriggerFuseCard(IDataRequestContext context, List<IDataEventBase> events, int count, string fusionID, IGameRandom random, IGameTime time) { }

	public static bool TriggerGainArtifact(IDataRequestContext context, List<IDataEventBase> events, int count, int campaignLevel, int campaignChapter, int difficulty, string dungeonId, IDataModelEquipment artifact, IGameRandom random, IGameTime time) { }

	public static bool TriggerGainCard(IDataRequestContext context, List<IDataEventBase> events, int count, int starsCount, AttackTypes attackType, RarityType rarityType, int ascension, CardTypes cardType, bool isNewCard, IGameRandom random, IGameTime time) { }

	public static bool TriggerGainGodsFragment(IDataRequestContext context, List<IDataEventBase> events, int count, IConfigCard cardConfig, IGameRandom random, IGameTime time) { }

	public static bool TriggerGainSkin(IDataRequestContext context, List<IDataEventBase> events, IConfigCard configCard, RarityType skinRarity, int count, IGameRandom random, IGameTime time) { }

	public static bool TriggerGainSoftCurrency(IDataRequestContext context, List<IDataEventBase> events, string softCurrencyId, int count, IGameRandom random, IGameTime time) { }

	public static bool TriggerGainSoulstone(IDataRequestContext context, List<IDataEventBase> events, int count, ResourceType resourceType, string sourceId, IGameRandom random, IGameTime time) { }

	public static bool TriggerGainStar(IDataRequestContext context, List<IDataEventBase> events, int count, int difficulty, int level, int chapter, IGameRandom random, IGameTime time) { }

	public static bool TriggerGodsLevelUp(IDataRequestContext context, List<IDataEventBase> events, int count, int level, CardTypes cardType, IGameRandom random, IGameTime time) { }

	public static bool TriggerGodsRankUp(IDataRequestContext context, List<IDataEventBase> events, int count, int rank, CardTypes cardType, IGameRandom random, IGameTime time) { }

	public static bool TriggerJoinGuild(IDataRequestContext context, List<IDataEventBase> events, int count, IGameRandom random, IGameTime time) { }

	private static bool TriggerKillUnit(IDataRequestContext context, List<IDataEventBase> events, int count, GameMode gameMode, IBattleDataDeadResult deadResult, bool isWin, IGameRandom random, IGameTime time) { }

	public static bool TriggerLevelUpSkin(IDataRequestContext context, List<IDataEventBase> events, int level, IConfigCard configCard, RarityType skinRarity, int count, IGameRandom random, IGameTime time) { }

	internal static bool TriggerMission(IDataRequestContext context, List<IDataEventBase> events, DataRootModelMissions dataMissions, Dictionary<String, Int32> idToOverFlowMap, DataModelMission triggerMission, int playerRank, MissionTrigger trigger, int count, DataMissionConditions conditions, DataFeatureLiveOps featureLiveOps, DataFeatureMissions featureMissions, IGameRandom random, IGameTime time) { }

	internal static bool TriggerMission(IDataRequestContext context, List<IDataEventBase> events, DataRootModelMissions dataMissions, int playerRank, MissionTrigger trigger, int count, DataMissionConditions conditions, IGameRandom random, IGameTime time) { }

	internal static bool TriggerMission(IDataRequestContext context, List<IDataEventBase> events, MissionTrigger trigger, int count, IGameRandom random, IGameTime time, DataMissionConditions conditions = null) { }

	internal static bool TriggerMissionFightArena(IDataRequestContext context, List<IDataEventBase> events, int count, Leagues league, bool haveDeadCards, bool isWin, int foil_1_Cards, IGameRandom random, IGameTime time) { }

	internal static bool TriggerMissionFightCampaign(IDataRequestContext context, List<IDataEventBase> events, int count, int level, int chapter, int difficulty, int minCardLevel, int stars, bool haveDeadCards, bool autoBattle, bool isWin, bool isFullDeck, int foil_1_Cards, IGameRandom random, IGameTime time) { }

	internal static bool TriggerMissionFightDungeon(IDataRequestContext context, List<IDataEventBase> events, int count, string dungeonId, int dungeonLevel, bool haveDeadCards, bool autoBattle, bool isWin, int foil_1_Cards, IGameRandom random, IGameTime time) { }

	internal static bool TriggerMissionFightTower(IDataRequestContext context, List<IDataEventBase> events, int count, int startFloor, int currentFloor, int enemyDefeatAmount, int foil_1_Cards, int maxFloor, IGameRandom random, IGameTime time) { }

	public static bool TriggerMissionSummonCard(IDataRequestContext context, List<IDataEventBase> events, int count, IConfigCard configCard, string summonType, IGameRandom random, IGameTime time) { }

	internal static bool TriggerMissionWithoutOverflow(IDataRequestContext context, List<IDataEventBase> events, DataRootModelMissions dataMissions, DataModelMission triggerMission, int playerRank, MissionTrigger trigger, int count, DataMissionConditions conditions, DataFeatureLiveOps featureLiveOps, DataFeatureMissions featureMissions, IGameRandom random, IGameTime time) { }

	public static bool TriggerMixSoulstone(IDataRequestContext context, List<IDataEventBase> events, int count, ResourceType resourceType, IGameRandom random, IGameTime time) { }

	internal static bool TriggerOnCreate(IDataRequestContext context, List<IDataEventBase> events, DataModelMission mission, IGameRandom random, IGameTime time) { }

	public static bool TriggerPromoteLeague(IDataRequestContext context, List<IDataEventBase> events, int count, Leagues league, IGameRandom random, IGameTime time) { }

	public static bool TriggerReceiveGuildHelp(IDataRequestContext context, List<IDataEventBase> events, int count, IConfigCard card, IGameRandom random, IGameTime time) { }

	public static bool TriggerRequestGuildHelp(IDataRequestContext context, List<IDataEventBase> events, int count, IConfigCard card, IGameRandom random, IGameTime time) { }

	public static bool TriggerSacrifice(IDataRequestContext context, List<IDataEventBase> events, int count, SacrificeTargetType mode, IDataModelCard card, IDeckCard sacrificeCard, IGameRandom random, IGameTime time) { }

	public static bool TriggerSendGuildHelp(IDataRequestContext context, List<IDataEventBase> events, int count, IConfigCard card, IGameRandom random, IGameTime time) { }

	internal static bool TriggerSetFavoriteCard(IDataRequestContext context, List<IDataEventBase> events, bool isAdd, IGameRandom random, IGameTime time) { }

	public static bool TriggerSummonGods(IDataRequestContext context, List<IDataEventBase> events, int count, string summonType, IGameRandom random, IGameTime time) { }

	public static bool TriggerTraitCard(IDataRequestContext context, List<IDataEventBase> events, int count, int traitLevel, IGameRandom random, IGameTime time) { }

	public static bool TriggerUpgradeAbility(IDataRequestContext context, List<IDataEventBase> events, int count, RarityType rarityType, bool useBook, AttackTypes attackType, CardTypes cardType, IGameRandom random, IGameTime time) { }

	public static bool TriggerUpgradeArtifact(IDataRequestContext context, List<IDataEventBase> events, int count, IDataModelEquipment equipment, bool resultIsSuccess, IGameRandom random, IGameTime time) { }

	public static bool TriggerUseEnergy(IDataRequestContext context, List<IDataEventBase> events, int count, GameMode mode, bool autoBattle, IGameRandom random, IGameTime time) { }

	public static bool TriggerUseExpBoost(IDataRequestContext context, List<IDataEventBase> events, int count, RarityType rarityType, ResourceType resourceType, IGameRandom random, IGameTime time) { }

}

