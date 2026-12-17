namespace BlackDeck.Feature.BillingService;

[Nullable(0)]
[NullableContext(1)]
public class FeatureIapBillingService : FeatureBase, IFeatureIAP, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static InitDelegate <>9__69_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <InitFacebook>b__69_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass45_0
	{
		[Nullable(0)]
		public SKProduct product; //Field offset: 0x10

		public <>c__DisplayClass45_0() { }

		[NullableContext(0)]
		internal bool <TryPurchaseProduct>b__0(PurchaseProcess x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass49_0
	{
		[Nullable(0)]
		public string offerId; //Field offset: 0x10

		public <>c__DisplayClass49_0() { }

		[NullableContext(0)]
		internal bool <WasOfferPurchased>b__0(NetworkInventoryItem x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass60_0
	{
		[Nullable(0)]
		public string offerId; //Field offset: 0x10

		public <>c__DisplayClass60_0() { }

		[NullableContext(0)]
		internal bool <ShowRewardPopup>b__0(IDataOfferActive o) { }

	}

	[CompilerGenerated]
	private struct <ApplyOffer>d__57 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		public AsyncUniTaskMethodBuilder<IReadOnlyList`1<IDataModelItem>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string offerId; //Field offset: 0x20
		[Nullable(0)]
		public NetworkInventoryItem item; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		[Nullable(0)]
		private OfferPurchaseRequest <applyRequest>5__2; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<OfferPurchaseRequest> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ApplyShopPack>d__58 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		public AsyncUniTaskMethodBuilder<IReadOnlyList`1<IDataModelItem>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureIapBillingService <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public NetworkInventoryItem item; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		[Nullable(0)]
		private PurchaseShopRewardRequest <request>5__2; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<PurchaseShopRewardRequest> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ApplySubscription>d__56 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		public AsyncUniTaskMethodBuilder<IReadOnlyList`1<IDataModelItem>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string productId; //Field offset: 0x20
		[Nullable(0)]
		public FeatureIapBillingService <>4__this; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataSubscriptionDailyBoostRequest> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CheckAllPurchases>d__47 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureIapBillingService <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private SKPurchasedProduct[] <notConfirmedProducts>5__2; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Awaiter<SKPurchasedProduct[]> <>u__1; //Field offset: 0x30
		private Awaiter <>u__2; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private SKPurchasedProduct[] <>7__wrap2; //Field offset: 0x58
		private int <>7__wrap3; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CheckInventoryCompensation>d__53 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureIapBillingService <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<NetworkInventoryItem> <>7__wrap1; //Field offset: 0x28
		[Nullable(0)]
		private NetworkInventoryItem <inventoryItem>5__3; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IReadOnlyList<IDataModelItem> <reward>5__4; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Awaiter<IReadOnlyList<IDataModelItem>> <>u__1; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<AddPurchaseRequest> <>u__2; //Field offset: 0x58
		private Awaiter <>u__3; //Field offset: 0x70

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ConfirmProduct>d__48 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public SKPurchasedProduct purchasedProduct; //Field offset: 0x18
		[Nullable(0)]
		public FeatureIapBillingService <>4__this; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		private SKProductInfo <productInfo>5__2; //Field offset: 0x30
		[Nullable(0)]
		private NetworkInventoryItem <inventoryItem>5__3; //Field offset: 0x38
		[Nullable(0)]
		private PurchaseProcess <process>5__4; //Field offset: 0x40
		private Awaiter <>u__1; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Awaiter<IReadOnlyList<IDataModelItem>> <>u__2; //Field offset: 0x58
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<AddPurchaseRequest> <>u__3; //Field offset: 0x70

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <GetActiveSubscriptionProductId>d__52 : IEnumerable<String>, IEnumerable, IEnumerator<String>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private string <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		public FeatureIapBillingService <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private SKInAppSubscription[] <>7__wrap1; //Field offset: 0x30
		private int <>7__wrap2; //Field offset: 0x38

		private override string System.Collections.Generic.IEnumerator<System.String>.Current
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
		public <GetActiveSubscriptionProductId>d__52(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<String> System.Collections.Generic.IEnumerable<System.String>.GetEnumerator() { }

		[DebuggerHidden]
		private override string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <GetSubscriptionsData>d__50 : IEnumerable<SubscriptionIAPData>, IEnumerable, IEnumerator<SubscriptionIAPData>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private SubscriptionIAPData <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x38
		[Nullable(0)]
		public FeatureIapBillingService <>4__this; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private SKInAppSubscription[] <>7__wrap1; //Field offset: 0x48
		private int <>7__wrap2; //Field offset: 0x50

		private override SubscriptionIAPData System.Collections.Generic.IEnumerator<BlackDeck.SubscriptionIAPData>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 16
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 96
		}

		[DebuggerHidden]
		public <GetSubscriptionsData>d__50(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<SubscriptionIAPData> System.Collections.Generic.IEnumerable<BlackDeck.SubscriptionIAPData>.GetEnumerator() { }

		[DebuggerHidden]
		private override SubscriptionIAPData System.Collections.Generic.IEnumerator<BlackDeck.SubscriptionIAPData>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private struct <NonConfirmedPurchaseReceivedAsync>d__63 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureIapBillingService <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private SKPurchasedProduct[] <notConfirmedProducts>5__2; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Awaiter<SKPurchasedProduct[]> <>u__1; //Field offset: 0x30
		private Awaiter <>u__2; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private SKPurchasedProduct[] <>7__wrap2; //Field offset: 0x58
		private int <>7__wrap3; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <PurchaseComplete>d__66 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureIapBillingService <>4__this; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		[Nullable(0)]
		public NetworkInventoryItem inventoryItem; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RestorePurchases>d__46 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RestoreSubscription>d__32 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureIapBillingService <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Awaiter<SKInAppSubscription[]> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TryPurchaseProduct>d__45 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<PurchaseResult> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IShopItemConfig packConfig; //Field offset: 0x20
		[Nullable(0)]
		public FeatureIapBillingService <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public string offerId; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyList<IDataModelItem> loot; //Field offset: 0x38
		public CancellationToken token; //Field offset: 0x40
		[Nullable(0)]
		private SelectorPaymentServicePopUp <selectorPaymentServicePopUp>5__2; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<PurchaseResult> <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TryPurchaseProductInternal>d__54 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<PurchaseResult> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public SelectorPaymentServicePopUp selector; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyList<IDataModelItem> loot; //Field offset: 0x28
		[Nullable(0)]
		public SKProduct product; //Field offset: 0x30
		[Nullable(0)]
		public FeatureIapBillingService <>4__this; //Field offset: 0x38
		[Nullable(0)]
		public string shopItemId; //Field offset: 0x40
		[Nullable(0)]
		public string offerId; //Field offset: 0x48
		public CancellationToken token; //Field offset: 0x50
		[Nullable(0)]
		private SKProductInfo <productInfo>5__2; //Field offset: 0x58
		[Nullable(0)]
		private PurchaseProcess <process>5__3; //Field offset: 0x60
		private Awaiter <>u__1; //Field offset: 0x68
		[Nullable(0)]
		private NetworkInventoryItem <inventoryItem>5__4; //Field offset: 0x70
		private Awaiter <>u__2; //Field offset: 0x78
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<PurchaseResult> <>u__3; //Field offset: 0x88
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Awaiter<IReadOnlyList<IDataModelItem>> <>u__4; //Field offset: 0xA0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<AddPurchaseRequest> <>u__5; //Field offset: 0xB8

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UpdatePaymentStatistics>d__68 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureIapBillingService <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WasOfferPurchased>d__49 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string offerId; //Field offset: 0x20
		[Nullable(0)]
		public FeatureIapBillingService <>4__this; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(0)]
		private <>c__DisplayClass49_0 <>8__1; //Field offset: 0x38
		private Awaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Nullable(2)]
	private Action<NetworkInventoryItem> OnProductPurchased; //Field offset: 0x10
	[CompilerGenerated]
	private bool <InPurchaseProcess>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsSubscriptionDataReady>k__BackingField; //Field offset: 0x19
	private readonly PriceFormat _priceFormat; //Field offset: 0x20
	private readonly Dictionary<String, SKPurchasedProduct> _transactionCache; //Field offset: 0x28
	private readonly List<PurchaseProcess> _purchaseProcesses; //Field offset: 0x30
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private SKInAppSubscription[] _activeSubscriptions; //Field offset: 0x38
	private Nullable<SubscriptionIAPData> _activeSessionSubscribe; //Field offset: 0x40
	private IFeatureApplication _featureApplication; //Field offset: 0x68
	private ExternalPaymentService _externalPaymentService; //Field offset: 0x70
	private PurchasedProducts _purchasedProducts; //Field offset: 0x78
	private PurchaseInventory _purchaseInventory; //Field offset: 0x80
	private IBillingService _billingService; //Field offset: 0x88
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private Dictionary<String, SKProduct> _products; //Field offset: 0x90
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private Dictionary<String, SKProductInfo> _productInfos; //Field offset: 0x98
	private int _iapInitTryCount; //Field offset: 0xA0
	[CompilerGenerated]
	[Nullable(2)]
	private IInAppProductsConfig <InAppProductsConfig>k__BackingField; //Field offset: 0xA8
	private Nullable<Boolean> _isPurchaseReceiveRetry; //Field offset: 0xB0

	[Nullable(2)]
	public override event Action<NetworkInventoryItem> OnProductPurchased
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 add { } //Length: 176
		[CompilerGenerated]
		[NullableContext(2)]
		 remove { } //Length: 176
	}

	[Nullable(2)]
	public private override IInAppProductsConfig InAppProductsConfig
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		private set { } //Length: 8
	}

	public private override bool InPurchaseProcess
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public override bool IsInitialized
	{
		 get { } //Length: 16
	}

	public override bool IsInventoryLoaded
	{
		 get { } //Length: 36
	}

	public override bool IsSubscription
	{
		 get { } //Length: 92
	}

	public override bool IsSubscriptionCanceled
	{
		 get { } //Length: 8
	}

	public private override bool IsSubscriptionDataReady
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public FeatureIapBillingService() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void add_OnProductPurchased(Action<NetworkInventoryItem> value) { }

	[AsyncStateMachine(typeof(<ApplyOffer>d__57))]
	private UniTask<IReadOnlyList`1<IDataModelItem>> ApplyOffer(string offerId, NetworkInventoryItem item, CancellationToken cancellationToken) { }

	private UniTask<IReadOnlyList`1<IDataModelItem>> ApplyPurchaseItem(NetworkInventoryItem item, SKProductType productType, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<ApplyShopPack>d__58))]
	private UniTask<IReadOnlyList`1<IDataModelItem>> ApplyShopPack(NetworkInventoryItem item, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<ApplySubscription>d__56))]
	private UniTask<IReadOnlyList`1<IDataModelItem>> ApplySubscription(string productId, CancellationToken cancellationToken) { }

	public override void CancelSubscription(IReadOnlyList<String> productPriority) { }

	[AsyncStateMachine(typeof(<CheckAllPurchases>d__47))]
	public override UniTask CheckAllPurchases(CancellationToken token) { }

	[AsyncStateMachine(typeof(<CheckInventoryCompensation>d__53))]
	public override UniTask CheckInventoryCompensation(CancellationToken token) { }

	[AsyncStateMachine(typeof(<ConfirmProduct>d__48))]
	private UniTask ConfirmProduct(SKPurchasedProduct purchasedProduct, CancellationToken token) { }

	private void DataEventDayCircleChangedHandler() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override IInAppProductsConfig get_InAppProductsConfig() { }

	[CompilerGenerated]
	public override bool get_InPurchaseProcess() { }

	public override bool get_IsInitialized() { }

	public override bool get_IsInventoryLoaded() { }

	public override bool get_IsSubscription() { }

	public override bool get_IsSubscriptionCanceled() { }

	[CompilerGenerated]
	public override bool get_IsSubscriptionDataReady() { }

	[IteratorStateMachine(typeof(<GetActiveSubscriptionProductId>d__52))]
	public override IEnumerable<String> GetActiveSubscriptionProductId() { }

	public override string GetDiscountPriceString(float discountValue, string productId) { }

	public override string GetOrderId(IapTransaction transaction) { }

	public override string GetProductPriceString(string productId, bool isIsoCurrencyCode = false) { }

	[IteratorStateMachine(typeof(<GetSubscriptionsData>d__50))]
	public override IEnumerable<SubscriptionIAPData> GetSubscriptionsData() { }

	public override IapTransaction GetTransaction(string productId) { }

	private void InitCultureInfo() { }

	private void InitFacebook() { }

	public override void Initialize(IInAppProductsConfig inAppProductsConfig) { }

	public override void NonConfirmedPurchaseReceived() { }

	[AsyncStateMachine(typeof(<NonConfirmedPurchaseReceivedAsync>d__63))]
	private UniTask NonConfirmedPurchaseReceivedAsync(CancellationToken token) { }

	private void OnAvailableProductsFetched(SKProduct[] products, SKBillingError billingError) { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	[AsyncStateMachine(typeof(<PurchaseComplete>d__66))]
	private UniTask PurchaseComplete(NetworkInventoryItem inventoryItem, CancellationToken cancellationToken) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void remove_OnProductPurchased(Action<NetworkInventoryItem> value) { }

	[AsyncStateMachine(typeof(<RestorePurchases>d__46))]
	public override UniTask RestorePurchases(CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<RestoreSubscription>d__32))]
	public override UniTask RestoreSubscription(CancellationToken token) { }

	private void SendFacebookEvent(SKPurchasedProduct purchasedProduct, SKProduct product) { }

	[CompilerGenerated]
	[NullableContext(2)]
	private void set_InAppProductsConfig(IInAppProductsConfig value) { }

	[CompilerGenerated]
	private void set_InPurchaseProcess(bool value) { }

	[CompilerGenerated]
	private void set_IsSubscriptionDataReady(bool value) { }

	private void SetActiveSubscriptions(SKInAppSubscription[] subscriptions) { }

	private IBaseWindow ShowRewardPopup(string productId, string offerId, IReadOnlyList<IDataModelItem> rewards, bool isExternalShop) { }

	private bool TryGetPurchaseProcess(SKPurchasedProduct purchasedProduct, out PurchaseProcess process) { }

	[AsyncStateMachine(typeof(<TryPurchaseProduct>d__45))]
	public override UniTask<PurchaseResult> TryPurchaseProduct(IShopItemConfig packConfig, IReadOnlyList<IDataModelItem> loot, string offerId, CancellationToken token) { }

	[AsyncStateMachine(typeof(<TryPurchaseProductInternal>d__54))]
	[NullableContext(2)]
	private UniTask<PurchaseResult> TryPurchaseProductInternal(SKProduct product, IReadOnlyList<IDataModelItem> loot, string shopItemId, string offerId, SelectorPaymentServicePopUp selector, CancellationToken token) { }

	[AsyncStateMachine(typeof(<UpdatePaymentStatistics>d__68))]
	private UniTask UpdatePaymentStatistics(CancellationToken token) { }

	[AsyncStateMachine(typeof(<WasOfferPurchased>d__49))]
	[NullableContext(0)]
	public override UniTask<Boolean> WasOfferPurchased(string offerId, CancellationToken token) { }

}

