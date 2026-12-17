namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BaseOfferPanel : PoolElement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_0
	{
		[Nullable(0)]
		public string offerId; //Field offset: 0x10

		public <>c__DisplayClass34_0() { }

		[NullableContext(0)]
		internal bool <ShowReward>b__0(IDataOfferActive o) { }

	}

	[CompilerGenerated]
	private struct <PurchaseProcess>d__32 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BaseOfferPanel <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<PurchaseResult> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetupReal>d__29 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BaseOfferPanel <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public TMP_Text priceText; //Field offset: 0x20
		[Nullable(0)]
		public GameObject saleState; //Field offset: 0x28
		[Nullable(0)]
		public TMP_Text oldPriceText; //Field offset: 0x30
		[Nullable(0)]
		public TMP_Text saleText; //Field offset: 0x38
		public CancellationToken token; //Field offset: 0x40
		private bool <isSale>5__2; //Field offset: 0x48
		private Awaiter <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string LoadingKey = "Windows.Offers.Loading"; //Field offset: 0x0
	private const string FormatGem = "<sprite name=Gem> {0}"; //Field offset: 0x0
	private const string FormatCoin = "<sprite name=Coin> {0}"; //Field offset: 0x0
	[CompilerGenerated]
	private Action OnCloseOffer; //Field offset: 0x50
	protected IFeatureOffers FeatureOffers; //Field offset: 0x58
	protected IFeatureIAP FeatureIAP; //Field offset: 0x60
	protected IDataOfferActive Progress; //Field offset: 0x68
	protected SourceType Source; //Field offset: 0x70
	protected IOfferConfig Config; //Field offset: 0x78
	protected ILocalization Localization; //Field offset: 0x80
	protected IUI UI; //Field offset: 0x88
	protected CancellationToken Token; //Field offset: 0x90
	private bool _setupRealBreak; //Field offset: 0x98
	private IOfferConfig _buyOfferConfig; //Field offset: 0xA0
	private UniTask _buyOffer; //Field offset: 0xA8

	public event Action OnCloseOffer
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	protected bool IsInStock
	{
		 get { } //Length: 736
	}

	protected bool IsTimer
	{
		 get { } //Length: 628
	}

	public string OfferId
	{
		 get { } //Length: 172
	}

	public BaseOfferPanel() { }

	[CompilerGenerated]
	private bool <SetupReal>b__29_0() { }

	[CompilerGenerated]
	public void add_OnCloseOffer(Action value) { }

	protected void BuyOffer() { }

	protected bool get_IsInStock() { }

	protected bool get_IsTimer() { }

	public string get_OfferId() { }

	public override float GetHeight() { }

	protected override void OnBuyCallBack(string offerId, IReadOnlyList<IDataModelItem> rewards) { }

	public virtual void OnCreate() { }

	private void PreBuy() { }

	[AsyncStateMachine(typeof(<PurchaseProcess>d__32))]
	private UniTask PurchaseProcess(CancellationToken token) { }

	public override void Refresh() { }

	[CompilerGenerated]
	public void remove_OnCloseOffer(Action value) { }

	public virtual void ResetElement() { }

	public override void Setup(IDataOfferActive progress, SourceType source) { }

	[AsyncStateMachine(typeof(<SetupReal>d__29))]
	protected UniTask SetupReal(TMP_Text priceText, GameObject saleState, TMP_Text saleText, TMP_Text oldPriceText, CancellationToken token) { }

	protected void SetupResource(TMP_Text priceText, GameObject saleState, TMP_Text saleText, TMP_Text oldPriceText) { }

	private void ShowReward(string offerId, IReadOnlyList<IDataModelItem> rewards) { }

}

