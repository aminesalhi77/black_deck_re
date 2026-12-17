using System;
using SayKitInternal;

namespace BlackDeck.Feature.BillingService;

public interface IBillingService
{
	bool IsDebug { get; }

	void GetAvailableProducts(SKProductInfo[] productInfos, Action<SKProduct[], SKBillingError> onAvailableProductsFetched);

	void PurchaseProduct(SKProductInfo productInfo, Action<bool, SKPurchasedProduct, SKBillingError> onPurchaseProductCompleted, SKPurchaseOptions options = null, string offer = null, string placement = null);

	void ConfirmPurchase(SKPurchasedProduct purchasedProduct, Action<bool, SKBillingError> onConfirmProductCompleted);

	void GetPurchasedProducts(Action<string[], SKInAppSubscription[], SKBillingError> onPurchasedProductsFetched);

	void GetNonConfirmedProducts(Action<SKPurchasedProduct[], SKBillingError> onNonConfirmedProductsFetched);

	void RestorePurchases(Action<string[], SKInAppSubscription[], SKBillingError> onRestorePurchasesCompleted);
}
