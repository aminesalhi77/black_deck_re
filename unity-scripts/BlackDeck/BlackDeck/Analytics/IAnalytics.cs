using System;
using System.Collections.Generic;
using BlackDeck.Data;
using BlackDeck.UI;
using Newtonsoft.Json.Linq;
using Sentry;

namespace BlackDeck.Analytics;

public interface IAnalytics : IModuleInitialize, IModule, IModuleDestroy, IDataAnalytics
{
	bool Initialized { get; }

	int CountUsualSteps { get; }

	int CountStepsAutoPlay { get; }

	void SetPlayerId(string playerId);

	void AutoPlayPower(bool autoPlayEnable);

	void AutoPlayMode(int speed);

	void LogStageStart(float aiLevel);

	void LogStageWin(int revivesCount, float aiLevel, int stars);

	void LogStageExit(int revivesCount, float aiLevel, string exitReason);

	void ArenaStart(string listId, bool isEnemyTurn = false);

	void ArenaExit(string exitReason, string listId, bool isEnemyTurn = false, int cupsDelta = 0);

	void ArenaWin(string listId, bool isEnemyTurn = false, int cupsDelta = 0);

	void LogUITap(string ui);

	void ShowScreen(ICleanNameProvider window, IReadOnlyList<ICleanNameProvider> openedWindows);

	void ShowPopup(string type, Dictionary<string, object> data);

	void LogCardEvolved(IDeckCard card);

	void LogCardLevelUp(IDeckCard card, string source);

	void LogCardSacrificed(IDeckCard card, string target);

	void SkipBattle(int count);

	void ClaimReward(int id, string type);

	void LeagueChanged();

	void PitLevelUpAvailable(IDeckCard card, int expDiff, int currentExp, int slotIndex, int slotLevel, int timeToLevelUp);

	void PitSlotUpgrade(int slotId, int level);

	void MarketSlotUnlock(int number);

	void MarketPurchase(ConfigEnums.ResourceType spendResource, int spendAmount, IDataModelItem buyItems);

	void MarketRefresh(int secTimer, bool isBuy);

	void GemMineUpgrade(int level);

	void DailyRewardClaimed(int day);

	void LogMissinSkip(string missionName, int difficulty);

	void OnLogout(ConfigEnums.LoginSourceType source, IAuthProvider provider);

	void PopupAttackTypes(bool isBattle);

	void PopupUnequip(bool isSolo);

	void PopupSacrificeUnequip();

	void PopupChapter();

	void InitiatePayment(decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, string placement, string? storeId = null);

	void RealPayment(string paymentId, decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, IapTransaction? transaction, string? storeId = null);

	void ValidatePayment(string paymentId, decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, IapTransaction? transaction, string? storeId = null);

	void ApplyPaymentItems(string paymentId, decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, IapTransaction? transaction, string? storeId = null);

	void ConsumePayment(string paymentId, decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, IapTransaction? transaction, string? storeId = null);

	void FailedPayment(string paymentId, decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, string error, string message = null, string? storeId = null);

	void RankUp(int level);

	void TutorialStart();

	void TutorialCompleteMain();

	void TutorialStartStage(int stage, string tutorialId);

	void TutorialCompleteStage(int stage, string tutorialId);

	void TutorialStartStep(int stage, int step, string tutorialId);

	void TutorialCompleteStep(int stage, int step, string tutorialId);

	[Obsolete("This method is obsolete. Use the TutorialStartStep/TutorialCompleteStep instead.")]
	void TutorialStep(int state, string tutorialId);

	void ShopPackPurchase(IDataEventShopPackPurchase dataEvent);

	void CardMissed(List<IDataModelItem> lostCards);

	void EventStart(string eventName, float aiLevel, double levelShift);

	void EventWin(string eventName, float aiLevel, double levelShift);

	void EventExit(string eventName, float aiLevel, double levelShift, string exitReason);

	void HeroSuicide(int playerTurns, int autoPlayTurns, BigNumber deckPower, BigNumber deckPowerEnemy, int duration);

	void AvatarChangeTap(int oldAvatarIndex, int newAvatarIndex);

	void TapUI(string name);

	void SummonmenuTap(string summonId);

	void SummonSkipTap(int shown, int skipped);

	void Summon(string summonType, int summonCounter, IReadOnlyDictionary<string, int> summonIndexHistory, IReadOnlyList<ISummonItem> summonedItems, string error);

	void BundlesRequested();

	void BundlesDownloaded(int group, string bundle);

	void SettingsTapCustomEvent();

	void SettingsSoundsCustomEvent(bool isEnable);

	void SettingsMusicCustomEvent(bool isEnable);

	void SettingsHapticCustomEvent(bool isEnable);

