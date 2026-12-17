namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class DailyRewardsPopUp : BaseWindow, IAnalyticsWindow
{
	[CompilerGenerated]
	private struct <ClaimReward>d__32 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public DailyRewardsPopUp <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		public bool isHide; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<IReadOnlyList<IDataModelItem>> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetupAsync>d__24 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x10
		[Nullable(0)]
		public DailyRewardsPopUp <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Header("Unique")]
	[SerializeField]
	private Transform tabsRoot; //Field offset: 0x118
	[SerializeField]
	private Transform dailyItemsRoot; //Field offset: 0x120
	[SerializeField]
	private EffectScroll tabsScrollRect; //Field offset: 0x128
	[SerializeField]
	private GrowthFundOfferPanel _growthFundOfferPanel; //Field offset: 0x130
	[SerializeField]
	private GameObject bannerState; //Field offset: 0x138
	private IFeatureRewards _featureRewards; //Field offset: 0x140
	private IFeatureOffers _featureOffers; //Field offset: 0x148
	private IFeatureApplication _featureApplication; //Field offset: 0x150
	private IAssets _assets; //Field offset: 0x158
	private ILocalization _localization; //Field offset: 0x160
	private IModuleConfigCards _configCards; //Field offset: 0x168
	private IConfigMain _configMain; //Field offset: 0x170
	private CancellationToken _token; //Field offset: 0x178
	private readonly List<DailyRewardItem> _dailyRewardItems; //Field offset: 0x180
	private readonly List<BlockTabButton> _tabs; //Field offset: 0x188
	private BlockTabButton _currentTab; //Field offset: 0x190
	[Nullable(2)]
	private IDataOfferActive _offer; //Field offset: 0x198
	private UniTask _claim; //Field offset: 0x1A0

	public override IReadOnlyDictionary<String, Object> ScreenShowAnalytics
	{
		 get { } //Length: 28
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public DailyRewardsPopUp() { }

	[CompilerGenerated]
	private void <ShowTab>b__25_0(IDataModelItem _) { }

	[AsyncStateMachine(typeof(<ClaimReward>d__32))]
	private UniTask ClaimReward(bool isHide, CancellationToken token) { }

	public override IReadOnlyDictionary<String, Object> get_ScreenShowAnalytics() { }

	public virtual WindowType get_WindowType() { }

	public virtual void Hide(bool animated = true) { }

	public virtual void OnBack() { }

	public void OnCloseClick() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

	private void Setup() { }

	[AsyncStateMachine(typeof(<SetupAsync>d__24))]
	private UniTaskVoid SetupAsync(CancellationToken token) { }

	private IBaseWindow ShowReward(IReadOnlyList<IDataModelItem> rewards) { }

	private void ShowTab(int index) { }

	private void UpdateOffer() { }

}

