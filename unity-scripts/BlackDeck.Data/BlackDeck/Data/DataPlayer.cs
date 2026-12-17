using System;
using System.Collections.Generic;

namespace BlackDeck.Data;

public class DataPlayer : IDataPlayer
{
	private readonly IDataContext _context;

	private IReadOnlyCollection<IDataModelEquipment>? _equipments;

	private readonly Dictionary<string, Collection> _collectionsLocal;

	private readonly Dictionary<string, Collection> _collectionsRemote;

	private readonly Dictionary<string, Collection> _collectionsRuntime;

	private readonly HashSet<string> _used;

	private object? _previousInfoData;

	private object? _previousInfoCollection;

	private IReadOnlyCollection<DataModelEquipment>? _readAllEquipments;

	private IReadOnlyCollection<DataModelCard>? _readAllCards;

	bool IDataPlayer.IsAvatarChanged => false;

	bool IDataPlayer.IsNameChanged => false;

	int IDataPlayer.Rank => 0;

	bool IDataPlayer.IsNewAvatar => false;

	IReadOnlyList<string> IDataPlayer.FoundCards => null;

	IReadOnlyList<string> IDataPlayer.NewFoundCards => null;

	IReadOnlyList<string> IDataPlayer.ClaimRewardCards => null;

	IReadOnlyCollection<IDataModelEquipment> IDataPlayer.Equipments => null;

	IDataModelDecks IDataPlayer.Decks => null;

	IDataModelGodsDecks IDataPlayer.GodsDecks => null;

	IReadOnlyList<IDataModelRewardDaily> IDataPlayer.DailyRewards => null;

	int IDataPlayer.CurrentDailyRewardDay => 0;

	IReadOnlyList<IDataModelRewardActivity> IDataPlayer.ActivityRewards => null;

	IDataModelMarket IDataPlayer.Market => null;

	IDataModelFragmentSummon IDataPlayer.FragmentSummon => null;

	IDataRootModelMissions IDataPlayer.Missions => null;

	IDataModelArena IDataPlayer.Arena => null;

	IDataModelArenaInfo IDataPlayer.ArenaInfo => null;

	IReadOnlyDictionary<string, bool> IDataPlayer.Stages => null;

	int IDataPlayer.UnitsPoolCount => 0;

	int IDataPlayer.HeroesPoolCount => 0;

	IDataModelTower IDataPlayer.Tower => null;

	IDataModelGuildBosses IDataPlayer.GuildBosses => null;

	IDataModelGuildWars IDataPlayer.GuildWars => null;

	IDataModelGuildFragments IDataPlayer.GuildFragments => null;

	IDataModelGuildShop IDataPlayer.GuildShop => null;

	IDataModelSettings IDataPlayer.Settings => null;

	public bool Loaded { get; private set; }

	IDataModelCampaign IDataPlayer.Campaign => null;

	IDataModelTimers IDataPlayer.Timers => null;

	IReadOnlyList<IDataModelLetter> IDataPlayer.Mail => null;

	int IDataPlayer.GemMineLevel => 0;

	IReadOnlyList<IDataModelSparringPitSlot> IDataPlayer.PitSlots => null;

	string IDataPlayer.PlayerName => null;

	int IDataPlayer.AvatarIndex => 0;

	IReadOnlyList<int> IDataPlayer.AvailableAvatars => null;

	public bool IsBetaTest => false;

	IDataModelAdRewards IDataPlayer.AdRewards => null;

	IDataModelOffers IDataPlayer.Offers => null;

	IDataModelOffersState IDataPlayer.OffersState => null;

	IDataModelOffersSegments IDataPlayer.OffersSegments => null;

	IReadOnlyList<IDataModelShopPack> IDataPlayer.ShopPack => null;

	IDataModelInfo IDataPlayer.Info => null;

	public int ActiveTime { get; set; }

	IDataModelTraits IDataPlayer.Traits => null;

	IDataModelDungeons IDataPlayer.Dungeons => null;

	IDataModelGuildChat IDataPlayer.GuildChat => null;

	IDataModelIAP IDataPlayer.IAP => null;

	IDataModelOfferwall IDataPlayer.Offerwall => null;

	IDataModelNotifications IDataPlayer.Notifications => null;

	IDataRootModelLiveOps IDataPlayer.RootLiveOps => null;

	IDataModelSeeds IDataPlayer.Seeds => null;

	public IReadOnlyDictionary<int, long> ActiveDays => null;

