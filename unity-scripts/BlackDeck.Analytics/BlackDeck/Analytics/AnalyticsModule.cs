using System;
using System.Collections.Generic;
using BlackDeck.Data;
using BlackDeck.UI;
using Newtonsoft.Json.Linq;
using Sentry;

namespace BlackDeck.Analytics;

internal class AnalyticsModule : IAnalytics, IModuleInitialize, IModule, IModuleDestroy, IDataAnalytics
{
	private enum LoginType
	{
		None = 0,
		GC = 1,
		GPG = 2,
		FB = 3,
		DeviceID = 4
	}

	private static readonly Dictionary<string, object> EventData;

	private static readonly Dictionary<string, object> ExtraEventData;

	private static readonly List<IAnalyticService> AnalyticServices;

	private IFeatureBattle _featureBattle;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureDecks _featureDecks;

	private IFeatureEquipmentCollection _featureEquipmentCollection;

	private IFeatureFoil _featureFoil;

	private IFeatureLevelUpEquipment _featureLevelUpEquipment;

	private IFeatureCampaign _featureCampaign;

	private IFeatureDungeons _featureDungeons;

	private IFeatureMiniGames _featureMiniGames;

	private IFeatureLiveOps _featureLiveOps;

	private IFeatureAdRewards _featureAdRewards;

	private IFeatureApplication _featureApplication;

	private IFeaturePreBattleWindows _featurePreBattleWindows;

	private IFeatureArena _featureArena;

	private IFeatureTimer _featureTimer;

	private IFeatureGuilds _featureGuilds;

	private IXPBoostFeature _xpBoostFeature;

	private IFeatureSubscribe _featureSubscribe;

	private IFeatureCardLevelUp _featureCardLevelUp;

	private IFeatureMoneyBox _featureMoneyBox;

	private IFeatureGuildBoss _featureGuildBoss;

	private IFeatureBattlePass _featureBattlePass;

	private IFeatureOffers _featureOffers;

	private IFeatureIAP _featureIAP;

	private IFeatureGuildWar _featureGuildWar;

	private IFeatureTower _featureTower;

	private IFeatureGods _featureGods;

	private IFeatureGodsDecks _featureGodsDecks;

	private IFeatureFastSacrifice _featureFastSacrifice;

	private IFeatureSentry _featureSentry;

	private IFeatureCardSkins _featureCardSkins;

	private IFeatureSettings _featureSettings;

	private IFeatureResources _featureResources;

	private IFeatureCardsStats _featureCardsStats;

	private static LoginType _oldLogin;

	private static LoginType _currentLogin;

	private readonly Dictionary<ConfigEnums.RarityType, string> _rarityTypeCache;

	private readonly Dictionary<ConfigEnums.AbilityStatsType, string> _abilityStatsTypeCache;

	private static readonly ILogger ErrorLogger;

	private static string GetLeagueInfo => null;

	public string GameHash { get; private set; }

	public bool Initialized => false;

	public int CountUsualSteps => 0;

	public int CountStepsAutoPlay => 0;

	public int Order => 0;

	public void OnInitialize()
	{
	}

	private void ModulesInitialized()
	{
	}

	public void OnDestroy()
	{
	}

	public void ShopPackPurchase(IDataEventShopPackPurchase dataEvent)
	{
	}

	private void OnMixSouls(ConfigEnums.ResourceType resourceType, int amount)
	{
	}

	private void OnCardAbilityUpgraded(IDataEventCardAbilityUpgraded dataEventCardAbilityUpgraded)
	{
	}

	private void OnLevelUpEquipmentChanged(IDataLevelUpEquipmentChanged dataLevelUpEquipment)
	{
	}

	private void OnEquipUnEquipEquipmentChanged(IReadOnlyList<IDataModelEquipment> equipEquipment, IReadOnlyList<IDataModelEquipment> unEquipEquipment, string cardId, bool isDestroy, ConfigEnums.EquipUnEquipEquipmentEventSource source)
	{
	}

	private void CraftSoulstone(ConfigEnums.ResourceType resourceType, int amount)
	{
	}

	private void SkillsUpgrade(IDataEventCardAbilityUpgraded dataEventCardAbilityUpgraded)
	{
	}

	private void EquipmentLevelUp(IDataLevelUpEquipmentChanged dataLevelUpEquipment, EUpgradeOption type)
	{
	}

	private void EquipCard(IDataModelEquipment equipEquipment, IDeckCard card, ConfigEnums.EquipUnEquipEquipmentEventSource eventSource)
	{
	}

	private void UnEquipCard(IDataModelEquipment equipEquipment, IDeckCard card, bool isDestroy, ConfigEnums.EquipUnEquipEquipmentEventSource eventSource)
	{
	}

	private JObject GetEquipmentStats(IDataModelEquipment equipEquipment)
	{
		return null;
	}

	public void EquipmentDrop(IDataModelEquipment equipEquipment, SourceData source)
	{
	}

	private void OnCardAscension(IDataEventCardAscension dataEventCardAscension)
	{
	}

	private void OnCardLevelUp(IDataEventCardLevelUp dataEventCardLevelUp)
	{
	}

