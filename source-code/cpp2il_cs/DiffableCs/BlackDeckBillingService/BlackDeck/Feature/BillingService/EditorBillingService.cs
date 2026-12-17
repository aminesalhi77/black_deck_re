namespace BlackDeck.Feature.BillingService;

[Nullable(0)]
[NullableContext(1)]
public class EditorBillingService : IBillingService
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		[Nullable(0)]
		public SKProductInfo productInfo; //Field offset: 0x10

		public <>c__DisplayClass6_0() { }

		[NullableContext(0)]
		internal bool <GetAvailableProducts>b__0(IInAppPrices x) { }

	}

	[CompilerGenerated]
	private struct <PurchaseProductAsync>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public int delay; //Field offset: 0x18
		[Nullable(0)]
		public EditorBillingService <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public SKPurchasedProduct product; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string CurrencyCode = "USD"; //Field offset: 0x0
	private readonly IInAppProductsConfig _inAppProductsConfig; //Field offset: 0x10
	private readonly List<SKPurchasedProduct> _notConfirmedProducts; //Field offset: 0x18

	public override bool IsDebug
	{
		 get { } //Length: 8
	}

	public EditorBillingService(IInAppProductsConfig inAppProductsConfig) { }

	public override void ConfirmPurchase(SKPurchasedProduct purchasedProduct, Action<Boolean, SKBillingError> onConfirmProductCompleted) { }

	public override bool get_IsDebug() { }

	public override void GetAvailableProducts(SKProductInfo[] productInfos, Action<SKProduct[], SKBillingError> onAvailableProductsFetched) { }

	public override void GetNonConfirmedProducts(Action<SKPurchasedProduct[], SKBillingError> onNonConfirmedProductsFetched) { }

	public override void GetPurchasedProducts(Action<String[], SKInAppSubscription[], SKBillingError> onPurchasedProductsFetched) { }

	public override void PurchaseProduct(SKProductInfo productInfo, Action<Boolean, SKPurchasedProduct, SKBillingError> onPurchaseProductCompleted, SKPurchaseOptions options = null, string offer = null, string placement = null) { }

	[AsyncStateMachine(typeof(<PurchaseProductAsync>d__12))]
	private UniTask PurchaseProductAsync(SKPurchasedProduct product, int delay) { }

	public override void RestorePurchases(Action<String[], SKInAppSubscription[], SKBillingError> onRestorePurchasesCompleted) { }

}