	int IDataPlayer.CompletedBattlePuzzles => 0;

	bool IDataPlayer.IsStartMiniGameComplete => false;

	int IDataPlayer.LastUnlockedBattlePuzzle => 0;

	public IGameTime ServerTime => null;

	public DateTime ServerTimeWithPlayerShift => default;

	public DateTime ServerTimeUtc => default;

	int IDataPlayer.PurchasesCount => 0;

	IDataModelFuse IDataPlayer.Fuse => null;

	IReadOnlyList<ConfigEnums.LockFeature> IDataPlayer.NeedShowWindow => null;

	public int HistoricalDeckPower => 0;

	public string SubscriptionId => null;

	public long SubscriptionRewardTime => 0L;

	IDataModelGuilds IDataPlayer.Guilds => null;

	IReadOnlyDictionary<int, bool> IDataPlayer.GuildsLevelRewards => null;

	IDataModelGods IDataPlayer.Gods => null;

	IDataModelCardClasses IDataPlayer.CardClasses => null;

	IDataModelCardSkins IDataPlayer.CardSkins => null;

	public int CardLevelCapLevel => 0;

	internal DataRootModelInfo ReadInfo => null;

	internal DataRootModelMain ReadMain => null;

	internal DataRootModelRewards ReadRewards => null;

	internal DataRootModelMissions ReadMissions => null;

	internal DataRootModelLiveOps ReadLiveOps => null;

	internal DataRootModelOffers ReadOffers => null;

	internal DataRootModelOffersState ReadOffersState => null;

	internal DataRootModelOffersSegments ReadOffersSegments => null;

	internal DataRootModelArena ReadArena => null;

	internal DataRootModelArenaInfo ReadArenaInfo => null;

	internal List<DataModelArenaLog> ReadArenaDefend => null;

	internal DataRootModelCards ReadCards => null;

	internal DataRootModelCards ReadCards0 => null;

	internal DataRootModelCards ReadCards1 => null;

	internal DataRootModelCards ReadCards2 => null;

	internal DataRootModelCards ReadCards3 => null;

	internal DataRootModelEquipments ReadEquipments => null;

	internal DataRootModelEquipments ReadEquipments0 => null;

	internal DataRootModelEquipments ReadEquipments1 => null;

	internal DataRootModelEquipments ReadEquipments2 => null;

	internal DataRootModelEquipments ReadEquipments3 => null;

	internal DataRootModelCardClasses ReadCardClasses => null;

	internal DataRootModelTraits ReadTraits => null;

	internal DataRootModelResources ReadResources => null;

	internal DataRootModelStatistics ReadStatistics => null;

	internal DataRootModelTownHall ReadTownHall => null;

	internal DataRootModelActivityRewards ReadActivityRewards => null;

	internal DataRootModelTimers ReadTimers => null;

	internal DataRootModelMarket ReadMarket => null;

	internal DataRootModelFragmentSummon ReadFragmentSummon => null;

	internal DataRootModelFuse ReadFuse => null;

	internal DataRootModelMail ReadMail => null;

	internal DataRootModelTower ReadTower => null;

	internal DataRootModelShop ReadShop => null;

	internal DataRootModelSparringPit ReadSparringPit => null;

	internal DataRootModelGemMine ReadGemMine => null;

	internal DataRootModelDeckInfo ReadDeckInfo => null;

	internal DataRootModelBattlePuzzle ReadBattlePuzzle => null;

	internal DataRootModelPlayer ReadPlayer => null;

	internal DataRootModelFeature ReadFeature => null;

	internal DataRootModelGods ReadGods => null;

	internal DataRootModelGodsDecks ReadGodsDecks => null;

	internal DataRootModelTutorial ReadTutorial => null;

	internal DataRootModelSubscription ReadSubscription => null;

	internal DataRootModelBaseDecks ReadBaseDecks => null;

	internal DataRootModelGuilds ReadGuilds => null;

	internal DataRootModelGuildBosses ReadGuildBosses => null;

	internal DataRootModelGuildWars ReadGuildWars => null;

	internal DataRootModelGuildFragments ReadGuildFragments => null;

	internal DataRootModelGuildShop ReadGuildShop => null;

	internal DataRootModelGuildChat ReadGuildChat => null;

	internal DataRootModelCampaign ReadCampaign => null;

	internal DataRootModelDungeons ReadDungeons => null;

	internal DataRootModelCardSkins ReadCardSkins => null;