	private void OnCardEvolve(IDataEventCardEvolve eventCardEvolve)
	{
	}

	private void OnCardConvert(IDataEventCardConvert eventCardConvert)
	{
	}

	private void OnCardFuse(IEventBase eventBase)
	{
	}

	private void CardAscention(string cardNew, IDeckCard oldCard)
	{
	}

	private List<IDataAnalyticsEventCustom> GetAnalyticsDate(ref List<IDataAnalyticsEventCustom> events)
	{
		return null;
	}

	private double GetPlayerSelectedDeckPowerDouble()
	{
		return 0.0;
	}

	private int GetPlayerSelectedDeckPowerInt()
	{
		return 0;
	}

	private static bool IsBattleItemAnalyticsResource(AnalyticsCurrency inCurrency)
	{
		return false;
	}

	private static void SoftIncome(ref IDataAnalyticsEventCustom analyticsEvent)
	{
	}

	private static void HardIncome(ref IDataAnalyticsEventCustom analyticsEvent)
	{
	}

	private static void SoftOutcome(ref IDataAnalyticsEventCustom analyticsEvent)
	{
	}

	private static void HardOutcome(ref IDataAnalyticsEventCustom analyticsEvent)
	{
	}

	public void EventStart(string eventName, float aiLevel, double levelShift)
	{
	}

	public void EventWin(string eventName, float aiLevel, double levelShift)
	{
	}

	public void EventExit(string eventName, float aiLevel, double levelShift, string exitReason)
	{
	}

	private Dictionary<string, object> CreateDungeonEventExtra2Data(string eventName, float aiLevel, BattleEventType battleEventType, out int battle)
	{
		battle = default;
		return null;
	}

	public void AvatarChangeTap(int oldAvatarIndex, int newAvatarIndex)
	{
	}

	public void TapUI(string name)
	{
	}

	public void TapUI(string name, Dictionary<string, object> data)
	{
	}

	public void EquipmentSold(int amoutCoins, List<IDataModelEquipment> dataEquipments)
	{
	}

	public void SummonmenuTap(string summonId)
	{
	}

	public void SummonSkipTap(int shown, int skipped)
	{
	}

	public void Summon(string summonType, int summonCounter, IReadOnlyDictionary<string, int> summonIndexHistory, IReadOnlyList<ISummonItem> summonedItems, string error)
	{
	}

	public void BundlesRequested()
	{
	}

	public void BundlesDownloaded(int group, string bundle)
	{
	}

	public void SettingsTapCustomEvent()
	{
	}

	public void SettingsSoundsCustomEvent(bool isEnable)
	{
	}

	public void SettingsMusicCustomEvent(bool isEnable)
	{
	}

	public void SettingsHapticCustomEvent(bool isEnable)
	{
	}

	public void SettingsNotificationCustomEvent(bool isEnable)
	{
	}

	public void ConsecutiveDays()
	{
	}

	private void DeckChange(string deckId, bool isActive, DeckCardEquipUnEquip state, string cardId, string prevDeckPower)
	{
	}

	public void LogStageStart(float aiLevel)
	{
	}

	public void LogStageWin(int revivesCount, float aiLevel, int stars)
	{
	}

	public void LogStageExit(int revivesCount, float aiLevel, string exitReason)
	{
	}

	private Dictionary<string, object> CreateStageEventExtra2Data(float aiLevel, out int level, out int stage, out int episode, out int difficulty, out int fullLevelNum)
	{
		level = default;
		stage = default;
		episode = default;
		difficulty = default;
		fullLevelNum = default;
		return null;
	}

	public void LogCardSlotPurchased(int amount)
	{
	}

	public void LogStaminaFinished()
	{
	}

	public void MarketSlotUnlock(int number)
	{
	}

	public void MarketPurchase(ConfigEnums.ResourceType spendResource, int spendAmount, IDataModelItem buyItems)
	{
	}

	public void MarketRefresh(int secTimer, bool isBuy)
	{
	}

	public void GemsPurchase(int priceInGems, string packId)
	{
	}

	public void GemMineUpgrade(int level)
	{
	}

	public void Fusion(IDataFuseEvent dataFuseEvent)
	{
	}

	public void HeroSuicide(int playerTurns, int autoPlayTurns, BigNumber deckPower, BigNumber deckPowerEnemy, int duration)
	{
	}

	public void XpBoostTurn(bool isEnable)
	{
	}

	public void SkipBattle(int count)
	{
	}

	public void OnLogout(ConfigEnums.LoginSourceType source, IAuthProvider provider)
	{
	}

	public void OnLogin(ConfigEnums.LoginSourceType source, IAuthProvider provider, bool created)
	{
	}

	public void LogCardEvolved(IDeckCard card)
	{
	}

	public void LogCardLevelUp(IDeckCard card, string source)
	{
	}

	public void LogCardSacrificed(IDeckCard card, string target)
	{
	}

	private void CardCollect(IDeckCard card, string source)
	{
	}

	public void ArenaDefenseResult(IDataModelArenaLog data, string listId)
	{
	}

	public void ArenaStart(string listId, bool isEnemyTurn = false)
	{
	}

