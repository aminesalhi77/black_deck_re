namespace BlackDeck;

[NullableContext(1)]
public interface IDataPlayer
{

	public IReadOnlyDictionary<Int32, Int64> ActiveDays
	{
		 get { } //Length: 0
	}

	public int ActiveTime
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IReadOnlyList<IDataModelRewardActivity> ActivityRewards
	{
		 get { } //Length: 0
	}

	public IDataModelAdRewards AdRewards
	{
		 get { } //Length: 0
	}

	public IDataModelArena Arena
	{
		 get { } //Length: 0
	}

	public IDataModelArenaInfo ArenaInfo
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<Int32> AvailableAvatars
	{
		 get { } //Length: 0
	}

	public int AvatarIndex
	{
		 get { } //Length: 0
	}

	public IDataModelCampaign Campaign
	{
		 get { } //Length: 0
	}

	public IDataModelCardClasses CardClasses
	{
		 get { } //Length: 0
	}

	public int CardLevelCapLevel
	{
		 get { } //Length: 0
	}

	public IDataModelCardSkins CardSkins
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<String> ClaimRewardCards
	{
		 get { } //Length: 0
	}

	public int CompletedBattlePuzzles
	{
		 get { } //Length: 0
	}

	public int CurrentDailyRewardDay
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelRewardDaily> DailyRewards
	{
		 get { } //Length: 0
	}

	public IDataModelDecks Decks
	{
		 get { } //Length: 0
	}

	public IDataModelDungeons Dungeons
	{
		 get { } //Length: 0
	}

	public IReadOnlyCollection<IDataModelEquipment> Equipments
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<String> FoundCards
	{
		 get { } //Length: 0
	}

	public IDataModelFragmentSummon FragmentSummon
	{
		 get { } //Length: 0
	}

	public IDataModelFuse Fuse
	{
		 get { } //Length: 0
	}

	public int GemMineLevel
	{
		 get { } //Length: 0
	}

	public IDataModelGods Gods
	{
		 get { } //Length: 0
	}

	public IDataModelGodsDecks GodsDecks
	{
		 get { } //Length: 0
	}

	public IDataModelGuildBosses GuildBosses
	{
		 get { } //Length: 0
	}

	public IDataModelGuildChat GuildChat
	{
		 get { } //Length: 0
	}

	public IDataModelGuildFragments GuildFragments
	{
		 get { } //Length: 0
	}

	public IDataModelGuilds Guilds
	{
		 get { } //Length: 0
	}

	public IDataModelGuildShop GuildShop
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<Int32, Boolean> GuildsLevelRewards
	{
		 get { } //Length: 0
	}

	public IDataModelGuildWars GuildWars
	{
		 get { } //Length: 0
	}

	public int HeroesPoolCount
	{
		 get { } //Length: 0
	}

	public int HistoricalDeckPower
	{
		 get { } //Length: 0
	}

	public IDataModelIAP IAP
	{
		 get { } //Length: 0
	}

	public IDataModelInfo Info
	{
		 get { } //Length: 0
	}

	public bool IsAvatarChanged
	{
		 get { } //Length: 0
	}

	public bool IsBetaTest
	{
		 get { } //Length: 0
	}

	public bool IsNameChanged
	{
		 get { } //Length: 0
	}

	public bool IsNewAvatar
	{
		 get { } //Length: 0
	}

	public bool IsStartMiniGameComplete
	{
		 get { } //Length: 0
	}

	public int LastUnlockedBattlePuzzle
	{
		 get { } //Length: 0
	}

	public bool Loaded
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelLetter> Mail
	{
		 get { } //Length: 0
	}

	public IDataModelMarket Market
	{
		 get { } //Length: 0
	}

	public IDataRootModelMissions Missions
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<LockFeature> NeedShowWindow
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<String> NewFoundCards
	{
		 get { } //Length: 0
	}

	public IDataModelNotifications Notifications
	{
		 get { } //Length: 0
	}

	public IDataModelOffers Offers
	{
		 get { } //Length: 0
	}

	public IDataModelOffersSegments OffersSegments
	{
		 get { } //Length: 0
	}

	public IDataModelOffersState OffersState
	{
		 get { } //Length: 0
	}

	public IDataModelOfferwall Offerwall
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelSparringPitSlot> PitSlots
	{
		 get { } //Length: 0
	}

	public string PlayerName
	{
		 get { } //Length: 0
	}

	public int PurchasesCount
	{
		 get { } //Length: 0
	}

	public int Rank
	{
		 get { } //Length: 0
	}

	public IDataRootModelLiveOps RootLiveOps
	{
		 get { } //Length: 0
	}

	public IDataModelSeeds Seeds
	{
		 get { } //Length: 0
	}

	public IGameTime ServerTime
	{
		 get { } //Length: 0
	}

	public DateTime ServerTimeUtc
	{
		 get { } //Length: 0
	}

	public DateTime ServerTimeWithPlayerShift
	{
		 get { } //Length: 0
	}

	public IDataModelSettings Settings
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelShopPack> ShopPack
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<String, Boolean> Stages
	{
		 get { } //Length: 0
	}

	public string SubscriptionId
	{
		 get { } //Length: 0
	}

	public long SubscriptionRewardTime
	{
		 get { } //Length: 0
	}

	public IDataModelTimers Timers
	{
		 get { } //Length: 0
	}

	public IDataModelTower Tower
	{
		 get { } //Length: 0
	}

