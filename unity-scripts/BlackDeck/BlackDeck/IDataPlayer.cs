using System;
using System.Collections.Generic;
using BlackDeck.Data;

namespace BlackDeck;

public interface IDataPlayer
{
	bool Loaded { get; }

	IDataModelCampaign Campaign { get; }

	IDataModelTimers Timers { get; }

	IDataModelOffers Offers { get; }

	bool IsAvatarChanged { get; }

	bool IsNameChanged { get; }

	int Rank { get; }

	bool IsNewAvatar { get; }

	IReadOnlyList<string> FoundCards { get; }

	IReadOnlyList<string> NewFoundCards { get; }

	IReadOnlyList<string> ClaimRewardCards { get; }

	IReadOnlyCollection<IDataModelEquipment> Equipments { get; }

	IDataModelDecks Decks { get; }

	IReadOnlyList<IDataModelRewardDaily> DailyRewards { get; }

	int CurrentDailyRewardDay { get; }

	IReadOnlyList<IDataModelRewardActivity> ActivityRewards { get; }

	IDataModelMarket Market { get; }

	IDataModelFragmentSummon FragmentSummon { get; }

	int UnitsPoolCount { get; }

	int HeroesPoolCount { get; }

	IGameTime ServerTime { get; }

	DateTime ServerTimeWithPlayerShift { get; }

	DateTime ServerTimeUtc { get; }

	IDataModelArena Arena { get; }

	IDataModelArenaInfo ArenaInfo { get; }

	IDataModelTower Tower { get; }

	IDataRootModelMissions Missions { get; }

	IReadOnlyList<IDataModelShopPack> ShopPack { get; }

	IDataModelFuse Fuse { get; }

	IDataModelInfo Info { get; }

	int PurchasesCount { get; }

	IReadOnlyList<IDataModelLetter> Mail { get; }

	string PlayerName { get; }

	int AvatarIndex { get; }

	IReadOnlyList<int> AvailableAvatars { get; }

	bool IsBetaTest { get; }

	IDataModelAdRewards AdRewards { get; }

	IReadOnlyList<ConfigEnums.LockFeature> NeedShowWindow { get; }

	IReadOnlyDictionary<string, bool> Stages { get; }

	int GemMineLevel { get; }

	IReadOnlyList<IDataModelSparringPitSlot> PitSlots { get; }

	IDataModelGuilds Guilds { get; }

	IReadOnlyDictionary<int, bool> GuildsLevelRewards { get; }

	IDataModelGods Gods { get; }

	IDataModelCardClasses CardClasses { get; }

	IDataModelCardSkins CardSkins { get; }

	IReadOnlyDictionary<int, long> ActiveDays { get; }

	int CompletedBattlePuzzles { get; }

	bool IsStartMiniGameComplete { get; }

	int LastUnlockedBattlePuzzle { get; }

	int HistoricalDeckPower { get; }

	string SubscriptionId { get; }

	long SubscriptionRewardTime { get; }

	int ActiveTime { get; set; }

	int CardLevelCapLevel { get; }

	IDataModelTraits Traits { get; }

	IDataModelGuildBosses GuildBosses { get; }

	IDataModelGuildWars GuildWars { get; }

	IDataModelGuildFragments GuildFragments { get; }

	IDataModelGuildShop GuildShop { get; }

	IDataModelGodsDecks GodsDecks { get; }

	IDataModelOffersState OffersState { get; }

	IDataModelOffersSegments OffersSegments { get; }

	IDataModelSettings Settings { get; }

	IDataModelDungeons Dungeons { get; }

	IDataModelGuildChat GuildChat { get; }

	IDataModelIAP IAP { get; }

	IDataModelOfferwall Offerwall { get; }

	IDataModelNotifications Notifications { get; }

	IDataRootModelLiveOps RootLiveOps { get; }

	IDataModelSeeds Seeds { get; }

	TimeSpan GetTimeShift();

	TimeSpan GetCheatTimeShift();

	TimeSpan GetServerCheatTimeShift();

	TimeSpan GetTotalTimeShift();

	DateTime GetTimeWithShift(DateTime time);

	int GetResourceCount(ConfigEnums.ResourceType resourceType);

	bool HasResource(ConfigEnums.ResourceType resourceType, int count);

	IEnumerable<IDataModelCard> GetAllCards();

	List<IDataModelCard> GetAllCardsOfType(ConfigEnums.CardTypes type);

	List<IDataModelCard> GetAllCardsName(string name);

	bool IsCardInDeck(string cardId);

	IDataModelDeck GetSelectedDeckData();

	int GetTownHallLevel(ConfigEnums.FractionType fractionType);

	bool IsDungeonAlert(bool isAllFactions);

	bool IsCardInFavorites(string cardId);

	bool IsFeatureOpenContains(ConfigEnums.LockFeature feature);

	int GetStatistic(string key, int defaultValue = 0);

	bool HasCardShard(string cardId, int amount);

	bool IsNewbie();

	string GetReport();

	bool IsUnlockFeature(ConfigEnums.UnlockFeature feature);

	bool IsNewFeature(ConfigEnums.LockFeature lockFeature);
}