	public void ArenaWin(string listId, bool isEnemyTurn = false, int cupsDelta = 0)
	{
	}

	public void ArenaExit(string exitReason, string listId, bool isEnemyTurn = false, int cupsDelta = 0)
	{
	}

	private Dictionary<string, object> CreateArenaEventExtra2Data(string listId, bool isEnemyTurn)
	{
		return null;
	}

	public void LeagueChanged()
	{
	}

	public void ArenaRefresh(int isAutoRefresh, int league, IReadOnlyList<IDataModelArenaPlayer> enemies, string listId, string refreshType)
	{
	}

	private void CollectionEquipmentStats(IReadOnlyList<IDeckCard> collectionCards, string eventName)
	{
	}

	private void EquipmentStats(IReadOnlyCollection<IDataModelEquipment> equipments, string eventName)
	{
	}

	private void DecksStats()
	{
	}

	private Dictionary<string, object> GetDeckStats(List<string> deckIds, ref int notEmptyDecksCount)
	{
		return null;
	}

	private JObject GetEquipmentStats(IReadOnlyList<IDeckCard> collectionCards, ref int cardsWithEquipmentCount)
	{
		return null;
	}

	private JObject GetCardsCollectionParameters(IReadOnlyList<IDataModelArenaPlayer> enemies)
	{
		return null;
	}

	private JObject GetArenaPlayerData(IDataModelArenaPlayer arenaPlayer)
	{
		return null;
	}

	public void UpgradeFactionStrength(int level, ConfigEnums.FractionType fractionType)
	{
	}

	public void DailyRewardClaimed(int day)
	{
	}

	public void ClaimReward(int id, string type)
	{
	}

	private JObject GetMarketSlotCollection(IReadOnlyList<IDataModelMarketSlot> slots)
	{
		return null;
	}

	private JObject GetLootCollectionsParams(IReadOnlyList<IDataModelItem> loots)
	{
		return null;
	}

	public void ClaimActivityReward(int index)
	{
	}

	public void ClaimMissionReward(IConfigMission configMission, IReadOnlyList<IDataModelItem> loot, bool isRewardFromAd)
	{
	}

	public void MissionCompleted(IConfigMission configMission)
	{
	}

	public void ShowPopup(string type, Dictionary<string, object> data)
	{
	}

	public void ShowScreen(ICleanNameProvider window, IReadOnlyList<ICleanNameProvider> openedWindows)
	{
	}

	public void ScreenClose(ICleanNameProvider window, int windowLiveTimeSeconds)
	{
	}

	public void OnScreenClosed(IReadOnlyList<ICleanNameProvider> openedWindows)
	{
	}

	public void PopUpAction(ICleanNameProvider window, string popUpAction)
	{
	}

	public void PopUpAction(string windowName, string popUpAction)
	{
	}

	public void PopUpAction(string windowName, KeyValuePair<string, string> arg)
	{
	}

	public void CheatDetected(AntiCheatState antiCheatState, string reason)
	{
	}

	public void TrackLoaded()
	{
	}

	public void UserSegmentChange(IReadOnlyList<string> segments)
	{
	}

	public void CurrentSegment(string current)
	{
	}

	private JObject GetOpenedWindowParams(IReadOnlyList<ICleanNameProvider> openedWindows)
	{
		return null;
	}

	public void PopupAttackTypes(bool isBattle)
	{
	}

	public void PopupUnequip(bool isSolo)
	{
	}

	public void PopupSacrificeUnequip()
	{
	}

	public void PopupChapter()
	{
	}

	public void InitiatePayment(decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, string placement, string storeId = null)
	{
	}

	public void RealPayment(string paymentId, decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, IapTransaction? transaction, string storeId = null)
	{
	}

	public void ValidatePayment(string paymentId, decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, IapTransaction? transaction, string storeId = null)
	{
	}

	public void ApplyPaymentItems(string paymentId, decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, IapTransaction? transaction, string storeId = null)
	{
	}

	public void ConsumePayment(string paymentId, decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, IapTransaction? transaction, string storeId = null)
	{
	}

	public void FailedPayment(string paymentId, decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, string error, string message = null, string? storeId = null)
	{
	}

	public void LogMissinSkip(string missionName, int difficulty)
	{
	}

	private static string GetOrderId(string receipt)
	{
		return null;
	}

	public void RankUp(int level)
	{
	}

	public void TutorialStart()
	{
	}

	public void TutorialCompleteMain()
	{
	}

	public void TutorialStartStage(int stage, string tutorialId)
	{
	}

	public void TutorialCompleteStage(int stage, string tutorialId)
	{
	}

	public void TutorialStartStep(int stage, int step, string tutorialId)
	{
	}

	public void TutorialCompleteStep(int stage, int step, string tutorialId)
	{
	}

	[Obsolete("This method is obsolete. Use the TutorialStartStep/TutorialCompleteStep instead.")]
	public void TutorialStep(int stage, string tutorialId)
	{
	}

	public void LogUITap(string ui)
	{
	}

	private void EventLoose()
	{
	}

	private static string GetMaxStage(int lvl)
	{
		return null;
	}

	public void CurrencyMovement(IDataAnalyticsEventCustom value, string id)
	{
	}

