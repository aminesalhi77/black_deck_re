using System;
using SayKitInternal;

namespace BlackDeck.Feature.BillingService;

public class SayKitBillingService : IBillingService
{
	public bool IsDebug => false;

	public void GetAvailableProducts(SKProductInfo[] productInfos, Action<SKProduct[], SKBillingError> onAvailableProductsFetched)
	{
	}

	public void PurchaseProduct(SKProductInfo productInfo, Action<bool, SKPurchasedProduct, SKBillingError> onPurchaseProductCompleted, SKPurchaseOptions options = null, string offer = null, string placement = null)
	{
	}

	public void ConfirmPurchase(SKPurchasedProduct purchasedProduct, Action<bool, SKBillingError> onConfirmProductCompleted)
	{
	}

	public void GetPurchasedProducts(Action<string[], SKInAppSubscription[], SKBillingError> onPurchasedProductsFetched)
	{
	}

	public void GetNonConfirmedProducts(Action<SKPurchasedProduct[], SKBillingError> onNonConfirmedProductsFetched)
	{
	}

	public void RestorePurchases(Action<string[], SKInAppSubscription[], SKBillingError> onRestorePurchasesCompleted)
	{
	}
}
