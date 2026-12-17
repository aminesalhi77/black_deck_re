namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureAdRewards : FeatureBase, IFeatureAdRewards, IFeature
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass102_0
	{
		public bool isSuccess; //Field offset: 0x10
		public bool isComplete; //Field offset: 0x11

		public <>c__DisplayClass102_0() { }

		internal void <ShowVideoAsync>b__0(SourceData _, string _, bool success) { }

		internal bool <ShowVideoAsync>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass103_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Action<SourceData, String, Boolean> onCloseCallback; //Field offset: 0x10
		public SourceData source; //Field offset: 0x18
		[Nullable(0)]
		public string place; //Field offset: 0x28

		public <>c__DisplayClass103_0() { }

		internal void <ShowVideo>b__0(bool isShowed) { }

	}

	[CompilerGenerated]
	private struct <ShowActivityRewardsTimerVideo>d__95 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureAdRewards <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public RectTransform rectTransform; //Field offset: 0x28
		private bool <isSuccess>5__2; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestAdReward> <>u__1; //Field offset: 0x38
		[Nullable(0)]
		private Awaiter<Boolean> <>u__2; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ShowBattleCardResurrectVideo>d__97 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureAdRewards <>4__this; //Field offset: 0x20
		public GameMode gameMode; //Field offset: 0x28
		[Nullable(0)]
		public RectTransform rectTransform; //Field offset: 0x30
		[Nullable(0)]
		private string <place>5__2; //Field offset: 0x38
		private bool <isSuccess>5__3; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestAdReward> <>u__1; //Field offset: 0x48
		[Nullable(0)]
		private Awaiter<Boolean> <>u__2; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ShowBattlePassAdsVideo>d__114 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureAdRewards <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string battlePassId; //Field offset: 0x28
		[Nullable(0)]
		public RectTransform rectTransform; //Field offset: 0x30
		public int expCount; //Field offset: 0x38
		private bool <isSuccess>5__2; //Field offset: 0x3C
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataBattlePassExpPurchaseRequest> <>u__1; //Field offset: 0x40
		[Nullable(0)]
		private Awaiter<Boolean> <>u__2; //Field offset: 0x58
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestAdReward> <>u__3; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ShowBattleRewardVideo>d__85 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IConfigAdRewardsBattleRewardLoot loot; //Field offset: 0x20
		[Nullable(0)]
		public FeatureAdRewards <>4__this; //Field offset: 0x28
		public SourceData source; //Field offset: 0x30
		[Nullable(0)]
		public RectTransform rectTransform; //Field offset: 0x40
		[Nullable(0)]
		private string <place>5__2; //Field offset: 0x48
		private bool <isSuccess>5__3; //Field offset: 0x50
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestAdRewardBattleRewardShowed> <>u__1; //Field offset: 0x58
		[Nullable(0)]
		private Awaiter<Boolean> <>u__2; //Field offset: 0x70

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ShowEliteFreeChipTimerVideo>d__92 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureAdRewards <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public RectTransform rectTransform; //Field offset: 0x28
		private bool <isSuccess>5__2; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestAdReward> <>u__1; //Field offset: 0x38
		[Nullable(0)]
		private Awaiter<Boolean> <>u__2; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ShowLuckyBoardVideo>d__90 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureAdRewards <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public RectTransform rectTransform; //Field offset: 0x28
		private bool <isSuccess>5__2; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestAdReward> <>u__1; //Field offset: 0x38
		[Nullable(0)]
		private Awaiter<Boolean> <>u__2; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ShowShopItemVideo>d__96 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureAdRewards <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string packId; //Field offset: 0x28
		[Nullable(0)]
		public RectTransform rectTransform; //Field offset: 0x30
		private bool <isSuccess>5__2; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestAdReward> <>u__1; //Field offset: 0x40
		[Nullable(0)]
		private Awaiter<Boolean> <>u__2; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ShowSparringPitTimerVideo>d__93 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureAdRewards <>4__this; //Field offset: 0x20
		public int slotIndex; //Field offset: 0x28
		[Nullable(0)]
		public RectTransform rectTransform; //Field offset: 0x30
		private bool <isSuccess>5__2; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestAdReward> <>u__1; //Field offset: 0x40
		[Nullable(0)]
		private Awaiter<Boolean> <>u__2; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ShowTempleRaidingVideo>d__91 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureAdRewards <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public RectTransform rectTransform; //Field offset: 0x28
		private bool <isSuccess>5__2; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestAdReward> <>u__1; //Field offset: 0x38
		[Nullable(0)]
		private Awaiter<Boolean> <>u__2; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ShowTowerStaminaTimerVideo>d__94 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureAdRewards <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public RectTransform rectTransform; //Field offset: 0x28
		private bool <isSuccess>5__2; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestAdReward> <>u__1; //Field offset: 0x38
		[Nullable(0)]
		private Awaiter<Boolean> <>u__2; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ShowVideoAsync>d__101 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string place; //Field offset: 0x20
		[Nullable(0)]
		public FeatureAdRewards <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public RectTransform rectTransform; //Field offset: 0x30
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ShowVideoAsync>d__102 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureAdRewards <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string place; //Field offset: 0x28
		[Nullable(0)]
		public RectTransform rectTransform; //Field offset: 0x30
		public SourceData source; //Field offset: 0x38
		[Nullable(0)]
		private <>c__DisplayClass102_0 <>8__1; //Field offset: 0x48
		private DateTime <startTime>5__2; //Field offset: 0x50
		private Awaiter <>u__1; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public static ILogger Logger; //Field offset: 0x0
	private const string AdRewardedPrefix = "ad_rewarded_"; //Field offset: 0x0
	private const string NotEnoughResourcesCategory = "NotEnoughResourcesDefault"; //Field offset: 0x0
	private bool _isStamina; //Field offset: 0x10
	private IFeatureTimer _featureTimer; //Field offset: 0x18
	private IFeatureTutorial _featureTutorial; //Field offset: 0x20
	private IFeaturePreBattleWindows _featurePreBattleWindows; //Field offset: 0x28
	private IFeatureSparringPit _featureSparringPit; //Field offset: 0x30
	private DataFeatureRank _dataFeatureRank; //Field offset: 0x38
	[CompilerGenerated]
	private Action<IReadOnlyList`1<IDataModelItem>, IReadOnlyList`1<IDataModelItem>> OnBattleRewardShowed; //Field offset: 0x40
	[CompilerGenerated]
	private Action<Int32> OnNotEnoughShowed; //Field offset: 0x48
	[CompilerGenerated]
	private Action OnSummonShowed; //Field offset: 0x50
	[CompilerGenerated]
	private Action<Boolean> OnAdVideoAfterShowed; //Field offset: 0x58
	private string PlaceResultSummon; //Field offset: 0x60
	private string PlaceStaminaRefill; //Field offset: 0x68
	private string PlaceArenaStaminaRefill; //Field offset: 0x70
	private string PlaceClaimQuestLoot; //Field offset: 0x78
	private string PlaceNotEnoughResources; //Field offset: 0x80
	private string PlaceRedeal; //Field offset: 0x88
	private string PlaceTempleRaiding; //Field offset: 0x90
	private string PlaceEliteFreeChipTimer; //Field offset: 0x98
	private string PlaceSparringPitTimer; //Field offset: 0xA0
	private string PlaceTreasureTowerTimer; //Field offset: 0xA8
	private string PlaceActivityRewardsTimer; //Field offset: 0xB0
	private string PlaceBattleResurrectCard; //Field offset: 0xB8
	private string PlaceLuckyBoard; //Field offset: 0xC0
	private string PlaceBattlePass; //Field offset: 0xC8
	private string PlaceCampaignReviveCard; //Field offset: 0xD0
	private bool _isAdsSkipEnabled; //Field offset: 0xD8
	private UniTask _adRewardSummonShowedTask; //Field offset: 0xE0

	public override event Action<Boolean> OnAdVideoAfterShowed
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action<IReadOnlyList`1<IDataModelItem>, IReadOnlyList`1<IDataModelItem>> OnBattleRewardShowed
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action<Int32> OnNotEnoughShowed
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action OnSummonShowed
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	private string PlaceSummon
	{
		private get { } //Length: 64
	}

	private static FeatureAdRewards() { }

	public FeatureAdRewards() { }

	[CompilerGenerated]
	public override void add_OnAdVideoAfterShowed(Action<Boolean> value) { }

	[CompilerGenerated]
	public override void add_OnBattleRewardShowed(Action<IReadOnlyList`1<IDataModelItem>, IReadOnlyList`1<IDataModelItem>> value) { }

	[CompilerGenerated]
	public override void add_OnNotEnoughShowed(Action<Int32> value) { }

	[CompilerGenerated]
	public override void add_OnSummonShowed(Action value) { }

	public override void EnableAdsSkip(bool isEnable) { }

	private IReadOnlyList<IConfigAdRewardsBattleRewardLoot> FindBattleRewardPlaceCategory(string place) { }

	private string get_PlaceSummon() { }

	public override string GetActivityRewardsPlace() { }

	public override int GetActivityRewardsTimerVideoCount() { }

	private int GetAdTicketCount() { }

	private int GetAvailableVideoCount(string place) { }

	public override int GetBattleCardResurrectVideoCount(GameMode gameMode) { }

	public override string GetBattlePassPlace() { }

	private string GetBattlePlace(GameMode gameMode, string place) { }

	public override string GetBattleResurrectPlace() { }

	public override IDataModelItem GetBattleReward(IConfigAdRewardsBattleRewardLoot loot, int seed) { }

	public override IReadOnlyList<IConfigAdRewardsBattleRewardLoot> GetBattleRewardLoot(string place, bool isWin) { }

	public override string GetBattleRewardPlace(string place, bool isWin) { }

	public override string GetCampaignReviveCardPlace() { }

	public override string GetClaimQuestLootPlacement() { }

	public override string GetEliteFreeChipPlace() { }

	public override TimeSpan GetEliteFreeChipTimerReward() { }

	public override int GetEliteFreeChipTimerVideoCount() { }

	public override string GetLuckyBoardPlace() { }

	public override TimeSpan GetNextBattlePassVideo(string eventId) { }

	public override int GetNotEnoughRefillAmount(bool isStamina) { }

	public override IReadOnlyList<IConfigAdRewardsBattleRewardLoot> GetNotEnoughResourcesReward() { }

	public override int GetNotEnoughVideoCount(bool isStamina) { }

	public override string GetPlaceNotEnoughResources() { }

	public override string GetRedealPlace(GameMode gameMode) { }

	public override int GetShopItemVideoCount(string packId) { }

	public override TimeSpan GetShopItemVideoNextIn(string packId) { }

	public override string GetSparringPitPlace() { }

	public override TimeSpan GetSparringPitTimerReward() { }

	public override int GetSparringPitTimerVideoCount() { }

	public override string GetSummonPlace(bool isResultSummon) { }

	private TimeSpan GetTempleRaidingVideoCooldown() { }

	public override int GetTempleRaidingVideoCount() { }

	public TimeSpan GetTimerReward(string place) { }

	public override TimeSpan GetTowerStaminaTimerReward() { }

	public override int GetTowerStaminaTimerVideoCount() { }

	public override string GetTreasureTowerPlace() { }

	private void InvokeOnNotEnoughShowed(IEventBase eventBase) { }

	private void InvokeOnStageWinShowed(IEventBase eventBase) { }

	private void InvokeOnSummonShowed() { }

	public override bool IsActivityRewardsTimerVideoAvailable() { }

	private bool IsAdBlockDataStatistic() { }

	private bool IsAdRewardAvailable(string place) { }

	public override bool IsAdTicketAvailable() { }

	public override bool IsAdTicketLock() { }

	private bool IsAvailableVideo(string place) { }

	public override bool IsBattlePassVideoAvailable(string eventId) { }

	public override bool IsBattleRewardVideo(string partPlace, bool isWin) { }

	public override bool IsEliteFreeChipTimerVideoAvailable() { }

	public override bool IsLuckyBoardVideoAvailable() { }

	public override bool IsNotEnoughResourcesVideo(out bool isAvailable) { }

	public override bool IsNotEnoughVideo(bool isStamina) { }

	public override bool IsQuestVideo() { }

	public override bool IsRedealBattleCardsVideo(GameMode gameMode) { }

	public override bool IsShopItemVideoAvailable(string packId) { }

	public override bool IsSparringPitTimerVideoAvailable() { }

	public override bool IsSummonVideo(out bool isAvailable, bool isResultSummon) { }

	public override bool IsTempleRaidingVideoAvailable() { }

	public override bool IsTowerStaminaTimerVideoAvailable() { }

	private void OnAdVideoShowed(SourceData source, string place, bool isShowed) { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	private void OnNotEnoughVideoShowed(SourceData source, string place, bool isShowed) { }

	private void OnSummonVideoShowed(SourceData source, string place, bool isShowed) { }

	[CompilerGenerated]
	public override void remove_OnAdVideoAfterShowed(Action<Boolean> value) { }

	[CompilerGenerated]
	public override void remove_OnBattleRewardShowed(Action<IReadOnlyList`1<IDataModelItem>, IReadOnlyList`1<IDataModelItem>> value) { }

	[CompilerGenerated]
	public override void remove_OnNotEnoughShowed(Action<Int32> value) { }

	[CompilerGenerated]
	public override void remove_OnSummonShowed(Action value) { }

	private UniTask<DataRequestAdReward> SendActivityRewardsTimerRequest(bool isSkipTicket) { }

	private UniTask<DataRequestAdReward> SendBattleCardResurrectRequest(string place, bool isSkipTicket) { }

	private UniTask<DataRequestAdReward> SendBattlePassRequest() { }

	private UniTask<DataRequestAdReward> SendEliteFreeChipTimerRequest(bool isSkipTicket) { }

	private UniTask<DataRequestAdReward> SendLuckyBoardRequest(bool isSkipTicket) { }

	private UniTask<DataRequestAdReward> SendShopItemRequest(string packId, bool isSkipTicket) { }

	private UniTask<DataRequestAdReward> SendSparringPitTimerRequest(int slotIndex, bool isSkipTicket) { }

	private UniTask<DataRequestAdReward> SendTempleRaidingRequest(bool isSkipTicket) { }

	private UniTask<DataRequestAdReward> SendTowerStaminaTimerRequest(bool isSkipTicket) { }

	[AsyncStateMachine(typeof(<ShowActivityRewardsTimerVideo>d__95))]
	[NullableContext(0)]
	public override UniTask<Boolean> ShowActivityRewardsTimerVideo(RectTransform rectTransform) { }

	[AsyncStateMachine(typeof(<ShowBattleCardResurrectVideo>d__97))]
	[NullableContext(0)]
	public override UniTask<Boolean> ShowBattleCardResurrectVideo(GameMode gameMode, RectTransform rectTransform) { }

	[AsyncStateMachine(typeof(<ShowBattlePassAdsVideo>d__114))]
	public override UniTask<Boolean> ShowBattlePassAdsVideo(RectTransform rectTransform, string battlePassId, int expCount) { }

	[AsyncStateMachine(typeof(<ShowBattleRewardVideo>d__85))]
	public override UniTask<Boolean> ShowBattleRewardVideo(RectTransform rectTransform, IConfigAdRewardsBattleRewardLoot loot, SourceData source) { }

	[AsyncStateMachine(typeof(<ShowEliteFreeChipTimerVideo>d__92))]
	[NullableContext(0)]
	public override UniTask<Boolean> ShowEliteFreeChipTimerVideo(RectTransform rectTransform) { }

	[AsyncStateMachine(typeof(<ShowLuckyBoardVideo>d__90))]
	[NullableContext(0)]
	public override UniTask<Boolean> ShowLuckyBoardVideo(RectTransform rectTransform) { }

	public override void ShowNotEnoughVideo(RectTransform rectTransform, bool isStamina) { }

	public override void ShowQuestVideo(RectTransform rectTransform, string missionId) { }

	public override void ShowRedealBattleCardsVideo(GameMode gameMode, RectTransform rectTransform) { }

	[AsyncStateMachine(typeof(<ShowShopItemVideo>d__96))]
	public override UniTask<Boolean> ShowShopItemVideo(string packId, RectTransform rectTransform) { }

	[AsyncStateMachine(typeof(<ShowSparringPitTimerVideo>d__93))]
	[NullableContext(0)]
	public override UniTask<Boolean> ShowSparringPitTimerVideo(int slotIndex, RectTransform rectTransform) { }

	public override void ShowSummonVideo(RectTransform rectTransform, bool isResultSummon) { }

	[AsyncStateMachine(typeof(<ShowTempleRaidingVideo>d__91))]
	[NullableContext(0)]
	public override UniTask<Boolean> ShowTempleRaidingVideo(RectTransform rectTransform) { }

	[AsyncStateMachine(typeof(<ShowTowerStaminaTimerVideo>d__94))]
	[NullableContext(0)]
	public override UniTask<Boolean> ShowTowerStaminaTimerVideo(RectTransform rectTransform) { }

	private void ShowVideo(RectTransform rectTransform, SourceData source, string place, Action<SourceData, String, Boolean> onCloseCallback) { }

	[AsyncStateMachine(typeof(<ShowVideoAsync>d__102))]
	private UniTask<Boolean> ShowVideoAsync(RectTransform rectTransform, SourceData source, string place) { }

	[AsyncStateMachine(typeof(<ShowVideoAsync>d__101))]
	private UniTask<Boolean> ShowVideoAsync(RectTransform rectTransform, string place) { }

	public override void SkipBattleRewardVideo(SourceData source, IConfigAdRewardsBattleRewardLoot loot) { }

}

