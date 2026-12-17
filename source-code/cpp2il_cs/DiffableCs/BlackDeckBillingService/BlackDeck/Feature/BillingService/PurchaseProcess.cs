namespace BlackDeck.Feature.BillingService;

[Nullable(0)]
[NullableContext(1)]
public class PurchaseProcess
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<NetworkEventType> <>9__44_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal NetworkEventType <ProcessPurchaseValidate>b__44_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass45_0
	{
		[Nullable(0)]
		public string productId; //Field offset: 0x10

		public <>c__DisplayClass45_0() { }

		[NullableContext(0)]
		internal bool <GetPrice>b__0(IInAppPrices prices) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass47_0
	{
		[Nullable(0)]
		public PurchaseProcess <>4__this; //Field offset: 0x10
		public PurchaseProcessStatus status; //Field offset: 0x18

		public <>c__DisplayClass47_0() { }

		internal bool <WaitWhileStatus>b__0() { }

	}

	[CompilerGenerated]
	private struct <Confirm>d__41 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PurchaseProcess <>4__this; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestIAPClearPurchase> <>u__2; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ProcessPurchaseValidate>d__44 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public SKPurchasedProduct purchasedProduct; //Field offset: 0x18
		[Nullable(0)]
		public PurchaseProcess <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public IInAppProductsConfig inAppProductsConfig; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		private IapTransaction <transaction>5__2; //Field offset: 0x38
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultInventory>> <>u__1; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Purchase>d__39 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PurchaseProcess <>4__this; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestIAPAddPurchase> <>u__1; //Field offset: 0x28
		private Awaiter <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Validate>d__40 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PurchaseProcess <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public IInAppProductsConfig inAppProductsConfig; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WaitWhileStatus>d__47 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PurchaseProcess <>4__this; //Field offset: 0x18
		public PurchaseProcessStatus status; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IBillingService _billingService; //Field offset: 0x10
	[CompilerGenerated]
	private readonly SKProductInfo <ProductInfo>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly SKProduct <Product>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IReadOnlyList<IDataModelItem> <Loot>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[Nullable(2)]
	private readonly string <PackId>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[Nullable(2)]
	private readonly string <OfferId>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly string <ProductId>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly string <PlacementId>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly SKPurchaseOptions <Options>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[Nullable(2)]
	private string <ErrorMessage>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private PurchaseProcessStatus <Status>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[Nullable(2)]
	private SKPurchasedProduct <PurchasedProduct>k__BackingField; //Field offset: 0x68

	[Nullable(2)]
	public private string ErrorMessage
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		private set { } //Length: 8
	}

	public IReadOnlyList<IDataModelItem> Loot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(2)]
	public string OfferId
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
	}

	public SKPurchaseOptions Options
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(2)]
	public string PackId
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
	}

	public string PlacementId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SKProduct Product
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string ProductId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SKProductInfo ProductInfo
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(2)]
	public private SKPurchasedProduct PurchasedProduct
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		private set { } //Length: 8
	}

	public private PurchaseProcessStatus Status
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public PurchaseProcess(IBillingService billingService, SKProduct product, SKPurchasedProduct purchasedProduct, IReadOnlyList<IDataModelItem> loot, string packId, string offerId, string productId) { }

	public PurchaseProcess(IBillingService billingService, SKProduct product, SKProductInfo productInfo, IReadOnlyList<IDataModelItem> loot, string packId, string offerId, string productId, string placementId, SKPurchaseOptions options) { }

	[AsyncStateMachine(typeof(<Confirm>d__41))]
	public UniTask Confirm(CancellationToken cancellationToken) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_ErrorMessage() { }

	[CompilerGenerated]
	public IReadOnlyList<IDataModelItem> get_Loot() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_OfferId() { }

	[CompilerGenerated]
	public SKPurchaseOptions get_Options() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_PackId() { }

	[CompilerGenerated]
	public string get_PlacementId() { }

	[CompilerGenerated]
	public SKProduct get_Product() { }

	[CompilerGenerated]
	public string get_ProductId() { }

	[CompilerGenerated]
	public SKProductInfo get_ProductInfo() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public SKPurchasedProduct get_PurchasedProduct() { }

	[CompilerGenerated]
	public PurchaseProcessStatus get_Status() { }

	private DataPurchase GetDataPurchase() { }

	private float GetPrice(string productId, IInAppProductsConfig inAppProductsConfig) { }

	private string GetStoreId() { }

	private void OnPurchaseConfirmed(bool isSuccess, SKBillingError error) { }

	private void OnPurchaseProductCompleted(bool isSuccess, SKPurchasedProduct purchasedProduct, SKBillingError error) { }

	[AsyncStateMachine(typeof(<ProcessPurchaseValidate>d__44))]
	private UniTask ProcessPurchaseValidate(SKPurchasedProduct purchasedProduct, IInAppProductsConfig inAppProductsConfig, CancellationToken token) { }

	[AsyncStateMachine(typeof(<Purchase>d__39))]
	public UniTask Purchase(CancellationToken cancellationToken) { }

	private string PurchaseToString(SKPurchasedProduct purchasedProduct) { }

	[CompilerGenerated]
	[NullableContext(2)]
	private void set_ErrorMessage(string value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	private void set_PurchasedProduct(SKPurchasedProduct value) { }

	[CompilerGenerated]
	private void set_Status(PurchaseProcessStatus value) { }

	public void SetPurchasedProduct(SKPurchasedProduct product) { }

	[AsyncStateMachine(typeof(<Validate>d__40))]
	[NullableContext(2)]
	public UniTask Validate(IInAppProductsConfig inAppProductsConfig, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<WaitWhileStatus>d__47))]
	public UniTask WaitWhileStatus(PurchaseProcessStatus status, CancellationToken cancellationToken) { }

}