	internal DataRootModelSettings ReadSettings => null;

	internal DataRootModelNotifications ReadNotifications => null;

	internal DataRootModelIAP ReadIAP => null;

	internal DataRootModelOfferwall ReadOfferwall => null;

	internal DataRootModelSeeds ReadSeeds => null;

	internal DataRootModelInfo Info => null;

	internal DataRootModelMain Main => null;

	internal DataRootModelRewards Rewards => null;

	internal DataRootModelMissions Missions => null;

	internal DataRootModelLiveOps LiveOps => null;

	internal DataRootModelOffers Offers => null;

	internal DataRootModelOffersState OffersState => null;

	internal DataRootModelOffersSegments OffersSegments => null;

	internal DataRootModelArena RootModelArena => null;

	internal DataRootModelArenaInfo RootModelArenaInfo => null;

	internal List<DataModelArenaLog> ArenaDefend => null;

	internal DataRootModelCards Cards => null;

	internal DataRootModelCards Cards0 => null;

	internal DataRootModelCards Cards1 => null;

	internal DataRootModelCards Cards2 => null;

	internal DataRootModelCards Cards3 => null;

	internal DataRootModelEquipments Equipments => null;

	internal DataRootModelEquipments Equipments0 => null;

	internal DataRootModelEquipments Equipments1 => null;

	internal DataRootModelEquipments Equipments2 => null;

	internal DataRootModelEquipments Equipments3 => null;

	internal DataRootModelCardClasses CardClasses => null;

	internal DataRootModelTraits Traits => null;

	internal DataRootModelResources Resources => null;

	internal DataRootModelStatistics Statistics => null;

	internal DataRootModelTownHall TownHall => null;

	internal DataRootModelActivityRewards ActivityRewards => null;

	internal DataRootModelTimers Timers => null;

	internal DataRootModelMarket Market => null;

	internal DataRootModelFragmentSummon FragmentSummon => null;

	internal DataRootModelFuse Fuse => null;

	internal DataRootModelMail Mail => null;

	internal DataRootModelTower Tower => null;

	internal DataRootModelShop Shop => null;

	internal DataRootModelSparringPit SparringPit => null;

	internal DataRootModelGemMine GemMine => null;

	internal DataRootModelDeckInfo DeckInfo => null;

	internal DataRootModelBattlePuzzle BattlePuzzle => null;

	internal DataRootModelPlayer Player => null;

	internal DataRootModelFeature Feature => null;

	internal DataRootModelGods Gods => null;

	internal DataRootModelGodsDecks GodsDecks => null;

	internal DataRootModelTutorial Tutorial => null;

	internal DataRootModelSubscription Subscription => null;

	internal DataRootModelBaseDecks BaseDecks => null;

	internal DataRootModelGuilds Guilds => null;

	internal DataRootModelGuildBosses GuildBosses => null;

	internal DataRootModelGuildWars GuildWars => null;

	internal DataRootModelGuildFragments GuildFragments => null;

	internal DataRootModelGuildShop GuildShop => null;

	internal DataRootModelGuildChat GuildChat => null;

	internal DataRootModelCampaign Campaign => null;

	internal DataRootModelDungeons Dungeons => null;

	internal DataRootModelCardSkins CardSkins => null;

	internal DataRootModelSettings Settings => null;

	internal DataRootModelNotifications Notifications => null;

	internal DataRootModelIAP IAP => null;

	internal DataRootModelOfferwall Offerwall => null;

	internal DataRootModelSeeds Seeds => null;

	internal IReadOnlyCollection<DataModelEquipment> ReadAllEquipments => null;

	internal IList<DataModelEquipment> AllEquipments => null;

	internal IReadOnlyCollection<DataModelCard> ReadAllCards => null;

	internal IList<DataModelCard> ReadAllGodsCards => null;

	internal IList<DataModelCard> AllCards => null;

	public DataPlayer(IDataContext context)
	{
	}

	public DataPlayer()
	{
	}

	public void SetLoaded()
	{
	}

	public bool IsDungeonAlert(bool isAllFactions)
	{
		return false;
	}

	public int GetStatistic(string key, int defaultValue = 0)
	{
		return 0;
	}

	public void AddActiveDay(int index, long serverTime, int activeDaysHistoryLength)
	{
	}

	internal void SetStatistic(string statistic, int value, bool executeSegmentsActions = true)
	{
	}

	internal void IncrementStatistic(string statistic, int value = 1, bool executeSegmentsActions = true)
	{
	}