	private void UpdatePlayerProgressTracking()
	{
	}

	public void GenerageGameHash()
	{
	}

	public void Click(string name)
	{
	}

	private string GerenateGameHash()
	{
		return null;
	}

	private string GerenateCurrencyMoveHash(string source)
	{
		return null;
	}

	private JObject GetCardsCollectionParameters(IReadOnlyList<IDeckCard> collection, bool isAddSkills = false, bool isAddEquipment = false)
	{
		return null;
	}

	public JObject GetCardStats(IDeckCard card, bool isAddSkills = false, bool isAddEquipment = false)
	{
		return null;
	}

	private int GetCardSetCount(IDeckCard card)
	{
		return 0;
	}

	private JObject GetCardSkillsObject(IDeckCard card)
	{
		return null;
	}

	private JObject GetEquipmentsObject(IDeckCard card)
	{
		return null;
	}

	private JObject GetEmptyEquipmentSlot(IDeckCard card, EquipmentSlot slot)
	{
		return null;
	}

	private JObject GetEquipmentObject(IDataModelEquipment equipment)
	{
		return null;
	}

	private JObject GetEquipmentStatsObject(IReadOnlyList<IDataModelEquipmentAttribute> equipmentAttributes)
	{
		return null;
	}

	public void SendBattleLog(ConfigEnums.GameMode mode, string placeId, string levelId, BattleResult battleResult, Dictionary<string, object> battleLog)
	{
	}

	public void SendBattleInfo(Dictionary<string, object> battleInfo)
	{
	}

	public void CollectionLimitReached(bool isOverflowUnitsSlots, bool isOverflowHeroSlots)
	{
	}

	private int FindCardsInLettersByType(ConfigEnums.GameItemType cardType)
	{
		return 0;
	}

	private void LogCollectionLimitReached(ConfigEnums.CardTypes cardType, int totalCardsCount, int poolCardsCount)
	{
	}

	public void SetPlayerId(string playerId)
	{
	}

	public void AutoPlayPower(bool autoPlayEnable)
	{
	}

	public void AutoPlayMode(int speed)
	{
	}

	private void CheckStaminaIsFinished()
	{
	}

	private void CheckAddedCards(List<IDataAnalyticsEventCustom> events)
	{
	}

	private void LogSummon(List<IDeckCard> cards, string source)
	{
	}

	private void CheckDeckChanged(List<IDataAnalyticsEventCustom> events)
	{
	}

	public void LiveopsEnd(List<ISummonLiveOpsAnalytics> analyticsList)
	{
	}

	public void ShardsIncome(IFragmentSummonLoot loot, SourceData source)
	{
	}

	public void ShardsOutcome(IFragmentSummonLoot loot, SourceData source)
	{
	}

	public void MailNew(IDataModelLetter mail, SourceData source)
	{
	}

	public void MailRead(IDataModelLetter mail, SourceData source)
	{
	}

	public void MailClaim(IDataModelLetter mail, SourceData source)
	{
	}

	public void AvailableMails()
	{
	}

	private string GetMailId(IDataModelLetter mail)
	{
		return null;
	}

	private Dictionary<string, object> GetMailExtraData(IDataModelLetter mail, SourceData source)
	{
		return null;
	}

	public void LiveOpsGetPoints(int count, string id)
	{
	}

	public void LiveOpsNewTier(int tier, string id)
	{
	}

	public void LiveOpsGetLoot(string id, int tier, List<IDataModelItem> loot)
	{
	}

	public void RateUsShow()
	{
	}

	public void EquipmentOfferPick(ConfigEnums.FractionType fractionType, EquipmentAttributeType attributeType)
	{
	}

	public void SkipBattleStart(int countFights, bool continueMaxLvl, bool continueLose, bool useGems, IReadOnlyList<int> ranks)
	{
	}

	public void SkipBattleEnd(int countFights, int factFights, int staminaUsed)
	{
	}

	public void GoldenPassActivation()
	{
	}

	public void GoldenPassCheck(bool isSubscribed, bool isExpired, bool isCancelled, bool isFreeTrial, bool isAutoRenewing)
	{
	}

	public void CardMissed(List<IDataModelItem> lostCards)
	{
	}

	private void CheckDropEquipment(List<IDataAnalyticsEventCustom> events)
	{
	}

	private void CheckIsFragmentSummon(List<IDataAnalyticsEventCustom> events)
	{
	}

	public bool ProcessDataLogicAnalytics(List<IDataAnalyticsEventCustom> events)
	{
		return false;
	}

	public void AutoEquipDeck(string deckId, ConfigEnums.DeckType deckType, IReadOnlyList<IDeckCard> cardsBefore, IReadOnlyList<IDeckCard> cardsAfter)
	{
	}

	public void UndoAutoEquipDeck(string deckId, ConfigEnums.DeckType deckType, IReadOnlyList<IDeckCard> cardsBefore, IReadOnlyList<IDeckCard> cardsAfter)
	{
	}

	private Dictionary<string, object> GetAutoEquipDeckExtra1(IReadOnlyList<IDeckCard> cards)
	{
		return null;
	}

