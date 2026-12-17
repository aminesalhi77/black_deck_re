namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
internal class FeatureAnalytics : FeatureBase, IFeatureAnalytics
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass39_0
	{
		[Nullable(0)]
		public string id; //Field offset: 0x10

		public <>c__DisplayClass39_0() { }

		internal bool <EventLiveOpsGetLoot>b__0(IDataModelMission x) { }

	}

	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x10

	public FeatureAnalytics() { }

	private void AnalyticsEventCustomHandler(IEventBase eventBase) { }

	private void ClaimActivityRewardEventHandler(IEventBase eventBase) { }

	private void ClaimDailyRewardEventHandler(IEventBase eventBase) { }

	private void DataEventAdRewardsBattleRewardShowedHandler(IEventBase eventBase) { }

	private void DataEventArenaMilestoneCollected(IEventBase eventBase) { }

	private void DataEventArenaRewardClaimedHandler(IEventBase eventBase) { }

	private void DataEventArenaSeasonCompletedHandler(IEventBase eventBase) { }

	private void DataEventArenaSeasonStartedHandler(IEventBase eventBase) { }

	private void DataEventCardXpChangedHandler(IEventBase eventBase) { }

	private void DataEventCheatDetectedHandler(IEventBase eventBase) { }

	private void DataEventGainStarsHandler(IEventBase eventBase) { }

	private void DataEventLiveOpsLootClaimHandler(IEventBase eventBase) { }

	private void DataEventMakeFoilCardHandler(IEventBase eventBase) { }

	private void DataEventPlayerNameChangedHandler(IEventBase eventBase) { }

	private void DataEventRewardedVideoSkippedHandler(IEventBase eventBase) { }

	private void DataEventTimeReducedHandler(IEventBase eventBase) { }

	private void EventArenaHandler(IEventBase eventBase) { }

	private void EventCardCollectionLimitReached(IEventBase eventBase) { }

	private void EventCardFoilLevelPurchasedHandler(IEventBase eventBase) { }

	private void EventCardFoilResetHandler(IEventBase eventBase) { }

	private void EventCardLevelCapUpgradedHandler(IEventBase eventBase) { }

	private void EventCardSkinAddedHandler(IEventBase eventBase) { }

	private void EventCardSkinAssignedHandler(IEventBase eventBase) { }

	private void EventCardSkinResetHandler(IEventBase eventBase) { }

	private void EventCardSkinSelectedHandler(IEventBase eventBase) { }

	private void EventCardSkinUpgradedHandler(IEventBase eventBase) { }

	private void EventCardTraitifyHandler(IEventBase eventBase) { }

	private void EventClaimMissionRewardHandler(IEventBase eventBase) { }

	private void EventDeckCreatedHandler(IEventBase eventBase) { }

	private void EventEventTempleRaidingHandler(IEventBase eventBase) { }

	private void EventFuseHandler(IEventBase eventBase) { }

	private void EventGemMineUpgradedHandler(IEventBase eventBase) { }

	private void EventGodsCardCollectedHandler(IEventBase eventBase) { }

	private void EventGodsCardUpgradedHandler(IEventBase eventBase) { }

	private void EventGuildBossChestClaimedHandler(IEventBase eventBase) { }

	private void EventGuildBossChestUnlockedHandler(IEventBase eventBase) { }

	private void EventGuildBossDifficultyUnlockedHandler(IEventBase eventBase) { }

	private void EventGuildQuestRewardCollectedHandler(IEventBase eventBase) { }

	private void EventGuildShopChangedHandler(IEventBase eventBase) { }

	private void EventGuildShopItemPurchasedHandler(IEventBase eventBase) { }

	private void EventGuildWarRewardClaimedHandler(IEventBase eventBase) { }

	private void EventLevelUpHandler() { }

	private void EventLiveOpsGetLoot(IEventBase eventBase) { }

	private void EventMarketItemPurchasedHandler(IEventBase eventBase) { }

	private void EventMarketLootRefreshHandler(IEventBase eventBase) { }

	private void EventMarketSlotPurchasedHandler(IEventBase eventBase) { }

	private void EventMoneyBoxChangedHandler(IEventBase eventBase) { }

	private void EventShopPackPurchaseHandler(IEventBase eventBase) { }

	private void EventSummonLiveOpsChangedHandler(IEventBase eventBase) { }

	private void EventTownHallCardClassUpgradedHandler(IEventBase eventBase) { }

	private void EventWheelOfFortuneSpin(IEventBase eventBase) { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

}