	void SettingsNotificationCustomEvent(bool isEnable);

	void GemsPurchase(int priceInGems, string packId);

	void XpBoostTurn(bool isEnable);

	void GenerageGameHash();

	void Fusion(IDataFuseEvent dataFuseEvent);

	void EquipmentDrop(IDataModelEquipment equipEquipment, SourceData source);

	void Click(string name);

	void SendBattleLog(ConfigEnums.GameMode mode, string placeId, string levelId, BattleResult battleResult, Dictionary<string, object> battleLog);

	void SendBattleInfo(Dictionary<string, object> battleInfo);

	void ClaimMissionReward(IConfigMission configMission, IReadOnlyList<IDataModelItem> loot, bool isRewardFromAd);

	bool ProcessDataLogicAnalytics(List<IDataAnalyticsEventCustom> events);

	void ClaimActivityReward(int index);

	void GoldenPassActivation();

	void GoldenPassCheck(bool isSubscribed, bool isExpired, bool isCancelled, bool isFreeTrial, bool isAutoRenewing);

	void SkipBattleStart(int countFights, bool continueMaxLvl, bool continueLose, bool useGems, IReadOnlyList<int> ranks);

	void SkipBattleEnd(int countFights, int factFights, int staminaUsed);

	void ScreenClose(ICleanNameProvider window, int windowLiveTimeSeconds);

	void OnScreenClosed(IReadOnlyList<ICleanNameProvider> openedWindows);

	void ArenaRefresh(int isAutoRefresh, int league, IReadOnlyList<IDataModelArenaPlayer> enemies, string listId, string refreshType);

	void UpgradeFactionStrength(int level, ConfigEnums.FractionType fractionType);

	void LogErrorSayKitValidate(InAppError error);

	void LiveopsEnd(List<ISummonLiveOpsAnalytics> analyticsList);

	void EquipmentOfferPick(ConfigEnums.FractionType fractionType, EquipmentAttributeType attributeType);

	void ShardsIncome(IFragmentSummonLoot loot, SourceData source);

	void MailRead(IDataModelLetter mail, SourceData source);

	void LiveOpsGetPoints(int count, string id);

	void LiveOpsNewTier(int tier, string id);

	void LiveOpsGetLoot(string id, int tier, List<IDataModelItem> loot);

	void RateUsShow();

	void PopUpAction(ICleanNameProvider window, string popUpAction);

	void PopUpAction(string windowName, string popUpAction);

	void PopUpAction(string windowName, KeyValuePair<string, string> arg);

	void CheatDetected(AntiCheatState antiCheatState, string reason);

	void TrackLoaded();

	void MinigameUnlocked();

	void TapOnMinigame();

	void MinigameStart(MiniGameMode mode);

	void MinigameWin(IMinigameLogs minigameLogs);

	void MinigameFail(IMinigameLogs minigameLogs);

	void MinigameFailTap(bool isReplay);

	void MinigameExit(IMinigameLogs minigameLogs);

	void EventWindowOpen(string eventId, ConfigEnums.LiveOpsEventType eventType);

	void EventsStatusInfo(string eventId);

	void EventsTap();

	void EventParticipationWarning(string eventId, LiveOpsLockStatus lockStatus);

	void LeaderboardRefresh(string eventId, int position);

	void ClaimTournamentReward(string eventId, IReadOnlyList<IDataModelItem> loot);

	void TournamentFinished(string eventId, int position, int points);

	void AutoEquipDeck(string deckId, ConfigEnums.DeckType deckType, IReadOnlyList<IDeckCard> cardsBefore, IReadOnlyList<IDeckCard> cardsAfter);

	void UndoAutoEquipDeck(string deckId, ConfigEnums.DeckType deckType, IReadOnlyList<IDeckCard> cardsBefore, IReadOnlyList<IDeckCard> cardsAfter);

	void AutoEquipCard(IDeckCard card, double powerBefore, ConfigEnums.EquipUnEquipEquipmentEventSource eventSource);

	void UndoAutoEquip(IDeckCard card, double powerBefore, ConfigEnums.EquipUnEquipEquipmentEventSource eventSource);

	void InterstitialOffer(string place);

	void ClaimRewardedVideoLoot(IReadOnlyList<IDataModelItem> rewards, string lootTag);

	void ClaimRewardedVideoStamina(int refillAmount);

	void RewardedVideoAvailableBattleFinished(string placement, string lootTag);

	void RewardedVideoAvailablePreBattle();

	void RewardedVideoAvailableSummon(bool isResultSummon);

	void RewardedVideoAvailebleClaimQuestLoot();

	void RewardedVideoAvailableRedeal();

	void RewardedVideoAvailable(string placement);

	void CollectionLimitReached(bool isOverflowUnitsSlots, bool isOverflowHeroSlots);