	private Dictionary<string, object> GetAutoEquipDeckExtra2(string deckId, ConfigEnums.DeckType deckType, IReadOnlyList<IDeckCard> cardsBefore, IReadOnlyList<IDeckCard> cardsAfter)
	{
		return null;
	}

	private string GetDeckType(ConfigEnums.DeckType deckType)
	{
		return null;
	}

	public void AutoEquipCard(IDeckCard card, double powerBefore, ConfigEnums.EquipUnEquipEquipmentEventSource eventSource)
	{
	}

	public void UndoAutoEquip(IDeckCard card, double powerBefore, ConfigEnums.EquipUnEquipEquipmentEventSource eventSource)
	{
	}

	private Dictionary<string, object> GetAutoEquipExtra2(IDeckCard card, double powerBefore, ConfigEnums.EquipUnEquipEquipmentEventSource eventSource)
	{
		return null;
	}

	public void PlayerNameChanged(string oldName, string newName)
	{
	}

	public void CardFoil(IDataModelCard cardModel, bool isMigration, string source, int foilCardsCount)
	{
	}

	public void EventWindowOpen(string eventId, ConfigEnums.LiveOpsEventType eventType)
	{
	}

	public void EventsStatusInfo(string eventId)
	{
	}

	public void EventsTap()
	{
	}

	public void EventParticipationWarning(string eventId, LiveOpsLockStatus lockStatus)
	{
	}

	public void EventPointsIncome(string eventId, int pointsCount, SourceData source)
	{
	}

	public void MinigameUnlocked()
	{
	}

	public void TapOnMinigame()
	{
	}

	public void MinigameStart(MiniGameMode mode)
	{
	}

	public void MinigameWin(IMinigameLogs minigameLogs)
	{
	}

	public void MinigameFail(IMinigameLogs minigameLogs)
	{
	}

	public void MinigameFailTap(bool isReplay)
	{
	}

	public void MinigameExit(IMinigameLogs minigameLogs)
	{
	}

	private int GetMigigamePuzzleStars()
	{
		return 0;
	}

	public void LeaderboardRefresh(string eventId, int position)
	{
	}

	public void ClaimTournamentReward(string eventId, IReadOnlyList<IDataModelItem> loot)
	{
	}

	public void TournamentFinished(string eventId, int position, int points)
	{
	}

	private JObject CreateEventsInfo()
	{
		return null;
	}

	public void InterstitialOffer(string place)
	{
	}

	public void ClaimRewardedVideoLoot(IReadOnlyList<IDataModelItem> rewards, string lootTag)
	{
	}

	private JObject CreateRewardedVideoLootInfo(IReadOnlyList<IDataModelItem> rewards)
	{
		return null;
	}

	private List<IDataModelItem> UnpackLootPackage(IReadOnlyList<IDataModelItem> loot)
	{
		return null;
	}

	public void ClaimRewardedVideoStamina(int refillAmount)
	{
	}

	public void RewardedVideoAvailableBattleFinished(string placement, string lootTag)
	{
	}

	public void RewardedVideoAvailablePreBattle()
	{
	}

	public void RewardedVideoAvailableSummon(bool isResultSummon)
	{
	}

	public void RewardedVideoAvailebleClaimQuestLoot()
	{
	}

	public void RewardedVideoAvailableRedeal()
	{
	}

	public void RewardedVideoAvailable(string placement)
	{
	}

	private void RewardedOffer(string place)
	{
	}

	public void ClaimArenaDailyMilestoneReward(int lostBattles, int milestoneTire, bool isAutoCollect)
	{
	}

	public void ArenaSeasonComplete(DataTypes.Leagues oldLeague, DataTypes.Leagues newLeague, int oldCups, int newCups, bool isChest, string leagueSeasonChestId, int position)
	{
	}

	public void ArenaSeasonStarted(DataTypes.Leagues league, int cups, string leagueSeasonChestId)
	{
	}

	public void ArenaChestClaim(DataTypes.Leagues league, IReadOnlyList<IDataModelItem> loot, bool isAutoClaim, int crystalLeagueRewardPosition)
	{
	}

	public void LogPushNotificationReceived(string data)
	{
	}

	public void LogPushNotificationSend(string data)
	{
	}

	public void LogPushNotificationOpen(string data)
	{
	}

	public void TimerAcceleration(IDataEventTimeReduced data)
	{
	}

	public void BattleChangedXpCard(IDeckCard card, string source, int gainedCardExp, bool isBattleWin)
	{
	}

	public void BrewChangedXpCard(IDeckCard card, int gainedCardExp, IReadOnlyDictionary<ConfigEnums.ResourceType, (int count, int exp)> resourceSpendDict)
	{
	}

	public void CardChangedXpCard(IDeckCard card, int gainedCardExp, IReadOnlyDictionary<IDeckCard, int> cardSpendDict)
	{
	}

	public void PitLevelUpAvailable(IDeckCard card, int expDiff, int currentExp, int slotIndex, int slotLevel, int timeToLevelUp)
	{
	}

	public void PitSlotUpgrade(int slotId, int level)
	{
	}

	public void PitCardEquipUnequip(IDeckCard card, int slotIndex, int slotLevel, int timeToLevelUp, bool isEquip, int timeFromPrevious)
	{
	}