	public IDataModelTraits Traits
	{
		 get { } //Length: 0
	}

	public int UnitsPoolCount
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<Int32, Int64> get_ActiveDays() { }

	public int get_ActiveTime() { }

	public IReadOnlyList<IDataModelRewardActivity> get_ActivityRewards() { }

	public IDataModelAdRewards get_AdRewards() { }

	public IDataModelArena get_Arena() { }

	public IDataModelArenaInfo get_ArenaInfo() { }

	public IReadOnlyList<Int32> get_AvailableAvatars() { }

	public int get_AvatarIndex() { }

	public IDataModelCampaign get_Campaign() { }

	public IDataModelCardClasses get_CardClasses() { }

	public int get_CardLevelCapLevel() { }

	public IDataModelCardSkins get_CardSkins() { }

	public IReadOnlyList<String> get_ClaimRewardCards() { }

	public int get_CompletedBattlePuzzles() { }

	public int get_CurrentDailyRewardDay() { }

	public IReadOnlyList<IDataModelRewardDaily> get_DailyRewards() { }

	public IDataModelDecks get_Decks() { }

	public IDataModelDungeons get_Dungeons() { }

	public IReadOnlyCollection<IDataModelEquipment> get_Equipments() { }

	public IReadOnlyList<String> get_FoundCards() { }

	public IDataModelFragmentSummon get_FragmentSummon() { }

	public IDataModelFuse get_Fuse() { }

	public int get_GemMineLevel() { }

	public IDataModelGods get_Gods() { }

	public IDataModelGodsDecks get_GodsDecks() { }

	public IDataModelGuildBosses get_GuildBosses() { }

	public IDataModelGuildChat get_GuildChat() { }

	public IDataModelGuildFragments get_GuildFragments() { }

	public IDataModelGuilds get_Guilds() { }

	public IDataModelGuildShop get_GuildShop() { }

	public IReadOnlyDictionary<Int32, Boolean> get_GuildsLevelRewards() { }

	public IDataModelGuildWars get_GuildWars() { }

	public int get_HeroesPoolCount() { }

	public int get_HistoricalDeckPower() { }

	public IDataModelIAP get_IAP() { }

	public IDataModelInfo get_Info() { }

	public bool get_IsAvatarChanged() { }

	public bool get_IsBetaTest() { }

	public bool get_IsNameChanged() { }

	public bool get_IsNewAvatar() { }

	public bool get_IsStartMiniGameComplete() { }

	public int get_LastUnlockedBattlePuzzle() { }

	public bool get_Loaded() { }

	public IReadOnlyList<IDataModelLetter> get_Mail() { }

	public IDataModelMarket get_Market() { }

	public IDataRootModelMissions get_Missions() { }

	public IReadOnlyList<LockFeature> get_NeedShowWindow() { }

	public IReadOnlyList<String> get_NewFoundCards() { }

	public IDataModelNotifications get_Notifications() { }

	public IDataModelOffers get_Offers() { }

	public IDataModelOffersSegments get_OffersSegments() { }

	public IDataModelOffersState get_OffersState() { }

	public IDataModelOfferwall get_Offerwall() { }

	public IReadOnlyList<IDataModelSparringPitSlot> get_PitSlots() { }

	public string get_PlayerName() { }

	public int get_PurchasesCount() { }

	public int get_Rank() { }

	public IDataRootModelLiveOps get_RootLiveOps() { }

	public IDataModelSeeds get_Seeds() { }

	public IGameTime get_ServerTime() { }

	public DateTime get_ServerTimeUtc() { }

	public DateTime get_ServerTimeWithPlayerShift() { }

	public IDataModelSettings get_Settings() { }

	public IReadOnlyList<IDataModelShopPack> get_ShopPack() { }

	public IReadOnlyDictionary<String, Boolean> get_Stages() { }

	public string get_SubscriptionId() { }

	public long get_SubscriptionRewardTime() { }

	public IDataModelTimers get_Timers() { }

	public IDataModelTower get_Tower() { }

	public IDataModelTraits get_Traits() { }

	public int get_UnitsPoolCount() { }

	public IEnumerable<IDataModelCard> GetAllCards() { }

	public List<IDataModelCard> GetAllCardsName(string name) { }

	public List<IDataModelCard> GetAllCardsOfType(CardTypes type) { }

	public TimeSpan GetCheatTimeShift() { }

	public string GetReport() { }

	public int GetResourceCount(ResourceType resourceType) { }

	public IDataModelDeck GetSelectedDeckData() { }

	public TimeSpan GetServerCheatTimeShift() { }

	public int GetStatistic(string key, int defaultValue = 0) { }

	public TimeSpan GetTimeShift() { }

	public DateTime GetTimeWithShift(DateTime time) { }

	public TimeSpan GetTotalTimeShift() { }

	public int GetTownHallLevel(FractionType fractionType) { }

	public bool HasCardShard(string cardId, int amount) { }

	public bool HasResource(ResourceType resourceType, int count) { }

	public bool IsCardInDeck(string cardId) { }

	public bool IsCardInFavorites(string cardId) { }

	public bool IsDungeonAlert(bool isAllFactions) { }

	public bool IsFeatureOpenContains(LockFeature feature) { }

	public bool IsNewbie() { }

	public bool IsNewFeature(LockFeature lockFeature) { }

	public bool IsUnlockFeature(UnlockFeature feature) { }

	public void set_ActiveTime(int value) { }

}