	public TimeSpan GetTimeShift()
	{
		return default;
	}

	public DateTime GetTimeWithShift(DateTime time)
	{
		return default;
	}

	public TimeSpan GetCheatTimeShift()
	{
		return default;
	}

	public TimeSpan GetServerCheatTimeShift()
	{
		return default;
	}

	public void UpdateServerCheatTimeShift(TimeSpan timeShift)
	{
	}

	public TimeSpan GetTotalTimeShift()
	{
		return default;
	}

	public void AddCheatTimeShift(TimeSpan addSpan)
	{
	}

	public bool IsFeatureOpenContains(ConfigEnums.LockFeature feature)
	{
		return false;
	}

	public bool IsCardInFavorites(string cardId)
	{
		return false;
	}

	public bool IsNewbie()
	{
		return false;
	}

	public bool IsNewFeature(ConfigEnums.LockFeature lockFeature)
	{
		return false;
	}

	public bool IsUnlockFeature(ConfigEnums.UnlockFeature feature)
	{
		return false;
	}

	internal void SetFeatureUnlockState(ConfigEnums.UnlockFeature feature, bool isUnLock)
	{
	}

	public string GetReport()
	{
		return null;
	}

	internal void ClearUsed()
	{
	}

	internal void UsedCheckCardsAndEquipments()
	{
	}

	internal bool IsUsed(string collectionId)
	{
		return false;
	}

	internal void SetUsed(string collectionId)
	{
	}

	private T GetData<T>(string collectionId, bool track) where T : class
	{
		return null;
	}

	public void SetCollection(CollectionType type, Collection collection, string source)
	{
	}

	public IReadOnlyDictionary<string, Collection> GetCollections(CollectionType type)
	{
		return null;
	}

	public Collection GetCollection(CollectionType type, string group)
	{
		return null;
	}

	public int GetTownHallLevel(ConfigEnums.FractionType fractionType)
	{
		return 0;
	}

	public int GetResourceCount(ConfigEnums.ResourceType resourceType)
	{
		return 0;
	}

	public bool HasResource(ConfigEnums.ResourceType resourceType, int count)
	{
		return false;
	}

	public void SetResourceCount(ConfigEnums.ResourceType resourceType, int count, List<IDataEventBase> events)
	{
	}

	public void AddResource(ConfigEnums.ResourceType resourceType, int amount, List<IDataEventBase> events)
	{
	}

	public bool TrySpendResource(ConfigEnums.ResourceType resourceType, int amount, SourceData source, List<IDataEventBase> analytics)
	{
		return false;
	}

	internal bool TrySpendResource(string softCurrency, int amount, SourceData spendSource, List<IDataEventBase> events)
	{
		return false;
	}

	public int AddCardShard(string cardId, int amount)
	{
		return 0;
	}

	public bool HasCardShard(string cardId, int amount)
	{
		return false;
	}

	public bool TrySpendCardShard(string cardId, int amount)
	{
		return false;
	}

	internal List<DataModelCard> AddCard(string cardConfigId, int amount)
	{
		return null;
	}

	internal List<DataModelCard> AddGodCard(string cardConfigId)
	{
		return null;
	}

	internal string GetCardUnicId(bool temp, string configId)
	{
		return null;
	}

	internal ulong GetEquipmentUnicId()
	{
		return 0uL;
	}

	internal ulong GetLetterUnicId()
	{
		return 0uL;
	}

	internal void RemoveCard(DataModelCard card)
	{
	}

	internal bool RemoveCardInDecks(DataModelCard card)
	{
		return false;
	}

	internal void AddEquipment(DataModelEquipment equipment)
	{
	}

	internal void RemoveEquipment(DataModelEquipment equipment)
	{
	}

	internal DataModelEquipment? GetEquipment(ulong equipmentId)
	{
		return null;
	}

	public IEnumerable<IDataModelCard> GetAllCards()
	{
		return null;
	}

	internal DataModelCard GetCard(string cardId)
	{
		return null;
	}

	public List<IDataModelCard> GetAllCardsOfType(ConfigEnums.CardTypes type)
	{
		return null;
	}

	public List<IDataModelCard> GetAllCardsName(string name)
	{
		return null;
	}

	public bool IsCardInDeck(string cardId)
	{
		return false;
	}

	public IDataModelDeck GetSelectedDeckData()
	{
		return null;
	}

	public void Reset()
	{
	}

	public void ResetLocalData()
	{
	}
}