	public void PitChangedXpCard(IDeckCard card, int gainedCardExp, int slotIndex, int slotLevel, int timeToLevelUp, int timeFromPrevious, bool isLevelUp)
	{
	}

	private JObject CreateBrewChangedCardXpInfo(IReadOnlyDictionary<ConfigEnums.ResourceType, (int count, int exp)> resourceSpendDict)
	{
		return null;
	}

	private JObject CreateCardChangedCardXpInfo(IReadOnlyDictionary<IDeckCard, int> cardSpendDict)
	{
		return null;
	}

	public void TapOnButton(ICleanNameProvider window, string buttonName)
	{
	}

	public void TapOnButton(string screenId, string buttonName)
	{
	}

	public void LogConfigUpdate(bool isReady, int configIDFrom, int configIDTo)
	{
	}

	public void SetCustomValue(string key, string value)
	{
	}

	public void LanguageChanged(string oldLanguage, string newLanguage)
	{
	}

	public void DeviceIdSwap(string deviceIdInUse, string realDeviceId)
	{
	}

	public void LinkDeviceId(string userId, string authToken, string deviceId, bool linkResult)
	{
	}

	public ITransactionTracer StartTrackingExecutionTime(string stepName)
	{
		return null;
	}

	public void TrackExecutionTime(string stepName, float stepDuration)
	{
	}

	public void RewardedVideoSkip(string placement)
	{
	}

	public void WheelOfFortuneSpin(IDataEventWheelOfFortuneSpin data, AnalyticsCurrency currency)
	{
	}

	public void PiggyBankCompleted()
	{
	}

	public void SendBuildNumberChanged(int buildNumber, int platform)
	{
	}

	public void SendEnvironmentChanged(int environmentIndex, string environment, int platform)
	{
	}

	public void LuckyBoardShow(string luckyBoardGuid, string luckyBoardId)
	{
	}

	public void LuckyBoardSpin(string luckyBoardGuid, string luckyBoardId, IReadOnlyList<IGameItemWeight> items, int rewardId, bool isFreeSpin, int counter)
	{
	}

	public void OfferwallAction(string actionName)
	{
	}

	public void OfferwallRevenue(int cents, string offerwallId)
	{
	}

	public void ClaimCodexReward(IDataAnalyticsEventCustom value, string source, string source_class)
	{
	}

	public void BattlePassExpIncome(string battlePassId, int expCount, SourceData source)
	{
	}

	public void BattlePassLevelUp()
	{
	}

	public void BattlePassStats()
	{
	}

	public void BattlePassChestUnlock(IGameRandom random)
	{
	}

	public void BattlePassChestClaim(int level, IReadOnlyList<IDataModelItem> reward)
	{
	}

	public void BattlePassTournamentWindowOpen(IDataModelLiveOps tournamentData, IConfigLiveOpsEvent tournamentConfig)
	{
	}

	public void RequestSend(string requestId, long time)
	{
	}

	public void RequestComplete(string requestId, long time, bool isSuccess)
	{
	}

	public void ProgressionOfferStats(IReadOnlyList<IDataOfferActive> offers)
	{
	}

	public void LogSubscriptionsInfo(string activeSubscription, string[] subscriptionsNetwork, string networkError)
	{
	}

	private void GrowthFundRewardUnlock(IConfigMission configMission)
	{
	}

	public void TempleRaidingUpdate(IDataEventTempleRaiding data)
	{
	}

	public void SetOverrideAnalytics(int abGroup)
	{
	}

	public void LogAbTest(int abTest)
	{
	}

	public void LogRemoteConfigUpdate(int updateTime, int variation)
	{
	}

	public void LogOperation(string operationId, IReadOnlyDictionary<string, long> operationValues)
	{
	}

	private void GrowthFundRewardClaim(IConfigMission configMission)
	{
	}

	private void AddGrowthFundExtraData(IConfigMission configMission, Dictionary<string, object> data)
	{
	}

	private void OnAddActiveOffer(IEventBase eventBase)
	{
	}

	public void TriggerOffer(IOfferConfig config)
	{
	}

	public void FoilLevelPurchase(IDataEventCardFoilLevelPurchased data)
	{
	}

	public void CardFoilUndo(IDataEventCardFoilReset data)
	{
	}

	public void UpgradeClassStrength(IDataEventTownHallCardClassUpgraded dataEvent)
	{
	}

	public void UpgradeCardMaxLevel()
	{
	}

	public void UpgradeCardClassLevel(IDataEventCardTraitify data)
	{
	}

	public void ShowAdReward(string place, bool isSuccess, float time)
	{
	}

	public void TrophyRoadRewardStatusChanged(string trophyRoadId, IDataModelMission modelMission)
	{
	}

	public void DeepLink(ICleanNameProvider baseWindow)
	{
	}

	public void PurchaseTap(string productId, string? offerId = null)
	{
	}

	public void PaymentScreenOpen(string productId, string? source)
	{
	}

	public void PaymentTypeSelected(string productId, string paymentType, string? source)
	{
	}

	public void CollectionsFetch(Dictionary<string, ulong> remote, Dictionary<string, ulong> local)
	{
	}

