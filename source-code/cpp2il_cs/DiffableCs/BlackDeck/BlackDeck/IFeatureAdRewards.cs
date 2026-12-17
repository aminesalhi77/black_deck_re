namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureAdRewards : IFeature
{

	public event Action<Boolean> OnAdVideoAfterShowed
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<IReadOnlyList`1<IDataModelItem>, IReadOnlyList`1<IDataModelItem>> OnBattleRewardShowed
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<Int32> OnNotEnoughShowed
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnSummonShowed
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnAdVideoAfterShowed(Action<Boolean> value) { }

	[CompilerGenerated]
	public void add_OnBattleRewardShowed(Action<IReadOnlyList`1<IDataModelItem>, IReadOnlyList`1<IDataModelItem>> value) { }

	[CompilerGenerated]
	public void add_OnNotEnoughShowed(Action<Int32> value) { }

	[CompilerGenerated]
	public void add_OnSummonShowed(Action value) { }

	public void EnableAdsSkip(bool isEnable) { }

	public string GetActivityRewardsPlace() { }

	public int GetActivityRewardsTimerVideoCount() { }

	public int GetBattleCardResurrectVideoCount(GameMode gameMode) { }

	public string GetBattlePassPlace() { }

	public string GetBattleResurrectPlace() { }

	public IDataModelItem GetBattleReward(IConfigAdRewardsBattleRewardLoot loot, int seed) { }

	public IReadOnlyList<IConfigAdRewardsBattleRewardLoot> GetBattleRewardLoot(string place, bool isWin) { }

	public string GetBattleRewardPlace(string place, bool isWin) { }

	public string GetCampaignReviveCardPlace() { }

	public string GetClaimQuestLootPlacement() { }

	public string GetEliteFreeChipPlace() { }

	public TimeSpan GetEliteFreeChipTimerReward() { }

	public int GetEliteFreeChipTimerVideoCount() { }

	public string GetLuckyBoardPlace() { }

	public TimeSpan GetNextBattlePassVideo(string eventId) { }

	public int GetNotEnoughRefillAmount(bool isStamina) { }

	public IReadOnlyList<IConfigAdRewardsBattleRewardLoot> GetNotEnoughResourcesReward() { }

	public int GetNotEnoughVideoCount(bool isStamina) { }

	public string GetPlaceNotEnoughResources() { }

	public string GetRedealPlace(GameMode gameMode) { }

	public int GetShopItemVideoCount(string packId) { }

	public TimeSpan GetShopItemVideoNextIn(string packId) { }

	public string GetSparringPitPlace() { }

	public TimeSpan GetSparringPitTimerReward() { }

	public int GetSparringPitTimerVideoCount() { }

	public string GetSummonPlace(bool isResultSummon) { }

	public int GetTempleRaidingVideoCount() { }

	public TimeSpan GetTowerStaminaTimerReward() { }

	public int GetTowerStaminaTimerVideoCount() { }

	public string GetTreasureTowerPlace() { }

	public bool IsActivityRewardsTimerVideoAvailable() { }

	public bool IsAdTicketAvailable() { }

	public bool IsAdTicketLock() { }

	public bool IsBattlePassVideoAvailable(string eventId) { }

	public bool IsBattleRewardVideo(string place, bool isWin) { }

	public bool IsEliteFreeChipTimerVideoAvailable() { }

	public bool IsLuckyBoardVideoAvailable() { }

	public bool IsNotEnoughResourcesVideo(out bool isAvailable) { }

	public bool IsNotEnoughVideo(bool isStamina) { }

	public bool IsQuestVideo() { }

	public bool IsRedealBattleCardsVideo(GameMode gameMode) { }

	public bool IsShopItemVideoAvailable(string packId) { }

	public bool IsSparringPitTimerVideoAvailable() { }

	public bool IsSummonVideo(out bool isNotAvailable, bool isResultSummon) { }

	public bool IsTempleRaidingVideoAvailable() { }

	public bool IsTowerStaminaTimerVideoAvailable() { }

	[CompilerGenerated]
	public void remove_OnAdVideoAfterShowed(Action<Boolean> value) { }

	[CompilerGenerated]
	public void remove_OnBattleRewardShowed(Action<IReadOnlyList`1<IDataModelItem>, IReadOnlyList`1<IDataModelItem>> value) { }

	[CompilerGenerated]
	public void remove_OnNotEnoughShowed(Action<Int32> value) { }

	[CompilerGenerated]
	public void remove_OnSummonShowed(Action value) { }

	[NullableContext(0)]
	public UniTask<Boolean> ShowActivityRewardsTimerVideo(RectTransform rectTransform) { }

	[NullableContext(0)]
	public UniTask<Boolean> ShowBattleCardResurrectVideo(GameMode gameMode, RectTransform rectTransform) { }

	public UniTask<Boolean> ShowBattlePassAdsVideo(RectTransform rectTransform, string battlePassId, int expCount) { }

	public UniTask<Boolean> ShowBattleRewardVideo(RectTransform rectTransform, IConfigAdRewardsBattleRewardLoot loot, SourceData source) { }

	[NullableContext(0)]
	public UniTask<Boolean> ShowEliteFreeChipTimerVideo(RectTransform rectTransform) { }

	[NullableContext(0)]
	public UniTask<Boolean> ShowLuckyBoardVideo(RectTransform rectTransform) { }

	public void ShowNotEnoughVideo(RectTransform rectTransform, bool isStamina) { }

	public void ShowQuestVideo(RectTransform rectTransform, string missionId) { }

	public void ShowRedealBattleCardsVideo(GameMode gameMode, RectTransform rectTransform) { }

	public UniTask<Boolean> ShowShopItemVideo(string packId, RectTransform rectTransform) { }

	[NullableContext(0)]
	public UniTask<Boolean> ShowSparringPitTimerVideo(int slotIndex, RectTransform rectTransform) { }

	public void ShowSummonVideo(RectTransform rectTransform, bool isResultSummon) { }

	[NullableContext(0)]
	public UniTask<Boolean> ShowTempleRaidingVideo(RectTransform rectTransform) { }

	[NullableContext(0)]
	public UniTask<Boolean> ShowTowerStaminaTimerVideo(RectTransform rectTransform) { }

	public void SkipBattleRewardVideo(SourceData source, IConfigAdRewardsBattleRewardLoot loot) { }

}