	void ClaimArenaDailyMilestoneReward(int lostBattles, int milestoneTire, bool isAutoCollect);

	void TimerAcceleration(IDataEventTimeReduced data);

	void TapOnButton(ICleanNameProvider window, string buttonName);

	void TapOnButton(string screenId, string buttonName);

	void LogConfigUpdate(bool isReady, int configIDFrom, int configIDTo);

	void SetCustomValue(string key, string value);

	void PlayerNameChanged(string oldName, string newName);

	void LanguageChanged(string oldLanguage, string newLanguage);

	void DeviceIdSwap(string deviceIdInUse, string realDeviceId);

	void LinkDeviceId(string userId, string authToken, string deviceId, bool linkResult);

	void CardFoil(IDataModelCard cardModel, bool isMigration, string source, int foilCardsCount);

	void ArenaSeasonComplete(DataTypes.Leagues oldLeague, DataTypes.Leagues newLeague, int oldCups, int newCups, bool isChest, string leagueSeasonChestId, int position);

	void ArenaSeasonStarted(DataTypes.Leagues league, int cups, string leagueSeasonChestId);

	void ArenaChestClaim(DataTypes.Leagues league, IReadOnlyList<IDataModelItem> loot, bool isAutoClaim, int crystalLeagueRewardPosition);

	ITransactionTracer StartTrackingExecutionTime(string stepName);

	void TrackExecutionTime(string stepName, float stepDuration);

	void LogPushNotificationReceived(string data);

	void LogPushNotificationSend(string data);

	void LogPushNotificationOpen(string data);

	void RewardedVideoSkip(string placement);

	void BattleChangedXpCard(IDeckCard card, string source, int gainedCardExp, bool isBattleWin);

	void BrewChangedXpCard(IDeckCard card, int gainedCardExp, IReadOnlyDictionary<ConfigEnums.ResourceType, (int count, int exp)> resourceSpendDict);

	void CardChangedXpCard(IDeckCard card, int gainedCardExp, IReadOnlyDictionary<IDeckCard, int> cardSpendDict);

	void PitChangedXpCard(IDeckCard card, int gainedCardExp, int slotIndex, int slotLevel, int timeToLevelUp, int timeFromPrevious, bool isLevelUp);

	void GuildCreate(NetworkGuildInfo guildInfo);

	void GuildStats(NetworkGuildInfo guildInfo, GuildChangeStatsType guildChangeType, string exceptUser = null);

	void GuildChange(NetworkGuildInfo guildInfo, string name, string description, string avatarUrl, bool isOpen, int minRank, string language, bool isDescriptionChanged, bool isIconChanged, bool isIntroTypeChanged, bool isLanguageChanged, bool isMinRankChanged, bool isNameChanged);

	void GuildSearch(string inputText, int introType, string language, bool isUseFilters, IReadOnlyList<NetworkGuildInfo> guilds);

	void GuildChangeRoleType(NetworkGuildInfo guildInfo, string userId, GuildRole roleOld, GuildRole roleNew);

	void GuildJoin(NetworkGuildInfo guildInfo, GuildJoinType guildJoinType);

	void GuildLeave(NetworkGuildInfo guildInfo, GuildRole role);

	void GuildKick(NetworkGuildInfo guildInfo, string userId);

	void GuildRequestJoin(NetworkGuildInfo guildInfo);

	void GuildRequestJoinReply(NetworkGuildInfo guildInfo, bool isReject);

	void GuildFragmentsHelpRequest(NetworkGuildInfo guildInfo, int requestFragmentsCount, string messageId, string cardId);

	void GuildFragmentsHelpRequestDonate(NetworkGuildInfo guildInfo, int sendCount, int leftCount, string messageId, string cardId);

	void GuildMessage(NetworkGuildInfo guildInfo, int sentMessagesCount);

	void GuildUpdateAnnouncement(NetworkGuildInfo guildInfo);

	void GuildXpIncome(NetworkGuildInfo guildInfo, int addExp, SourceData source);

	void GuildLevelUp(NetworkGuildInfo guildInfo);

	void ClaimGuildQuestReward(string questId, IReadOnlyList<IDataModelItem> rewards);

	void GuildShopRefresh(GuildShopChangedType guildShopChangedType);

	void GuildShopPurchase(IDataEventGuildShopItemPurchased dataEvent);

	void ClaimGuildBossReward(IDataEventGuildBossChestClaimed dataEvent);

	void GuildBossStart(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty configGuildBossDifficulty);

	void GuildBossWin(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty configGuildBossDifficulty, long damage);

	void GuildBossExit(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty configGuildBossDifficulty, long damage);