	public void CollectionsSync(Dictionary<string, ulong> collection, bool isOk)
	{
	}

	private string GetAbilityStatsTypeString(ConfigEnums.AbilityStatsType type)
	{
		return null;
	}

	private string GetRarityTypeString(ConfigEnums.RarityType type)
	{
		return null;
	}

	private JObject GetCardSkinsObject(IDeckCard card)
	{
		return null;
	}

	private JObject GetCurrenciesObject(IReadOnlyDictionary<ConfigEnums.ResourceType, int> currencies)
	{
		return null;
	}

	public void SkinObtain(IDataEventCardSkinAdded data)
	{
	}

	public void SkinUpgrade(IDataEventCardSkinUpgraded data)
	{
	}

	public void SkinAssign(IDataEventCardSkinAssigned data)
	{
	}

	public void SkinReset(IDataEventCardSkinReset data)
	{
	}

	public void SkinViewChange(IDataEventCardSkinSelected data)
	{
	}

	private void ErrorModuleConstructor()
	{
	}

	public void LogWaringWithDescription(string message, string description, Exception exception, params string[] tags)
	{
	}

	public void LogNetworkErrorWithDescription(string message, string description, Exception exception, params string[] tags)
	{
	}

	public void LogServerScriptError(string message, string description, Exception exception, params string[] tags)
	{
	}

	public void LogErrorWithDescription(string message, string description, Exception exception, params string[] tags)
	{
	}

	public void LogErrorSayKitValidate(InAppError error)
	{
	}

	private static void WaitLogsToWriteAndReportToCrashlytics(string message)
	{
	}

	private void WaitLogsToWriteAndReportToCrashlytics(Exception exception)
	{
	}

	private string LogToAnalytics(string eventName, string eventMessage, string eventDescription, Exception e, params string[] eventTags)
	{
		return null;
	}

	private static string GetBundleName()
	{
		return null;
	}

	private static string GetServerVersion()
	{
		return null;
	}

	private static string GetOpenedWindows()
	{
		return null;
	}

	private static string GetDataInformation()
	{
		return null;
	}

	public void GodsCollectionStats()
	{
	}

	private JObject GetGodCardsCollectionParameters(IReadOnlyList<IDeckCard> collection)
	{
		return null;
	}

	private JObject GetGodCardStats(IDeckCard card)
	{
		return null;
	}

	private JObject GetGodsDecksCollectionParameters()
	{
		return null;
	}

	public void GodsDeckCreate(string deckId)
	{
	}

	public void GodCardCollect(IDataEventGodsCardCollected data)
	{
	}

	public void GodCardLevelUp(string cardName)
	{
	}

	public void GodCardPromotion(string cardName)
	{
	}

	private void GodCardStarCompleted(IDeckCard card)
	{
	}

	public void GuildCreate(NetworkGuildInfo guildInfo)
	{
	}

	public void GuildStats(NetworkGuildInfo guildInfo, GuildChangeStatsType guildChangeType, string exceptUser = null)
	{
	}

	public void GuildChange(NetworkGuildInfo guildInfo, string name, string description, string avatarUrl, bool isOpen, int minRank, string language, bool isDescriptionChanged, bool isIconChanged, bool isIntroTypeChanged, bool isLanguageChanged, bool isMinRankChanged, bool isNameChanged)
	{
	}

	public void GuildSearch(string inputText, int introType, string language, bool isUseFilters, IReadOnlyList<NetworkGuildInfo> guilds)
	{
	}

	public void GuildChangeRoleType(NetworkGuildInfo guildInfo, string userId, GuildRole roleOld, GuildRole roleNew)
	{
	}

	public void GuildJoin(NetworkGuildInfo guildInfo, GuildJoinType guildJoinType)
	{
	}

	public void GuildLeave(NetworkGuildInfo guildInfo, GuildRole role)
	{
	}

	public void GuildKick(NetworkGuildInfo guildInfo, string userId)
	{
	}

	public void GuildRequestJoin(NetworkGuildInfo guildInfo)
	{
	}

	public void GuildRequestJoinReply(NetworkGuildInfo guildInfo, bool isReject)
	{
	}

	public void GuildFragmentsHelpRequest(NetworkGuildInfo guildInfo, int requestCount, string messageId, string cardId)
	{
	}

	public void GuildFragmentsHelpRequestDonate(NetworkGuildInfo guildInfo, int sendCount, int leftCount, string messageId, string cardId)
	{
	}

	public void GuildMessage(NetworkGuildInfo guildInfo, int sentMessagesCount)
	{
	}

	public void GuildUpdateAnnouncement(NetworkGuildInfo guildInfo)
	{
	}

	public void GuildXpIncome(NetworkGuildInfo guildInfo, int addExp, SourceData source)
	{
	}

	public void GuildLevelUp(NetworkGuildInfo guildInfo)
	{
	}

	public void GuildQuestCompleted(IConfigMission configMission)
	{
	}

	public void ClaimGuildQuestReward(string questId, IReadOnlyList<IDataModelItem> rewards)
	{
	}

	public void GuildShopRefresh(GuildShopChangedType guildShopChangedType)
	{
	}

