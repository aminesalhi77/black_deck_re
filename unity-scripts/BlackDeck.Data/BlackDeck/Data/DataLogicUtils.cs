using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CodeStage.AntiCheat.ObscuredTypes;

namespace BlackDeck.Data;

public static class DataLogicUtils
{
	private readonly struct GenerationOffer(IOfferConfig inConfig, float inWeight)
	{
		public readonly IOfferConfig Config = null;

		public readonly float Weight = 0f;
	}

	internal enum StarterOffersStatus
	{
		None = 0,
		Shown = 1,
		Declined = 2,
		Missed = 3,
		Bought = 4
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass60_0
	{
		public string indexType;

		internal bool _003CSummonCards_003Eb__0(DataModelIndexSummon item)
		{
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class _003CGenerateLootByGroup_003Ed__17 : IEnumerable<DataModelItem>, IEnumerable, IEnumerator<DataModelItem>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private DataModelItem _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private string groupId;

		public string _003C_003E3__groupId;

		private IGameRandom random;

		public IGameRandom _003C_003E3__random;

		private List<string> usedGroupItems;

		public List<string> _003C_003E3__usedGroupItems;

		private int rank;

		public int _003C_003E3__rank;

		private int limit;

		public int _003C_003E3__limit;

		private bool isLimited;

		public bool _003C_003E3__isLimited;

		private List<DataModelItem> _003CgroupGameItems_003E5__2;

		private int _003Cgi_003E5__3;

		DataModelItem IEnumerator<DataModelItem>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CGenerateLootByGroup_003Ed__17(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<DataModelItem> IEnumerable<DataModelItem>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003CSummonCards_003Ed__60 : IEnumerable<IConfigCard>, IEnumerable, IEnumerator<IConfigCard>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private IConfigCard _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private string summonType;

		public string _003C_003E3__summonType;

		private IDataRequestContext context;

		public IDataRequestContext _003C_003E3__context;

		private IGameRandom random;

		public IGameRandom _003C_003E3__random;

		private int summonAmount;

		public int _003C_003E3__summonAmount;

		private _003C_003Ec__DisplayClass60_0 _003C_003E8__1;

		private int eventMultiplier;

		public int _003C_003E3__eventMultiplier;

		private Dictionary<string, int> summonIndexHistory;

		public Dictionary<string, int> _003C_003E3__summonIndexHistory;

		private IGameTime time;

		public IGameTime _003C_003E3__time;

		private List<string> badConfigs;

		public List<string> _003C_003E3__badConfigs;

		private DataModelIndexSummon _003Cindexes_003E5__2;

		private int _003CmaxTry_003E5__3;

		private DataFeatureSummon _003CdataFeatureSummon_003E5__4;

		private IDataSummonPanel _003CsummonPanel_003E5__5;

		private ConfigEnums.SummonRarityType[] _003Crares_003E5__6;

		private int _003CsummonItemsCounter_003E5__7;

		IConfigCard IEnumerator<IConfigCard>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CSummonCards_003Ed__60(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<IConfigCard> IEnumerable<IConfigCard>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	internal const string NothingKey = "Nothing";

	private static IDataContext _context;

	private const string AddBigTrigger = "add_big";

	private const string AddSmallTrigger = "add_small";

	private const string StarterTrigger = "starter";

	private const string StatisticRandomPrefix = "random_";

	private static readonly int starterOffersLevel;

	private static readonly DateTime _ZeroTime;

	private static Dictionary<string, ConfigEnums.TimeStatisticKeys> timeStatKeys;

	private static HashSet<string> timeNames;

	private static readonly string _StatisticsDataTimeKey;

	private static readonly Dictionary<IDataSegmentCondition, int> _CachedSegmentValues;

	private static readonly Dictionary<ConfigEnums.CountryCode, int> _CachedCountryValues;

	internal static object CreateData(string collectionId, IGameRandom random, IGameTime gameTime)
	{
		return null;
	}

	internal static List<DataModelIndexSummon> GenerateSummonIndexes(IConfig config, IGameRandom random)
	{
		return null;
	}

	internal static DataModelIndexSummon GenerateSummonIndex(string summonType, IConfig config, IGameRandom random, float modification = 1f)
	{
		return null;
	}

	internal static List<DataModelItem> ApplySubscriptionBonus(List<DataModelItem> loot, IDataRequestContext context)
	{
		return null;
	}

	internal static Dictionary<ConfigEnums.FractionType, ObscuredInt> GenerateTownHallBaseValues()
	{
		return null;
	}

	internal static void ValidateSparringPit(List<DataModelSparringPitSlot> slots)
	{
	}

	internal static List<DataModelMarketLootItem> GenerateMarketLoot(int rank, IGameRandom random, int limit = -1, bool withChanceLoot = true)
	{
		return null;
	}

	internal static bool TryCreateGameItem(string itemID, int amount, IConfig config, out DataModelItem item, string eventId = "")
	{
		item = null;
		return false;
	}

	private static DataModelItem CreateGameItem(string itemID, int amount, IConfig config, string eventId = "")
	{
		return null;
	}

	public static void SetContext(IDataContext context)
	{
	}

	public static List<DataModelItem> GenerateLoot(IEnumerable<IDataLootConfig> lootEntries, int rank, IGameRandom random = null, int limit = -1, bool withChanceLoot = true, string eventId = "")
	{
		return null;
	}

	public static IReadOnlyList<IDataModelItem> MergeRewards(IReadOnlyList<IDataModelItem> rawRewards)
	{
		return null;
	}

	private static bool TryMergeLuckyBoard(IDataModelItem a, IDataModelItem b)
	{
		return false;
	}

	private static int LootSortFunc(IDataModelItem a, IDataModelItem b)
	{
		return 0;
	}

	private static IEnumerable<IDataLootConfig> GetLootEntriesFromGroup(IGameItemGroup group, IGameRandom random, List<string> usedGroupItems = null)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CGenerateLootByGroup_003Ed__17))]
	private static IEnumerable<DataModelItem> GenerateLootByGroup(string groupId, List<string> usedGroupItems, int rank, bool isLimited, int limit, IGameRandom random)
	{
		return null;
	}

	internal static List<DataModelRewardsDaily> GenerateDailyRewards(int rank, IGameRandom random)
	{
		return null;
	}

	internal static List<DataModelActivityReward> GenerateActivityRewards(IDataContext context, int rank, IGameRandom random)
	{
		return null;
	}

	internal static List<DataModelCard> GenerateStartCards(IReadOnlyList<string> cardIds, IModuleConfigCards cardConfig)
	{
		return null;
	}

	private static void RestoreStamina(ConfigEnums.ResourceType resourceType, int rank, IDataRequestContext context, List<IDataEventBase> events)
	{
	}

	private static void RestoreStamina(ConfigEnums.ResourceType resourceType, int rank, IDataRequestContext context, int amount, ref int staminaCount, List<IDataEventBase> events)
	{
	}

	internal static List<IDataEventBase> ApplyLoot(IReadOnlyList<IDataModelItem> loot, IDataRequestContext context, SourceData source, bool isPayment, ref bool missionTrigger, IGameRandom random, IGameTime time, List<IDataModelCard> addedCards = null)
	{
		return null;
	}

	public static void TryAddAvatar(DataPlayer playerData, int avatarId, List<IDataEventBase> events)
	{
	}

	private static void ApplyEquipmentLootEvents(DataModelEquipment newEquipment, List<IDataEventBase> events, IDataRequestContext context, SourceData source, ref bool missionTrigger, IGameRandom random, IGameTime time)
	{
	}

	public static List<IDataEventBase> ApplyLootWithLimits(IEnumerable<IDataModelItem> loot, List<IDataModelItem> applyLoot, IDataRequestContext context, SourceData source, bool isPayment, ref bool missionTrigger, DataModelLetter letterLootOverflow, out bool isLootOverflow, IGameRandom random, IGameTime time, List<IDataModelCard> addedCards = null, bool isWaitReactLootOverflow = true, bool ignoreCardsOverflow = false)
	{
		isLootOverflow = default;
		return null;
	}

	private static void AddLootWithLimits(IEnumerable<IDataModelItem> loot, List<IDataModelItem> lootWithLimits, List<IDataModelItem> lootToMail, ref bool isUnitCards, ref int freeUnitsSlots, ref bool isOverflowUnitsSlots, ref int overflowCardCount, ref bool isHeroCards, ref int freeHeroSlots, ref bool isOverflowHeroSlots, ref int freeEquipmentSlots, ref bool isOverflowEquipmentSlots, bool ignoreCardsOverflow)
	{
	}

	internal static bool UpdateTutorial(Dictionary<string, bool> tutorial, DataPlayer player)
	{
		return false;
	}

	internal static List<IDataEventBase> LevelUp(int fromRank, int toRank, IDataRequestContext context, ref bool triggerMission, IGameRandom random, IGameTime time)
	{
		return null;
	}

	internal static List<IConfigCard> GetSummonCards(IReadOnlyList<IDataSummonCard> summonCards, ConfigEnums.SummonRarityType rarity, IDataRequestContext context, IGameTime time)
	{
		return null;
	}

	internal static void SetCardsSlotsStats(IDataRequestContext context)
	{
	}

	internal static void SetCardsStats(IDataRequestContext context)
	{
	}

	internal static void TryStartResourceTimer(DataPlayer player, ConfigEnums.ResourceType resource, IGameTime gameTime, DateTime? startTime = null)
	{
	}

	internal static List<DataModelItem> AutoSellEquipment(IReadOnlyList<DataModelItem> loot, List<IDataEventBase> events, IDataRequestContext context, IReadOnlyList<int> itemRanks, SourceData source, ref bool missionTrigger, IGameRandom random, IGameTime time)
	{
		return null;
	}

	internal static List<IDataEventBase> UpdateResourceTimers(IDataRequestContext context, IGameTime time)
	{
		return null;
	}

	public static Dictionary<string, DataModelDeck> GenerateStartDeck(IReadOnlyList<IDataDeckDefault> startDeck, List<DataModelCard> cardsCards)
	{
		return null;
	}

	internal static Dictionary<ConfigEnums.ResourceType, ObscuredInt> GenerateResources(IConfig config)
	{
		return null;
	}

	internal static List<DataModelProgressCampaign> GenerateLevelOpen(int count)
	{
		return null;
	}

	internal static Dictionary<string, bool> GenerateTutorial()
	{
		return null;
	}

	internal static List<DataModelIndexEquipmentLevelUpLevel> RegenerateEquipmentUpdateIndexes(IGameRandom random)
	{
		return null;
	}

	internal static Dictionary<TimersType, ObscuredLong> GenerateTimers(long timeShift, IGameTime gameTime)
	{
		return null;
	}

	internal static Dictionary<string, ObscuredInt> GenerateStatistics()
	{
		return null;
	}

	internal static long GenerateTimeShift()
	{
		return 0L;
	}

	internal static DateTime GetNextTimeFromNow(DateTime now, TimeSpan duration)
	{
		return default;
	}

	internal static DateTime GetNextDailyTimeFromNow(DateTime now, TimersType dailyUpdateTime)
	{
		return default;
	}

	internal static DateTime GetNextWeeklyTimeFromNow(DateTime now)
	{
		return default;
	}

	internal static DateTime GetNextMonthlyTimeFromNow(DateTime now)
	{
		return default;
	}

	internal static DateTime GetNextArenaUpdateTimeFromNow(DateTime now, TimeSpan timeShift)
	{
		return default;
	}

	internal static DateTime GetNextDailyUtcTime6FromNow(DateTime now, TimeSpan timeShift)
	{
		return default;
	}

	internal static DateTime GetNextWeeklyUtcTime6FromNow(DateTime now, TimeSpan timeShift)
	{
		return default;
	}

	internal static string GetLeagueSeasonChestId(DateTime dateTime)
	{
		return null;
	}

	internal static List<DataModelShopPack> GenerateShopPacks()
	{
		return null;
	}

	internal static DataRootModelArena GenerateArena(IConfig config)
	{
		return null;
	}

	internal static DataRootModelArena GenerateArena(int cups, DataTypes.Leagues league, int startCount, List<DataTypes.Leagues> reward)
	{
		return null;
	}

	internal static List<ConfigEnums.LockFeature> RankUpOrStageCompleteCheckFeature(int rank, int stage)
	{
		return null;
	}

	public static float GetGemMineCountFloat(IDataPlayer dataPlayer, IConfig config, IGameTime gameTime)
	{
		return 0f;
	}

	internal static void ResetArenaMilestones(IDataRequestContext context)
	{
	}

	internal static void ResetGuildQuestsDaily(IDataRequestContext context)
	{
	}

	internal static void AddCustomMail(string letterId, IReadOnlyList<DataModelItem> items, DataPlayer playerData, int ltv, IGameTime gameTime)
	{
	}

	[IteratorStateMachine(typeof(_003CSummonCards_003Ed__60))]
	internal static IEnumerable<IConfigCard> SummonCards(IDataRequestContext context, string summonType, int summonAmount, int eventMultiplier, IGameRandom random, IGameTime time, List<string>? badConfigs = null, Dictionary<string, int>? summonIndexHistory = null)
	{
		return null;
	}

	public static string GetIndexType(string summonType)
	{
		return null;
	}

	internal static bool UpdateGlobalStrengthMultipl(DataRootModelGods dataModelGods, IConfigGodsUpgrade config)
	{
		return false;
	}

	internal static int GetDailyActivityDay(IDataRequestContext context)
	{
		return 0;
	}

	internal static IEnumerable<IDataEventBase> RestoreSkipTickets(IDataRequestContext context)
	{
		return null;
	}

	private static void UpdateProgressSummonStatistics(DataPlayer player, string summonIndexType, int eventMultiplier, ConfigEnums.SummonRarityType summonRarity, bool isReset)
	{
	}

	private static bool IsNextGuaranteedSummon(IDataRequestContext context, string summonType, string summonIndexType, ConfigEnums.SummonRarityType rarity, int eventMultiplier)
	{
		return false;
	}

	private static int GetSubscriptionBoost(ConfigEnums.ResourceType resourceType, int amount)
	{
		return 0;
	}

	public static void UpdateUniversalShop(IDataRequestContext context, string shopId)
	{
	}

	public static bool IsValidDeckCards(IReadOnlyList<IDataModelCard> cards)
	{
		return false;
	}

	public static List<IDataEventBase> BoostLevel(DataModelCard dataDeckCard, int level, IGameRandom random)
	{
		return null;
	}

	public static List<IDataEventBase> FakeEquip(DataModelCard dataDeckCard, int level, IGameRandom random)
	{
		return null;
	}

	public static List<IDataModelCard> GetSelectedDeckCards(IDataRequestContext context)
	{
		return null;
	}

	public static void ResetCardSkins(IDataRequestContext context, IDataModelCard card, SourceData source, List<IDataEventBase> events)
	{
	}

	public static void AddResource(DataPlayer playerData, ConfigEnums.ResourceType resourceType, int value, SourceData source, List<IDataEventBase> events)
	{
	}

	public static int GetEquipmentFreeSlots(IDataRequestContext context)
	{
		return 0;
	}

	public static int GetEquipmentFreeSlots(IDataPlayer dataPlayer, IConfigEquipment configEquipment)
	{
		return 0;
	}

	public static IReadOnlyList<IConfigSetEquipment> GetAllSetsInCard(IDeckCard card)
	{
		return null;
	}

	internal static IConfigItemGenerationWeight FindFilter(IReadOnlyList<IConfigItemGenerationWeight> configItemGenerationWeights, DataModelEquipment equipment)
	{
		return null;
	}

	public static IDataModelEquipment GenerateEquipment(IConfigItemGenerationDefinition itemGenerationDefinition, EquipmentSlot equipmentSlot, string equipmentSetId, EquipmentRarity equipmentRarity, int equipmentRank, int equipmentLevel, ConfigEnums.FractionType equipmentFaction, EquipmentType equipmentType, IConfig config, bool isFake = false)
	{
		return null;
	}

	public static IDataModelEquipment GenerateEquipment(IDataLootConfig loot, IConfig config, bool isFake = false)
	{
		return null;
	}

	public static IDataModelEquipment GenerateEquipment(IConfigItemGenerationDefinition itemGenerationDefinition, IConfig config, bool isFake)
	{
		return null;
	}

	public static List<IDataModelEquipmentAttribute> GenerateAttributes(EquipmentSlot equipmentSlot, string equipmentSetId, EquipmentRarity equipmentRarity, int equipmentRank, int equipmentLevel, string idAttributeConfig, IReadOnlyList<EquipmentAttributeType> attributeTypes)
	{
		return null;
	}

	public static List<IDataModelEquipmentAttribute> GenerateRandomAttributes(EquipmentSlot equipmentSlot, string equipmentSetId, EquipmentRarity equipmentRarity, int equipmentRank, int equipmentLevel, string idAttributeConfig)
	{
		return null;
	}

	public static IDataModelEquipment GetEquipmentToLevel(IDataModelEquipment equipment, int toLevel)
	{
		return null;
	}

	public static int GetSecondaryStatCount(IDataModelEquipment equipment, int secondaryAttributeIndex, IConfig config)
	{
		return 0;
	}

	public static int GetSetFactionCount(IDataModelEquipment equipment, IConfig config)
	{
		return 0;
	}

	private static string GenerateValue(string id, ConfigEnums.WeightItemType type, IConfig config, EquipmentSlot equipmentSlot, string equipmentSetId, EquipmentRarity equipmentRarity, int equipmentRank, EquipmentAttributeType equipmentPrimaryAttributeType, List<string> ignoreList)
	{
		return null;
	}

	public static IConfigItemGenerationWeight FindFilter(IReadOnlyList<IConfigItemGenerationWeight> generationWeights, EquipmentSlot equipmentSlot, string equipmentSetId, EquipmentRarity equipmentRarity, int equipmentRank, EquipmentAttributeType equipmentPrimaryAttributeType)
	{
		return null;
	}

	internal static void DayChanged(IDataRequestContext context)
	{
	}

	internal static void DayCircleChanged(IDataRequestContext context)
	{
	}

	internal static bool CheckOffers(IDataRequestContext context, List<IDataEventBase> events, IGameTime time, IGameRandom random)
	{
		return false;
	}

	internal static bool CheckOffers(int stageNum, IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, IGameTime time)
	{
		return false;
	}

	internal static bool UpdateOffers(IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, DateTime time, DateTime timeUtc)
	{
		return false;
	}

	private static bool TryGenerateOfferByStartTime(IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, DateTime time, DateTime timeUtc)
	{
		return false;
	}

	private static bool HasOffer(IOfferConfig offer, IDataRequestContext context)
	{
		return false;
	}

	private static void TryGenerateOfferByTriggerAndStartTime(string triggerId, IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, DateTime time, DateTime timeUtc)
	{
	}

	private static void TryGenerateAllOffersByTriggerAndStartTime(string triggerId, IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, DateTime time, DateTime timeUtc)
	{
	}

	private static bool TryGenerateOfferByTrigger(string triggerId, IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, DateTime time, DateTime timeUtc)
	{
		return false;
	}

	private static void TryGenerateAllOffersByTrigger(string triggerId, IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, DateTime time, DateTime timeUtc)
	{
	}

	private static bool CheckOfferStartTime(DateTime serverTime, IOfferConfig config, IDataRequestContext context)
	{
		return false;
	}

	private static bool CheckOfferSegment(string offerSegment, IDataRequestContext context)
	{
		return false;
	}

	internal static void CheckStartOffers(int level, IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, DateTime time, DateTime timeUtc)
	{
	}

	internal static void OfferBought(string offerId, IDataRequestContext context, IGameRandom random, IGameTime time)
	{
	}

	internal static void TriggerOfferByID(string id, IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, IGameTime time)
	{
	}

	internal static DataModelOfferActive TriggerOffer(IOfferConfig offer, float inWeight, IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, DateTime time, DateTime timeUtc)
	{
		return null;
	}

	private static DataModelOfferActive AddActiveOffer(DataModelOfferActive activeModelOffer, IOfferConfig offer, IDataRequestContext context, List<IDataEventBase> events)
	{
		return null;
	}

	private static int SortComparison(IConfig config, IDataOfferActive offer1, IDataOfferActive offer2)
	{
		return 0;
	}

	internal static void ReGenerateLootFromConfig(DataModelOfferActive offer, DataRootModelOffersState offersSate, int rank, IDataRequestContext context, IGameRandom random)
	{
	}

	public static IReadOnlyList<IDataModelItem> GetOfferLoot(string offerId, IGameTime time = null, IGameRandom random = null)
	{
		return null;
	}

	internal static IReadOnlyList<IDataModelItem> GetMultiOfferRewards(IReadOnlyList<IDataModelItem> items)
	{
		return null;
	}

	internal static DataModelOfferActive CreateOfferFromConfig(IOfferConfig offer, float inWeight, DataPlayer playerData, IConfig config, DataRootModelOffersState offersSate, DateTime time, DateTime timeUtc, int rank, IGameRandom random)
	{
		return null;
	}

	internal static void SetOfferTimer(DataModelOfferActive activeOffer, IOfferConfig offer, DataPlayer playerData, DateTime time)
	{
	}

	internal static void AddCooldownForGroup(DataRootModelOffersState offerState, IOfferConfig config, DateTime now)
	{
	}

	private static TimeSpan GetLeftTime(DataPlayer player, TimersType timerType, DateTime time)
	{
		return default;
	}

	private static ConfigEnums.ResourceType GenerateNextEssense(DataRootModelOffersState offers, IGameRandom random)
	{
		return ConfigEnums.ResourceType.Experience;
	}

	internal static int GetStatistic(DataPlayer player, string key, int defaultValue = 0)
	{
		return 0;
	}

	private static int GenerateSeedFromString(string input)
	{
		return 0;
	}

	private static int GetRandomStatistic(string key)
	{
		return 0;
	}

	internal static void SetStatistic(DataPlayer player, string key, int value, IGameTime gameTime, bool executeSegmentsActions = true)
	{
	}

	private static int GetTimeStatistic(DataPlayer player, string key, IGameTime gameTime)
	{
		return 0;
	}

	internal static void UpdateSegments(DataPlayer player, IGameTime time, IDataAnalytics analytics, bool executeSegmentsActions = true)
	{
	}

	internal static int GetCountryValue(string rawCountryCode)
	{
		return 0;
	}

	internal static IDataEventBase[] TryAddToMoneyBox(IDataRequestContext context, ConfigEnums.ResourceType resource, int value, IGameTime gameTime)
	{
		return null;
	}

	private static void SetOffersAdditionalParams(DataPlayer player, IEnumerable<ISegmentAction> parameters, IGameTime time)
	{
	}

	internal static void TryRemoveActiveOffer(DataRootModelOffersState offers, DataModelOfferActive activeModelOffer, bool isBought)
	{
	}

	private static void RemoveActiveOffer(DataRootModelOffersState offers, IDataOfferActive active)
	{
	}

	internal static void TryClearRemovedOffer(DataRootModelOffersState offers, DataModelOfferInactive removeModelOffer)
	{
	}

	private static void ClearRemovedOffer(DataRootModelOffersState offers, IDataOfferInactive offer)
	{
	}

	internal static bool IsAvailableOffer(IOfferConfig config, IDataOfferActive active, DateTime serverTime)
	{
		return false;
	}

	internal static void ValidateDecks(Dictionary<string, DataModelDeck> decks)
	{
	}

	internal static void ValidateTimers(Dictionary<TimersType, ObscuredLong> dataTimers, DataPlayer player, IGameTime gameTime)
	{
	}

	internal static void ValidateTutorial(Dictionary<string, bool> tutorials)
	{
	}

	internal static List<DataModelSparringPitSlot> ValidatePit(DataRootModelSparringPit sparringPit, IDataRequestContext context)
	{
		return null;
	}

	internal static int ValidatePassiveIncomeBuildings(DataRootModelGemMine gemMine, IDataRequestContext context, IGameTime gameTime)
	{
		return 0;
	}

	internal static void ValidateOffersState(DataRootModelOffersState offersState, DateTime timeUtc, IDataRequestContext context)
	{
	}

	internal static void ValidateCards(DataRootModelCards cards, DataRootModelCards cards0, DataRootModelCards cards1, DataRootModelCards cards2, DataRootModelCards cards3, IDataRequestContext context, IGameRandom random, IGameTime gameTime)
	{
	}

	private static void ValidateCards(DataRootModelCards cards, List<DataModelItem> items, IDataRequestContext context, ref int ltvFromCompensation, IGameRandom random)
	{
	}

	internal static void ValidateTraits(IList<DataModelCard> allCards, DataRootModelTraits traits)
	{
	}

	internal static void ValidateEquipments(DataPlayer player)
	{
	}

	internal static void ValidateCardSkins(IDataRequestContext context)
	{
	}

	internal static void ValidateCompensations(IList<DataModelCard> allCards, IList<DataModelEquipment> allEquipments, IDataRequestContext context, IGameRandom random, IGameTime gameTime)
	{
	}

	private static int GetAbilityMaxLevel(IDeckCard card, ConfigEnums.AbilitySlot slot, IDataRequestContext context)
	{
		return 0;
	}

	internal static void ValidateShopPacks(List<DataModelShopPack> shopPacks, DataPlayer player)
	{
	}

	internal static void ValidateTowerEvent(DataRootModelTower towerEvent, List<IDataEventBase> events, IDataRequestContext context, IGameRandom random, IGameTime time)
	{
	}

	internal static List<DataModelLetter> ValidateMail(List<DataModelLetter> dataMail, MailConfig remoteMailConfig, Version migrateVersion, List<MailLetterConfig> backendMail, IDataRequestContext context, IGameRandom random, IGameTime gameTime)
	{
		return null;
	}

	public static bool CheckLetterConditions(MailLetterConfig letterConfig)
	{
		return false;
	}

	private static void ValidateLetter(List<DataModelLetter> dataMail, DataModelLetter dataLetter, MailLetterConfig letterConfig, Version? migrateVersion, IDataRequestContext context, IGameRandom random, IGameTime gameTime)
	{
	}

	internal static void ValidateMissions(DataRootModelMissions dataMissions, IDataRequestContext context, List<IDataEventBase> events, bool isCreated, ref bool wasTriggered, IGameRandom random, IGameTime time)
	{
	}

	internal static void ValidateLiveOps(DataRootModelLiveOps dataLiveOps, IDataRequestContext context, IGameRandom random)
	{
	}

	internal static void ValidateHistoricalDeckPower(DataPlayer player, DataRootModelCards cards, DataRootModelCards cards0, DataRootModelCards cards1, DataRootModelCards cards2, DataRootModelCards cards3, IDataRequestContext context)
	{
	}

	internal static void ValidatePlayer(DataRootModelPlayer player, IDataRequestContext context)
	{
	}

	internal static List<DataModelCard> ValidateGods(DataPlayer player, IDataRequestContext context, SourceData source, List<IDataEventBase> events, IGameRandom random)
	{
		return null;
	}

	private static void AddGodCard(DataPlayer player, IDataRequestContext context, SourceData source, List<IDataEventBase> events, List<DataModelCard> cards, IFragmentSummonCardConfig shardConfig)
	{
	}

	internal static void ValidateGuildShop(IDataRequestContext context)
	{
	}

	public static void ValidateGuilds(DataRootModelGuilds playerGuilds)
	{
	}
}
