namespace BlackDeck.Analytics;

[NullableContext(1)]
public interface IAnalytics : IModuleInitialize, IModule, IModuleDestroy, IDataAnalytics
{

	public int CountStepsAutoPlay
	{
		 get { } //Length: 0
	}

	public int CountUsualSteps
	{
		 get { } //Length: 0
	}

	public bool Initialized
	{
		 get { } //Length: 0
	}

	public void ApplyPaymentItems(string paymentId, decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, Nullable<IapTransaction> transaction, string storeId = null) { }

	public void ArenaChestClaim(Leagues league, IReadOnlyList<IDataModelItem> loot, bool isAutoClaim, int crystalLeagueRewardPosition) { }

	public void ArenaExit(string exitReason, string listId, bool isEnemyTurn = false, int cupsDelta = 0) { }

	public void ArenaRefresh(int isAutoRefresh, int league, IReadOnlyList<IDataModelArenaPlayer> enemies, string listId, string refreshType) { }

	public void ArenaSeasonComplete(Leagues oldLeague, Leagues newLeague, int oldCups, int newCups, bool isChest, string leagueSeasonChestId, int position) { }

	public void ArenaSeasonStarted(Leagues league, int cups, string leagueSeasonChestId) { }

	public void ArenaStart(string listId, bool isEnemyTurn = false) { }

	public void ArenaWin(string listId, bool isEnemyTurn = false, int cupsDelta = 0) { }

	public void AutoEquipCard(IDeckCard card, double powerBefore, EquipUnEquipEquipmentEventSource eventSource) { }

	public void AutoEquipDeck(string deckId, DeckType deckType, IReadOnlyList<IDeckCard> cardsBefore, IReadOnlyList<IDeckCard> cardsAfter) { }

	public void AutoPlayMode(int speed) { }

	public void AutoPlayPower(bool autoPlayEnable) { }

	public void AvatarChangeTap(int oldAvatarIndex, int newAvatarIndex) { }

	public void BattleChangedXpCard(IDeckCard card, string source, int gainedCardExp, bool isBattleWin) { }

	public void BattleLogGuildBoss(BattleResult battleResult, Dictionary<String, Object> battleLog, IConfigGuildBossDifficulty configGuildBossDifficulty) { }

	public void BattlePassChestClaim(int level, IReadOnlyList<IDataModelItem> reward) { }

	public void BattlePassExpIncome(string battlePassId, int expCount, SourceData source) { }

	public void BattlePassTournamentWindowOpen(IDataModelLiveOps tournamentData, IConfigLiveOpsEvent tournamentConfig) { }