	public void GuildShopPurchase(IDataEventGuildShopItemPurchased dataEvent)
	{
	}

	public void ClaimGuildBossReward(IDataEventGuildBossChestClaimed dataEvent)
	{
	}

	public void GuildBossStart(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty configGuildBossDifficulty)
	{
	}

	public void GuildBossWin(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty configGuildBossDifficulty, long damage)
	{
	}

	public void GuildBossExit(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty configGuildBossDifficulty, long damage)
	{
	}

	public void GuildBossDifficultyUnlocked(IDataEventGuildBossDifficultyUnlocked dataEvent)
	{
	}

	public void GuildBossChestUnlocked(IDataEventGuildBossChestUnlocked dataEvent)
	{
	}

	public void BattleLogGuildBoss(BattleResult battleResult, Dictionary<string, object> battleLog, IConfigGuildBossDifficulty configGuildBossDifficulty)
	{
	}

	public void GuildChangeChampionStatus(bool isActiveChampion, int championsCount, NetworkGuildWarChampion selectedChampion)
	{
	}

	public void GuildLoseChampionStatus(NetworkGuildInfo guildInfo, GuildRole role, GuildLoseChampionStatusType reason)
	{
	}

	public void ClaimGuildWarsReward(IDataEventGuildWarRewardClaimed eventData)
	{
	}

	private void GuildWarsPointsIncome(int addPoints, string source, string warId)
	{
	}

	public void GuildWarsSeasonComplete()
	{
	}

	public void GuildWarsOffenseDeck(string vsGuildId, ConfigEnums.GuildWarPosition warPosition, int slotIndex, bool isGods)
	{
	}

	private string GetDeckCategory(bool isGods)
	{
		return null;
	}

	public void GuildWarsDefenseDeck(ConfigEnums.GuildWarPosition warPosition, int slotIndex, int deckIndex, bool isRemove, bool isGods)
	{
	}

	private JArray GetGuildWarDefenceDecksPower(int deckIndex, bool isRemove)
	{
		return null;
	}

	private void GuildWarsDeckChange(string cardId, string deckId, string balance, string prevDeckPower)
	{
	}

	private JArray GetGuildWarDefenceDecksPower()
	{
		return null;
	}

	private void GuildWarsDecksStats(bool isDefense)
	{
	}

	public void GuildWarsFightStart(NetworkGuildWarChampion vsChampion, int rawPosition, double vsDeckpower, int aliveCards, bool isGods)
	{
	}

	public void GuildWarsFightWin(NetworkGuildWarAction action, int cardsCount, double vsDeckpower, bool isGods)
	{
	}

	public void GuildWarsFightExit(NetworkGuildWarAction action, int cardsCount, int aliveCardsCount, double vsDeckpower, bool isLeave, bool isGods)
	{
	}

	public void GuildWarsFightEmptySlot(List<NetworkGuildWarAction> actions)
	{
	}

	private JObject GetGuildBannerTypeObject(NetworkGuildInfo guildInfo)
	{
		return null;
	}

	private JObject GetGuildBannerTypeObject(string avatarUrl)
	{
		return null;
	}

	private JArray GetFoundGuildsList(IReadOnlyList<NetworkGuildInfo> guilds)
	{
		return null;
	}

	private JObject CreateRewardListInfo(IReadOnlyList<IDataModelItem> rewards)
	{
		return null;
	}

	private JObject CreateGuildShopListStatsInfo(int guildLevel)
	{
		return null;
	}

	private string GetGuildBossChestsInfo(ConfigEnums.GuildBossType bossType, ConfigEnums.GuildBossDifficulty bossDifficulty)
	{
		return null;
	}

	private Dictionary<string, object> GetGuildBossBattleExtra2(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty configGuildBossDifficulty, NetworkGuildInfo guildInfo, int currentBossDamage)
	{
		return null;
	}

	private Dictionary<string, object> GetGuildBattleExtra1()
	{
		return null;
	}

	private JArray CreateGuildUsersDeckPowerInfo(IReadOnlyList<NetworkUserInfo> users)
	{
		return null;
	}

	private int GetDayNum()
	{
		return 0;
	}

	private int IsActiveWar()
	{
		return 0;
	}

	private int GuildChampions()
	{
		return 0;
	}

	private double GetSelectedDeckPower(ConfigEnums.DeckType deckType)
	{
		return 0.0;
	}

	private JArray GetGuildWarDecksPower(bool isDefense)
	{
		return null;
	}

	private (JObject, double) GetGuildWarDeckStats(bool isDefense, bool isGods)
	{
		return default;
	}

	private int GetGuildWarDeckNumber(bool isDefense)
	{
		return 0;
	}

	private int GetPlayerStatisticValue(string statisticKey)
	{
		return 0;
	}

	private int GetGuildWarBattleTryNumber()
	{
		return 0;
	}

	private string GetGuildWarId()
	{
		return null;
	}

	private void CheckAnalyticEvent(string eventName, int param1 = 0, int param2 = 0, int param3 = 0, Dictionary<string, object> extra1 = null, Dictionary<string, object> extra2 = null)
	{
	}
}