	void GuildBossDifficultyUnlocked(IDataEventGuildBossDifficultyUnlocked dataEvent);

	void GuildBossChestUnlocked(IDataEventGuildBossChestUnlocked dataEvent);

	void BattleLogGuildBoss(BattleResult battleResult, Dictionary<string, object> battleLog, IConfigGuildBossDifficulty configGuildBossDifficulty);

	void GuildChangeChampionStatus(bool isActiveChampion, int championsCount, NetworkGuildWarChampion selectedChampion);

	void GuildLoseChampionStatus(NetworkGuildInfo guildInfo, GuildRole role, GuildLoseChampionStatusType reason);

	void ClaimGuildWarsReward(IDataEventGuildWarRewardClaimed eventData);

	void GuildWarsSeasonComplete();

	void GuildWarsOffenseDeck(string vsGuildId, ConfigEnums.GuildWarPosition warPosition, int slotIndex, bool isGods);

	void GuildWarsDefenseDeck(ConfigEnums.GuildWarPosition warPosition, int slotIndex, int deckIndex, bool isRemove, bool isGods);

	void GuildWarsFightStart(NetworkGuildWarChampion vsChampion, int rawPosition, double vsDeckpower, int aliveCards, bool isGods);

	void GuildWarsFightWin(NetworkGuildWarAction action, int cardsCount, double vsDeckpower, bool isGods);

	void GuildWarsFightExit(NetworkGuildWarAction action, int cardsCount, int aliveCardsCount, double vsDeckpower, bool isLeave, bool isGods);

	void GuildWarsFightEmptySlot(List<NetworkGuildWarAction> actions);

	void WheelOfFortuneSpin(IDataEventWheelOfFortuneSpin data, AnalyticsCurrency analyticsCurrency);

	void PiggyBankCompleted();

	void ClaimCodexReward(IDataAnalyticsEventCustom value, string source, string source_class);

	void RequestSend(string requestId, long time);

	void RequestComplete(string requestId, long time, bool isSuccess);

	void LuckyBoardShow(string luckyBoardGuid, string luckyBoardId);

	void LuckyBoardSpin(string luckyBoardGuid, string luckyBoardId, IReadOnlyList<IGameItemWeight> items, int rewardId, bool isFreeSpin, int counter);

	void OfferwallAction(string actionName);

	void OfferwallRevenue(int cents, string offerwallId);

	void BattlePassExpIncome(string battlePassId, int expCount, SourceData source);

	void BattlePassChestClaim(int level, IReadOnlyList<IDataModelItem> reward);

	void BattlePassTournamentWindowOpen(IDataModelLiveOps tournamentData, IConfigLiveOpsEvent tournamentConfig);

	void ProgressionOfferStats(IReadOnlyList<IDataOfferActive> offers);

	void LogSubscriptionsInfo(string activeSubscription, string[] subscriptionsNetwork, string networkError);

	void TempleRaidingUpdate(IDataEventTempleRaiding data);

	void FoilLevelPurchase(IDataEventCardFoilLevelPurchased data);

	void CardFoilUndo(IDataEventCardFoilReset data);

	void SetOverrideAnalytics(int abGroup);

	void LogAbTest(int abTest);

	void LogRemoteConfigUpdate(int updateTime, int variation);

	void LogOperation(string operationId, IReadOnlyDictionary<string, long> operationValues);

	void GodsDeckCreate(string deckId);

	void GodCardCollect(IDataEventGodsCardCollected data);

	void GodCardLevelUp(string cardName);

	void GodCardPromotion(string cardName);

	void UpgradeClassStrength(IDataEventTownHallCardClassUpgraded dataEvent);

	void UpgradeCardMaxLevel();

	void UpgradeCardClassLevel(IDataEventCardTraitify data);

	JObject GetCardStats(IDeckCard card, bool isAddSkills = false, bool isAddEquipment = false);

	void ShowAdReward(string place, bool isSuccess, float time);

	void TrophyRoadRewardStatusChanged(string trophyRoadId, IDataModelMission modelMission);

	void DeepLink(ICleanNameProvider baseWindow);

	void PurchaseTap(string productId, string? offerId = null);

	void PaymentScreenOpen(string productId, string? source);

	void PaymentTypeSelected(string productId, string paymentType, string? source);

	void SkinObtain(IDataEventCardSkinAdded data);

	void SkinUpgrade(IDataEventCardSkinUpgraded data);

	void SkinAssign(IDataEventCardSkinAssigned data);

	void SkinReset(IDataEventCardSkinReset data);

	void SkinViewChange(IDataEventCardSkinSelected data);

	void CollectionsFetch(Dictionary<string, ulong> remote, Dictionary<string, ulong> local);

	void CollectionsSync(Dictionary<string, ulong> collection, bool isOk);
}
