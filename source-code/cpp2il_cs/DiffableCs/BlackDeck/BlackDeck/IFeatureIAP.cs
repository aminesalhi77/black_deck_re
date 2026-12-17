namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureIAP : IFeature
{

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	public event Action<NetworkInventoryItem> OnProductPurchased
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[Nullable(2)]
	public IInAppProductsConfig InAppProductsConfig
	{
		[NullableContext(2)]
		 get { } //Length: 0
	}

	public bool InPurchaseProcess
	{
		 get { } //Length: 0
	}

	public bool IsInitialized
	{
		 get { } //Length: 0
	}

	public bool IsInventoryLoaded
	{
		 get { } //Length: 0
	}

	public bool IsSubscription
	{
		 get { } //Length: 0
	}

	public bool IsSubscriptionCanceled
	{
		 get { } //Length: 0
	}

	public bool IsSubscriptionDataReady
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnProductPurchased(Action<NetworkInventoryItem> value) { }

	public void CancelSubscription(IReadOnlyList<String> productPriority) { }

	public UniTask CheckAllPurchases(CancellationToken token) { }

	public UniTask CheckInventoryCompensation(CancellationToken token) { }

	[NullableContext(2)]
	public IInAppProductsConfig get_InAppProductsConfig() { }

	public bool get_InPurchaseProcess() { }

	public bool get_IsInitialized() { }

	public bool get_IsInventoryLoaded() { }

	public bool get_IsSubscription() { }

	public bool get_IsSubscriptionCanceled() { }

	public bool get_IsSubscriptionDataReady() { }

	public IEnumerable<String> GetActiveSubscriptionProductId() { }

	public string GetDiscountPriceString(float discountValue, string productId) { }

	public string GetOrderId(IapTransaction transaction) { }

	public string GetProductPriceString(string productId, bool isIsoCurrencyCode = false) { }

	public IEnumerable<SubscriptionIAPData> GetSubscriptionsData() { }

	public IapTransaction GetTransaction(string productId) { }

	public void Initialize(IInAppProductsConfig inAppProductsConfig) { }

	public void NonConfirmedPurchaseReceived() { }

	[CompilerGenerated]
	public void remove_OnProductPurchased(Action<NetworkInventoryItem> value) { }

	public UniTask RestorePurchases(CancellationToken token) { }

	public UniTask RestoreSubscription(CancellationToken token) { }

	public UniTask<PurchaseResult> TryPurchaseProduct(IShopItemConfig packConfig, IReadOnlyList<IDataModelItem> loot, string offerId, CancellationToken token) { }

	[NullableContext(0)]
	public UniTask<Boolean> WasOfferPurchased(string offerId, CancellationToken token) { }

}

