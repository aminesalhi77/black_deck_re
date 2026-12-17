namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureAlerts : FeatureBase, IFeatureAlerts, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__45_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__45_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IConfigGuildWarMapLocation, Boolean> <>9__81_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <UpdateCardsCounter>b__45_0(IDeckCard x) { }

		[NullableContext(0)]
		internal bool <UpdateCardsCounter>b__45_1(IDeckCard x) { }

		[NullableContext(0)]
		internal bool <UpdateGuildWarsNextDefenseAlert>b__81_0(IConfigGuildWarMapLocation l) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass57_0
	{
		public OfferDisplayArea displayArea; //Field offset: 0x10
		[Nullable(0)]
		public IDataOfferActive offer; //Field offset: 0x18

		public <>c__DisplayClass57_0() { }

		[NullableContext(0)]
		internal bool <UpdateGrowthFundCounter>b__0(IDataOfferActive x) { }

		internal bool <UpdateGrowthFundCounter>b__1(IDataModelMission x) { }

	}

	[CompilerGenerated]
	private struct <OnPlayerRankChangedAsync>d__32 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureAlerts <>4__this; //Field offset: 0x18
		public int rank; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		private int <i>5__2; //Field offset: 0x30
		private LockFeature <lockFeature>5__3; //Field offset: 0x34
		private bool <isFeatureLock>5__4; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestSetNewFeatureState> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private Action OnChanged; //Field offset: 0x10
	private bool _isDirty; //Field offset: 0x18
	private readonly Dictionary<AlertType, Int32> _alertCounters; //Field offset: 0x20
	private readonly Dictionary<String, Int32> _alertCountersByStringId; //Field offset: 0x28
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x30
	private IFeatureTownHall _featureTownHall; //Field offset: 0x38
	private IFeatureGuilds _featureGuilds; //Field offset: 0x40
	private IFeatureGuildChat _featureGuildChat; //Field offset: 0x48
	private IFeatureArena _featureArena; //Field offset: 0x50
	private IFeatureGods _featureGods; //Field offset: 0x58
	private IFeaturePlayer _featurePlayer; //Field offset: 0x60
	private IFeatureMissions _featureMissions; //Field offset: 0x68
	private IFeatureGuildBoss _featureGuildBoss; //Field offset: 0x70
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x78
	private IFeatureFragmentSummon _featureFragmentSummon; //Field offset: 0x80
	private IFeatureCodex _featureCodex; //Field offset: 0x88
	private IFeatureBattlePass _featureBattlePass; //Field offset: 0x90
	private IFeatureCardClasses _featureCardClasses; //Field offset: 0x98
	private IFeatureCardLevelCap _featureCardLevelCap; //Field offset: 0xA0
	private IFeatureCardConverter _featureCardConverter; //Field offset: 0xA8
	private IFeatureShopPacks _featureShopPacks; //Field offset: 0xB0
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0xB8
	private IFeatureDungeons _featureDungeons; //Field offset: 0xC0
	private DataFeatureRank _dataFeatureRank; //Field offset: 0xC8

	public override event Action OnChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public FeatureAlerts() { }

	[CompilerGenerated]
	private void <OnInitialized>b__26_0(IDeckCard arg1, bool arg2) { }

	[CompilerGenerated]
	private void <OnInitialized>b__26_1(ShopTabs x) { }

	[CompilerGenerated]
	private void <OnInitialized>b__26_2(string x) { }

	[CompilerGenerated]
	private void <OnInitialized>b__26_3(string s, int s1, string arg3) { }

	[CompilerGenerated]
	private void <OnInitialized>b__26_4(IDataModelLetter l) { }

	[CompilerGenerated]
	private void <OnInitialized>b__26_5(string s) { }

	[CompilerGenerated]
	private void <OnInitialized>b__26_6(IFeatureTutorialStage x) { }

	[CompilerGenerated]
	private void <OnInitialized>b__26_7(IFeatureTutorialStage x) { }

	[CompilerGenerated]
	private void <OpenFeature>b__37_0(DataRequestSetNewFeatureState _) { }

	[CompilerGenerated]
	public override void add_OnChanged(Action value) { }

	private void BattlePuzzleChanged() { }

	private void DungeonsChanged() { }

	private void EventResourceChanged(IEventBase eventBase) { }

	private void FragmentSummonChanged() { }

	private void FuseChanged() { }

	private void GemMineChanged() { }

	public override int GetAlertCount(AlertType alertType) { }

	public override int GetAlertCount(string alertName) { }

	private void GuildsChanged() { }

	private void LiveOpsChanged() { }

	private void MailChanged() { }

	private void OnCompleteMiniGames(bool isVictory) { }

	public virtual void OnDispose() { }

	public void OnGuildAnnouncementChanged(string message) { }

	public virtual void OnInitialized() { }

	private void OnPlayerRankChanged(int rank) { }

	[AsyncStateMachine(typeof(<OnPlayerRankChangedAsync>d__32))]
	private UniTask OnPlayerRankChangedAsync(int rank, CancellationToken token) { }

	public override void OnSummonPanelTap(AlertType alertType) { }

	public override void OpenFeature(LockFeature lockFeature) { }

	[CompilerGenerated]
	public override void remove_OnChanged(Action value) { }

	private void SetCounter(AlertType alertType, int count) { }

	private void Setup() { }

	private void ShopAlertChanged() { }

	private void ShopBankChanged() { }

	private void ShopGemsChanged() { }

	private void ShopPackChanged() { }

	private void ShopTabOffersChanged() { }

	private void SparringPitChanged() { }

	private void SupportMessageChanged() { }

	private void TimerUpdatedHandler() { }

	private void TownHallFactionsChanged() { }

	public override void UpdateAlert() { }

	private void UpdateArenaCounter() { }

	private void UpdateBattlePassCounter() { }

	private void UpdateBattlePassTournamentAlert() { }

	private void UpdateCardsCounter() { }

	private void UpdateChallengesCounter() { }

	private void UpdateCodexCardsCounter() { }

	private void UpdateCodexCardsRewardsCounter() { }

	private void UpdateCodexProgressRewardsCounter() { }

	private void UpdateFoodConverterAlert() { }

	private void UpdateGodsDeckBuilderCounter() { }

	private void UpdateGodsSummonCounter() { }

	private void UpdateGrowthFundCampaignCounter() { }

	private void UpdateGrowthFundCounter(OfferDisplayArea displayArea, AlertType alertType) { }

	private void UpdateGrowthFundDailyReward() { }

	private void UpdateGrowthFundRankCounter() { }

	private void UpdateGrowthFundTowerCounter() { }

	private void UpdateGuildBossAlert() { }

	private void UpdateGuildChatAlert() { }

	private void UpdateGuildChatUnreadAlert() { }

	private void UpdateGuildQuestsCounter() { }

	private void UpdateGuildShopAlert() { }

	private int UpdateGuildWarsNewWarAlert() { }

	private int UpdateGuildWarsNextDefenseAlert() { }

	private void UpdateGuildWarsRewardsAlert() { }

	private void UpdateMarketCounter() { }

	private void UpdateMissionsCounter() { }

	private void UpdateQuestsCounter() { }

	private void UpdateRewardsCounter() { }

	private void UpdateSummonCounter() { }

	private void UpdateTowerCounter() { }

	private void UpdateTownHallCardClassesCounter() { }

	private void UpdateTownHallCardLevelCounter() { }

	private void UpdateTownHallCounter() { }

	private void Validate() { }

	private void WheelOfFortuneChanged() { }

}

