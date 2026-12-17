namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureOffers : FeatureBase, IFeatureOffers, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDataOfferActive, Boolean> <>9__38_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDataModelMission, Boolean> <>9__41_2; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IDataOfferActive, Boolean> <>9__42_0; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IDataOfferActive, Boolean> <>9__46_0; //Field offset: 0x20
		[Nullable(0)]
		public static Func<IDataOfferActive, Boolean> <>9__52_0; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <GetActiveCardSkinOffers>b__38_0(IDataOfferActive o) { }

		[NullableContext(0)]
		internal bool <GetActiveGrowthFundOffer>b__41_2(IDataModelMission x) { }

		[NullableContext(0)]
		internal bool <GetCalendarClaimAlert>b__46_0(IDataOfferActive o) { }

		[NullableContext(0)]
		internal bool <GetLoginCalendarOfferAvailable>b__52_0(IDataOfferActive o) { }

		[NullableContext(0)]
		internal bool <GetShopOffers>b__42_0(IDataOfferActive x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		[Nullable(0)]
		public FeatureOffers <>4__this; //Field offset: 0x10
		public bool isLogin; //Field offset: 0x18

		public <>c__DisplayClass26_0() { }

		internal void <ShowOffers>b__0(ShowOffersRequest r) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_0
	{
		[Nullable(0)]
		public Action onComplete; //Field offset: 0x10

		public <>c__DisplayClass28_0() { }

		internal void <DisableAlert>b__0(OfferDisableAlertRequest x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass37_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<IDataOfferActive> offers; //Field offset: 0x10
		[Nullable(0)]
		public Func<IDataOfferActive, Boolean> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass37_0() { }

		[NullableContext(0)]
		internal bool <GetActiveOffers>b__0(IDataOfferActive o) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass39_0
	{
		[Nullable(0)]
		public IConfigCardSkin configCardSkin; //Field offset: 0x10
		[Nullable(0)]
		public Func<IDataModelItem, Boolean> <>9__1; //Field offset: 0x18

		public <>c__DisplayClass39_0() { }

		[NullableContext(0)]
		internal bool <IsActiveSkinOffer>b__0(IDataOfferActive offer) { }

		[NullableContext(0)]
		internal bool <IsActiveSkinOffer>b__1(IDataModelItem item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass41_0
	{
		public OfferDisplayArea displayArea; //Field offset: 0x10
		[Nullable(0)]
		public IDataOfferActive offer; //Field offset: 0x18

		public <>c__DisplayClass41_0() { }

		[NullableContext(0)]
		internal bool <GetActiveGrowthFundOffer>b__0(IDataOfferActive x) { }

		internal bool <GetActiveGrowthFundOffer>b__1(IDataModelMission x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass43_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<IDataOfferActive> offers; //Field offset: 0x10
		[Nullable(0)]
		public Func<IDataOfferActive, Boolean> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass43_0() { }

		[NullableContext(0)]
		internal bool <GetMainMenuIconOffers>b__0(IDataOfferActive o) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass44_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<IDataOfferActive> offers; //Field offset: 0x10
		[Nullable(0)]
		public Func<IDataOfferActive, Boolean> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass44_0() { }

		[NullableContext(0)]
		internal bool <GetGuildLobbyIconOffers>b__0(IDataOfferActive o) { }

	}

	[CompilerGenerated]
	private struct <BuyOffer>d__31 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IDataOfferActive offer; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<OfferPurchaseRequest> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RemoveFlashOffer>d__32 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IDataOfferActive offer; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<RemoveOfferRequest> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private IDataOfferActive _temp; //Field offset: 0x10
	private UniTask _showOffers; //Field offset: 0x18
	private bool _isShowOffersAtLogin; //Field offset: 0x28
	private IFeatureUnlock _featureUnlock; //Field offset: 0x30
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0x38
	private IFeatureSeason _featureSeason; //Field offset: 0x40
	private IFeatureGuilds _featureGuilds; //Field offset: 0x48
	private IFeaturePlayer _featurePlayer; //Field offset: 0x50
	private IFeatureMissions _featureMissions; //Field offset: 0x58
	private IXPBoostFeature _xpBoostFeature; //Field offset: 0x60
	private FeatureCustomOfferBehaviour _featureCustomOfferBehaviour; //Field offset: 0x68
	private DataFeatureOffers _dataFeatureOffers; //Field offset: 0x70
	private DataFeatureRank _dataFeatureRank; //Field offset: 0x78
	[CompilerGenerated]
	private Action OnOffersChanged; //Field offset: 0x80
	[CompilerGenerated]
	private Action<String, IReadOnlyList`1<IDataModelItem>> OnBuyOffer; //Field offset: 0x88

	public override event Action<String, IReadOnlyList`1<IDataModelItem>> OnBuyOffer
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action OnOffersChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override IReadOnlyList<IDataOfferActive> AllOffers
	{
		 get { } //Length: 28
	}

	public FeatureOffers() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <GetPlayerSegments>b__45_0(IDataSegment segment) { }

	[CompilerGenerated]
	public override void add_OnBuyOffer(Action<String, IReadOnlyList`1<IDataModelItem>> value) { }

	[CompilerGenerated]
	public override void add_OnOffersChanged(Action value) { }

	[AsyncStateMachine(typeof(<BuyOffer>d__31))]
	public override UniTask BuyOffer(IDataOfferActive offer) { }

	public override bool CheckBuyOffer(IDataOfferActive offer) { }

	private void DayCircleChanged() { }

	public override void DisableAlert(string id, Action onComplete = null) { }

	public override IReadOnlyList<IDataOfferActive> get_AllOffers() { }

	public override IReadOnlyList<IDataOfferActive> GetActiveAlertsNoPopUpOffers() { }

	public override IReadOnlyList<IDataOfferActive> GetActiveAlertsProgressNoPopUpOffers() { }

	public override IEnumerable<IDataOfferActive> GetActiveCardSkinOffers() { }

	[NullableContext(2)]
	public override IDataOfferActive GetActiveGrowthFundOffer(OfferDisplayArea displayArea) { }

	public override IReadOnlyList<IDataOfferActive> GetActiveOffers() { }

	private bool GetCalendarClaimAlert(IDataOfferActive offer) { }

	public override int GetCalendarClaimAlerts() { }

	public override IReadOnlyList<IDataOfferActive> GetGuildLobbyIconOffers() { }

	public override IOfferConfig GetHeadGroupOfferConfig(IOfferConfig offerConfig) { }

	public override IDataOfferActive GetLoginCalendarOfferAvailable(IDataOfferActive offer) { }

	public override TimeSpan GetLoginCalendarRewardNextLeftTime() { }

	public override DateTime GetLoginCalendarRewardNextTime() { }

	public override IReadOnlyList<IDataOfferActive> GetMainMenuIconOffers() { }

	public override IReadOnlyList<IOfferConfig> GetOtherGroupOfferConfigs(IOfferConfig offerConfig) { }

	public override IReadOnlyList<IDataOfferInactive> GetOtherGroupOffers(IDataOfferInactive offer, bool isIncludeSelf = false) { }

	public override IReadOnlyList<IDataOfferActive> GetOtherGroupOffers(IDataOfferActive offer, bool isIncludeSelf = false) { }

	public override IEnumerable<IDataSegment> GetPlayerSegments(Func<IDataSegment, Boolean> predicate) { }

	public override IReadOnlyList<IDataOfferActive> GetShopOffers() { }

	private void InvokeOnBuyOffer(IEventBase eventBase) { }

	private void InvokeOnDayCircleChanged() { }

	private void InvokeOnOffersChanged() { }

	public override bool IsActiveOffer(IOfferConfig config, IDataOfferActive active) { }

	public override bool IsActiveSkinOffer(IConfigCardSkin configCardSkin) { }

	public override bool IsAlertEnable(IDataOfferActive offer) { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	private void OnShowOfferRequest(bool isLogin, OfferDisplayArea displayArea, ShowOffersResult result) { }

	[CompilerGenerated]
	public override void remove_OnBuyOffer(Action<String, IReadOnlyList`1<IDataModelItem>> value) { }

	[CompilerGenerated]
	public override void remove_OnOffersChanged(Action value) { }

	[AsyncStateMachine(typeof(<RemoveFlashOffer>d__32))]
	public override UniTask RemoveFlashOffer(IDataOfferActive offer) { }

	public override void SetEquipmentsAsMultiSelectAttributes(IReadOnlyList<IDataModelItem> items) { }

	public override void SetEquipmentsAsRandomSecondaryAttributes(IReadOnlyList<IDataModelItem> items) { }

	private void ShowGuildPopUps() { }

	private static void ShowLiveOpsEndPopUps(ShowOffersResult result) { }

	private void ShowLiveOpsStartPopUps(ShowOffersResult result) { }

	private void ShowOffer(IReadOnlyList<ValueTuple`2<IDataOfferActive, Boolean>> showQueue, bool isLogin, List<CurrencyType> types) { }

	public override void ShowOfferPopUp(IDataOfferActive progress, SourceType source, bool isAutoOpen, WindowOpenWhen condition = 1) { }

	private void ShowOfferPopUpInternal(IDataOfferActive progress, SourceType source, bool isAutoOpen, WindowOpenWhen condition) { }

	public override UniTask ShowOffers(bool isLogin, OfferDisplayArea displayArea) { }

	private void ShowSeasonNewWeekPopUps(ShowOffersResult result) { }

	private void ShowTowerPopUps(bool isLogin) { }

	private void ShowUnlockFeature(LockFeature feature) { }

	private void TryShowTower() { }

}

