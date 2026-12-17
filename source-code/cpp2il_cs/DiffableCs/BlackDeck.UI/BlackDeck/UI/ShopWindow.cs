namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ShopWindow : BaseWindow, ITopPanelWindow
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass35_0
	{
		[Nullable(0)]
		public string id; //Field offset: 0x10

		public <>c__DisplayClass35_0() { }

		internal bool <OnPackPurchase>b__0(ShopPackElement x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass39_0
	{
		[Nullable(0)]
		public string packId; //Field offset: 0x10

		public <>c__DisplayClass39_0() { }

		[NullableContext(0)]
		internal bool <ScrollToPack>b__0(ShopPackElement p) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass45_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1, 1})]
		public KeyValuePair<ShopTabs, Dictionary`2<String, List`1<IConfigShopPack>>> tabs; //Field offset: 0x10

		public <>c__DisplayClass45_0() { }

		internal bool <GenerateTabs>b__0(ShopTabInfo x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass45_1
	{
		[Nullable(0)]
		public IConfigShopPack item; //Field offset: 0x10

		public <>c__DisplayClass45_1() { }

		[NullableContext(0)]
		internal bool <GenerateTabs>b__2(IDataModelShopPack x) { }

	}

	[CompilerGenerated]
	private struct <ScrollToOffer>d__38 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public ShopWindow <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string offerId; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <StartScrollTo>d__41 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public ShopWindow <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public BaseElement element; //Field offset: 0x28

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		[DebuggerHidden]
		public <StartScrollTo>d__41(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[NullableContext(0)]
	private struct ShopTabInfo
	{
		public ShopTabs Tab; //Field offset: 0x0
		[Nullable(1)]
		public Transform Parent; //Field offset: 0x8

	}

	[SerializeField]
	[Space]
	private TopPanel topPanel; //Field offset: 0x118
	[SerializeField]
	private List<ShopTabInfo> shopTabs; //Field offset: 0x120
	[SerializeField]
	private TabsPanel tabsPanel; //Field offset: 0x128
	[SerializeField]
	private ScrollRect scroll; //Field offset: 0x130
	[SerializeField]
	private CardSkinsShopContent cardSkinsShopContent; //Field offset: 0x138
	[SerializeField]
	private OffersPanel offersPanel; //Field offset: 0x140
	[SerializeField]
	private ShopSubscriptionSelector subscriptionSelector; //Field offset: 0x148
	[SerializeField]
	[Space]
	private Canvas backButtonCanvas; //Field offset: 0x150
	[SerializeField]
	private Canvas shadowCanvas; //Field offset: 0x158
	[SerializeField]
	[Space]
	private GameObject offersNormalTabState; //Field offset: 0x160
	[SerializeField]
	private GameObject offersAnimationTabState; //Field offset: 0x168
	[SerializeField]
	private GameObject skinsTabState; //Field offset: 0x170
	[SerializeField]
	private GameObject skinsTabLockedState; //Field offset: 0x178
	[SerializeField]
	[Space]
	private RectTransform layoutRectTransform; //Field offset: 0x180
	[SerializeField]
	private RectTransform skinsLockedRectTransform; //Field offset: 0x188
	private IFeatureShopPacks _featureShopPacks; //Field offset: 0x190
	private IFeatureAdRewards _featureAdRewards; //Field offset: 0x198
	private IFeatureSubscribe _featureSubscribe; //Field offset: 0x1A0
	private IFeatureOffers _featureOffers; //Field offset: 0x1A8
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0x1B0
	private IFeatureRank _featureRank; //Field offset: 0x1B8
	private readonly List<PoolElement> _poolableElements; //Field offset: 0x1C0
	private readonly List<ShopPackElement> _packElements; //Field offset: 0x1C8
	private int _selectTab; //Field offset: 0x1D0
	private bool _isSkinsLockedRank; //Field offset: 0x1D4
	private IRankLock _skinsLockConfig; //Field offset: 0x1D8

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public ShopWindow() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <GenerateTabs>b__45_1(IConfigShopPack item) { }

	private void GenerateTabs() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	protected virtual void OnClose() { }

	public void OnCloseButtonClick() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	private void OnPackPurchase(string id) { }

	public void OnSkinsLockedTap() { }

	private void OnTabSelected(TabInfo tabInfo) { }

	protected virtual void ResetWindow() { }

	[AsyncStateMachine(typeof(<ScrollToOffer>d__38))]
	private UniTask ScrollToOffer(string offerId, CancellationToken token) { }

	public void ScrollToOffer(string offerId) { }

	public void ScrollToPack(string packId) { }

	public void SetActivePanel(ShopTabs tabs) { }

	public virtual void SetOrderCanvases(int order) { }

	[IteratorStateMachine(typeof(<StartScrollTo>d__41))]
	private IEnumerator StartScrollTo(BaseElement element) { }

	private void UpdateWindowState() { }

}

