namespace BlackDeck.Feature.BillingService;

[Nullable(0)]
[NullableContext(1)]
public class SayKitBillingService : IBillingService
{

	public override bool IsDebug
	{
		 get { } //Length: 8
	}

	public SayKitBillingService() { }

	public override void ConfirmPurchase(SKPurchasedProduct purchasedProduct, Action<Boolean, SKBillingError> onConfirmProductCompleted) { }

	public override bool get_IsDebug() { }

	public override void GetAvailableProducts(SKProductInfo[] productInfos, Action<SKProduct[], SKBillingError> onAvailableProductsFetched) { }

	public override void GetNonConfirmedProducts(Action<SKPurchasedProduct[], SKBillingError> onNonConfirmedProductsFetched) { }

	public override void GetPurchasedProducts(Action<String[], SKInAppSubscription[], SKBillingError> onPurchasedProductsFetched) { }

	public override void PurchaseProduct(SKProductInfo productInfo, Action<Boolean, SKPurchasedProduct, SKBillingError> onPurchaseProductCompleted, SKPurchaseOptions options = null, string offer = null, string placement = null) { }

	public override void RestorePurchases(Action<String[], SKInAppSubscription[], SKBillingError> onRestorePurchasesCompleted) { }

}