	public void BrewChangedXpCard(IDeckCard card, int gainedCardExp, IReadOnlyDictionary<ResourceType, ValueTuple`2<Int32, Int32>> resourceSpendDict) { }

	public void BundlesDownloaded(int group, string bundle) { }

	public void BundlesRequested() { }

	public void CardChangedXpCard(IDeckCard card, int gainedCardExp, IReadOnlyDictionary<IDeckCard, Int32> cardSpendDict) { }

	public void CardFoil(IDataModelCard cardModel, bool isMigration, string source, int foilCardsCount) { }

	public void CardFoilUndo(IDataEventCardFoilReset data) { }

	public void CardMissed(List<IDataModelItem> lostCards) { }

	public void CheatDetected(AntiCheatState antiCheatState, string reason) { }

	public void ClaimActivityReward(int index) { }

	public void ClaimArenaDailyMilestoneReward(int lostBattles, int milestoneTire, bool isAutoCollect) { }

	public void ClaimCodexReward(IDataAnalyticsEventCustom value, string source, string source_class) { }

	public void ClaimGuildBossReward(IDataEventGuildBossChestClaimed dataEvent) { }

	public void ClaimGuildQuestReward(string questId, IReadOnlyList<IDataModelItem> rewards) { }

	public void ClaimGuildWarsReward(IDataEventGuildWarRewardClaimed eventData) { }

	public void ClaimMissionReward(IConfigMission configMission, IReadOnlyList<IDataModelItem> loot, bool isRewardFromAd) { }

	public void ClaimReward(int id, string type) { }

	public void ClaimRewardedVideoLoot(IReadOnlyList<IDataModelItem> rewards, string lootTag) { }

	public void ClaimRewardedVideoStamina(int refillAmount) { }

	public void ClaimTournamentReward(string eventId, IReadOnlyList<IDataModelItem> loot) { }

	public void Click(string name) { }

	public void CollectionLimitReached(bool isOverflowUnitsSlots, bool isOverflowHeroSlots) { }

	public void CollectionsFetch(Dictionary<String, UInt64> remote, Dictionary<String, UInt64> local) { }

	public void CollectionsSync(Dictionary<String, UInt64> collection, bool isOk) { }

	public void ConsumePayment(string paymentId, decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, Nullable<IapTransaction> transaction, string storeId = null) { }

	public void DailyRewardClaimed(int day) { }

	public void DeepLink(ICleanNameProvider baseWindow) { }

	public void DeviceIdSwap(string deviceIdInUse, string realDeviceId) { }

	public void EquipmentDrop(IDataModelEquipment equipEquipment, SourceData source) { }

	public void EquipmentOfferPick(FractionType fractionType, EquipmentAttributeType attributeType) { }

	public void EventExit(string eventName, float aiLevel, double levelShift, string exitReason) { }

	public void EventParticipationWarning(string eventId, LiveOpsLockStatus lockStatus) { }

	public void EventsStatusInfo(string eventId) { }

	public void EventsTap() { }

	public void EventStart(string eventName, float aiLevel, double levelShift) { }

	public void EventWin(string eventName, float aiLevel, double levelShift) { }

	public void EventWindowOpen(string eventId, LiveOpsEventType eventType) { }

	public void FailedPayment(string paymentId, decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, string error, string message = null, string storeId = null) { }

	public void FoilLevelPurchase(IDataEventCardFoilLevelPurchased data) { }

	public void Fusion(IDataFuseEvent dataFuseEvent) { }

	public void GemMineUpgrade(int level) { }

	public void GemsPurchase(int priceInGems, string packId) { }

	public void GenerageGameHash() { }

	public int get_CountStepsAutoPlay() { }

	public int get_CountUsualSteps() { }

	public bool get_Initialized() { }

	public JObject GetCardStats(IDeckCard card, bool isAddSkills = false, bool isAddEquipment = false) { }

	public void GodCardCollect(IDataEventGodsCardCollected data) { }

	public void GodCardLevelUp(string cardName) { }

	public void GodCardPromotion(string cardName) { }

	public void GodsDeckCreate(string deckId) { }

	public void GoldenPassActivation() { }

	public void GoldenPassCheck(bool isSubscribed, bool isExpired, bool isCancelled, bool isFreeTrial, bool isAutoRenewing) { }

	public void GuildBossChestUnlocked(IDataEventGuildBossChestUnlocked dataEvent) { }

	public void GuildBossDifficultyUnlocked(IDataEventGuildBossDifficultyUnlocked dataEvent) { }

	public void GuildBossExit(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty configGuildBossDifficulty, long damage) { }

	public void GuildBossStart(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty configGuildBossDifficulty) { }

	public void GuildBossWin(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty configGuildBossDifficulty, long damage) { }

	public void GuildChange(NetworkGuildInfo guildInfo, string name, string description, string avatarUrl, bool isOpen, int minRank, string language, bool isDescriptionChanged, bool isIconChanged, bool isIntroTypeChanged, bool isLanguageChanged, bool isMinRankChanged, bool isNameChanged) { }

	public void GuildChangeChampionStatus(bool isActiveChampion, int championsCount, NetworkGuildWarChampion selectedChampion) { }

	public void GuildChangeRoleType(NetworkGuildInfo guildInfo, string userId, GuildRole roleOld, GuildRole roleNew) { }

	public void GuildCreate(NetworkGuildInfo guildInfo) { }

	public void GuildFragmentsHelpRequest(NetworkGuildInfo guildInfo, int requestFragmentsCount, string messageId, string cardId) { }

	public void GuildFragmentsHelpRequestDonate(NetworkGuildInfo guildInfo, int sendCount, int leftCount, string messageId, string cardId) { }

	public void GuildJoin(NetworkGuildInfo guildInfo, GuildJoinType guildJoinType) { }

	public void GuildKick(NetworkGuildInfo guildInfo, string userId) { }

	public void GuildLeave(NetworkGuildInfo guildInfo, GuildRole role) { }

	public void GuildLevelUp(NetworkGuildInfo guildInfo) { }

	public void GuildLoseChampionStatus(NetworkGuildInfo guildInfo, GuildRole role, GuildLoseChampionStatusType reason) { }

	public void GuildMessage(NetworkGuildInfo guildInfo, int sentMessagesCount) { }

	public void GuildRequestJoin(NetworkGuildInfo guildInfo) { }

	public void GuildRequestJoinReply(NetworkGuildInfo guildInfo, bool isReject) { }

	public void GuildSearch(string inputText, int introType, string language, bool isUseFilters, IReadOnlyList<NetworkGuildInfo> guilds) { }

	public void GuildShopPurchase(IDataEventGuildShopItemPurchased dataEvent) { }

	public void GuildShopRefresh(GuildShopChangedType guildShopChangedType) { }

	public void GuildStats(NetworkGuildInfo guildInfo, GuildChangeStatsType guildChangeType, string exceptUser = null) { }

	public void GuildUpdateAnnouncement(NetworkGuildInfo guildInfo) { }

	public void GuildWarsDefenseDeck(GuildWarPosition warPosition, int slotIndex, int deckIndex, bool isRemove, bool isGods) { }

	public void GuildWarsFightEmptySlot(List<NetworkGuildWarAction> actions) { }

	public void GuildWarsFightExit(NetworkGuildWarAction action, int cardsCount, int aliveCardsCount, double vsDeckpower, bool isLeave, bool isGods) { }

	public void GuildWarsFightStart(NetworkGuildWarChampion vsChampion, int rawPosition, double vsDeckpower, int aliveCards, bool isGods) { }

	public void GuildWarsFightWin(NetworkGuildWarAction action, int cardsCount, double vsDeckpower, bool isGods) { }

	public void GuildWarsOffenseDeck(string vsGuildId, GuildWarPosition warPosition, int slotIndex, bool isGods) { }

	public void GuildWarsSeasonComplete() { }

	public void GuildXpIncome(NetworkGuildInfo guildInfo, int addExp, SourceData source) { }

	public void HeroSuicide(int playerTurns, int autoPlayTurns, BigNumber deckPower, BigNumber deckPowerEnemy, int duration) { }

	public void InitiatePayment(decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, string placement, string storeId = null) { }

	public void InterstitialOffer(string place) { }

	public void LanguageChanged(string oldLanguage, string newLanguage) { }

	public void LeaderboardRefresh(string eventId, int position) { }

	public void LeagueChanged() { }

	public void LinkDeviceId(string userId, string authToken, string deviceId, bool linkResult) { }

	public void LiveopsEnd(List<ISummonLiveOpsAnalytics> analyticsList) { }

	public void LiveOpsGetLoot(string id, int tier, List<IDataModelItem> loot) { }

	public void LiveOpsGetPoints(int count, string id) { }

	public void LiveOpsNewTier(int tier, string id) { }

	public void LogAbTest(int abTest) { }

	public void LogCardEvolved(IDeckCard card) { }

	public void LogCardLevelUp(IDeckCard card, string source) { }

	public void LogCardSacrificed(IDeckCard card, string target) { }

	public void LogConfigUpdate(bool isReady, int configIDFrom, int configIDTo) { }

	public void LogErrorSayKitValidate(InAppError error) { }

	public void LogMissinSkip(string missionName, int difficulty) { }

	public void LogOperation(string operationId, IReadOnlyDictionary<String, Int64> operationValues) { }

	public void LogPushNotificationOpen(string data) { }

	public void LogPushNotificationReceived(string data) { }

	public void LogPushNotificationSend(string data) { }

	public void LogRemoteConfigUpdate(int updateTime, int variation) { }

	public void LogStageExit(int revivesCount, float aiLevel, string exitReason) { }

	public void LogStageStart(float aiLevel) { }

	public void LogStageWin(int revivesCount, float aiLevel, int stars) { }

	public void LogSubscriptionsInfo(string activeSubscription, String[] subscriptionsNetwork, string networkError) { }

	public void LogUITap(string ui) { }

	public void LuckyBoardShow(string luckyBoardGuid, string luckyBoardId) { }

	public void LuckyBoardSpin(string luckyBoardGuid, string luckyBoardId, IReadOnlyList<IGameItemWeight> items, int rewardId, bool isFreeSpin, int counter) { }

	public void MailRead(IDataModelLetter mail, SourceData source) { }

	public void MarketPurchase(ResourceType spendResource, int spendAmount, IDataModelItem buyItems) { }

	public void MarketRefresh(int secTimer, bool isBuy) { }

	public void MarketSlotUnlock(int number) { }

	public void MinigameExit(IMinigameLogs minigameLogs) { }

	public void MinigameFail(IMinigameLogs minigameLogs) { }

	public void MinigameFailTap(bool isReplay) { }

	public void MinigameStart(MiniGameMode mode) { }

	public void MinigameUnlocked() { }

	public void MinigameWin(IMinigameLogs minigameLogs) { }

	public void OfferwallAction(string actionName) { }

	public void OfferwallRevenue(int cents, string offerwallId) { }

	public void OnLogout(LoginSourceType source, IAuthProvider provider) { }

	public void OnScreenClosed(IReadOnlyList<ICleanNameProvider> openedWindows) { }

	public void PaymentScreenOpen(string productId, string source) { }

	public void PaymentTypeSelected(string productId, string paymentType, string source) { }

	public void PiggyBankCompleted() { }

	public void PitChangedXpCard(IDeckCard card, int gainedCardExp, int slotIndex, int slotLevel, int timeToLevelUp, int timeFromPrevious, bool isLevelUp) { }

	public void PitLevelUpAvailable(IDeckCard card, int expDiff, int currentExp, int slotIndex, int slotLevel, int timeToLevelUp) { }

	public void PitSlotUpgrade(int slotId, int level) { }

	public void PlayerNameChanged(string oldName, string newName) { }

	public void PopUpAction(string windowName, KeyValuePair<String, String> arg) { }

	public void PopUpAction(string windowName, string popUpAction) { }

	public void PopUpAction(ICleanNameProvider window, string popUpAction) { }

	public void PopupAttackTypes(bool isBattle) { }

	public void PopupChapter() { }

	public void PopupSacrificeUnequip() { }

	public void PopupUnequip(bool isSolo) { }

	public bool ProcessDataLogicAnalytics(List<IDataAnalyticsEventCustom> events) { }

	public void ProgressionOfferStats(IReadOnlyList<IDataOfferActive> offers) { }

	public void PurchaseTap(string productId, string offerId = null) { }

	public void RankUp(int level) { }

	public void RateUsShow() { }

	public void RealPayment(string paymentId, decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, Nullable<IapTransaction> transaction, string storeId = null) { }

	public void RequestComplete(string requestId, long time, bool isSuccess) { }

	public void RequestSend(string requestId, long time) { }

	public void RewardedVideoAvailable(string placement) { }

	public void RewardedVideoAvailableBattleFinished(string placement, string lootTag) { }

	public void RewardedVideoAvailablePreBattle() { }

	public void RewardedVideoAvailableRedeal() { }

	public void RewardedVideoAvailableSummon(bool isResultSummon) { }

	public void RewardedVideoAvailebleClaimQuestLoot() { }

	public void RewardedVideoSkip(string placement) { }

	public void ScreenClose(ICleanNameProvider window, int windowLiveTimeSeconds) { }

	public void SendBattleInfo(Dictionary<String, Object> battleInfo) { }

	public void SendBattleLog(GameMode mode, string placeId, string levelId, BattleResult battleResult, Dictionary<String, Object> battleLog) { }

	public void SetCustomValue(string key, string value) { }

	public void SetOverrideAnalytics(int abGroup) { }

	public void SetPlayerId(string playerId) { }

	public void SettingsHapticCustomEvent(bool isEnable) { }

	public void SettingsMusicCustomEvent(bool isEnable) { }

	public void SettingsNotificationCustomEvent(bool isEnable) { }

	public void SettingsSoundsCustomEvent(bool isEnable) { }

	public void SettingsTapCustomEvent() { }

	public void ShardsIncome(IFragmentSummonLoot loot, SourceData source) { }

	public void ShopPackPurchase(IDataEventShopPackPurchase dataEvent) { }

	public void ShowAdReward(string place, bool isSuccess, float time) { }

	public void ShowPopup(string type, Dictionary<String, Object> data) { }

	public void ShowScreen(ICleanNameProvider window, IReadOnlyList<ICleanNameProvider> openedWindows) { }

	public void SkinAssign(IDataEventCardSkinAssigned data) { }

	public void SkinObtain(IDataEventCardSkinAdded data) { }

	public void SkinReset(IDataEventCardSkinReset data) { }

	public void SkinUpgrade(IDataEventCardSkinUpgraded data) { }

	public void SkinViewChange(IDataEventCardSkinSelected data) { }

	public void SkipBattle(int count) { }

	public void SkipBattleEnd(int countFights, int factFights, int staminaUsed) { }

	public void SkipBattleStart(int countFights, bool continueMaxLvl, bool continueLose, bool useGems, IReadOnlyList<Int32> ranks) { }

	public ITransactionTracer StartTrackingExecutionTime(string stepName) { }

	public void Summon(string summonType, int summonCounter, IReadOnlyDictionary<String, Int32> summonIndexHistory, IReadOnlyList<ISummonItem> summonedItems, string error) { }

	public void SummonmenuTap(string summonId) { }

	public void SummonSkipTap(int shown, int skipped) { }

	public void TapOnButton(ICleanNameProvider window, string buttonName) { }

	public void TapOnButton(string screenId, string buttonName) { }

	public void TapOnMinigame() { }

	public void TapUI(string name) { }

	public void TempleRaidingUpdate(IDataEventTempleRaiding data) { }

	public void TimerAcceleration(IDataEventTimeReduced data) { }

	public void TournamentFinished(string eventId, int position, int points) { }

	public void TrackExecutionTime(string stepName, float stepDuration) { }

	public void TrackLoaded() { }

	public void TrophyRoadRewardStatusChanged(string trophyRoadId, IDataModelMission modelMission) { }

	public void TutorialCompleteMain() { }

	public void TutorialCompleteStage(int stage, string tutorialId) { }

	public void TutorialCompleteStep(int stage, int step, string tutorialId) { }

	public void TutorialStart() { }

	public void TutorialStartStage(int stage, string tutorialId) { }

	public void TutorialStartStep(int stage, int step, string tutorialId) { }

	[Obsolete("This method is obsolete. Use the TutorialStartStep/TutorialCompleteStep instead.")]
	public void TutorialStep(int state, string tutorialId) { }

	public void UndoAutoEquip(IDeckCard card, double powerBefore, EquipUnEquipEquipmentEventSource eventSource) { }

	public void UndoAutoEquipDeck(string deckId, DeckType deckType, IReadOnlyList<IDeckCard> cardsBefore, IReadOnlyList<IDeckCard> cardsAfter) { }

	public void UpgradeCardClassLevel(IDataEventCardTraitify data) { }

	public void UpgradeCardMaxLevel() { }

	public void UpgradeClassStrength(IDataEventTownHallCardClassUpgraded dataEvent) { }

	public void UpgradeFactionStrength(int level, FractionType fractionType) { }

	public void ValidatePayment(string paymentId, decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, Nullable<IapTransaction> transaction, string storeId = null) { }

	public void WheelOfFortuneSpin(IDataEventWheelOfFortuneSpin data, AnalyticsCurrency analyticsCurrency) { }

	public void XpBoostTurn(bool isEnable) { }

}

