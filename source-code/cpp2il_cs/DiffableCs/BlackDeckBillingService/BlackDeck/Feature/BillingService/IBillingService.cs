namespace BlackDeck.Feature.BillingService;

[NullableContext(1)]
public interface IBillingService
{

	public bool IsDebug
	{
		 get { } //Length: 0
	}

	public void ConfirmPurchase(SKPurchasedProduct purchasedProduct, Action<Boolean, SKBillingError> onConfirmProductCompleted) { }

	public bool get_IsDebug() { }

	public void GetAvailableProducts(SKProductInfo[] productInfos, Action<SKProduct[], SKBillingError> onAvailableProductsFetched) { }

	public void GetNonConfirmedProducts(Action<SKPurchasedProduct[], SKBillingError> onNonConfirmedProductsFetched) { }

	public void GetPurchasedProducts(Action<String[], SKInAppSubscription[], SKBillingError> onPurchasedProductsFetched) { }

	public void PurchaseProduct(SKProductInfo productInfo, Action<Boolean, SKPurchasedProduct, SKBillingError> onPurchaseProductCompleted, SKPurchaseOptions options = null, string offer = null, string placement = null) { }

	public void RestorePurchases(Action<String[], SKInAppSubscription[], SKBillingError> onRestorePurchasesCompleted) { }

}

