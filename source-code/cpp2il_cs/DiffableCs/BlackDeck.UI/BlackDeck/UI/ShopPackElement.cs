namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ShopPackElement : PoolElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IGameItemWeight, Boolean> <>9__76_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDataModelItem, Boolean> <>9__82_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <ClickWithoutConfirmWindow>b__76_0(IGameItemWeight item) { }

		[NullableContext(0)]
		internal bool <ShowLoot>b__82_0(IDataModelItem l) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass81_0
	{
		[Nullable(0)]
		public TweenerCore<Vector3, Vector3, VectorOptions> buyAnimScale; //Field offset: 0x10
		[Nullable(0)]
		public ShopPackElement <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public TweenerCore<Single, Single, FloatOptions> buyAnimsFade; //Field offset: 0x20
		[Nullable(0)]
		public ShopElementItem animationItem; //Field offset: 0x28

		public <>c__DisplayClass81_0() { }

		internal void <BuyAnimation>b__0() { }

	}

	[CompilerGenerated]
	private struct <Purchase>d__79 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ShopPackElement <>4__this; //Field offset: 0x18
		public int amount; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x30
		[Nullable(0)]
		private Awaiter<IReadOnlyList<IDataModelItem>> <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <PurchaseOnAdReward>d__83 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ShopPackElement <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public RectTransform rectTransform; //Field offset: 0x20
		private CancellationToken <token>5__2; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x30
		[Nullable(0)]
		private Awaiter<IReadOnlyList<IDataModelItem>> <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private TMP_Text label; //Field offset: 0x50
	[SerializeField]
	private TMP_Text subtitle; //Field offset: 0x58
	[SerializeField]
	private DownloadImage tag; //Field offset: 0x60
	[SerializeField]
	private TMP_Text price; //Field offset: 0x68
	[SerializeField]
	private ShopElementItem shopElementItem; //Field offset: 0x70
	[SerializeField]
	private GameObject greenButtonParent; //Field offset: 0x78
	[SerializeField]
	private GameObject grayButtonParent; //Field offset: 0x80
	[SerializeField]
	private GameObject yellowButtonParent; //Field offset: 0x88
	[SerializeField]
	private GameObject lockParent; //Field offset: 0x90
	[SerializeField]
	private GameObject fullParent; //Field offset: 0x98
	[SerializeField]
	private GameObject maxParent; //Field offset: 0xA0
	[SerializeField]
	private DefaultButton buyButton; //Field offset: 0xA8
	[SerializeField]
	private DefaultButton selfRectButton; //Field offset: 0xB0
	[SerializeField]
	private ConditionButton conditionButton; //Field offset: 0xB8
	[SerializeField]
	[Space]
	private TimerBarUI lockTimer; //Field offset: 0xC0
	[SerializeField]
	private GameObject timeState; //Field offset: 0xC8
	[SerializeField]
	private GameObject outOfStockState; //Field offset: 0xD0
	[SerializeField]
	[Space]
	private TMP_Text lootText; //Field offset: 0xD8
	[SerializeField]
	private GameObject refreshParent; //Field offset: 0xE0
	[SerializeField]
	private TMP_Text refreshText; //Field offset: 0xE8
	[SerializeField]
	private ParticleSystem particleSystem; //Field offset: 0xF0
	[SerializeField]
	[Space]
	private AdBubbleTimerReduce adBubble; //Field offset: 0xF8
	[SerializeField]
	private RectTransform adButtonContainer; //Field offset: 0x100
	[SerializeField]
	private RectTransform buyButtonsContainer; //Field offset: 0x108
	[SerializeField]
	private AdButtonView adButtonView; //Field offset: 0x110
	[SerializeField]
	private ShopPackSubscriptionIndicator subscriptionIndicator; //Field offset: 0x118
	[SerializeField]
	[Space]
	private CanvasGroup sale; //Field offset: 0x120
	[SerializeField]
	private TMP_Text saleLabel; //Field offset: 0x128
	[SerializeField]
	private CanvasGroup profit; //Field offset: 0x130
	[SerializeField]
	private TMP_Text profitLabel; //Field offset: 0x138
	[SerializeField]
	private GameObject notificationAlert; //Field offset: 0x140
	private string _packId; //Field offset: 0x148
	private IConfigShopPack _config; //Field offset: 0x150
	private ILootPackages _lootPackages; //Field offset: 0x158
	private IFeatureShopPacks _featureShopPacks; //Field offset: 0x160
	private IFeatureTimer _featureTimer; //Field offset: 0x168
	private IFeatureAdRewards _featureAdRewards; //Field offset: 0x170
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0x178
	private DataFeatureResources _dataFeatureResources; //Field offset: 0x180
	private Vector3 _flyLootStartPosition; //Field offset: 0x188
	private int _selectTab; //Field offset: 0x194
	private UniTask _purchase; //Field offset: 0x198
	private UniTask _adRewardTask; //Field offset: 0x1A8
	[Nullable(2)]
	private Action _onBoughtCallback; //Field offset: 0x1B8
	private bool _isPackage; //Field offset: 0x1C0
	private bool _isGameItemView; //Field offset: 0x1C1
	private string _localizeLabel; //Field offset: 0x1C8
	private string _description; //Field offset: 0x1D0
	private bool _hasDescription; //Field offset: 0x1D8
	[Nullable(2)]
	private IDataModelItem _lootItem; //Field offset: 0x1E0
	private bool _showLootText; //Field offset: 0x1E8
	private bool _needShowRefresh; //Field offset: 0x1E9
	[Nullable(2)]
	private IDataModelShopPack _modelShopPack; //Field offset: 0x1F0
	private readonly List<ShopElementItem> _buyAnimationItems; //Field offset: 0x1F8
	private readonly List<Tween> _buyAnimsScale; //Field offset: 0x200
	private readonly List<Tween> _buyAnimsFade; //Field offset: 0x208

	public string Id
	{
		 get { } //Length: 8
	}

	public ShopPackElement() { }

	[CompilerGenerated]
	private void <ClickWithConfirmWindow>b__75_0() { }

	[CompilerGenerated]
	private void <ClickWithoutConfirmWindow>b__76_1() { }

	[CompilerGenerated]
	private void <OnAdBubbleClick>b__71_0(bool isSuccess) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <RefreshInfoText>b__66_0(IDataModelShopPack shopPack) { }

	private void BuyAnimation() { }

	private void CheckLockState(ShopPackState state) { }

	private void CheckProfit(ShopPackState state) { }

	private void CheckSale(ShopPackState state) { }

	private void CheckTag() { }

	private void Click() { }

	private void ClickWithConfirmWindow() { }

	private void ClickWithoutConfirmWindow() { }

	public string get_Id() { }

	private void InitAdBubble() { }

	private void InitSubscriptionIndicator() { }

	private bool IsAdBubbleAvailable() { }

	public void OnAdBubbleClick() { }

	public void OnAdButtonClick() { }

	private void OnAdHandler(RectTransform rect) { }

	public void OnBuyButtonClick() { }

	private void OnCompletePurchase(IReadOnlyList<IDataModelItem> loot) { }

	private void OnPurchaseHandler(int amount) { }

	[AsyncStateMachine(typeof(<Purchase>d__79))]
	private UniTask Purchase(int amount, CancellationToken token) { }

	[AsyncStateMachine(typeof(<PurchaseOnAdReward>d__83))]
	private UniTask PurchaseOnAdReward(RectTransform rectTransform) { }

	private void RefreshInfoText() { }

	public virtual void ResetElement() { }

	private void SetParticleColor(Color color) { }

	public void Setup(string packId, Action onBoughtCallback = null) { }

	private void SetupLoot() { }

	private void SetupPackage() { }

	private void ShowLoot(IReadOnlyList<IDataModelItem> loots) { }

	private void UpdateUI() { }

}

