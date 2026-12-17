namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GrowthFundOfferPanel : BaseOfferPanel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDataModelMission, Boolean> <>9__33_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <ClaimAllAsync>b__33_0(IDataModelMission x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		[Nullable(0)]
		public string offerId; //Field offset: 0x10
		[Nullable(0)]
		public GrowthFundOfferPanel <>4__this; //Field offset: 0x18

		public <>c__DisplayClass27_0() { }

		internal bool <Setup>b__0(IDataModelMission x) { }

		[NullableContext(0)]
		internal GrowthFundItemController <Setup>b__1(IDataModelMission mission) { }

	}

	[CompilerGenerated]
	private struct <ClaimAllAsync>d__33 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GrowthFundOfferPanel <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Awaiter<IReadOnlyList<IDataModelItem>> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly List<PoolElement> _rewards; //Field offset: 0xB8
	[CompilerGenerated]
	private Action OnCloseOffer; //Field offset: 0xC0
	[SerializeField]
	private TMP_Text titleLabel; //Field offset: 0xC8
	[SerializeField]
	private TMP_Text descriptionLabel; //Field offset: 0xD0
	[SerializeField]
	private TMP_Text priceText; //Field offset: 0xD8
	[SerializeField]
	private GameObject saleState; //Field offset: 0xE0
	[SerializeField]
	private TMP_Text saleText; //Field offset: 0xE8
	[SerializeField]
	private DownloadImage iconImage; //Field offset: 0xF0
	[SerializeField]
	private Image backgroundImage; //Field offset: 0xF8
	[SerializeField]
	private RectTransform totalRewardsContainer; //Field offset: 0x100
	[SerializeField]
	private RectTransform buyButtonActiveState; //Field offset: 0x108
	[SerializeField]
	private RectTransform claimAllInactiveState; //Field offset: 0x110
	[SerializeField]
	private RectTransform claimAllActiveState; //Field offset: 0x118
	[SerializeField]
	[Space]
	private EffectScroll effectScroll; //Field offset: 0x120
	[SerializeField]
	private GrowthFundDynamicGrid dynamicGrid; //Field offset: 0x128
	[SerializeField]
	[Space]
	private bool isEnableScroll; //Field offset: 0x130
	private IFeatureMissions _featureMissions; //Field offset: 0x138
	private IFeatureRewards _featureRewards; //Field offset: 0x140
	private IFeatureTimer _featureTimer; //Field offset: 0x148
	private IAssets _assets; //Field offset: 0x150
	private IData _data; //Field offset: 0x158
	private List<IDataModelMission> _missions; //Field offset: 0x160
	private UniTask _activeProcess; //Field offset: 0x168
	private bool _isOfferRemove; //Field offset: 0x178

	public event Action OnCloseOffer
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public GrowthFundOfferPanel() { }

	[CompilerGenerated]
	public void add_OnCloseOffer(Action value) { }

	public void ClaimAll() { }

	[AsyncStateMachine(typeof(<ClaimAllAsync>d__33))]
	private UniTask ClaimAllAsync(CancellationToken token) { }

	public IReadOnlyDictionary<String, Object> GetAnalyticsData() { }

	private float GetStartScrollPosition() { }

	private bool HasUnclaimedMission() { }

	private bool IsAllMissionsCollected() { }

	protected virtual void OnBuyCallBack(string offerId, IReadOnlyList<IDataModelItem> rewards) { }

	public void OnBuyTap() { }

	public void OnClose() { }

	public virtual void OnCreate() { }

	[CompilerGenerated]
	public void remove_OnCloseOffer(Action value) { }

	private void RemoveOffer() { }

	public virtual void ResetElement() { }

	private void SetTotalRewards(IEnumerable<IDataModelItem> rewards) { }

	public virtual void Setup(IDataOfferActive progress, SourceType source) { }

	private void SetupButton(bool isClaimAvailable) { }

	private void ShowInfo(RectTransform rect, string id) { }

	public void ShowPopUpClaimAllLocked() { }

	private void UpdateMissions() { }

}

